using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace McREAD.Types.HotelResort
{

    public partial class Catering
    {
        public Catering(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
