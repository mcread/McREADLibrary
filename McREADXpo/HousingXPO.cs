using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;

//namespace Enterprise.Types.GeneratedTypes.XPO.Housing
//{

//    public partial class HousingUnit : XPCustomObject
//    {
//        private Nullable<DateTime> _DateOfTakeOut;
//        private decimal _LoanAmountApproved;
//        private int _FinancingInstitutionCustomerId;
//        private Nullable<DateTime> _DateLoanApproved;
//        private decimal _LoanAmount;
//        private Nullable<DateTime> _DateOfReservation;
//        private decimal _EquityAmount;
//        private decimal _ProcessingAmount;
//        private decimal _ReservationAmount;
//        private Nullable<double> _LotArea;
//        private bool _IsCornerLot;
//        private int _AccountsReceivableNonTradeId;
//        private int _ContactId;
//        private int _StatusId;
//        private int _LotNo;
//        private string _TitleNo;
//        private int _BlockNo;
//        private int _PhaseNo;
//        private int _SubdivisionId;
//        private int _HouseModelId;
//        private int _CustomerId;
//        private int _PackageId;
//        int fHousingUnitId;

//        [Key(true)]
//        public int HousingUnitId
//        {
//            get { return fHousingUnitId; }
//            set { SetPropertyValue<int>("HousingUnitId", ref fHousingUnitId, value); }
//        }


//        public int PackageId
//        {
//            get
//            {
//                return _PackageId;
//            }
//            set
//            {
//                SetPropertyValue("PackageId", ref _PackageId, value);
//            }
//        }


//        public int CustomerId
//        {
//            get
//            {
//                return _CustomerId;
//            }
//            set
//            {
//                SetPropertyValue("CustomerId", ref _CustomerId, value);
//            }
//        }

     

//        public int HouseModelId
//        {
//            get
//            {
//                return _HouseModelId;
//            }
//            set
//            {
//                SetPropertyValue("HouseModelId", ref _HouseModelId, value);
//            }
//        }


//        public int SubdivisionId
//        {
//            get
//            {
//                return _SubdivisionId;
//            }
//            set
//            {
//                SetPropertyValue("SubdivisionId", ref _SubdivisionId, value);
//            }
//        }


//        public int PhaseNo
//        {
//            get
//            {
//                return _PhaseNo;
//            }
//            set
//            {
//                SetPropertyValue("PhaseNo", ref _PhaseNo, value);
//            }
//        }


//        public int BlockNo
//        {
//            get
//            {
//                return _BlockNo;
//            }
//            set
//            {
//                SetPropertyValue("BlockNo", ref _BlockNo, value);
//            }
//        }



//        public int LotNo
//        {
//            get
//            {
//                return _LotNo;
//            }
//            set
//            {
//                SetPropertyValue("LotNo", ref _LotNo, value);
//            }
//        }

//      public string TitleNo
//        {
//            get
//            {
//                return _TitleNo;
//            }
//            set
//            {
//                SetPropertyValue("TitleNo", ref _TitleNo, value);
//            }
//        }     
//        public bool IsCornerLot
//        {
//            get
//            {
//                return _IsCornerLot;
//            }
//            set
//            {
//                SetPropertyValue("IsCornerLot", ref _IsCornerLot, value);
//            }
//        }


//        public Nullable<double> LotArea
//        {
//            get
//            {
//                return _LotArea;
//            }
//            set
//            {
//                SetPropertyValue("LotArea", ref _LotArea, value);
//            }
//        }

//        public int ContactId
//        {
//            get
//            {
//                return _ContactId;
//            }
//            set
//            {
//                SetPropertyValue("ContactId", ref _ContactId, value);
//            }
//        }

//        public int StatusId
//        {
//            get
//            {
//                return _StatusId;
//            }
//            set
//            {
//                SetPropertyValue("StatusId", ref _StatusId, value);
//            }
//        }


