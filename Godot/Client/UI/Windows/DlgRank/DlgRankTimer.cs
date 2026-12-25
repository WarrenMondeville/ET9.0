using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    [Invoke(TimerInvokeType.RankUI)]
    public class DlgRankTimer : ATimer<DlgRank>
    {
        protected override void Run(DlgRank t)
        {
            t?.RefreshRankInfo().NoContext();
        }
    }
}
