using System;
using ET.EventType;

namespace ET.Client
{
    [NumericWatcher(SceneType.StateSync, NumericType.Exp)]

    //[NumericWatcher(SceneType.Process,NumericType.AttributePoint)]
    //[NumericWatcher(SceneType.Process,NumericType.DamageValue)]
    //[NumericWatcher(SceneType.Process,NumericType.AdditionalDamage)]
    //[NumericWatcher(SceneType.Process,NumericType.HPValue)]
    //[NumericWatcher(SceneType.Process,NumericType.MPValue)]
    //[NumericWatcher(SceneType.Process,NumericType.ArmorValue)]
    //[NumericWatcher(SceneType.Process,NumericType.AdditionalArmor)]
    //[NumericWatcher(SceneType.Process,NumericType.DogeValue)]
    //[NumericWatcher(SceneType.Process,NumericType.AdditionalDoge)]
    //[NumericWatcher(SceneType.Process,NumericType.CriticalHitValue)]
    public class NumericWatcher_AddExp:INumericWatcher
    {
        public void Run(Unit unit, NumbericChange args)
        {

            if (args.NumericType == NumericType.Exp)
            {
                NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
                int unitLevel = numericComponent.GetAsInt(NumericType.Level);
                if (PlayerLevelConfigCategory.Instance.Contain(unitLevel))
                {
                    long needExp = PlayerLevelConfigCategory.Instance.Get(unitLevel).NeedExp;
                    if (args.New >=needExp)
                    {
                        RedDotHelper.ShowRedDotNode(unit.Root(), "UpLevelButton");
                    }
                    else
                    {
                        RedDotHelper.HideRedDotNode(unit.Root(), "UpLevelButton");
                    }
                }
            }

            if (args.NumericType == NumericType.AttributePoint)
            {
                if (args.New>0)
                {
                    RedDotHelper.ShowRedDotNode(unit.Root(), "AddAttribute");
                }
                else
                {
                    RedDotHelper.HideRedDotNode(unit.Root(), "AddAttribute");
                }
            }
            
            unit.Root().GetComponent<UIComponent>().GetDlgLogic<DlgRoleInfo>()?.Refresh();
        }

    }
}
