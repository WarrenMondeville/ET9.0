using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Unity.Mathematics;

namespace Lemon.Client
{
    public partial class AdventureNode:Entity
    {
        public long Battletimer = 0;
        public int Round = 0;
        public List<long> EnemyIdList = new List<long>();
        public List<long> AliveEnemyIdList = new List<long>();
        public SRandom Random { get; set; }

            [Invoke(TimerInvokeType.BattleRound)]
            public class AdventureBattleRoundTimer: ATimer<AdventureNode>
            {
                protected override void Run(AdventureNode t)
                {
                    if (t != null)
                    {
                        t.PlayOneBattleRound().Forget();
                    }
                }
            }

        public void SetBattleRandomSeed()
        {
            uint seed = (uint) UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root())).GetNode<NumericNode>()
                    .GetAsInt(NumericType.BattleRandomSeed);
            if (this.Random == null)
            {
                this.Random = new SRandom(seed);
            }
            else
            {
                this.Random.SetRandomSeed(seed);
            }
        }

        public void ResetAdventure()
        {
            foreach (long l in this.EnemyIdList)
            {
                CurrentScenesNode.CurrentScene(this.Root()).GetNode<UnitNode>().Remove(l);
            }

            this.Root().GetNode<TimerNode>()?.Remove(ref this.Battletimer);
            this.Battletimer = 0;
            this.Round = 0;
            this.EnemyIdList.Clear();
            this.AliveEnemyIdList.Clear();

            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root()));
            int maxHp = unit.GetNode<NumericNode>().GetAsInt(NumericType.HPValue);
            unit.GetNode<NumericNode>().Set(NumericType.Hp, maxHp);
            unit.GetNode<NumericNode>().Set(NumericType.IsAlive, 1);
            EventSystem.Instance.Publish(this.Root(), new EventType.AdventureRoundReset() {ClientScene = this.Root() });
        }

        public async UniTask StartAdventure()
        {
            this.ResetAdventure();
            await this.CreateAdventureEnemy();
            this.Battletimer = this.Root().GetNode<TimerNode>().NewOnceTimer(TimeInfo.Instance.ServerNow()+ 500, TimerInvokeType.BattleRound, this);
        }

        public async UniTask CreateAdventureEnemy()
        {
            //根据关卡ID创建怪物
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root()));
            int levelId = unit.GetNode<NumericNode>().GetAsInt(NumericType.AdventureState);
            BattleLevelConfig battleLevelConfig = BattleLevelConfigCategory.Instance.Get(levelId);
            float y = 0;
            foreach (int monsterId in battleLevelConfig.MonsterIds)
            {
                y++;
                Unit monsterUnit = UnitFactory.CreateMonster(CurrentScenesNode.CurrentScene(this.Root()), monsterId);
                monsterUnit.Position = new float3(1.5f, -2 + y, 0);
                this.EnemyIdList.Add(monsterUnit.Id);
            }

            await UniTask.CompletedTask;
        }

        public async UniTask PlayOneBattleRound()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root()));
            if (this.Round%2==0)
            {
                //玩家回合
                Unit monster = this.GetTargetMonsterUnit();
                EventSystem.Instance.PublishAsync(this.Root(),
                    new EventType.AdventureBattleRoundView() { ClientScene = this.Root(), AttackUnit = unit, TargetUnit = monster }).Forget();
                EventSystem.Instance.Publish(this.Root(),
                    new EventType.AdventureBattleRound() { ClientScene = this.Root(), AttackUnit = unit, TargetUnit = monster });

                await this.Root().GetNode<TimerNode>().WaitAsync(1000);
            }
            else
            {
                // 敌人回合
                foreach (long l in this.EnemyIdList)
                {
                    if (!unit.IsAlive())
                    {
                        break;
                    }

                    Unit monster = CurrentScenesNode.CurrentScene(this.Root()).GetNode<UnitNode>().Get(l);
                    if (!monster.IsAlive())
                    {
                        continue;
                    }


                    EventSystem.Instance.PublishAsync(this.Root(),
                        new EventType.AdventureBattleRoundView() { ClientScene = this.Root(), AttackUnit = monster, TargetUnit = unit }).Forget();
                    EventSystem.Instance.Publish(this.Root(),
                        new EventType.AdventureBattleRound() { ClientScene = this.Root(),AttackUnit = monster, TargetUnit = unit });


                    await this.Root().GetNode<TimerNode>().WaitAsync(1000);
                }
            }
            this.BattleRoundOver();
        }

        public void BattleRoundOver()
        {
            ++this.Round;
            BattleRoundResult battleRoundResult = this.GetBattleRoundResult();
            Log.Debug($"当前回合结果:{battleRoundResult}");
            switch (battleRoundResult)
            {
                case BattleRoundResult.KeepBattle:
                    this.Battletimer = this.Root().GetNode<TimerNode>().NewOnceTimer(TimeInfo.Instance.ServerNow()+500, TimerInvokeType.BattleRound, this);
                    break;
                case BattleRoundResult.WinBattle:
                    Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root()));
                    EventSystem.Instance.Publish(this.Root(),new EventType.AdventureBattleOver() { ClientScene = this.Root(), WinUnit = unit });
                    break;
                case BattleRoundResult.LoseBattle:
                    foreach (long l in this.EnemyIdList)
                    {
                        Unit monster = CurrentScenesNode.CurrentScene(this.Root()).GetNode<UnitNode>().Get(l);
                        if (!monster.IsAlive())
                        {
                            continue;
                        }
                        EventSystem.Instance.Publish(this.Root(),new EventType.AdventureBattleOver() { ClientScene = this.Root(), WinUnit = monster });
                    }
                    break;

            }
            EventSystem.Instance.Publish(this.Root(),new EventType.AdventureBattleReport() { Round = this.Round,BattleRoundResult = (BattleRoundResult)battleRoundResult,ClientScene = this.Root()});
        }

        public BattleRoundResult GetBattleRoundResult()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root()));
            if (!unit.IsAlive())
            {
                return BattleRoundResult.LoseBattle;
            }

            Unit monster = this.GetTargetMonsterUnit();
            if (monster == null)
            {
                return BattleRoundResult.WinBattle;
            }

            return BattleRoundResult.KeepBattle;

        }

        public Unit GetTargetMonsterUnit()
        {
            this.AliveEnemyIdList.Clear();
            foreach (long l in this.EnemyIdList)
            {
                Unit monster = CurrentScenesNode.CurrentScene(this.Root()).GetNode<UnitNode>().Get(l);
                if (monster.IsAlive())
                {
                    this.AliveEnemyIdList.Add(l);
                }
            }

            if (this.AliveEnemyIdList.Count<=0)
            {
                return null;
            }

            return CurrentScenesNode.CurrentScene(this.Root()).GetNode<UnitNode>().Get(this.AliveEnemyIdList.First());
        }
    }
}