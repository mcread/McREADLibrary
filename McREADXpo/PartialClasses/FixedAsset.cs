using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class FixedAsset
    {
        public FixedAsset Load(Int32 FixedAssetId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo,FixedAssetId) as FixedAsset;

        }



    }
}
