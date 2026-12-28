using Cysharp.Threading.Tasks;
using System;
using Lemon.EventType;

namespace Lemon.Client
{
    [Event(SceneType.StateSync)]
    public class AdventureBattleRoundEvent_CalculateDamage: AEvent<Scene, EventType.AdventureBattleRound>
    {
        protected override async UniTask Run(Scene scene, AdventureBattleRound a)
        {
            if (!a.AttackUnit.IsAlive() || !a.TargetUnit.IsAlive())
            {
                return;
            }

            var random = CurrentScenesNode.CurrentScene(a.ClientScene).GetNode<AdventureNode>().Random;
            

            int damage = a.AttackUnit.GetNode<NumericNode>().GetAsInt(NumericType.DamageValue);
            int hp = a.TargetUnit.GetNode<NumericNode>().GetAsInt(NumericType.Hp);
            hp -= damage;
            Log.Debug($"******************{a.AttackUnit.Type()}攻击造成伤害{damage}**********{a.TargetUnit.Type()}被攻击剩余血量{hp}**************************");
            if (hp <= 0)
            {
                hp = 0;
                a.TargetUnit.SetAlive(false);
                Log.Debug($"****************{a.TargetUnit.Config().Name} 死亡**********************");
            }

            a.TargetUnit.GetNode<NumericNode>().Set(NumericType.Hp, hp);
            
            await UniTask.CompletedTask;
        }
        
    }
}