//        public int AccountsReceivableNonTradeId
//        {
//            get
//            {
//                return _AccountsReceivableNonTradeId;
//            }
//            set
//            {
//                SetPropertyValue("AccountsReceivableNonTradeId", ref _AccountsReceivableNonTradeId, value);
//            }
//        }

//        decimal fUnitPrice;
//        public decimal UnitPrice
//        {
//            get { return fUnitPrice; }
//            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
//        }



//        public decimal LoanAmount
//        {
//            get
//            {
//                return _LoanAmount;
//            }
//            set
//            {
//                SetPropertyValue("LoanAmount", ref _LoanAmount, value);
//            }
//        }

//        public decimal ReservationAmount
//        {
//            get
//            {
//                return _ReservationAmount;
//            }
//            set
//            {
//                SetPropertyValue("ReservationAmount", ref _ReservationAmount, value);
//            }
//        }


//        public decimal ProcessingAmount
//        {
//            get
//            {
//                return _ProcessingAmount;
//            }
//            set
//            {
//                SetPropertyValue("ProcessingAmount", ref _ProcessingAmount, value);
//            }
//        }


//        public decimal EquityAmount
//        {
//            get
//            {
//                return _EquityAmount;
//            }
//            set
//            {
//                SetPropertyValue("EquityAmount", ref _EquityAmount, value);
//            }
//        }


//        public Nullable<DateTime> DateOfReservation
//        {
//            get
//            {
//                return _DateOfReservation;
//            }
//            set
//            {
//                SetPropertyValue("DateOfReservation", ref _DateOfReservation, value);
//            }
//        }


//        public Nullable<DateTime> DateLoanApproved
//        {
//            get
//            {
//                return _DateLoanApproved;
//            }
//            set
//            {
//                SetPropertyValue("DateLoanApproved", ref _DateLoanApproved, value);
//            }
//        }


//        public decimal LoanAmountApproved
//        {
//            get
//            {
//                return _LoanAmountApproved;
//            }
//            set
//            {
//                SetPropertyValue("LoanAmountApproved", ref _LoanAmountApproved, value);
//            }
//        }

//        public int FinancingInstitutionCustomerId
//        {
//            get
//            {
//                return _FinancingInstitutionCustomerId;
//            }
//            set
//            {
//                SetPropertyValue("FinancingInstitutionCustomerId", ref _FinancingInstitutionCustomerId, value);
//            }
//        }


//        public Nullable<DateTime> DateOfTakeOut
//        {
//            get
//            {
//                return _DateOfTakeOut;
//            }
//            set
//            {
//                SetPropertyValue("DateOfTakeOut", ref _DateOfTakeOut, value);
//            }
//        }
//        public HousingUnit(Session session) : base(session) { }
//        public HousingUnit() : base(new Session()) { }
//        public override void AfterConstruction() { base.AfterConstruction(); }
//    }

//    public partial class SubDivision : XPCustomObject
//    {
//        private string _Code;
//        private string _SubDivisionName;
//        private int _StatusId;
//        //private int _SubdivisionId;
//        int fSubDivisionId;

//        [Key(true)]
//        public int SubDivisionId
//        {
//            get { return fSubDivisionId; }
//            set { SetPropertyValue<int>("SubDivisionId", ref fSubDivisionId, value); }
//        }


//        public string SubDivisionName
//        {
//            get
//            {
//                return _SubDivisionName;
//            }
//            set
//            {
//                SetPropertyValue("SubDivisionName", ref _SubDivisionName, value);
//            }
//        }


//        public string Code
//        {
//            get
//            {
//                return _Code;
//            }
//            set
//            {
//                SetPropertyValue("Code", ref _Code, value);
//            }
//        }

//        public int StatusId
//        {
//            get
//            {
//                return _StatusId;
//            }
//            set
//            {
//                SetPropertyValue("StatusId", ref _StatusId, value);
//            }
//        }

