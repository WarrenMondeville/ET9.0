using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    [Invoke(TimerInvokeType.MakeQueueUI)]
    public class DlgForgeMakeQueueTimer : ATimer<DlgForge>
    {
        protected override void Run(DlgForge t)
        {
            if (t != null)
            {
                t.RefreshMakeQueue().NoContext();
            }
        }
    }
}
