using System.Linq;
using System.Numerics;
using Unity.Mathematics;


namespace ET.Client
{
    //[Timer(TimerType.BattleRound)]
    
    [Invoke(TimerInvokeType.BattleRound)]
    public class AdventureBattleRoundTimer: ATimer<AdventureComponent>
    {
        protected override void Run(AdventureComponent t)
        {
            t?.PlayOneBattleRound().NoContext();
        }
    }

    [FriendOf(typeof (AdventureComponent))]
    public static class AdventureComponentSystem
    {
        public static void SetBattleRandomSeed(this AdventureComponent self)
        {
            uint seed = (uint) UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene()).GetComponent<NumericComponent>()
                    .GetAsInt(NumericType.BattleRandomSeed);
            if (self.Random == null)
            {
                self.Random = new SRandom(seed);
            }
            else
            {
                self.Random.SetRandomSeed(seed);
            }
        }

        public static void ResetAdventure(this AdventureComponent self)
        {
            foreach (long l in self.EnemyIdList)
            {
                self.Root().CurrentScene().GetComponent<UnitComponent>().Remove(l);
            }

            self.Root().GetComponent<TimerComponent>()?.Remove(ref self.Battletimer);
            self.Battletimer = 0;
            self.Round = 0;
            self.EnemyIdList.Clear();
            self.AliveEnemyIdList.Clear();

            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());
            int maxHp = unit.GetComponent<NumericComponent>().GetAsInt(NumericType.HPValue);
            unit.GetComponent<NumericComponent>().Set(NumericType.Hp, maxHp);
            unit.GetComponent<NumericComponent>().Set(NumericType.IsAlive, 1);
            EventSystem.Instance.Publish(self.Root(), new EventType.AdventureRoundReset() {ClientScene = self.Root() });
        }

        public static async ETTask StartAdventure(this AdventureComponent self)
        {
            self.ResetAdventure();
            await self.CreateAdventureEnemy();
            self.Battletimer = self.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow()+ 500, TimerInvokeType.BattleRound, self);
        }

        public static async ETTask CreateAdventureEnemy(this AdventureComponent self)
        {
            //根据关卡ID创建怪物
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());
            int levelId = unit.GetComponent<NumericComponent>().GetAsInt(NumericType.AdventureState);
            BattleLevelConfig battleLevelConfig = BattleLevelConfigCategory.Instance.Get(levelId);
            float y = 0;
            foreach (int monsterId in battleLevelConfig.MonsterIds)
            {
                y++;
                Unit monsterUnit = UnitFactory.CreateMonster(self.Root().CurrentScene(), monsterId);
                monsterUnit.Position = new float3(1.5f, -2 + y, 0);
                self.EnemyIdList.Add(monsterUnit.Id);
            }

            await ETTask.CompletedTask;
        }

        public static async ETTask PlayOneBattleRound(this AdventureComponent self)
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());
            if (self.Round%2==0)
            {
                //玩家回合
                Unit monster = self.GetTargetMonsterUnit();
                EventSystem.Instance.PublishAsync(self.Root(),
                    new EventType.AdventureBattleRoundView() { ClientScene = self.Root(), AttackUnit = unit, TargetUnit = monster }).NoContext();
                EventSystem.Instance.Publish(self.Root(),
                    new EventType.AdventureBattleRound() { ClientScene = self.Root(), AttackUnit = unit, TargetUnit = monster });

                await self.Root().GetComponent<TimerComponent>().WaitAsync(1000);
            }
            else
            {
                // 敌人回合
                foreach (long l in self.EnemyIdList)
                {
                    if (!unit.IsAlive())
                    {
                        break;
                    }

                    Unit monster = self.Root().CurrentScene().GetComponent<UnitComponent>().Get(l);
                    if (!monster.IsAlive())
                    {
                        continue;
                    }
                    
                    
                    EventSystem.Instance.PublishAsync(self.Root(),
                        new EventType.AdventureBattleRoundView() { ClientScene = self.Root(), AttackUnit = monster, TargetUnit = unit }).NoContext();
                    EventSystem.Instance.Publish(self.Root(),
                        new EventType.AdventureBattleRound() { ClientScene = self.Root(),AttackUnit = monster, TargetUnit = unit });
                    

                    await self.Root().GetComponent<TimerComponent>().WaitAsync(1000);
                }
            }
            self.BattleRoundOver();
        }

        public static void BattleRoundOver(this AdventureComponent self)
        {
            ++self.Round;
            BattleRoundResult battleRoundResult = self.GetBattleRoundResult();
            Log.Debug($"当前回合结果:{battleRoundResult}");
            switch (battleRoundResult)
            {
                case BattleRoundResult.KeepBattle:
                    self.Battletimer = self.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow()+500, TimerInvokeType.BattleRound, self);
                    break;
                case BattleRoundResult.WinBattle:
                    Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());
                    EventSystem.Instance.Publish(self.Root(),new EventType.AdventureBattleOver() { ClientScene = self.Root(), WinUnit = unit });
                    break;
                case BattleRoundResult.LoseBattle:
                    foreach (long l in self.EnemyIdList)
                    {
                        Unit monster = self.Root().CurrentScene().GetComponent<UnitComponent>().Get(l);
                        if (!monster.IsAlive())
                        {
                            continue;
                        }
                        EventSystem.Instance.Publish(self.Root(),new EventType.AdventureBattleOver() { ClientScene = self.Root(), WinUnit = monster });
                    }
                    break;
                
            }
            EventSystem.Instance.Publish(self.Root(),new EventType.AdventureBattleReport() { Round = self.Round,BattleRoundResult = (BattleRoundResult)battleRoundResult,ClientScene = self.Root()});
        }
        
        public static BattleRoundResult GetBattleRoundResult(this AdventureComponent self)
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());
            if (!unit.IsAlive())
            {
                return BattleRoundResult.LoseBattle;
            }

            Unit monster = self.GetTargetMonsterUnit();
            if (monster == null)
            {
                return BattleRoundResult.WinBattle;
            }

            return BattleRoundResult.KeepBattle;

        }

        public static Unit GetTargetMonsterUnit(this AdventureComponent self)
        {
            self.AliveEnemyIdList.Clear();
            foreach (long l in self.EnemyIdList)
            {
                Unit monster = self.Root().CurrentScene().GetComponent<UnitComponent>().Get(l);
                if (monster.IsAlive())
                {
                    self.AliveEnemyIdList.Add(l);
                }
            }

            if (self.AliveEnemyIdList.Count<=0)
            {
                return null;
            }

            return self.Root().CurrentScene().GetComponent<UnitComponent>().Get(self.AliveEnemyIdList.First());
        }
    }
}