//        public SubDivision(Session session) : base(session) { }
//        public SubDivision() : base(new Session()) { }
//        public override void AfterConstruction() { base.AfterConstruction(); }
//    }

//    public partial class HouseModel : XPCustomObject
//    {
//        private int _CommissionsAccountId;
//         private int _EquityReceivableAccountId;
//        private int _CommissionsPayableAccountId;
//        private int _AccountsReceivableAccountId;
//        private int _SalesAccountId;
//        private string _HouseModelName;
//        private int _StatusId;
//        private int _HouseModelId;

//        [Key(true)]
//        public int HouseModelId
//        {
//            get { return _HouseModelId; }
//            set { SetPropertyValue<int>("HouseModelId", ref _HouseModelId, value); }
//        }


//        public string HouseModelName
//        {
//            get
//            {
//                return _HouseModelName;
//            }
//            set
//            {
//                SetPropertyValue("HouseModelName", ref _HouseModelName, value);
//            }
//        }

//        public int StatusId
//        {
//            get
//            {
//                return _StatusId;
//            }
//            set
//            {
//                SetPropertyValue("StatusId", ref _StatusId, value);
//            }
//        }


//        public int SalesAccountId
//        {
//            get
//            {
//                return _SalesAccountId;
//            }
//            set
//            {
//                SetPropertyValue("SalesAccountId", ref _SalesAccountId, value);
//            }
//        }


//        public int AccountsReceivableAccountId
//        {
//            get
//            {
//                return _AccountsReceivableAccountId;
//            }
//            set
//            {
//                SetPropertyValue("AccountsReceivableAccountId", ref _AccountsReceivableAccountId, value);
//            }
//        }


//        public int EquityReceivableAccountId
//        {
//            get { return _EquityReceivableAccountId; }
//            set
//            {
//                _EquityReceivableAccountId = value;
//            }
//        }


//        public int CommissionsAccountId
//        {
//            get { return _CommissionsAccountId; }
//            set
//            {
//                _CommissionsAccountId = value;
//            }
//        }
         
//        public int CommissionsPayableAccountId
//        {
//            get { return _CommissionsPayableAccountId; }
//            set
//            {
//                _CommissionsPayableAccountId = value;
//            }
//        }

//        double fFloorArea;
//        public double FloorArea
//        {
//            get { return fFloorArea; }
//            set { SetPropertyValue<double>("FloorArea", ref fFloorArea, value); }
//        }


//        public HouseModel Load(Int32 houseModelId)
//        {
//            return this.Session.GetObjectByKey(this.ClassInfo, houseModelId) as HouseModel;

//        }

//        public HouseModel(Session session) : base(session) { }
//        public HouseModel() : base(new Session()) { }
//        public override void AfterConstruction() { base.AfterConstruction(); }
//    }

//    public partial class HousingStatus : XPCustomObject
//    {

//        private string _StatusName;
//        private int _StatusId;

//        [Key(true)]
//        public int StatusId
//        {
//            get
//            {
//                return _StatusId;
//            }
//            set
//            {
//                SetPropertyValue("StatusId", ref _StatusId, value);
//            }
//        }


//        public string StatusName
//        {
//            get
//            {
//                return _StatusName;
//            }
//            set
//            {
//                SetPropertyValue("StatusName", ref _StatusName, value);
//            }
//        }

//        public HousingStatus(Session session) : base(session) { }
//        public HousingStatus() : base(new Session()) { }
//        public override void AfterConstruction() { base.AfterConstruction(); }
//    }




//}

//namespace Enterprise.Types.GeneratedTypes.XPO
//{

//    public partial class Customer
//    {

//        // Fields...
//        private int _HousingUnitId;

//        public int HousingUnitId
//        {
//            get
//            {
//                return _HousingUnitId;
//            }
//            set
//            {
//                SetPropertyValue("HousingUnitId", ref _HousingUnitId, value);
//            }
//        }
//    }
//}