using System;
using ET.EventType;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class AdventureBattleRoundEvent_CalculateDamage: AEvent<Scene, EventType.AdventureBattleRound>
    {
        protected override async ETTask Run(Scene scene, AdventureBattleRound a)
        {
            if (!a.AttackUnit.IsAlive() || !a.TargetUnit.IsAlive())
            {
                return;
            }

            var random = CurrentScenesComponent.CurrentScene(a.ClientScene).GetComponent<AdventureComponent>().Random;
            

            int damage = a.AttackUnit.GetComponent<NumericComponent>().GetAsInt(NumericType.DamageValue);
            int hp = a.TargetUnit.GetComponent<NumericComponent>().GetAsInt(NumericType.Hp);
            hp -= damage;
            Log.Debug($"******************{a.AttackUnit.Type()}攻击造成伤害{damage}**********{a.TargetUnit.Type()}被攻击剩余血量{hp}**************************");
            if (hp <= 0)
            {
                hp = 0;
                a.TargetUnit.SetAlive(false);
                Log.Debug($"****************{a.TargetUnit.Config().Name} 死亡**********************");
            }

            a.TargetUnit.GetComponent<NumericComponent>().Set(NumericType.Hp, hp);
            
            await ETTask.CompletedTask;
        }
        
    }
}