using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IControlSettings
    {
        string ControlName { get; set; }
        int? BackColor { get; set; }
        int? BackColor2 { get; set; }
        string FontAsString { get; set; }
    }
}
