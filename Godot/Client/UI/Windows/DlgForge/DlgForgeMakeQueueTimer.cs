using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [Invoke(TimerInvokeType.MakeQueueUI)]
    public class DlgForgeMakeQueueTimer : ATimer<DlgForge>
    {
        protected override void Run(DlgForge t)
        {
            if (t != null)
            {
                t.RefreshMakeQueue().Forget();
            }
        }
    }
}
