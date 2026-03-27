using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IProgressBarEventArgs
    {
        int MaximumCount { get; set; }
        int MinimumCount { get; set; }
        int Increment { get; set; }
        bool IsRightToLeft { get; set; }
        bool IsFlowAnimationEnabled { get; set; }
        Color? StartColor { get; set; }
        Color? EndColor { get; set; }
        Color? BackColor { get; set; }
    }
}
