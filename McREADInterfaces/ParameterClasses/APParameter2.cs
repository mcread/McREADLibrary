using System;
using System.Collections.Generic;
using Enterprise.Types.Generated.XPO.Enterprise.Housing;

namespace McREAD.Interfaces.ParameterClasses
{
    public class APParameter2 
    {
        public Enterprise.Types.GeneratedTypes.XPO.Contact Provider { get; set; }

       // public Contact Contact { get; set; }

        public int ContactId { get; set; } 

       // public AccountsPayableConfig APTradeConfig { get; set; }

        public bool IsBeginningBalance { get; set; }


        public int RRTransactionId { get; set; }

        public int ProviderId { get; set; }


        public DateTime TransactionDate { get; set; }


        public double TotalAmount { get; set; }


        //public Personnel SessionUser { get; set; }

        public int APAccountId { get; set; }

        // Fields...
        private int _CreditAccountId;
        private int _DebitAccountId;

        public int DebitAccountId
        {
            get { return _DebitAccountId; }
            set
            {
                _DebitAccountId = value;
            }
        }


        public int CreditAccountId
        {
            get { return _CreditAccountId; }
            set
            {
                _CreditAccountId = value;
            }
        }
        

        public DateTime DueDate { get; set; }



        public string ReferenceDoc { get; set; }



        public string Particulars { get; set; }
    }

}
