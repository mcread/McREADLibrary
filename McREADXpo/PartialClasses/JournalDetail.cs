using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class JournalDetail
    {

        public JournalDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as JournalDetail;
        }


        public void ChangeDebitAmount(decimal newAmount)
        {
            this.Debit = newAmount;
            this.Save();
        }

        public void ChangeCreditAmount(decimal newAmount)
        {
            this.Credit = newAmount;
            this.Save();
            
        }

        public XPCollection GetByJournalHeaderId(Int32 JournalHeaderId)
        {
            string criteria = "JournalHeaderId=" + JournalHeaderId.ToString();

            XPCollection JournalDetailList = new XPCollection(new Session(), typeof(JournalDetail), CriteriaOperator.Parse(criteria));

            return JournalDetailList;

        }

        public void SaveJournalDetail(JournalHeader journalHeader)
        {
            if (journalHeader != null)
            {
                //VoucherDetail voucherHeader = new VoucherDetail();
                XPCollection voucherDetails = VoucherDetail.GetByVoucherId(Convert.ToInt32(journalHeader.VoucherId));
                foreach (VoucherDetail voucherDetail in voucherDetails)
                {
                    JournalDetail journalDetail = new JournalDetail();
                    journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;
                    if (voucherDetail.CustomerId != null)
                        journalDetail.CustomerId = voucherDetail.CustomerId;
                    if (voucherDetail.ProviderId != null)
                        journalDetail.ProviderId = Convert.ToInt32(voucherDetail.ProviderId);
                    if (voucherDetail.ContactId != null)
                        journalDetail.ContactId = Convert.ToInt32(voucherDetail.ContactId);
                    if (voucherDetail.PersonnelId != null)
                        journalDetail.PersonnelId = Convert.ToInt32(voucherDetail.PersonnelId);
                    if (voucherDetail.MemberId != null)
                        journalDetail.ClientId = Convert.ToInt32(voucherDetail.MemberId);
                    //if (!Convert.IsDBNull(drv["Debit"]))
                    journalDetail.Debit = Convert.ToDecimal(voucherDetail.Debit);
                    //if (!Convert.IsDBNull(drv["Credit"]))
                    journalDetail.Credit = Convert.ToDecimal(voucherDetail.Credit);
                    journalDetail.AccountId = Convert.ToInt32(voucherDetail.AccountId);
                    journalDetail.IsCancelled = false;
                    journalDetail.Save();

                }
                // DataRowView dr = drv;
                //   UpdateSubsidiaryLedger(ref voucherHeader, ref account, ref dr, voucherHeader.VoucherNumber, voucherHeader.Particulars);

                //   UpdateOtherLedgers(ref voucherHeader, ref  account, ref dr, voucherHeader.VoucherNumber, voucherHeader.Particulars);

            }

        }

    }
}
