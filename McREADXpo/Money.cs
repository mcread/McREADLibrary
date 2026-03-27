using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public struct Money
    {

        public static readonly Money Undefined = new Money(-1, null);

        private RegionInfo _regionInfo;
        #region Constructors

        //public Money(decimal amount)
        //    : this()
        //{
        //    Amount = amount;
        //}
        public static implicit operator Money(decimal amount)
        {
            return new Money(amount);
        }

        public Money(decimal amount)
            : this(amount, RegionInfo.CurrentRegion)
        {

        }

        public Money(decimal amount, RegionInfo regionInfo)
            : this()
        {
            _regionInfo = regionInfo;
            Amount = amount;
        }



        #endregion

        #region Properties


        public decimal Amount
        {
            get;
            private set;
        }

        public string CurrencyName
        {
            get
            {
                return _regionInfo.CurrencyEnglishName;
            }
        }
        public string CurrencySymbol
        {
            get
            {
                return _regionInfo.CurrencySymbol;
            }
        }
        #endregion

        #region Methods


        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Money other = (Money)obj;
            return _regionInfo == other._regionInfo && Amount == other.Amount;
        }
        public static Money operator +(Money lhs, Money rhs)
        {
            Money result = Money.Undefined;
            if (lhs._regionInfo == rhs._regionInfo)
            {
                result = new Money(lhs.Amount + rhs.Amount);
            }
            return result;
        }

        public static Money operator -(Money lhs, Money rhs)
        {
            Money result = Money.Undefined;
            if (lhs._regionInfo == rhs._regionInfo)
            {
                result = new Money(lhs.Amount - rhs.Amount);
            }
            return result;
        }

        public override int GetHashCode()
        {
            return Amount.GetHashCode() ^ _regionInfo.GetHashCode();
        }

        #endregion






    }



    public interface IAccount
    {
        #region Properties

        string Name
        {
            get;
        }

        Money Balance
        {
            get;
        }

        IAccount Parent
        {
            set;
            get;

        }

        #endregion
    }

    public class CompositeAccount : IAccount
    {
        private ICollection<IAccount> _childAccounts;

        #region IAccount Implementation
        public CompositeAccount()
        {
            _childAccounts = new List<IAccount>();
        }

        public CompositeAccount(string name)
        {
            Name = name;
            _childAccounts = new List<IAccount>();
        }
        public string Name
        {
            set { throw new NotImplementedException(); }
            get { throw new NotImplementedException(); }
        }



        public Money Balance
        {
            get { throw new NotImplementedException(); }
        }

        public IEnumerable<IAccount> ChildAccounts
        {
            get { return _childAccounts; }

        }
        public IAccount Parent
        {
            get;
            set;
        }
        #endregion

        #region Methods

        public void AddAccount(IAccount account)
        {
            if (account.Parent != null)
            {
                throw new InvalidOperationException("Cannot add an account that has a parent  without removing it first");
            }
            if (_childAccounts.Count(child => child.Name == account.Name) > 0)
            {
                throw new InvalidOperationException("Cannot add an account that has the same name  as an existing sibling");
            }
            if (IsAncestor(account))
            {
                throw new InvalidOperationException("Cannot create a cyclical account hierarchy");
            }
            _childAccounts.Add(account);
            account.Parent = this;
        }


        protected virtual bool IsAncestor(IAccount possibleAncestor)
        {
            bool isAncestor = false;
            IAccount ancestor = this;
            while (ancestor != null)
            {
                if (possibleAncestor == ancestor)
                {
                    isAncestor = true;
                    break;
                }
                ancestor = ancestor.Parent;
            }
            return isAncestor;
        }

    }
        #endregion
    public class LeafAccount : IAccount
    {
        #region IAccount Implementation
       public ICollection<Entry> Entries;
        public string Name
        {
            get { throw new NotImplementedException(); }
        }
        public Money Balance
        {
            get
            {
                Money balance = Money.Undefined;
                foreach (Entry entry in Entries)
                {
                    balance = entry.CalculateNewBalance(balance);
                }
                return balance;
            }
        }
        public IAccount Parent
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        #endregion

        public void AddEntry(Entry entry)
        {
        Entries.Add(entry);
        }

    }


}
