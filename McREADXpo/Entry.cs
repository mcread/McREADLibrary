using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public enum EntryType
    {
        Deposit,
        Withdrawal
    }


    public class Entry
    {
        
        public Entry(EntryType entryType, Money amount)
        {
            EntryType = entryType;
            Amount = amount;

        }
        //public Entry()
        //{

        //    TypeOfEntry = "" ;
        //    Amount = 0;
        //}

        private Money _Amount;
        private EntryType _EntryType;
        public EntryType EntryType
        {
            get
            {
                return _EntryType;
            }
            private set
            {
                _EntryType = value;
            }
        }
        public Money Amount
        {
            get
            {
                return _Amount;
            }
            private set
            {
                _Amount = value;
            }
        }


        public Money CalculateNewBalance(Money oldBalance)
        {
            Money newBalance = Money.Undefined;
            switch (EntryType)
            {
                case EntryType.Deposit:
                    newBalance = oldBalance + Amount;
                    break;
                case EntryType.Withdrawal:
                    newBalance = oldBalance - Amount;
                    break;
            }
            return newBalance;
        }
    }
}
