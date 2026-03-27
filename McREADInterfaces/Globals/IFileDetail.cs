using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IFileDetail
    {
        string FileName { get; set; }
        string FilePath { get; set; }
        string FileExtension { get; set; }
        string ContentType { get; set; }
        byte[] Data { get; set; }
        int MediaId { get; set; }
        Bitmap ThumbNail { get; set; }
        bool IsModified { get; set; }
        bool IsEnabled { get; set; }
        string DatabaseName { get; set; }
    }
}
