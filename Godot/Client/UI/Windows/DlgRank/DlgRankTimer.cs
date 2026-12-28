using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    [Invoke(TimerInvokeType.RankUI)]
    public class DlgRankTimer : ATimer<DlgRank>
    {
        protected override void Run(DlgRank t)
        {
            if (t != null)
            {
                t.RefreshRankInfo().Forget();
            }
        }
    }
}
