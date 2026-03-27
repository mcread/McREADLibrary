using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CheckRegister
    {
        public CheckRegister Load(Int32 CheckPaymentId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CheckPaymentId) as CheckRegister;

        }
        public static CheckRegister GetByVoucherId(Int32 voucherId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "VoucherId=" + voucherId.ToString();
            XPCollection CheckRegisterList = new XPCollection(session, typeof(CheckRegister), CriteriaOperator.Parse(criteria));
            if (CheckRegisterList.Count == 1)
                return CheckRegisterList[0] as CheckRegister;
            else
                return null;
        }

        public static CheckRegister GetByCheckRegisterId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(CheckRegister), id) as CheckRegister;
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

        public void CheckPrinted(bool IsPrinted=true)
        {

            this.IsCheckPrinted = IsPrinted;
            this.Save();
            this.Reload();
        }



        public CheckRegister UpdateCheckVoucherIds(int? checkVoucherId, bool isRemove = false)
        {
            if (checkVoucherId != null)
            {
                if (this.CheckVoucherIds == null)
                    this.CheckVoucherIds = checkVoucherId.ToString();
                else
                {
                    bool isCheckVoucherDocumentIdExists = false;
                    int[] nums = Array.ConvertAll(this.CheckVoucherIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == checkVoucherId)
                        {
                            isCheckVoucherDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isCheckVoucherDocumentIdExists && !isRemove)
                        this.CheckVoucherIds += "," + checkVoucherId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, checkVoucherId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.CheckVoucherIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.CheckVoucherIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }


    }
}
