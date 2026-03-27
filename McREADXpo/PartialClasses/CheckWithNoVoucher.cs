using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Data.Filtering;
using DevExpress.Xpo;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CheckWithNoVoucher
    {
        public CheckWithNoVoucher Load(Int32 CheckPaymentId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CheckPaymentId) as CheckWithNoVoucher;

        }
        public CheckRegister GetByVoucherId(Int32 voucherId)
        {
            string criteria = "VoucherId=" + voucherId.ToString();
            XPCollection CheckRegisterList = new XPCollection(new Session(), typeof(CheckRegister), CriteriaOperator.Parse(criteria));
            if (CheckRegisterList.Count == 1)
                return CheckRegisterList[0] as CheckRegister;
            else
                return null;
        }

        // Fields...
        private bool _IsCheckPrinted;

        public bool IsCheckPrinted
        {
            get
            {
                return _IsCheckPrinted;
            }
            set
            {
                SetPropertyValue("IsCheckPrinted", ref _IsCheckPrinted, value);
            }
        }

        public void CheckPrinted(bool IsPrinted = true)
        {

            this.IsCheckPrinted = IsPrinted;
            this.Save();
        }

    }
}
