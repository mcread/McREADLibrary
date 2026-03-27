using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
