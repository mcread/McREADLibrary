using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Bank
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Bank));
        }

        public Bank Load(Int32 bankId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, bankId) as Bank;

        }

        public static Bank GetByBankId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(Bank), id) as Bank;
        }

        // Fields...
        private int _NumberOfCheckDigits;

        public int NumberOfCheckDigits
        {
            get
            {
                return _NumberOfCheckDigits;
            }
            set
            {
                SetPropertyValue("NumberOfCheckDigits", ref _NumberOfCheckDigits, value);
            }
        }

        public static  Bank GetBankByAccountId(Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            Bank payingBank;
               ICollection  bank2;
            XPCollection banks;
            if (session != null)
            {
                payingBank = null;
 
                bank2 = new XPCollection(session,(typeof(Bank)));
                foreach (Bank bank in bank2)
                    if (bank.AccountId == accountId)
                        payingBank = bank;
                return payingBank;

            }
            else
            {
                payingBank = null;
                banks = new XPCollection(session, typeof(Bank), CriteriaOperator.Parse("AccountId=" + accountId));
                foreach (Bank bank in banks)
                    payingBank = bank;
                return payingBank;
            }
        }
    
 
       //public static Bank  GetByBankId(Int32 BankId,Session session=null)
       // {
       //     if (session == null)
       //          { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

       //     Bank bank=new Bank(session);
       //   bank = bank.Load(BankId);
       //     return bank  ;
       //  }



        public Bank UpdateAllowedPersonnelIds(int? AllowedPersonnelId, bool isRemove = false)
        {
            if (AllowedPersonnelId != null)
            {
                if (this.AllowedPersonnelIds == null)
                    this.AllowedPersonnelIds = AllowedPersonnelId.ToString();
                else
                {
                    bool isAllowedPersonnelIdExists = false;
                    int[] nums = Array.ConvertAll(this.AllowedPersonnelIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == AllowedPersonnelId)
                        {
                            isAllowedPersonnelIdExists = true;
                            break;
                        }
                    }
                    if (!isAllowedPersonnelIdExists && !isRemove)
                        this.AllowedPersonnelIds += "," + AllowedPersonnelId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, AllowedPersonnelId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != AllowedPersonnelId).ToArray();

                        if (nums.Length > 0)
                            this.AllowedPersonnelIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.AllowedPersonnelIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }


    }
}


    
 




