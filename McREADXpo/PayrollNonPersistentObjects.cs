using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.NonPersistent
{
    #region PayrollNonPersistentObjects

    //[NonPersistent]
    //public class PayrollRegister : PersistentBase
    //{
    //    decimal fAmount;
    //    public decimal Amount
    //    {
    //        get { return fAmount; }
    //        set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }C
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    int fPayroll_ID;
    //    public int Payroll_ID
    //    {
    //        get { return fPayroll_ID; }
    //        set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
    //    }
    //    int fPayroll_Item_ID;
    //    public int Payroll_Item_ID
    //    {
    //        get { return fPayroll_Item_ID; }
    //        set { SetPropertyValue<int>("Payroll_Item_ID", ref fPayroll_Item_ID, value); }
    //    }
    //    int fPayrollRegister_ID;
    //    public int PayrollRegister_ID
    //    {
    //        get { return fPayrollRegister_ID; }
    //        set { SetPropertyValue<int>("PayrollRegister_ID", ref fPayrollRegister_ID, value); }
    //    }
    //    public PayrollRegister(Session session) : base(session) { }
    //    public PayrollRegister() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [NonPersistent]
    public class DeductionView : PersistentBase
    {
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        decimal fAmount_Balance;
        public decimal Amount_Balance
        {
            get { return fAmount_Balance; }
            set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
        }
        int fRecord_Id;
        public int Record_Id
        {
            get { return fRecord_Id; }
            set { SetPropertyValue<int>("Record_Id", ref fRecord_Id, value); }
        }
        bool fIsExcluded;
        public bool IsExcluded
        {
            get { return fIsExcluded; }
            set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
        }
        public DeductionView(Session session) : base(session) { }
        public DeductionView() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //[NonPersistent]
    //public class Office : PersistentBase
    //{
    //    string fApprovedBy;
    //    public string ApprovedBy
    //    {
    //        get { return fApprovedBy; }
    //        set { SetPropertyValue<string>("ApprovedBy", ref fApprovedBy, value); }
    //    }
    //    string fApprovedByPosition;
    //    public string ApprovedByPosition
    //    {
    //        get { return fApprovedByPosition; }
    //        set { SetPropertyValue<string>("ApprovedByPosition", ref fApprovedByPosition, value); }
    //    }
    //    string fNotedBy;
    //    public string NotedBy
    //    {
    //        get { return fNotedBy; }
    //        set { SetPropertyValue<string>("NotedBy", ref fNotedBy, value); }
    //    }
    //    string fNotedByPosition;
    //    public string NotedByPosition
    //    {
    //        get { return fNotedByPosition; }
    //        set { SetPropertyValue<string>("NotedByPosition", ref fNotedByPosition, value); }
    //    }
    //    string fOfficeCode;
    //    public string OfficeCode
    //    {
    //        get { return fOfficeCode; }
    //        set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
    //    }
    //    string fOfficeName;
    //    public string OfficeName
    //    {
    //        get { return fOfficeName; }
    //        set { SetPropertyValue<string>("OfficeName", ref fOfficeName, value); }
    //    }
    //    string fPreparedBy;
    //    public string PreparedBy
    //    {
    //        get { return fPreparedBy; }
    //        set { SetPropertyValue<string>("PreparedBy", ref fPreparedBy, value); }
    //    }
    //    string fPreparedByPosition;
    //    public string PreparedByPosition
    //    {
    //        get { return fPreparedByPosition; }
    //        set { SetPropertyValue<string>("PreparedByPosition", ref fPreparedByPosition, value); }
    //    }
    //    public Office(Session session) : base(session) { }
    //    public Office() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class Income : PersistentBase
    //{
    //    decimal fAmount;
    //    public decimal Amount
    //    {
    //        get { return fAmount; }
    //        set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    string fIncome_ID;
    //    public string Income_ID
    //    {
    //        get { return fIncome_ID; }
    //        set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
    //    }
    //    int fRecord_ID;
    //    public int Record_ID
    //    {
    //        get { return fRecord_ID; }
    //        set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
    //    }
    //    bool fIsSuspended;
    //    public bool IsSuspended
    //    {
    //        get { return fIsSuspended; }
    //        set { SetPropertyValue<bool>("IsSuspended", ref fIsSuspended, value); }
    //    }
    //    public Income(Session session) : base(session) { }
    //    public Income() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class ALOBSDetail : PersistentBase
    //{
    //    int fALOBSDetail_Id;
    //    public int ALOBSDetail_Id
    //    {
    //        get { return fALOBSDetail_Id; }
    //        set { SetPropertyValue<int>("ALOBSDetail_Id", ref fALOBSDetail_Id, value); }
    //    }
    //    int fALOBS_Id;
    //    public int ALOBS_Id
    //    {
    //        get { return fALOBS_Id; }
    //        set { SetPropertyValue<int>("ALOBS_Id", ref fALOBS_Id, value); }
    //    }
    //    string fAccountCode;
    //    public string AccountCode
    //    {
    //        get { return fAccountCode; }
    //        set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
    //    }
    //    decimal fAmount;
    //    public decimal Amount
    //    {
    //        get { return fAmount; }
    //        set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
    //    }
    //    public ALOBSDetail(Session session) : base(session) { }
    //    public ALOBSDetail() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [NonPersistent]
    public class GetByPayroll_ID : PersistentBase
    {
        int fDJournal_ID;
        public int DJournal_ID
        {
            get { return fDJournal_ID; }
            set { SetPropertyValue<int>("DJournal_ID", ref fDJournal_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        public GetByPayroll_ID(Session session) : base(session) { }
        public GetByPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetSecurityTagBySecurityTag_ID : PersistentBase
    {
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        int fSecurityTag_ID;
        public int SecurityTag_ID
        {
            get { return fSecurityTag_ID; }
            set { SetPropertyValue<int>("SecurityTag_ID", ref fSecurityTag_ID, value); }
        }
        string fSecurityTagName;
        public string SecurityTagName
        {
            get { return fSecurityTagName; }
            set { SetPropertyValue<string>("SecurityTagName", ref fSecurityTagName, value); }
        }
        public GetSecurityTagBySecurityTag_ID(Session session) : base(session) { }
        public GetSecurityTagBySecurityTag_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //[NonPersistent]
    //public class EmployeeNames : PersistentBase
    //{
    //    string fEmployeeName;
    //    public string EmployeeName
    //    {
    //        get { return fEmployeeName; }
    //        set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    string fJobPositionDescription;
    //    public string JobPositionDescription
    //    {
    //        get { return fJobPositionDescription; }
    //        set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
    //    }
    //    string fOfficeCode;
    //    public string OfficeCode
    //    {
    //        get { return fOfficeCode; }
    //        set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
    //    }
    //    string fDivisionCode;
    //    public string DivisionCode
    //    {
    //        get { return fDivisionCode; }
    //        set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
    //    }
    //    int fJobPositionCode;
    //    public int JobPositionCode
    //    {
    //        get { return fJobPositionCode; }
    //        set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
    //    }
    //    bool fHasPayroll;
    //    public bool HasPayroll
    //    {
    //        get { return fHasPayroll; }
    //        set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
    //    }
    //    string fEmploymentStatus;
    //    public string EmploymentStatus
    //    {
    //        get { return fEmploymentStatus; }
    //        set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
    //    }
    //    short fSalaryGrade_ID;
    //    public short SalaryGrade_ID
    //    {
    //        get { return fSalaryGrade_ID; }
    //        set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
    //    }
    //    short fStepIncrement;
    //    public short StepIncrement
    //    {
    //        get { return fStepIncrement; }
    //        set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
    //    }
    //    string fPayType;
    //    public string PayType
    //    {
    //        get { return fPayType; }
    //        set { SetPropertyValue<string>("PayType", ref fPayType, value); }
    //    }
    //    byte[] fPhoto;
    //    public byte[] Photo
    //    {
    //        get { return fPhoto; }
    //        set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
    //    }
    //    decimal fSalary;
    //    public decimal Salary
    //    {
    //        get { return fSalary; }
    //        set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
    //    }
    //    public EmployeeNames(Session session) : base(session) { }
    //    public EmployeeNames() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class Deduction : PersistentBase
    //{
    //    int fRecord_Id;
    //    public int Record_Id
    //    {
    //        get { return fRecord_Id; }
    //        set { SetPropertyValue<int>("Record_Id", ref fRecord_Id, value); }
    //    }
    //    int fEmployee_Id;
    //    public int Employee_Id
    //    {
    //        get { return fEmployee_Id; }
    //        set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
    //    }
    //    string fDeduction_Id;
    //    public string Deduction_Id
    //    {
    //        get { return fDeduction_Id; }
    //        set { SetPropertyValue<string>("Deduction_Id", ref fDeduction_Id, value); }
    //    }
    //    decimal fAmount_Billed;
    //    public decimal Amount_Billed
    //    {
    //        get { return fAmount_Billed; }
    //        set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
    //    }
    //    decimal fAmount_Deducted;
    //    public decimal Amount_Deducted
    //    {
    //        get { return fAmount_Deducted; }
    //        set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
    //    }
    //    decimal fAmount_Balance;
    //    public decimal Amount_Balance
    //    {
    //        get { return fAmount_Balance; }
    //        set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
    //    }
    //    bool fIsExcluded;
    //    public bool IsExcluded
    //    {
    //        get { return fIsExcluded; }
    //        set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
    //    }
    //    public Deduction(Session session) : base(session) { }
    //    public Deduction() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [NonPersistent]
    public class EmployeeNames : PersistentBase
    {
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fJobPositionDescription;
        public string JobPositionDescription
        {
            get { return fJobPositionDescription; }
            set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        bool fHasPayroll;
        public bool HasPayroll
        {
            get { return fHasPayroll; }
            set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        short fSalaryGrade_ID;
        public short SalaryGrade_ID
        {
            get { return fSalaryGrade_ID; }
            set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
        }
        short fStepIncrement;
        public short StepIncrement
        {
            get { return fStepIncrement; }
            set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        byte[] fPhoto;
        public byte[] Photo
        {
            get { return fPhoto; }
            set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
        }
        decimal fSalary;
        public decimal Salary
        {
            get { return fSalary; }
            set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
        }

        bool fIsExistPayroll;
        public bool IsExistPayroll
        {
            get { return fIsExistPayroll; }
            set { SetPropertyValue<bool>("IsExistPayroll", ref fIsExistPayroll, value); }
        }

        public EmployeeNames(Session session) : base(session) { }
        public EmployeeNames() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayListByOfficeCode : PersistentBase
    {
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        bool fHasPayroll;
        public bool HasPayroll
        {
            get { return fHasPayroll; }
            set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
        }
        public GetPayListByOfficeCode(Session session) : base(session) { }
        public GetPayListByOfficeCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //[NonPersistent]
    //public class EmployeeNames : PersistentBase
    //{
    //    string fEmployeeName;
    //    public string EmployeeName
    //    {
    //        get { return fEmployeeName; }
    //        set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    string fJobPositionDescription;
    //    public string JobPositionDescription
    //    {
    //        get { return fJobPositionDescription; }
    //        set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
    //    }
    //    string fOfficeCode;
    //    public string OfficeCode
    //    {
    //        get { return fOfficeCode; }
    //        set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
    //    }
    //    string fDivisionCode;
    //    public string DivisionCode
    //    {
    //        get { return fDivisionCode; }
    //        set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
    //    }
    //    int fJobPositionCode;
    //    public int JobPositionCode
    //    {
    //        get { return fJobPositionCode; }
    //        set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
    //    }
    //    bool fHasPayroll;
    //    public bool HasPayroll
    //    {
    //        get { return fHasPayroll; }
    //        set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
    //    }
    //    string fEmploymentStatus;
    //    public string EmploymentStatus
    //    {
    //        get { return fEmploymentStatus; }
    //        set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
    //    }
    //    short fSalaryGrade_ID;
    //    public short SalaryGrade_ID
    //    {
    //        get { return fSalaryGrade_ID; }
    //        set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
    //    }
    //    short fStepIncrement;
    //    public short StepIncrement
    //    {
    //        get { return fStepIncrement; }
    //        set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
    //    }
    //    string fPayType;
    //    public string PayType
    //    {
    //        get { return fPayType; }
    //        set { SetPropertyValue<string>("PayType", ref fPayType, value); }
    //    }
    //    byte[] fPhoto;
    //    public byte[] Photo
    //    {
    //        get { return fPhoto; }
    //        set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
    //    }
    //    decimal fSalary;
    //    public decimal Salary
    //    {
    //        get { return fSalary; }
    //        set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
    //    }
    //    public EmployeeNames(Session session) : base(session) { }
    //    public EmployeeNames() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class EmployeeNames : PersistentBase
    //{
    //    string fEmployeeName;
    //    public string EmployeeName
    //    {
    //        get { return fEmployeeName; }
    //        set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    string fJobPositionDescription;
    //    public string JobPositionDescription
    //    {
    //        get { return fJobPositionDescription; }
    //        set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
    //    }
    //    string fOfficeCode;
    //    public string OfficeCode
    //    {
    //        get { return fOfficeCode; }
    //        set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
    //    }
    //    string fDivisionCode;
    //    public string DivisionCode
    //    {
    //        get { return fDivisionCode; }
    //        set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
    //    }
    //    int fJobPositionCode;
    //    public int JobPositionCode
    //    {
    //        get { return fJobPositionCode; }
    //        set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
    //    }
    //    bool fHasPayroll;
    //    public bool HasPayroll
    //    {
    //        get { return fHasPayroll; }
    //        set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
    //    }
    //    string fEmploymentStatus;
    //    public string EmploymentStatus
    //    {
    //        get { return fEmploymentStatus; }
    //        set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
    //    }
    //    short fSalaryGrade_ID;
    //    public short SalaryGrade_ID
    //    {
    //        get { return fSalaryGrade_ID; }
    //        set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
    //    }
    //    short fStepIncrement;
    //    public short StepIncrement
    //    {
    //        get { return fStepIncrement; }
    //        set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
    //    }
    //    string fPayType;
    //    public string PayType
    //    {
    //        get { return fPayType; }
    //        set { SetPropertyValue<string>("PayType", ref fPayType, value); }
    //    }
    //    byte[] fPhoto;
    //    public byte[] Photo
    //    {
    //        get { return fPhoto; }
    //        set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
    //    }
    //    decimal fSalary;
    //    public decimal Salary
    //    {
    //        get { return fSalary; }
    //        set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
    //    }
    //    public EmployeeNames(Session session) : base(session) { }
    //    public EmployeeNames() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class Manhour : PersistentBase
    //{
    //    decimal fDays;
    //    public decimal Days
    //    {
    //        get { return fDays; }
    //        set { SetPropertyValue<decimal>("Days", ref fDays, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    decimal fHours;
    //    public decimal Hours
    //    {
    //        get { return fHours; }
    //        set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
    //    }
    //    string fIncome_ID;
    //    public string Income_ID
    //    {
    //        get { return fIncome_ID; }
    //        set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
    //    }
    //    int fManhour_ID;
    //    public int Manhour_ID
    //    {
    //        get { return fManhour_ID; }
    //        set { SetPropertyValue<int>("Manhour_ID", ref fManhour_ID, value); }
    //    }
    //    public Manhour(Session session) : base(session) { }
    //    public Manhour() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class Deduction : PersistentBase
    //{
    //    int fRecord_Id;
    //    public int Record_Id
    //    {
    //        get { return fRecord_Id; }
    //        set { SetPropertyValue<int>("Record_Id", ref fRecord_Id, value); }
    //    }
    //    int fEmployee_Id;
    //    public int Employee_Id
    //    {
    //        get { return fEmployee_Id; }
    //        set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
    //    }
    //    string fDeduction_Id;
    //    public string Deduction_Id
    //    {
    //        get { return fDeduction_Id; }
    //        set { SetPropertyValue<string>("Deduction_Id", ref fDeduction_Id, value); }
    //    }
    //    decimal fAmount_Billed;
    //    public decimal Amount_Billed
    //    {
    //        get { return fAmount_Billed; }
    //        set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
    //    }
    //    decimal fAmount_Deducted;
    //    public decimal Amount_Deducted
    //    {
    //        get { return fAmount_Deducted; }
    //        set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
    //    }
    //    decimal fAmount_Balance;
    //    public decimal Amount_Balance
    //    {
    //        get { return fAmount_Balance; }
    //        set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
    //    }
    //    bool fIsExcluded;
    //    public bool IsExcluded
    //    {
    //        get { return fIsExcluded; }
    //        set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
    //    }
    //    bool fIsEditProtected;
    //    public bool IsEditProtected
    //    {
    //        get { return fIsEditProtected; }
    //        set { SetPropertyValue<bool>("IsEditProtected", ref fIsEditProtected, value); }
    //    }
    //    short fSortOrder;
    //    public short SortOrder
    //    {
    //        get { return fSortOrder; }
    //        set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
    //    }
    //    int fOverDraftPriorityNumber;
    //    public int OverDraftPriorityNumber
    //    {
    //        get { return fOverDraftPriorityNumber; }
    //        set { SetPropertyValue<int>("OverDraftPriorityNumber", ref fOverDraftPriorityNumber, value); }
    //    }
    //    public Deduction(Session session) : base(session) { }
    //    public Deduction() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [NonPersistent]
    public class GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount : PersistentBase
    {
        decimal fBaseTaxAmount;
        public decimal BaseTaxAmount
        {
            get { return fBaseTaxAmount; }
            set { SetPropertyValue<decimal>("BaseTaxAmount", ref fBaseTaxAmount, value); }
        }
        decimal fExcessTaxPercentRate;
        public decimal ExcessTaxPercentRate
        {
            get { return fExcessTaxPercentRate; }
            set { SetPropertyValue<decimal>("ExcessTaxPercentRate", ref fExcessTaxPercentRate, value); }
        }
        decimal fMaximumTaxableAmount;
        public decimal MaximumTaxableAmount
        {
            get { return fMaximumTaxableAmount; }
            set { SetPropertyValue<decimal>("MaximumTaxableAmount", ref fMaximumTaxableAmount, value); }
        }
        decimal fMinimumTaxableAmount;
        public decimal MinimumTaxableAmount
        {
            get { return fMinimumTaxableAmount; }
            set { SetPropertyValue<decimal>("MinimumTaxableAmount", ref fMinimumTaxableAmount, value); }
        }
        public GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount(Session session) : base(session) { }
        public GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //[NonPersistent]
    //public class PayrollSession : PersistentBase
    //{
    //    DateTime fEndDate;
    //    public DateTime EndDate
    //    {
    //        get { return fEndDate; }
    //        set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
    //    }
    //    string fOfficeCode;
    //    public string OfficeCode
    //    {
    //        get { return fOfficeCode; }
    //        set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
    //    }
    //    DateTime fPayDate;
    //    public DateTime PayDate
    //    {
    //        get { return fPayDate; }
    //        set { SetPropertyValue<DateTime>("PayDate", ref fPayDate, value); }
    //    }
    //    string fPayroll_Description;
    //    public string Payroll_Description
    //    {
    //        get { return fPayroll_Description; }
    //        set { SetPropertyValue<string>("Payroll_Description", ref fPayroll_Description, value); }
    //    }
    //    int fPayroll_ID;
    //    public int Payroll_ID
    //    {
    //        get { return fPayroll_ID; }
    //        set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
    //    }
    //    DateTime fPeriod;
    //    public DateTime Period
    //    {
    //        get { return fPeriod; }
    //        set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
    //    }
    //    bool fProcess_Flag;
    //    public bool Process_Flag
    //    {
    //        get { return fProcess_Flag; }
    //        set { SetPropertyValue<bool>("Process_Flag", ref fProcess_Flag, value); }
    //    }
    //    DateTime fStartDate;
    //    public DateTime StartDate
    //    {
    //        get { return fStartDate; }
    //        set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
    //    }
    //    public PayrollSession(Session session) : base(session) { }
    //    public PayrollSession() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class PHIC : PersistentBase
    //{
    //    decimal fEmployeeShare;
    //    public decimal EmployeeShare
    //    {
    //        get { return fEmployeeShare; }
    //        set { SetPropertyValue<decimal>("EmployeeShare", ref fEmployeeShare, value); }
    //    }
    //    decimal fEmployerShare;
    //    public decimal EmployerShare
    //    {
    //        get { return fEmployerShare; }
    //        set { SetPropertyValue<decimal>("EmployerShare", ref fEmployerShare, value); }
    //    }
    //    decimal fMaximumSalary;
    //    public decimal MaximumSalary
    //    {
    //        get { return fMaximumSalary; }
    //        set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
    //    }
    //    decimal fMinimumSalary;
    //    public decimal MinimumSalary
    //    {
    //        get { return fMinimumSalary; }
    //        set { SetPropertyValue<decimal>("MinimumSalary", ref fMinimumSalary, value); }
    //    }
    //    decimal fSalary;
    //    public decimal Salary
    //    {
    //        get { return fSalary; }
    //        set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
    //    }
    //    public PHIC(Session session) : base(session) { }
    //    public PHIC() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class Division : PersistentBase
    //{
    //    string fApprovedBy;
    //    public string ApprovedBy
    //    {
    //        get { return fApprovedBy; }
    //        set { SetPropertyValue<string>("ApprovedBy", ref fApprovedBy, value); }
    //    }
    //    string fApprovedByPosition;
    //    public string ApprovedByPosition
    //    {
    //        get { return fApprovedByPosition; }
    //        set { SetPropertyValue<string>("ApprovedByPosition", ref fApprovedByPosition, value); }
    //    }
    //    string fCompanyCode;
    //    public string CompanyCode
    //    {
    //        get { return fCompanyCode; }
    //        set { SetPropertyValue<string>("CompanyCode", ref fCompanyCode, value); }
    //    }
    //    string fDepartmentCode;
    //    public string DepartmentCode
    //    {
    //        get { return fDepartmentCode; }
    //        set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
    //    }
    //    string fDivisionCode;
    //    public string DivisionCode
    //    {
    //        get { return fDivisionCode; }
    //        set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
    //    }
    //    string fDivisionName;
    //    public string DivisionName
    //    {
    //        get { return fDivisionName; }
    //        set { SetPropertyValue<string>("DivisionName", ref fDivisionName, value); }
    //    }
    //    string fNotedBy;
    //    public string NotedBy
    //    {
    //        get { return fNotedBy; }
    //        set { SetPropertyValue<string>("NotedBy", ref fNotedBy, value); }
    //    }
    //    string fNotedByPosition;
    //    public string NotedByPosition
    //    {
    //        get { return fNotedByPosition; }
    //        set { SetPropertyValue<string>("NotedByPosition", ref fNotedByPosition, value); }
    //    }
    //    string fOfficeCode;
    //    public string OfficeCode
    //    {
    //        get { return fOfficeCode; }
    //        set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
    //    }
    //    string fPreparedBy;
    //    public string PreparedBy
    //    {
    //        get { return fPreparedBy; }
    //        set { SetPropertyValue<string>("PreparedBy", ref fPreparedBy, value); }
    //    }
    //    string fPreparedByPosition;
    //    public string PreparedByPosition
    //    {
    //        get { return fPreparedByPosition; }
    //        set { SetPropertyValue<string>("PreparedByPosition", ref fPreparedByPosition, value); }
    //    }
    //    public Division(Session session) : base(session) { }
    //    public Division() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class DeductionSetup : PersistentBase
    //{
    //    string fAccountCode;
    //    public string AccountCode
    //    {
    //        get { return fAccountCode; }
    //        set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
    //    }
    //    byte fActiveFlag;
    //    public byte ActiveFlag
    //    {
    //        get { return fActiveFlag; }
    //        set { SetPropertyValue<byte>("ActiveFlag", ref fActiveFlag, value); }
    //    }
    //    string fDeductionCategory;
    //    public string DeductionCategory
    //    {
    //        get { return fDeductionCategory; }
    //        set { SetPropertyValue<string>("DeductionCategory", ref fDeductionCategory, value); }
    //    }
    //    string fDeduction_Id;
    //    public string Deduction_Id
    //    {
    //        get { return fDeduction_Id; }
    //        set { SetPropertyValue<string>("Deduction_Id", ref fDeduction_Id, value); }
    //    }
    //    string fDescription;
    //    public string Description
    //    {
    //        get { return fDescription; }
    //        set { SetPropertyValue<string>("Description", ref fDescription, value); }
    //    }
    //    bool fIsTaxExempted;
    //    public bool IsTaxExempted
    //    {
    //        get { return fIsTaxExempted; }
    //        set { SetPropertyValue<bool>("IsTaxExempted", ref fIsTaxExempted, value); }
    //    }
    //    int fOverDraftPriorityNumber;
    //    public int OverDraftPriorityNumber
    //    {
    //        get { return fOverDraftPriorityNumber; }
    //        set { SetPropertyValue<int>("OverDraftPriorityNumber", ref fOverDraftPriorityNumber, value); }
    //    }
    //    int fRecord_Id;
    //    public int Record_Id
    //    {
    //        get { return fRecord_Id; }
    //        set { SetPropertyValue<int>("Record_Id", ref fRecord_Id, value); }
    //    }
    //    bool fResetFlag;
    //    public bool ResetFlag
    //    {
    //        get { return fResetFlag; }
    //        set { SetPropertyValue<bool>("ResetFlag", ref fResetFlag, value); }
    //    }
    //    string fRptColumnName;
    //    public string RptColumnName
    //    {
    //        get { return fRptColumnName; }
    //        set { SetPropertyValue<string>("RptColumnName", ref fRptColumnName, value); }
    //    }
    //    string fShortname;
    //    public string Shortname
    //    {
    //        get { return fShortname; }
    //        set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
    //    }
    //    short fSortOrder;
    //    public short SortOrder
    //    {
    //        get { return fSortOrder; }
    //        set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
    //    }
    //    public DeductionSetup(Session session) : base(session) { }
    //    public DeductionSetup() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class PayrollJournal : PersistentBase
    //{
    //    decimal fECC;
    //    public decimal ECC
    //    {
    //        get { return fECC; }
    //        set { SetPropertyValue<decimal>("ECC", ref fECC, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    decimal fGrossDeduction;
    //    public decimal GrossDeduction
    //    {
    //        get { return fGrossDeduction; }
    //        set { SetPropertyValue<decimal>("GrossDeduction", ref fGrossDeduction, value); }
    //    }
    //    decimal fGrossIncome;
    //    public decimal GrossIncome
    //    {
    //        get { return fGrossIncome; }
    //        set { SetPropertyValue<decimal>("GrossIncome", ref fGrossIncome, value); }
    //    }
    //    decimal fGrossSalary;
    //    public decimal GrossSalary
    //    {
    //        get { return fGrossSalary; }
    //        set { SetPropertyValue<decimal>("GrossSalary", ref fGrossSalary, value); }
    //    }
    //    decimal fGSISSS_EmployeeShare;
    //    public decimal GSISSS_EmployeeShare
    //    {
    //        get { return fGSISSS_EmployeeShare; }
    //        set { SetPropertyValue<decimal>("GSISSS_EmployeeShare", ref fGSISSS_EmployeeShare, value); }
    //    }
    //    decimal fGSISSS_EmployerShare;
    //    public decimal GSISSS_EmployerShare
    //    {
    //        get { return fGSISSS_EmployerShare; }
    //        set { SetPropertyValue<decimal>("GSISSS_EmployerShare", ref fGSISSS_EmployerShare, value); }
    //    }
    //    decimal fHDMF_EmployeeShare;
    //    public decimal HDMF_EmployeeShare
    //    {
    //        get { return fHDMF_EmployeeShare; }
    //        set { SetPropertyValue<decimal>("HDMF_EmployeeShare", ref fHDMF_EmployeeShare, value); }
    //    }
    //    decimal fHDMF_EmployerShare;
    //    public decimal HDMF_EmployerShare
    //    {
    //        get { return fHDMF_EmployerShare; }
    //        set { SetPropertyValue<decimal>("HDMF_EmployerShare", ref fHDMF_EmployerShare, value); }
    //    }
    //    decimal fIncomeTaxWithHeld;
    //    public decimal IncomeTaxWithHeld
    //    {
    //        get { return fIncomeTaxWithHeld; }
    //        set { SetPropertyValue<decimal>("IncomeTaxWithHeld", ref fIncomeTaxWithHeld, value); }
    //    }
    //    decimal fManhourDeduction;
    //    public decimal ManhourDeduction
    //    {
    //        get { return fManhourDeduction; }
    //        set { SetPropertyValue<decimal>("ManhourDeduction", ref fManhourDeduction, value); }
    //    }
    //    decimal fNetPay;
    //    public decimal NetPay
    //    {
    //        get { return fNetPay; }
    //        set { SetPropertyValue<decimal>("NetPay", ref fNetPay, value); }
    //    }
    //    decimal fOtherIncome;
    //    public decimal OtherIncome
    //    {
    //        get { return fOtherIncome; }
    //        set { SetPropertyValue<decimal>("OtherIncome", ref fOtherIncome, value); }
    //    }
    //    int fPayroll_ID;
    //    public int Payroll_ID
    //    {
    //        get { return fPayroll_ID; }
    //        set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
    //    }
    //    decimal fPersonalDeduction;
    //    public decimal PersonalDeduction
    //    {
    //        get { return fPersonalDeduction; }
    //        set { SetPropertyValue<decimal>("PersonalDeduction", ref fPersonalDeduction, value); }
    //    }
    //    decimal fPHIC_EmployeeShare;
    //    public decimal PHIC_EmployeeShare
    //    {
    //        get { return fPHIC_EmployeeShare; }
    //        set { SetPropertyValue<decimal>("PHIC_EmployeeShare", ref fPHIC_EmployeeShare, value); }
    //    }
    //    decimal fPHIC_EmployerShare;
    //    public decimal PHIC_EmployerShare
    //    {
    //        get { return fPHIC_EmployerShare; }
    //        set { SetPropertyValue<decimal>("PHIC_EmployerShare", ref fPHIC_EmployerShare, value); }
    //    }
    //    int fPJournal_ID;
    //    public int PJournal_ID
    //    {
    //        get { return fPJournal_ID; }
    //        set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
    //    }
    //    decimal fThirteenthMonth;
    //    public decimal ThirteenthMonth
    //    {
    //        get { return fThirteenthMonth; }
    //        set { SetPropertyValue<decimal>("ThirteenthMonth", ref fThirteenthMonth, value); }
    //    }
    //    decimal fPERA;
    //    public decimal PERA
    //    {
    //        get { return fPERA; }
    //        set { SetPropertyValue<decimal>("PERA", ref fPERA, value); }
    //    }
    //    decimal fAdCom;
    //    public decimal AdCom
    //    {
    //        get { return fAdCom; }
    //        set { SetPropertyValue<decimal>("AdCom", ref fAdCom, value); }
    //    }
    //    decimal fNetPay1stHalf;
    //    public decimal NetPay1stHalf
    //    {
    //        get { return fNetPay1stHalf; }
    //        set { SetPropertyValue<decimal>("NetPay1stHalf", ref fNetPay1stHalf, value); }
    //    }
    //    decimal fNetPay2ndHalf;
    //    public decimal NetPay2ndHalf
    //    {
    //        get { return fNetPay2ndHalf; }
    //        set { SetPropertyValue<decimal>("NetPay2ndHalf", ref fNetPay2ndHalf, value); }
    //    }
    //    public PayrollJournal(Session session) : base(session) { }
    //    public PayrollJournal() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [NonPersistent]
    public class GetUserSecurityLevelBySecurityLevel : PersistentBase
    {
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        public GetUserSecurityLevelBySecurityLevel(Session session) : base(session) { }
        public GetUserSecurityLevelBySecurityLevel() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //[NonPersistent]
    //public class Section : PersistentBase
    //{
    //    string fCompanyCode;
    //    public string CompanyCode
    //    {
    //        get { return fCompanyCode; }
    //        set { SetPropertyValue<string>("CompanyCode", ref fCompanyCode, value); }
    //    }
    //    string fDepartmentCode;
    //    public string DepartmentCode
    //    {
    //        get { return fDepartmentCode; }
    //        set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
    //    }
    //    string fDivisionCode;
    //    public string DivisionCode
    //    {
    //        get { return fDivisionCode; }
    //        set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
    //    }
    //    int fDivisionID;
    //    public int DivisionID
    //    {
    //        get { return fDivisionID; }
    //        set { SetPropertyValue<int>("DivisionID", ref fDivisionID, value); }
    //    }
    //    int fSectionCode;
    //    public int SectionCode
    //    {
    //        get { return fSectionCode; }
    //        set { SetPropertyValue<int>("SectionCode", ref fSectionCode, value); }
    //    }
    //    int fSectionID;
    //    public int SectionID
    //    {
    //        get { return fSectionID; }
    //        set { SetPropertyValue<int>("SectionID", ref fSectionID, value); }
    //    }
    //    string fSectionName;
    //    public string SectionName
    //    {
    //        get { return fSectionName; }
    //        set { SetPropertyValue<string>("SectionName", ref fSectionName, value); }
    //    }
    //    public Section(Session session) : base(session) { }
    //    public Section() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //[NonPersistent]
    //public class IncomeJournal : PersistentBase
    //{
    //    decimal fAmount;
    //    public decimal Amount
    //    {
    //        get { return fAmount; }
    //        set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    int fIJournal_ID;
    //    public int IJournal_ID
    //    {
    //        get { return fIJournal_ID; }
    //        set { SetPropertyValue<int>("IJournal_ID", ref fIJournal_ID, value); }
    //    }
    //    string fIncome_ID;
    //    public string Income_ID
    //    {
    //        get { return fIncome_ID; }
    //        set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
    //    }
    //    int fPayroll_ID;
    //    public int Payroll_ID
    //    {
    //        get { return fPayroll_ID; }
    //        set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
    //    }
    //    int fPJournal_ID;
    //    public int PJournal_ID
    //    {
    //        get { return fPJournal_ID; }
    //        set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
    //    }
    //    public IncomeJournal(Session session) : base(session) { }
    //    public IncomeJournal() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [NonPersistent]
    public class npBatch : PersistentBase
    {
        string fBatchCode;
        public string BatchCode
        {
            get { return fBatchCode; }
            set { SetPropertyValue<string>("BatchCode", ref fBatchCode, value); }
        }
        string fBatchName;
        public string BatchName
        {
            get { return fBatchName; }
            set { SetPropertyValue<string>("BatchName", ref fBatchName, value); }
        }
        public npBatch(Session session) : base(session) { }
        public npBatch() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //[NonPersistent]
    //public class PayrollJournal : PersistentBase
    //{
    //    decimal fECC;
    //    public decimal ECC
    //    {
    //        get { return fECC; }
    //        set { SetPropertyValue<decimal>("ECC", ref fECC, value); }
    //    }
    //    int fEmployee_ID;
    //    public int Employee_ID
    //    {
    //        get { return fEmployee_ID; }
    //        set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
    //    }
    //    decimal fGrossDeduction;
    //    public decimal GrossDeduction
    //    {
    //        get { return fGrossDeduction; }
    //        set { SetPropertyValue<decimal>("GrossDeduction", ref fGrossDeduction, value); }
    //    }
    //    decimal fGrossIncome;
    //    public decimal GrossIncome
    //    {
    //        get { return fGrossIncome; }
    //        set { SetPropertyValue<decimal>("GrossIncome", ref fGrossIncome, value); }
    //    }
    //    decimal fGrossSalary;
    //    public decimal GrossSalary
    //    {
    //        get { return fGrossSalary; }
    //        set { SetPropertyValue<decimal>("GrossSalary", ref fGrossSalary, value); }
    //    }
    //    decimal fGSISSS_EmployeeShare;
    //    public decimal GSISSS_EmployeeShare
    //    {
    //        get { return fGSISSS_EmployeeShare; }
    //        set { SetPropertyValue<decimal>("GSISSS_EmployeeShare", ref fGSISSS_EmployeeShare, value); }
    //    }
    //    decimal fGSISSS_EmployerShare;
    //    public decimal GSISSS_EmployerShare
    //    {
    //        get { return fGSISSS_EmployerShare; }
    //        set { SetPropertyValue<decimal>("GSISSS_EmployerShare", ref fGSISSS_EmployerShare, value); }
    //    }
    //    decimal fHDMF_EmployeeShare;
    //    public decimal HDMF_EmployeeShare
    //    {
    //        get { return fHDMF_EmployeeShare; }
    //        set { SetPropertyValue<decimal>("HDMF_EmployeeShare", ref fHDMF_EmployeeShare, value); }
    //    }
    //    decimal fHDMF_EmployerShare;
    //    public decimal HDMF_EmployerShare
    //    {
    //        get { return fHDMF_EmployerShare; }
    //        set { SetPropertyValue<decimal>("HDMF_EmployerShare", ref fHDMF_EmployerShare, value); }
    //    }
    //    decimal fIncomeTaxWithHeld;
    //    public decimal IncomeTaxWithHeld
    //    {
    //        get { return fIncomeTaxWithHeld; }
    //        set { SetPropertyValue<decimal>("IncomeTaxWithHeld", ref fIncomeTaxWithHeld, value); }
    //    }
    //    decimal fManhourDeduction;
    //    public decimal ManhourDeduction
    //    {
    //        get { return fManhourDeduction; }
    //        set { SetPropertyValue<decimal>("ManhourDeduction", ref fManhourDeduction, value); }
    //    }
    //    decimal fNetPay;
    //    public decimal NetPay
    //    {
    //        get { return fNetPay; }
    //        set { SetPropertyValue<decimal>("NetPay", ref fNetPay, value); }
    //    }
    //    decimal fOtherIncome;
    //    public decimal OtherIncome
    //    {
    //        get { return fOtherIncome; }
    //        set { SetPropertyValue<decimal>("OtherIncome", ref fOtherIncome, value); }
    //    }
    //    int fPayroll_ID;
    //    public int Payroll_ID
    //    {
    //        get { return fPayroll_ID; }
    //        set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
    //    }
    //    decimal fPersonalDeduction;
    //    public decimal PersonalDeduction
    //    {
    //        get { return fPersonalDeduction; }
    //        set { SetPropertyValue<decimal>("PersonalDeduction", ref fPersonalDeduction, value); }
    //    }
    //    decimal fPHIC_EmployeeShare;
    //    public decimal PHIC_EmployeeShare
    //    {
    //        get { return fPHIC_EmployeeShare; }
    //        set { SetPropertyValue<decimal>("PHIC_EmployeeShare", ref fPHIC_EmployeeShare, value); }
    //    }
    //    decimal fPHIC_EmployerShare;
    //    public decimal PHIC_EmployerShare
    //    {
    //        get { return fPHIC_EmployerShare; }
    //        set { SetPropertyValue<decimal>("PHIC_EmployerShare", ref fPHIC_EmployerShare, value); }
    //    }
    //    int fPJournal_ID;
    //    public int PJournal_ID
    //    {
    //        get { return fPJournal_ID; }
    //        set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
    //    }
    //    decimal fThirteenthMonth;
    //    public decimal ThirteenthMonth
    //    {
    //        get { return fThirteenthMonth; }
    //        set { SetPropertyValue<decimal>("ThirteenthMonth", ref fThirteenthMonth, value); }
    //    }
    //    decimal fNetPay1stHalf;
    //    public decimal NetPay1stHalf
    //    {
    //        get { return fNetPay1stHalf; }
    //        set { SetPropertyValue<decimal>("NetPay1stHalf", ref fNetPay1stHalf, value); }
    //    }
    //    decimal fNetPay2ndHalf;
    //    public decimal NetPay2ndHalf
    //    {
    //        get { return fNetPay2ndHalf; }
    //        set { SetPropertyValue<decimal>("NetPay2ndHalf", ref fNetPay2ndHalf, value); }
    //    }
    //    public PayrollJournal(Session session) : base(session) { }
    //    public PayrollJournal() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [NonPersistent]
    public class GetDeductionJournalByDJournal_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fDJournal_ID;
        public int DJournal_ID
        {
            get { return fDJournal_ID; }
            set { SetPropertyValue<int>("DJournal_ID", ref fDJournal_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        public GetDeductionJournalByDJournal_ID(Session session) : base(session) { }
        public GetDeductionJournalByDJournal_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npPayrollJournal : PersistentBase
    {
        decimal fECC;
        public decimal ECC
        {
            get { return fECC; }
            set { SetPropertyValue<decimal>("ECC", ref fECC, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fGrossDeduction;
        public decimal GrossDeduction
        {
            get { return fGrossDeduction; }
            set { SetPropertyValue<decimal>("GrossDeduction", ref fGrossDeduction, value); }
        }
        decimal fGrossIncome;
        public decimal GrossIncome
        {
            get { return fGrossIncome; }
            set { SetPropertyValue<decimal>("GrossIncome", ref fGrossIncome, value); }
        }
        decimal fGrossSalary;
        public decimal GrossSalary
        {
            get { return fGrossSalary; }
            set { SetPropertyValue<decimal>("GrossSalary", ref fGrossSalary, value); }
        }
        decimal fGSIS_EmployeeShare;
        public decimal GSIS_EmployeeShare
        {
            get { return fGSIS_EmployeeShare; }
            set { SetPropertyValue<decimal>("GSIS_EmployeeShare", ref fGSIS_EmployeeShare, value); }
        }
        decimal fGSIS_EmployerShare;
        public decimal GSIS_EmployerShare
        {
            get { return fGSIS_EmployerShare; }
            set { SetPropertyValue<decimal>("GSIS_EmployerShare", ref fGSIS_EmployerShare, value); }
        }
        decimal fHDMF_EmployeeShare;
        public decimal HDMF_EmployeeShare
        {
            get { return fHDMF_EmployeeShare; }
            set { SetPropertyValue<decimal>("HDMF_EmployeeShare", ref fHDMF_EmployeeShare, value); }
        }
        decimal fHDMF_EmployerShare;
        public decimal HDMF_EmployerShare
        {
            get { return fHDMF_EmployerShare; }
            set { SetPropertyValue<decimal>("HDMF_EmployerShare", ref fHDMF_EmployerShare, value); }
        }
        decimal fIncomeTaxWithHeld;
        public decimal IncomeTaxWithHeld
        {
            get { return fIncomeTaxWithHeld; }
            set { SetPropertyValue<decimal>("IncomeTaxWithHeld", ref fIncomeTaxWithHeld, value); }
        }
        decimal fManhourDeduction;
        public decimal ManhourDeduction
        {
            get { return fManhourDeduction; }
            set { SetPropertyValue<decimal>("ManhourDeduction", ref fManhourDeduction, value); }
        }
        decimal fNetPay;
        public decimal NetPay
        {
            get { return fNetPay; }
            set { SetPropertyValue<decimal>("NetPay", ref fNetPay, value); }
        }
        decimal fOtherIncome;
        public decimal OtherIncome
        {
            get { return fOtherIncome; }
            set { SetPropertyValue<decimal>("OtherIncome", ref fOtherIncome, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        decimal fPersonalDeduction;
        public decimal PersonalDeduction
        {
            get { return fPersonalDeduction; }
            set { SetPropertyValue<decimal>("PersonalDeduction", ref fPersonalDeduction, value); }
        }
        decimal fPHIC_EmployeeShare;
        public decimal PHIC_EmployeeShare
        {
            get { return fPHIC_EmployeeShare; }
            set { SetPropertyValue<decimal>("PHIC_EmployeeShare", ref fPHIC_EmployeeShare, value); }
        }
        decimal fPHIC_EmployerShare;
        public decimal PHIC_EmployerShare
        {
            get { return fPHIC_EmployerShare; }
            set { SetPropertyValue<decimal>("PHIC_EmployerShare", ref fPHIC_EmployerShare, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        decimal fThirteenthMonth;
        public decimal ThirteenthMonth
        {
            get { return fThirteenthMonth; }
            set { SetPropertyValue<decimal>("ThirteenthMonth", ref fThirteenthMonth, value); }
        }
        decimal fPERA;
        public decimal PERA
        {
            get { return fPERA; }
            set { SetPropertyValue<decimal>("PERA", ref fPERA, value); }
        }
        decimal fAdCom;
        public decimal AdCom
        {
            get { return fAdCom; }
            set { SetPropertyValue<decimal>("AdCom", ref fAdCom, value); }
        }
        public npPayrollJournal(Session session) : base(session) { }
        public npPayrollJournal() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npIncome : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        public npIncome(Session session) : base(session) { }
        public npIncome() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npUser : PersistentBase
    {
        string fFullName;
        public string FullName
        {
            get { return fFullName; }
            set { SetPropertyValue<string>("FullName", ref fFullName, value); }
        }
        DateTime fLastLogin;
        public DateTime LastLogin
        {
            get { return fLastLogin; }
            set { SetPropertyValue<DateTime>("LastLogin", ref fLastLogin, value); }
        }
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        string fPassword;
        public string Password
        {
            get { return fPassword; }
            set { SetPropertyValue<string>("Password", ref fPassword, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        public npUser(Session session) : base(session) { }
        public npUser() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npUserSecurityLevel : PersistentBase
    {
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        public npUserSecurityLevel(Session session) : base(session) { }
        public npUserSecurityLevel() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npPHIC : PersistentBase
    {
        decimal fEmployeeShare;
        public decimal EmployeeShare
        {
            get { return fEmployeeShare; }
            set { SetPropertyValue<decimal>("EmployeeShare", ref fEmployeeShare, value); }
        }
        decimal fEmployerShare;
        public decimal EmployerShare
        {
            get { return fEmployerShare; }
            set { SetPropertyValue<decimal>("EmployerShare", ref fEmployerShare, value); }
        }
        decimal fMaximumSalary;
        public decimal MaximumSalary
        {
            get { return fMaximumSalary; }
            set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
        }
        decimal fMinimumSalary;
        public decimal MinimumSalary
        {
            get { return fMinimumSalary; }
            set { SetPropertyValue<decimal>("MinimumSalary", ref fMinimumSalary, value); }
        }
        decimal fSalary;
        public decimal Salary
        {
            get { return fSalary; }
            set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
        }
        public npPHIC(Session session) : base(session) { }
        public npPHIC() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetOfficebyOfficeCode : PersistentBase
    {
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fOfficeName;
        public string OfficeName
        {
            get { return fOfficeName; }
            set { SetPropertyValue<string>("OfficeName", ref fOfficeName, value); }
        }
        string fPreparedBy;
        public string PreparedBy
        {
            get { return fPreparedBy; }
            set { SetPropertyValue<string>("PreparedBy", ref fPreparedBy, value); }
        }
        string fPreparedByPosition;
        public string PreparedByPosition
        {
            get { return fPreparedByPosition; }
            set { SetPropertyValue<string>("PreparedByPosition", ref fPreparedByPosition, value); }
        }
        string fNotedBy;
        public string NotedBy
        {
            get { return fNotedBy; }
            set { SetPropertyValue<string>("NotedBy", ref fNotedBy, value); }
        }
        string fNotedByPosition;
        public string NotedByPosition
        {
            get { return fNotedByPosition; }
            set { SetPropertyValue<string>("NotedByPosition", ref fNotedByPosition, value); }
        }
        string fApprovedBy;
        public string ApprovedBy
        {
            get { return fApprovedBy; }
            set { SetPropertyValue<string>("ApprovedBy", ref fApprovedBy, value); }
        }
        string fApprovedByPosition;
        public string ApprovedByPosition
        {
            get { return fApprovedByPosition; }
            set { SetPropertyValue<string>("ApprovedByPosition", ref fApprovedByPosition, value); }
        }
        public GetOfficebyOfficeCode(Session session) : base(session) { }
        public GetOfficebyOfficeCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npFinalTaxSetup : PersistentBase
    {
        decimal fBaseTaxAmount;
        public decimal BaseTaxAmount
        {
            get { return fBaseTaxAmount; }
            set { SetPropertyValue<decimal>("BaseTaxAmount", ref fBaseTaxAmount, value); }
        }
        decimal fExcessTaxPercentRate;
        public decimal ExcessTaxPercentRate
        {
            get { return fExcessTaxPercentRate; }
            set { SetPropertyValue<decimal>("ExcessTaxPercentRate", ref fExcessTaxPercentRate, value); }
        }
        decimal fMaximumTaxableAmount;
        public decimal MaximumTaxableAmount
        {
            get { return fMaximumTaxableAmount; }
            set { SetPropertyValue<decimal>("MaximumTaxableAmount", ref fMaximumTaxableAmount, value); }
        }
        decimal fMinimumTaxableAmount;
        public decimal MinimumTaxableAmount
        {
            get { return fMinimumTaxableAmount; }
            set { SetPropertyValue<decimal>("MinimumTaxableAmount", ref fMinimumTaxableAmount, value); }
        }
        public npFinalTaxSetup(Session session) : base(session) { }
        public npFinalTaxSetup() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetHDMFBySalaryRange : PersistentBase
    {
        double fEmployeePercentage;
        public double EmployeePercentage
        {
            get { return fEmployeePercentage; }
            set { SetPropertyValue<double>("EmployeePercentage", ref fEmployeePercentage, value); }
        }
        double fEmployerPercentage;
        public double EmployerPercentage
        {
            get { return fEmployerPercentage; }
            set { SetPropertyValue<double>("EmployerPercentage", ref fEmployerPercentage, value); }
        }
        decimal fMaximumSalary;
        public decimal MaximumSalary
        {
            get { return fMaximumSalary; }
            set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
        }
        decimal fMinimumSalary;
        public decimal MinimumSalary
        {
            get { return fMinimumSalary; }
            set { SetPropertyValue<decimal>("MinimumSalary", ref fMinimumSalary, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public GetHDMFBySalaryRange(Session session) : base(session) { }
        public GetHDMFBySalaryRange() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeByEmployee_ID : PersistentBase
    {
        string fBankAcctNumber;
        public string BankAcctNumber
        {
            get { return fBankAcctNumber; }
            set { SetPropertyValue<string>("BankAcctNumber", ref fBankAcctNumber, value); }
        }
        string fBankCode;
        public string BankCode
        {
            get { return fBankCode; }
            set { SetPropertyValue<string>("BankCode", ref fBankCode, value); }
        }
        string fBatchCode;
        public string BatchCode
        {
            get { return fBatchCode; }
            set { SetPropertyValue<string>("BatchCode", ref fBatchCode, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        string fLastName;
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fSuffix;
        public string Suffix
        {
            get { return fSuffix; }
            set { SetPropertyValue<string>("Suffix", ref fSuffix, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        bool fGive13thMonth;
        public bool Give13thMonth
        {
            get { return fGive13thMonth; }
            set { SetPropertyValue<bool>("Give13thMonth", ref fGive13thMonth, value); }
        }
        string fGroupNumber;
        public string GroupNumber
        {
            get { return fGroupNumber; }
            set { SetPropertyValue<string>("GroupNumber", ref fGroupNumber, value); }
        }
        bool fHasACA;
        public bool HasACA
        {
            get { return fHasACA; }
            set { SetPropertyValue<bool>("HasACA", ref fHasACA, value); }
        }
        bool fHasBIR;
        public bool HasBIR
        {
            get { return fHasBIR; }
            set { SetPropertyValue<bool>("HasBIR", ref fHasBIR, value); }
        }
        bool fHasCoop;
        public bool HasCoop
        {
            get { return fHasCoop; }
            set { SetPropertyValue<bool>("HasCoop", ref fHasCoop, value); }
        }
        bool fHasGSIS;
        public bool HasGSIS
        {
            get { return fHasGSIS; }
            set { SetPropertyValue<bool>("HasGSIS", ref fHasGSIS, value); }
        }
        bool fHasPagIBIG1;
        public bool HasPagIBIG1
        {
            get { return fHasPagIBIG1; }
            set { SetPropertyValue<bool>("HasPagIBIG1", ref fHasPagIBIG1, value); }
        }
        bool fHasPagIBIG2;
        public bool HasPagIBIG2
        {
            get { return fHasPagIBIG2; }
            set { SetPropertyValue<bool>("HasPagIBIG2", ref fHasPagIBIG2, value); }
        }
        bool fHasPayroll;
        public bool HasPayroll
        {
            get { return fHasPayroll; }
            set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
        }
        bool fHasPERA;
        public bool HasPERA
        {
            get { return fHasPERA; }
            set { SetPropertyValue<bool>("HasPERA", ref fHasPERA, value); }
        }
        bool fHasPHIC;
        public bool HasPHIC
        {
            get { return fHasPHIC; }
            set { SetPropertyValue<bool>("HasPHIC", ref fHasPHIC, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        decimal fNetPayLimit;
        public decimal NetPayLimit
        {
            get { return fNetPayLimit; }
            set { SetPropertyValue<decimal>("NetPayLimit", ref fNetPayLimit, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        decimal fSalary;
        public decimal Salary
        {
            get { return fSalary; }
            set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
        }
        short fSalaryGrade_ID;
        public short SalaryGrade_ID
        {
            get { return fSalaryGrade_ID; }
            set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
        }
        short fStepIncrement;
        public short StepIncrement
        {
            get { return fStepIncrement; }
            set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
        }
        string fTaxExemptionCode;
        public string TaxExemptionCode
        {
            get { return fTaxExemptionCode; }
            set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        }
        byte[] fPhoto;
        public byte[] Photo
        {
            get { return fPhoto; }
            set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
        }
        bool fUnion_Member;
        public bool Union_Member
        {
            get { return fUnion_Member; }
            set { SetPropertyValue<bool>("Union_Member", ref fUnion_Member, value); }
        }
        public GetEmployeeByEmployee_ID(Session session) : base(session) { }
        public GetEmployeeByEmployee_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetUserByLogin_ID : PersistentBase
    {
        string fFullName;
        public string FullName
        {
            get { return fFullName; }
            set { SetPropertyValue<string>("FullName", ref fFullName, value); }
        }
        DateTime fLastLogin;
        public DateTime LastLogin
        {
            get { return fLastLogin; }
            set { SetPropertyValue<DateTime>("LastLogin", ref fLastLogin, value); }
        }
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        string fPassword;
        public string Password
        {
            get { return fPassword; }
            set { SetPropertyValue<string>("Password", ref fPassword, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        public GetUserByLogin_ID(Session session) : base(session) { }
        public GetUserByLogin_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByEmploymentStatusAndSectionCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByEmploymentStatusAndSectionCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByEmploymentStatusAndSectionCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetHealthCareTaxExemptionByEmployee_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fRecordId;
        public int RecordId
        {
            get { return fRecordId; }
            set { SetPropertyValue<int>("RecordId", ref fRecordId, value); }
        }
        public GetHealthCareTaxExemptionByEmployee_ID(Session session) : base(session) { }
        public GetHealthCareTaxExemptionByEmployee_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetIncomeJournalByPayroll_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fIJournal_ID;
        public int IJournal_ID
        {
            get { return fIJournal_ID; }
            set { SetPropertyValue<int>("IJournal_ID", ref fIJournal_ID, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        public GetIncomeJournalByPayroll_ID(Session session) : base(session) { }
        public GetIncomeJournalByPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetITWSetupByPayTypeAndExemptionCodeAndSalary : PersistentBase
    {
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        string fTaxExemptionCode;
        public string TaxExemptionCode
        {
            get { return fTaxExemptionCode; }
            set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        }
        decimal fMinimumSalary;
        public decimal MinimumSalary
        {
            get { return fMinimumSalary; }
            set { SetPropertyValue<decimal>("MinimumSalary", ref fMinimumSalary, value); }
        }
        decimal fMaximumSalary;
        public decimal MaximumSalary
        {
            get { return fMaximumSalary; }
            set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
        }
        decimal fBaseTaxAmount;
        public decimal BaseTaxAmount
        {
            get { return fBaseTaxAmount; }
            set { SetPropertyValue<decimal>("BaseTaxAmount", ref fBaseTaxAmount, value); }
        }
        decimal fExcessTaxPercentRate;
        public decimal ExcessTaxPercentRate
        {
            get { return fExcessTaxPercentRate; }
            set { SetPropertyValue<decimal>("ExcessTaxPercentRate", ref fExcessTaxPercentRate, value); }
        }
        public GetITWSetupByPayTypeAndExemptionCodeAndSalary(Session session) : base(session) { }
        public GetITWSetupByPayTypeAndExemptionCodeAndSalary() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npITWSetup : PersistentBase
    {
        decimal fBaseTaxAmount;
        public decimal BaseTaxAmount
        {
            get { return fBaseTaxAmount; }
            set { SetPropertyValue<decimal>("BaseTaxAmount", ref fBaseTaxAmount, value); }
        }
        decimal fExcessTaxPercentRate;
        public decimal ExcessTaxPercentRate
        {
            get { return fExcessTaxPercentRate; }
            set { SetPropertyValue<decimal>("ExcessTaxPercentRate", ref fExcessTaxPercentRate, value); }
        }
        decimal fMaximumSalary;
        public decimal MaximumSalary
        {
            get { return fMaximumSalary; }
            set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
        }
        decimal fMinimumSalary;
        public decimal MinimumSalary
        {
            get { return fMinimumSalary; }
            set { SetPropertyValue<decimal>("MinimumSalary", ref fMinimumSalary, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        string fTaxExemptionCode;
        public string TaxExemptionCode
        {
            get { return fTaxExemptionCode; }
            set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        }
        public npITWSetup(Session session) : base(session) { }
        public npITWSetup() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npEmployeeBenefits : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public npEmployeeBenefits(Session session) : base(session) { }
        public npEmployeeBenefits() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npEmployment : PersistentBase
    {
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        public npEmployment(Session session) : base(session) { }
        public npEmployment() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionJournalByDeductionIdAndOfficeCode : PersistentBase
    {
        int fDJournal_ID;
        public int DJournal_ID
        {
            get { return fDJournal_ID; }
            set { SetPropertyValue<int>("DJournal_ID", ref fDJournal_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        public GetDeductionJournalByDeductionIdAndOfficeCode(Session session) : base(session) { }
        public GetDeductionJournalByDeductionIdAndOfficeCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npManhourJournal : PersistentBase
    {
        decimal fDays;
        public decimal Days
        {
            get { return fDays; }
            set { SetPropertyValue<decimal>("Days", ref fDays, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fHours;
        public decimal Hours
        {
            get { return fHours; }
            set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fManhourJournal_ID;
        public int ManhourJournal_ID
        {
            get { return fManhourJournal_ID; }
            set { SetPropertyValue<int>("ManhourJournal_ID", ref fManhourJournal_ID, value); }
        }
        int fPayrol_ID;
        public int Payrol_ID
        {
            get { return fPayrol_ID; }
            set { SetPropertyValue<int>("Payrol_ID", ref fPayrol_ID, value); }
        }
        public npManhourJournal(Session session) : base(session) { }
        public npManhourJournal() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByEmploymentStatusAndOfficeCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByEmploymentStatusAndOfficeCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByEmploymentStatusAndOfficeCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npHDMF : PersistentBase
    {
        double fEmployeePercentage;
        public double EmployeePercentage
        {
            get { return fEmployeePercentage; }
            set { SetPropertyValue<double>("EmployeePercentage", ref fEmployeePercentage, value); }
        }
        double fEmployerPercentage;
        public double EmployerPercentage
        {
            get { return fEmployerPercentage; }
            set { SetPropertyValue<double>("EmployerPercentage", ref fEmployerPercentage, value); }
        }
        decimal fMaximumSalary;
        public decimal MaximumSalary
        {
            get { return fMaximumSalary; }
            set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
        }
        decimal fMinimumSalary;
        public decimal MinimumSalary
        {
            get { return fMinimumSalary; }
            set { SetPropertyValue<decimal>("MinimumSalary", ref fMinimumSalary, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public npHDMF(Session session) : base(session) { }
        public npHDMF() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId : PersistentBase
    {
        int fDJournal_ID;
        public int DJournal_ID
        {
            get { return fDJournal_ID; }
            set { SetPropertyValue<int>("DJournal_ID", ref fDJournal_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        public GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId(Session session) : base(session) { }
        public GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npIncomeJournal : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fIJournal_ID;
        public int IJournal_ID
        {
            get { return fIJournal_ID; }
            set { SetPropertyValue<int>("IJournal_ID", ref fIJournal_ID, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        public npIncomeJournal(Session session) : base(session) { }
        public npIncomeJournal() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetSalaryGradeBySalaryGrade_ID : PersistentBase
    {
        int fSalaryGrade_ID;
        public int SalaryGrade_ID
        {
            get { return fSalaryGrade_ID; }
            set { SetPropertyValue<int>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
        }
        decimal fStep1;
        public decimal Step1
        {
            get { return fStep1; }
            set { SetPropertyValue<decimal>("Step1", ref fStep1, value); }
        }
        decimal fStep2;
        public decimal Step2
        {
            get { return fStep2; }
            set { SetPropertyValue<decimal>("Step2", ref fStep2, value); }
        }
        decimal fStep3;
        public decimal Step3
        {
            get { return fStep3; }
            set { SetPropertyValue<decimal>("Step3", ref fStep3, value); }
        }
        decimal fStep4;
        public decimal Step4
        {
            get { return fStep4; }
            set { SetPropertyValue<decimal>("Step4", ref fStep4, value); }
        }
        decimal fStep5;
        public decimal Step5
        {
            get { return fStep5; }
            set { SetPropertyValue<decimal>("Step5", ref fStep5, value); }
        }
        decimal fStep6;
        public decimal Step6
        {
            get { return fStep6; }
            set { SetPropertyValue<decimal>("Step6", ref fStep6, value); }
        }
        decimal fStep7;
        public decimal Step7
        {
            get { return fStep7; }
            set { SetPropertyValue<decimal>("Step7", ref fStep7, value); }
        }
        decimal fStep8;
        public decimal Step8
        {
            get { return fStep8; }
            set { SetPropertyValue<decimal>("Step8", ref fStep8, value); }
        }
        public GetSalaryGradeBySalaryGrade_ID(Session session) : base(session) { }
        public GetSalaryGradeBySalaryGrade_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetIncomeJournalByIJournal_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fIJournal_ID;
        public int IJournal_ID
        {
            get { return fIJournal_ID; }
            set { SetPropertyValue<int>("IJournal_ID", ref fIJournal_ID, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        public GetIncomeJournalByIJournal_ID(Session session) : base(session) { }
        public GetIncomeJournalByIJournal_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPersonalServicesExpenseByPayrollIdAndAccountCode : PersistentBase
    {
        int fExpense_Id;
        public int Expense_Id
        {
            get { return fExpense_Id; }
            set { SetPropertyValue<int>("Expense_Id", ref fExpense_Id, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        string fAccountCode;
        public string AccountCode
        {
            get { return fAccountCode; }
            set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        public GetPersonalServicesExpenseByPayrollIdAndAccountCode(Session session) : base(session) { }
        public GetPersonalServicesExpenseByPayrollIdAndAccountCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByPayTypeAndDepartmentCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByPayTypeAndDepartmentCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByPayTypeAndDepartmentCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetGSISBySalaryRange : PersistentBase
    {
        double fBaseEmployeeShareRate;
        public double BaseEmployeeShareRate
        {
            get { return fBaseEmployeeShareRate; }
            set { SetPropertyValue<double>("BaseEmployeeShareRate", ref fBaseEmployeeShareRate, value); }
        }
        decimal fBaseSalary;
        public decimal BaseSalary
        {
            get { return fBaseSalary; }
            set { SetPropertyValue<decimal>("BaseSalary", ref fBaseSalary, value); }
        }
        decimal fEmployeesCompensationShare;
        public decimal EmployeesCompensationShare
        {
            get { return fEmployeesCompensationShare; }
            set { SetPropertyValue<decimal>("EmployeesCompensationShare", ref fEmployeesCompensationShare, value); }
        }
        double fExcessEmployeeShareRate;
        public double ExcessEmployeeShareRate
        {
            get { return fExcessEmployeeShareRate; }
            set { SetPropertyValue<double>("ExcessEmployeeShareRate", ref fExcessEmployeeShareRate, value); }
        }
        double fGovernmentShareRate;
        public double GovernmentShareRate
        {
            get { return fGovernmentShareRate; }
            set { SetPropertyValue<double>("GovernmentShareRate", ref fGovernmentShareRate, value); }
        }
        decimal fMaximumSalary;
        public decimal MaximumSalary
        {
            get { return fMaximumSalary; }
            set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public GetGSISBySalaryRange(Session session) : base(session) { }
        public GetGSISBySalaryRange() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPersonalServicesExpenseByPayrollId : PersistentBase
    {
        int fExpense_Id;
        public int Expense_Id
        {
            get { return fExpense_Id; }
            set { SetPropertyValue<int>("Expense_Id", ref fExpense_Id, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        string fAccountCode;
        public string AccountCode
        {
            get { return fAccountCode; }
            set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        public GetPersonalServicesExpenseByPayrollId(Session session) : base(session) { }
        public GetPersonalServicesExpenseByPayrollId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionAmountByEmployeeIdAndDeductionId : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        public GetDeductionAmountByEmployeeIdAndDeductionId(Session session) : base(session) { }
        public GetDeductionAmountByEmployeeIdAndDeductionId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetManhourByManhour_ID : PersistentBase
    {
        decimal fDays;
        public decimal Days
        {
            get { return fDays; }
            set { SetPropertyValue<decimal>("Days", ref fDays, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fHours;
        public decimal Hours
        {
            get { return fHours; }
            set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fManhour_ID;
        public int Manhour_ID
        {
            get { return fManhour_ID; }
            set { SetPropertyValue<int>("Manhour_ID", ref fManhour_ID, value); }
        }
        public GetManhourByManhour_ID(Session session) : base(session) { }
        public GetManhourByManhour_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npPosition : PersistentBase
    {
        string fPositionTitle;
        public string PositionTitle
        {
            get { return fPositionTitle; }
            set { SetPropertyValue<string>("PositionTitle", ref fPositionTitle, value); }
        }
        double fPostCode;
        public double PostCode
        {
            get { return fPostCode; }
            set { SetPropertyValue<double>("PostCode", ref fPostCode, value); }
        }
        public npPosition(Session session) : base(session) { }
        public npPosition() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetManhourJournalByPayrol_ID : PersistentBase
    {
        decimal fDays;
        public decimal Days
        {
            get { return fDays; }
            set { SetPropertyValue<decimal>("Days", ref fDays, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fHours;
        public decimal Hours
        {
            get { return fHours; }
            set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fManhourJournal_ID;
        public int ManhourJournal_ID
        {
            get { return fManhourJournal_ID; }
            set { SetPropertyValue<int>("ManhourJournal_ID", ref fManhourJournal_ID, value); }
        }
        int fPayrol_ID;
        public int Payrol_ID
        {
            get { return fPayrol_ID; }
            set { SetPropertyValue<int>("Payrol_ID", ref fPayrol_ID, value); }
        }
        public GetManhourJournalByPayrol_ID(Session session) : base(session) { }
        public GetManhourJournalByPayrol_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmploymentByEmploymentStatus : PersistentBase
    {
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        public GetEmploymentByEmploymentStatus(Session session) : base(session) { }
        public GetEmploymentByEmploymentStatus() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByPayTypeAndDivisionCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByPayTypeAndDivisionCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByPayTypeAndDivisionCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npHealthCareTaxExemption : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        public npHealthCareTaxExemption(Session session) : base(session) { }
        public npHealthCareTaxExemption() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionJournalByPJournal_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fDJournal_ID;
        public int DJournal_ID
        {
            get { return fDJournal_ID; }
            set { SetPropertyValue<int>("DJournal_ID", ref fDJournal_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        public GetDeductionJournalByPJournal_ID(Session session) : base(session) { }
        public GetDeductionJournalByPJournal_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetALOBSByPayrollId : PersistentBase
    {
        int fALOBS_Id;
        public int ALOBS_Id
        {
            get { return fALOBS_Id; }
            set { SetPropertyValue<int>("ALOBS_Id", ref fALOBS_Id, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        string fLGU;
        public string LGU
        {
            get { return fLGU; }
            set { SetPropertyValue<string>("LGU", ref fLGU, value); }
        }
        string fALOBSNo;
        public string ALOBSNo
        {
            get { return fALOBSNo; }
            set { SetPropertyValue<string>("ALOBSNo", ref fALOBSNo, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayee;
        public string Payee
        {
            get { return fPayee; }
            set { SetPropertyValue<string>("Payee", ref fPayee, value); }
        }
        string fAddress;
        public string Address
        {
            get { return fAddress; }
            set { SetPropertyValue<string>("Address", ref fAddress, value); }
        }
        string fResponsiblityCenter;
        public string ResponsiblityCenter
        {
            get { return fResponsiblityCenter; }
            set { SetPropertyValue<string>("ResponsiblityCenter", ref fResponsiblityCenter, value); }
        }
        string fAllotmentClass;
        public string AllotmentClass
        {
            get { return fAllotmentClass; }
            set { SetPropertyValue<string>("AllotmentClass", ref fAllotmentClass, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fRequestedByEmpId;
        public int RequestedByEmpId
        {
            get { return fRequestedByEmpId; }
            set { SetPropertyValue<int>("RequestedByEmpId", ref fRequestedByEmpId, value); }
        }
        int fCertifiedByEmpId;
        public int CertifiedByEmpId
        {
            get { return fCertifiedByEmpId; }
            set { SetPropertyValue<int>("CertifiedByEmpId", ref fCertifiedByEmpId, value); }
        }
        public GetALOBSByPayrollId(Session session) : base(session) { }
        public GetALOBSByPayrollId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetSecurityLogByLog_ID : PersistentBase
    {
        int fLog_ID;
        public int Log_ID
        {
            get { return fLog_ID; }
            set { SetPropertyValue<int>("Log_ID", ref fLog_ID, value); }
        }
        DateTime fLogin;
        public DateTime Login
        {
            get { return fLogin; }
            set { SetPropertyValue<DateTime>("Login", ref fLogin, value); }
        }
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        DateTime fLogout;
        public DateTime Logout
        {
            get { return fLogout; }
            set { SetPropertyValue<DateTime>("Logout", ref fLogout, value); }
        }
        public GetSecurityLogByLog_ID(Session session) : base(session) { }
        public GetSecurityLogByLog_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetGovExpenseByPayrollId : PersistentBase
    {
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        decimal f_N701;
        public decimal _N701
        {
            get { return f_N701; }
            set { SetPropertyValue<decimal>("_N701", ref f_N701, value); }
        }
        decimal f_N711;
        public decimal _N711
        {
            get { return f_N711; }
            set { SetPropertyValue<decimal>("_N711", ref f_N711, value); }
        }
        decimal f_N731;
        public decimal _N731
        {
            get { return f_N731; }
            set { SetPropertyValue<decimal>("_N731", ref f_N731, value); }
        }
        decimal f_N734;
        public decimal _N734
        {
            get { return f_N734; }
            set { SetPropertyValue<decimal>("_N734", ref f_N734, value); }
        }
        decimal f_N733;
        public decimal _N733
        {
            get { return f_N733; }
            set { SetPropertyValue<decimal>("_N733", ref f_N733, value); }
        }
        decimal f_N732;
        public decimal _N732
        {
            get { return f_N732; }
            set { SetPropertyValue<decimal>("_N732", ref f_N732, value); }
        }
        public GetGovExpenseByPayrollId(Session session) : base(session) { }
        public GetGovExpenseByPayrollId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollSessionByPeriod : PersistentBase
    {
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        DateTime fPayDate;
        public DateTime PayDate
        {
            get { return fPayDate; }
            set { SetPropertyValue<DateTime>("PayDate", ref fPayDate, value); }
        }
        string fPayroll_Description;
        public string Payroll_Description
        {
            get { return fPayroll_Description; }
            set { SetPropertyValue<string>("Payroll_Description", ref fPayroll_Description, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        bool fProcess_Flag;
        public bool Process_Flag
        {
            get { return fProcess_Flag; }
            set { SetPropertyValue<bool>("Process_Flag", ref fProcess_Flag, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        public GetPayrollSessionByPeriod(Session session) : base(session) { }
        public GetPayrollSessionByPeriod() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npSecurityTag : PersistentBase
    {
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        int fSecurityTag_ID;
        public int SecurityTag_ID
        {
            get { return fSecurityTag_ID; }
            set { SetPropertyValue<int>("SecurityTag_ID", ref fSecurityTag_ID, value); }
        }
        string fSecurityTagName;
        public string SecurityTagName
        {
            get { return fSecurityTagName; }
            set { SetPropertyValue<string>("SecurityTagName", ref fSecurityTagName, value); }
        }
        public npSecurityTag(Session session) : base(session) { }
        public npSecurityTag() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionViewByOfficeCodeAndDeductionId : PersistentBase
    {
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        decimal fAmount_Balance;
        public decimal Amount_Balance
        {
            get { return fAmount_Balance; }
            set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
        }
        int fRecord_Id;
        public int Record_Id
        {
            get { return fRecord_Id; }
            set { SetPropertyValue<int>("Record_Id", ref fRecord_Id, value); }
        }
        bool fIsExcluded;
        public bool IsExcluded
        {
            get { return fIsExcluded; }
            set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
        }
        public GetDeductionViewByOfficeCodeAndDeductionId(Session session) : base(session) { }
        public GetDeductionViewByOfficeCodeAndDeductionId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetTaxCodeByTaxExemptionCode : PersistentBase
    {
        decimal fAmountOfExemption;
        public decimal AmountOfExemption
        {
            get { return fAmountOfExemption; }
            set { SetPropertyValue<decimal>("AmountOfExemption", ref fAmountOfExemption, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fTaxExemptionCode;
        public string TaxExemptionCode
        {
            get { return fTaxExemptionCode; }
            set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        }
        public GetTaxCodeByTaxExemptionCode(Session session) : base(session) { }
        public GetTaxCodeByTaxExemptionCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npIncomeSetup : PersistentBase
    {
        byte fActiveFlag;
        public byte ActiveFlag
        {
            get { return fActiveFlag; }
            set { SetPropertyValue<byte>("ActiveFlag", ref fActiveFlag, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        bool fTaxableFlag;
        public bool TaxableFlag
        {
            get { return fTaxableFlag; }
            set { SetPropertyValue<bool>("TaxableFlag", ref fTaxableFlag, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        string fFormula;
        public string Formula
        {
            get { return fFormula; }
            set { SetPropertyValue<string>("Formula", ref fFormula, value); }
        }
        string fCategory;
        public string Category
        {
            get { return fCategory; }
            set { SetPropertyValue<string>("Category", ref fCategory, value); }
        }
        bool fIsLWOPDeductible;
        public bool IsLWOPDeductible
        {
            get { return fIsLWOPDeductible; }
            set { SetPropertyValue<bool>("IsLWOPDeductible", ref fIsLWOPDeductible, value); }
        }
        bool fIs1stHalfOnly;
        public bool Is1stHalfOnly
        {
            get { return fIs1stHalfOnly; }
            set { SetPropertyValue<bool>("Is1stHalfOnly", ref fIs1stHalfOnly, value); }
        }
        bool fIs2ndHalfOnly;
        public bool Is2ndHalfOnly
        {
            get { return fIs2ndHalfOnly; }
            set { SetPropertyValue<bool>("Is2ndHalfOnly", ref fIs2ndHalfOnly, value); }
        }
        public npIncomeSetup(Session session) : base(session) { }
        public npIncomeSetup() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetJobPositionByJobPositionCode : PersistentBase
    {
        decimal fDailyRate;
        public decimal DailyRate
        {
            get { return fDailyRate; }
            set { SetPropertyValue<decimal>("DailyRate", ref fDailyRate, value); }
        }
        decimal fExtraHazardPayRate;
        public decimal ExtraHazardPayRate
        {
            get { return fExtraHazardPayRate; }
            set { SetPropertyValue<decimal>("ExtraHazardPayRate", ref fExtraHazardPayRate, value); }
        }
        string fGenericPosition;
        public string GenericPosition
        {
            get { return fGenericPosition; }
            set { SetPropertyValue<string>("GenericPosition", ref fGenericPosition, value); }
        }
        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        string fJobPositionDescription;
        public string JobPositionDescription
        {
            get { return fJobPositionDescription; }
            set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
        }
        decimal fMonthlyRate;
        public decimal MonthlyRate
        {
            get { return fMonthlyRate; }
            set { SetPropertyValue<decimal>("MonthlyRate", ref fMonthlyRate, value); }
        }
        public GetJobPositionByJobPositionCode(Session session) : base(session) { }
        public GetJobPositionByJobPositionCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollSessionByPayroll_ID : PersistentBase
    {
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        DateTime fPayDate;
        public DateTime PayDate
        {
            get { return fPayDate; }
            set { SetPropertyValue<DateTime>("PayDate", ref fPayDate, value); }
        }
        string fPayroll_Description;
        public string Payroll_Description
        {
            get { return fPayroll_Description; }
            set { SetPropertyValue<string>("Payroll_Description", ref fPayroll_Description, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        bool fProcess_Flag;
        public bool Process_Flag
        {
            get { return fProcess_Flag; }
            set { SetPropertyValue<bool>("Process_Flag", ref fProcess_Flag, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        public GetPayrollSessionByPayroll_ID(Session session) : base(session) { }
        public GetPayrollSessionByPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetIncomeSetupByIncome_ID : PersistentBase
    {
        byte fActiveFlag;
        public byte ActiveFlag
        {
            get { return fActiveFlag; }
            set { SetPropertyValue<byte>("ActiveFlag", ref fActiveFlag, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        bool fTaxableFlag;
        public bool TaxableFlag
        {
            get { return fTaxableFlag; }
            set { SetPropertyValue<bool>("TaxableFlag", ref fTaxableFlag, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        string fFormula;
        public string Formula
        {
            get { return fFormula; }
            set { SetPropertyValue<string>("Formula", ref fFormula, value); }
        }
        string fCategory;
        public string Category
        {
            get { return fCategory; }
            set { SetPropertyValue<string>("Category", ref fCategory, value); }
        }
        bool fIsLWOPDeductible;
        public bool IsLWOPDeductible
        {
            get { return fIsLWOPDeductible; }
            set { SetPropertyValue<bool>("IsLWOPDeductible", ref fIsLWOPDeductible, value); }
        }
        bool fIs1stHalfOnly;
        public bool Is1stHalfOnly
        {
            get { return fIs1stHalfOnly; }
            set { SetPropertyValue<bool>("Is1stHalfOnly", ref fIs1stHalfOnly, value); }
        }
        bool fIs2ndHalfOnly;
        public bool Is2ndHalfOnly
        {
            get { return fIs2ndHalfOnly; }
            set { SetPropertyValue<bool>("Is2ndHalfOnly", ref fIs2ndHalfOnly, value); }
        }
        public GetIncomeSetupByIncome_ID(Session session) : base(session) { }
        public GetIncomeSetupByIncome_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npPayrollPeriod : PersistentBase
    {
        bool fIs_Active;
        public bool Is_Active
        {
            get { return fIs_Active; }
            set { SetPropertyValue<bool>("Is_Active", ref fIs_Active, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        bool fProcessed_Flag;
        public bool Processed_Flag
        {
            get { return fProcessed_Flag; }
            set { SetPropertyValue<bool>("Processed_Flag", ref fProcessed_Flag, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public npPayrollPeriod(Session session) : base(session) { }
        public npPayrollPeriod() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetManhourJournalByManhourJournal_ID : PersistentBase
    {
        decimal fDays;
        public decimal Days
        {
            get { return fDays; }
            set { SetPropertyValue<decimal>("Days", ref fDays, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fHours;
        public decimal Hours
        {
            get { return fHours; }
            set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fManhourJournal_ID;
        public int ManhourJournal_ID
        {
            get { return fManhourJournal_ID; }
            set { SetPropertyValue<int>("ManhourJournal_ID", ref fManhourJournal_ID, value); }
        }
        int fPayrol_ID;
        public int Payrol_ID
        {
            get { return fPayrol_ID; }
            set { SetPropertyValue<int>("Payrol_ID", ref fPayrol_ID, value); }
        }
        public GetManhourJournalByManhourJournal_ID(Session session) : base(session) { }
        public GetManhourJournalByManhourJournal_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionByRecord_ID : PersistentBase
    {
        decimal fAmount_Balance;
        public decimal Amount_Balance
        {
            get { return fAmount_Balance; }
            set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        bool fIsExcluded;
        public bool IsExcluded
        {
            get { return fIsExcluded; }
            set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public GetDeductionByRecord_ID(Session session) : base(session) { }
        public GetDeductionByRecord_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetSecurityTagByLogin_IDAndBySecurityLevel : PersistentBase
    {
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        int fSecurityTag_ID;
        public int SecurityTag_ID
        {
            get { return fSecurityTag_ID; }
            set { SetPropertyValue<int>("SecurityTag_ID", ref fSecurityTag_ID, value); }
        }
        string fSecurityTagName;
        public string SecurityTagName
        {
            get { return fSecurityTagName; }
            set { SetPropertyValue<string>("SecurityTagName", ref fSecurityTagName, value); }
        }
        public GetSecurityTagByLogin_IDAndBySecurityLevel(Session session) : base(session) { }
        public GetSecurityTagByLogin_IDAndBySecurityLevel() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionByEmployee_ID : PersistentBase
    {
        decimal fAmount_Balance;
        public decimal Amount_Balance
        {
            get { return fAmount_Balance; }
            set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        bool fIsExcluded;
        public bool IsExcluded
        {
            get { return fIsExcluded; }
            set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public GetDeductionByEmployee_ID(Session session) : base(session) { }
        public GetDeductionByEmployee_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionByDeduction_ID : PersistentBase
    {
        decimal fAmount_Balance;
        public decimal Amount_Balance
        {
            get { return fAmount_Balance; }
            set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        bool fIsExcluded;
        public bool IsExcluded
        {
            get { return fIsExcluded; }
            set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public GetDeductionByDeduction_ID(Session session) : base(session) { }
        public GetDeductionByDeduction_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByPayTypeAndSectionCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByPayTypeAndSectionCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByPayTypeAndSectionCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetAllEmployeeNames : PersistentBase
    {
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        decimal fSalary;
        public decimal Salary
        {
            get { return fSalary; }
            set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        bool fHasPayroll;
        public bool HasPayroll
        {
            get { return fHasPayroll; }
            set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
        }
        string fBankAcctNumber;
        public string BankAcctNumber
        {
            get { return fBankAcctNumber; }
            set { SetPropertyValue<string>("BankAcctNumber", ref fBankAcctNumber, value); }
        }
        byte[] fPhoto;
        public byte[] Photo
        {
            get { return fPhoto; }
            set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
        }
        short fSalaryGrade_ID;
        public short SalaryGrade_ID
        {
            get { return fSalaryGrade_ID; }
            set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
        }
        short fStepIncrement;
        public short StepIncrement
        {
            get { return fStepIncrement; }
            set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
        }
        string fJobPositionDescription;
        public string JobPositionDescription
        {
            get { return fJobPositionDescription; }
            set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
        }
        public GetAllEmployeeNames(Session session) : base(session) { }
        public GetAllEmployeeNames() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npSecurityLog : PersistentBase
    {
        int fLog_ID;
        public int Log_ID
        {
            get { return fLog_ID; }
            set { SetPropertyValue<int>("Log_ID", ref fLog_ID, value); }
        }
        DateTime fLogin;
        public DateTime Login
        {
            get { return fLogin; }
            set { SetPropertyValue<DateTime>("Login", ref fLogin, value); }
        }
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        DateTime fLogout;
        public DateTime Logout
        {
            get { return fLogout; }
            set { SetPropertyValue<DateTime>("Logout", ref fLogout, value); }
        }
        public npSecurityLog(Session session) : base(session) { }
        public npSecurityLog() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollSessionViewByPeriodAndProcessFlag : PersistentBase
    {
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fOfficeName;
        public string OfficeName
        {
            get { return fOfficeName; }
            set { SetPropertyValue<string>("OfficeName", ref fOfficeName, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        bool fProcess_Flag;
        public bool Process_Flag
        {
            get { return fProcess_Flag; }
            set { SetPropertyValue<bool>("Process_Flag", ref fProcess_Flag, value); }
        }
        bool fIsPayrollSpecial;
        public bool IsPayrollSpecial
        {
            get { return fIsPayrollSpecial; }
            set { SetPropertyValue<bool>("IsPayrollSpecial", ref fIsPayrollSpecial, value); }
        }
        public GetPayrollSessionViewByPeriodAndProcessFlag(Session session) : base(session) { }
        public GetPayrollSessionViewByPeriodAndProcessFlag() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionJournalByPayroll_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fDJournal_ID;
        public int DJournal_ID
        {
            get { return fDJournal_ID; }
            set { SetPropertyValue<int>("DJournal_ID", ref fDJournal_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        public GetDeductionJournalByPayroll_ID(Session session) : base(session) { }
        public GetDeductionJournalByPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionSetupByDeductionCategory : PersistentBase
    {
        byte fActiveFlag;
        public byte ActiveFlag
        {
            get { return fActiveFlag; }
            set { SetPropertyValue<byte>("ActiveFlag", ref fActiveFlag, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        string fDeductionCategory;
        public string DeductionCategory
        {
            get { return fDeductionCategory; }
            set { SetPropertyValue<string>("DeductionCategory", ref fDeductionCategory, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        int fOverDraftPriorityNumber;
        public int OverDraftPriorityNumber
        {
            get { return fOverDraftPriorityNumber; }
            set { SetPropertyValue<int>("OverDraftPriorityNumber", ref fOverDraftPriorityNumber, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        bool fResetFlag;
        public bool ResetFlag
        {
            get { return fResetFlag; }
            set { SetPropertyValue<bool>("ResetFlag", ref fResetFlag, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        public GetDeductionSetupByDeductionCategory(Session session) : base(session) { }
        public GetDeductionSetupByDeductionCategory() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollJournalViewByEmployeeId : PersistentBase
    {
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        decimal fGrossSalary;
        public decimal GrossSalary
        {
            get { return fGrossSalary; }
            set { SetPropertyValue<decimal>("GrossSalary", ref fGrossSalary, value); }
        }
        decimal fPERA;
        public decimal PERA
        {
            get { return fPERA; }
            set { SetPropertyValue<decimal>("PERA", ref fPERA, value); }
        }
        decimal fOtherIncome;
        public decimal OtherIncome
        {
            get { return fOtherIncome; }
            set { SetPropertyValue<decimal>("OtherIncome", ref fOtherIncome, value); }
        }
        decimal fGrossIncome;
        public decimal GrossIncome
        {
            get { return fGrossIncome; }
            set { SetPropertyValue<decimal>("GrossIncome", ref fGrossIncome, value); }
        }
        decimal fManhourDeduction;
        public decimal ManhourDeduction
        {
            get { return fManhourDeduction; }
            set { SetPropertyValue<decimal>("ManhourDeduction", ref fManhourDeduction, value); }
        }
        decimal fPersonalDeduction;
        public decimal PersonalDeduction
        {
            get { return fPersonalDeduction; }
            set { SetPropertyValue<decimal>("PersonalDeduction", ref fPersonalDeduction, value); }
        }
        decimal fGrossDeduction;
        public decimal GrossDeduction
        {
            get { return fGrossDeduction; }
            set { SetPropertyValue<decimal>("GrossDeduction", ref fGrossDeduction, value); }
        }
        decimal fNetPay;
        public decimal NetPay
        {
            get { return fNetPay; }
            set { SetPropertyValue<decimal>("NetPay", ref fNetPay, value); }
        }
        decimal fNetPay1stHalf;
        public decimal NetPay1stHalf
        {
            get { return fNetPay1stHalf; }
            set { SetPropertyValue<decimal>("NetPay1stHalf", ref fNetPay1stHalf, value); }
        }
        decimal fNetPay2ndHalf;
        public decimal NetPay2ndHalf
        {
            get { return fNetPay2ndHalf; }
            set { SetPropertyValue<decimal>("NetPay2ndHalf", ref fNetPay2ndHalf, value); }
        }
        public GetPayrollJournalViewByEmployeeId(Session session) : base(session) { }
        public GetPayrollJournalViewByEmployeeId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByPayTypeAndEmploymentStatus : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByPayTypeAndEmploymentStatus(Session session) : base(session) { }
        public GetEmployeeBenefitsByPayTypeAndEmploymentStatus() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId : PersistentBase
    {
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        public GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId(Session session) : base(session) { }
        public GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionLedgerHeaderViewByEmployeeId : PersistentBase
    {
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }
        decimal fAmortizationAmount;
        public decimal AmortizationAmount
        {
            get { return fAmortizationAmount; }
            set { SetPropertyValue<decimal>("AmortizationAmount", ref fAmortizationAmount, value); }
        }
        decimal fTotalPaid;
        public decimal TotalPaid
        {
            get { return fTotalPaid; }
            set { SetPropertyValue<decimal>("TotalPaid", ref fTotalPaid, value); }
        }
        decimal fBalance;
        public decimal Balance
        {
            get { return fBalance; }
            set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
        }
        DateTime fStartPaymentDate;
        public DateTime StartPaymentDate
        {
            get { return fStartPaymentDate; }
            set { SetPropertyValue<DateTime>("StartPaymentDate", ref fStartPaymentDate, value); }
        }
        DateTime fDueDate;
        public DateTime DueDate
        {
            get { return fDueDate; }
            set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
        }
        int fNumberOfPayment;
        public int NumberOfPayment
        {
            get { return fNumberOfPayment; }
            set { SetPropertyValue<int>("NumberOfPayment", ref fNumberOfPayment, value); }
        }
        public GetDeductionLedgerHeaderViewByEmployeeId(Session session) : base(session) { }
        public GetDeductionLedgerHeaderViewByEmployeeId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npPayType : PersistentBase
    {
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        public npPayType(Session session) : base(session) { }
        public npPayType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        bool fIsSuspended;
        public bool IsSuspended
        {
            get { return fIsSuspended; }
            set { SetPropertyValue<bool>("IsSuspended", ref fIsSuspended, value); }
        }
        public GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID(Session session) : base(session) { }
        public GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeNamesDetailedViewByOfficeCode : PersistentBase
    {
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fJobPositionDescription;
        public string JobPositionDescription
        {
            get { return fJobPositionDescription; }
            set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        bool fHasPayroll;
        public bool HasPayroll
        {
            get { return fHasPayroll; }
            set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        short fSalaryGrade_ID;
        public short SalaryGrade_ID
        {
            get { return fSalaryGrade_ID; }
            set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
        }
        short fStepIncrement;
        public short StepIncrement
        {
            get { return fStepIncrement; }
            set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        string fBankAcctNumber;
        public string BankAcctNumber
        {
            get { return fBankAcctNumber; }
            set { SetPropertyValue<string>("BankAcctNumber", ref fBankAcctNumber, value); }
        }
        string fLastName;
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fSuffix;
        public string Suffix
        {
            get { return fSuffix; }
            set { SetPropertyValue<string>("Suffix", ref fSuffix, value); }
        }
        string fTaxExemptionCode;
        public string TaxExemptionCode
        {
            get { return fTaxExemptionCode; }
            set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        }
        string fGroupNumber;
        public string GroupNumber
        {
            get { return fGroupNumber; }
            set { SetPropertyValue<string>("GroupNumber", ref fGroupNumber, value); }
        }
        decimal fSalary;
        public decimal Salary
        {
            get { return fSalary; }
            set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
        }
        string fBankCode;
        public string BankCode
        {
            get { return fBankCode; }
            set { SetPropertyValue<string>("BankCode", ref fBankCode, value); }
        }
        public GetEmployeeNamesDetailedViewByOfficeCode(Session session) : base(session) { }
        public GetEmployeeNamesDetailedViewByOfficeCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByEmploymentStatus : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByEmploymentStatus(Session session) : base(session) { }
        public GetEmployeeBenefitsByEmploymentStatus() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npSalaryGrade : PersistentBase
    {
        int fSalaryGrade_ID;
        public int SalaryGrade_ID
        {
            get { return fSalaryGrade_ID; }
            set { SetPropertyValue<int>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
        }
        decimal fStep1;
        public decimal Step1
        {
            get { return fStep1; }
            set { SetPropertyValue<decimal>("Step1", ref fStep1, value); }
        }
        decimal fStep2;
        public decimal Step2
        {
            get { return fStep2; }
            set { SetPropertyValue<decimal>("Step2", ref fStep2, value); }
        }
        decimal fStep3;
        public decimal Step3
        {
            get { return fStep3; }
            set { SetPropertyValue<decimal>("Step3", ref fStep3, value); }
        }
        decimal fStep4;
        public decimal Step4
        {
            get { return fStep4; }
            set { SetPropertyValue<decimal>("Step4", ref fStep4, value); }
        }
        decimal fStep5;
        public decimal Step5
        {
            get { return fStep5; }
            set { SetPropertyValue<decimal>("Step5", ref fStep5, value); }
        }
        decimal fStep6;
        public decimal Step6
        {
            get { return fStep6; }
            set { SetPropertyValue<decimal>("Step6", ref fStep6, value); }
        }
        decimal fStep7;
        public decimal Step7
        {
            get { return fStep7; }
            set { SetPropertyValue<decimal>("Step7", ref fStep7, value); }
        }
        decimal fStep8;
        public decimal Step8
        {
            get { return fStep8; }
            set { SetPropertyValue<decimal>("Step8", ref fStep8, value); }
        }
        public npSalaryGrade(Session session) : base(session) { }
        public npSalaryGrade() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDivisionByDivisionCode : PersistentBase
    {
        string fApprovedBy;
        public string ApprovedBy
        {
            get { return fApprovedBy; }
            set { SetPropertyValue<string>("ApprovedBy", ref fApprovedBy, value); }
        }
        string fApprovedByPosition;
        public string ApprovedByPosition
        {
            get { return fApprovedByPosition; }
            set { SetPropertyValue<string>("ApprovedByPosition", ref fApprovedByPosition, value); }
        }
        string fCompanyCode;
        public string CompanyCode
        {
            get { return fCompanyCode; }
            set { SetPropertyValue<string>("CompanyCode", ref fCompanyCode, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        string fDivisionName;
        public string DivisionName
        {
            get { return fDivisionName; }
            set { SetPropertyValue<string>("DivisionName", ref fDivisionName, value); }
        }
        string fNotedBy;
        public string NotedBy
        {
            get { return fNotedBy; }
            set { SetPropertyValue<string>("NotedBy", ref fNotedBy, value); }
        }
        string fNotedByPosition;
        public string NotedByPosition
        {
            get { return fNotedByPosition; }
            set { SetPropertyValue<string>("NotedByPosition", ref fNotedByPosition, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPreparedBy;
        public string PreparedBy
        {
            get { return fPreparedBy; }
            set { SetPropertyValue<string>("PreparedBy", ref fPreparedBy, value); }
        }
        string fPreparedByPosition;
        public string PreparedByPosition
        {
            get { return fPreparedByPosition; }
            set { SetPropertyValue<string>("PreparedByPosition", ref fPreparedByPosition, value); }
        }
        public GetDivisionByDivisionCode(Session session) : base(session) { }
        public GetDivisionByDivisionCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionTotalByEmployeeId : PersistentBase
    {
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        decimal fBalance;
        public decimal Balance
        {
            get { return fBalance; }
            set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
        }
        public GetDeductionTotalByEmployeeId(Session session) : base(session) { }
        public GetDeductionTotalByEmployeeId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetBatchByBatchCode : PersistentBase
    {
        string fBatchCode;
        public string BatchCode
        {
            get { return fBatchCode; }
            set { SetPropertyValue<string>("BatchCode", ref fBatchCode, value); }
        }
        string fBatchName;
        public string BatchName
        {
            get { return fBatchName; }
            set { SetPropertyValue<string>("BatchName", ref fBatchName, value); }
        }
        public GetBatchByBatchCode(Session session) : base(session) { }
        public GetBatchByBatchCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDepartmentByDepartmentCode : PersistentBase
    {
        byte fBillingFormat;
        public byte BillingFormat
        {
            get { return fBillingFormat; }
            set { SetPropertyValue<byte>("BillingFormat", ref fBillingFormat, value); }
        }
        string fCompanyCode;
        public string CompanyCode
        {
            get { return fCompanyCode; }
            set { SetPropertyValue<string>("CompanyCode", ref fCompanyCode, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        byte fDepartmentID;
        public byte DepartmentID
        {
            get { return fDepartmentID; }
            set { SetPropertyValue<byte>("DepartmentID", ref fDepartmentID, value); }
        }
        string fDepartmentName;
        public string DepartmentName
        {
            get { return fDepartmentName; }
            set { SetPropertyValue<string>("DepartmentName", ref fDepartmentName, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        string fEarningScheme;
        public string EarningScheme
        {
            get { return fEarningScheme; }
            set { SetPropertyValue<string>("EarningScheme", ref fEarningScheme, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        byte fPJournalFormat;
        public byte PJournalFormat
        {
            get { return fPJournalFormat; }
            set { SetPropertyValue<byte>("PJournalFormat", ref fPJournalFormat, value); }
        }
        public GetDepartmentByDepartmentCode(Session session) : base(session) { }
        public GetDepartmentByDepartmentCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npManhour : PersistentBase
    {
        decimal fDays;
        public decimal Days
        {
            get { return fDays; }
            set { SetPropertyValue<decimal>("Days", ref fDays, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fHours;
        public decimal Hours
        {
            get { return fHours; }
            set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fManhour_ID;
        public int Manhour_ID
        {
            get { return fManhour_ID; }
            set { SetPropertyValue<int>("Manhour_ID", ref fManhour_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        public npManhour(Session session) : base(session) { }
        public npManhour() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionJournalViewByPayroll_IDAndEmployee_ID : PersistentBase
    {
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        public GetDeductionJournalViewByPayroll_IDAndEmployee_ID(Session session) : base(session) { }
        public GetDeductionJournalViewByPayroll_IDAndEmployee_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npDepartment : PersistentBase
    {
        byte fBillingFormat;
        public byte BillingFormat
        {
            get { return fBillingFormat; }
            set { SetPropertyValue<byte>("BillingFormat", ref fBillingFormat, value); }
        }
        string fCompanyCode;
        public string CompanyCode
        {
            get { return fCompanyCode; }
            set { SetPropertyValue<string>("CompanyCode", ref fCompanyCode, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        byte fDepartmentID;
        public byte DepartmentID
        {
            get { return fDepartmentID; }
            set { SetPropertyValue<byte>("DepartmentID", ref fDepartmentID, value); }
        }
        string fDepartmentName;
        public string DepartmentName
        {
            get { return fDepartmentName; }
            set { SetPropertyValue<string>("DepartmentName", ref fDepartmentName, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        string fEarningScheme;
        public string EarningScheme
        {
            get { return fEarningScheme; }
            set { SetPropertyValue<string>("EarningScheme", ref fEarningScheme, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        byte fPJournalFormat;
        public byte PJournalFormat
        {
            get { return fPJournalFormat; }
            set { SetPropertyValue<byte>("PJournalFormat", ref fPJournalFormat, value); }
        }
        public npDepartment(Session session) : base(session) { }
        public npDepartment() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetIncomeByEmployee_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        bool fIsSuspended;
        public bool IsSuspended
        {
            get { return fIsSuspended; }
            set { SetPropertyValue<bool>("IsSuspended", ref fIsSuspended, value); }
        }
        public GetIncomeByEmployee_ID(Session session) : base(session) { }
        public GetIncomeByEmployee_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByEmployee_ID : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByEmployee_ID(Session session) : base(session) { }
        public GetEmployeeBenefitsByEmployee_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayJournalSumbyPayrollId : PersistentBase
    {
        int fNumOfRows;
        public int NumOfRows
        {
            get { return fNumOfRows; }
            set { SetPropertyValue<int>("NumOfRows", ref fNumOfRows, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        int fNumOfEmployees;
        public int NumOfEmployees
        {
            get { return fNumOfEmployees; }
            set { SetPropertyValue<int>("NumOfEmployees", ref fNumOfEmployees, value); }
        }
        decimal fColumn3;
        public decimal Column3
        {
            get { return fColumn3; }
            set { SetPropertyValue<decimal>("Column3", ref fColumn3, value); }
        }
        decimal fColumn4;
        public decimal Column4
        {
            get { return fColumn4; }
            set { SetPropertyValue<decimal>("Column4", ref fColumn4, value); }
        }
        decimal fColumn5;
        public decimal Column5
        {
            get { return fColumn5; }
            set { SetPropertyValue<decimal>("Column5", ref fColumn5, value); }
        }
        decimal fColumn6;
        public decimal Column6
        {
            get { return fColumn6; }
            set { SetPropertyValue<decimal>("Column6", ref fColumn6, value); }
        }
        decimal fColumn7;
        public decimal Column7
        {
            get { return fColumn7; }
            set { SetPropertyValue<decimal>("Column7", ref fColumn7, value); }
        }
        decimal fColumn8;
        public decimal Column8
        {
            get { return fColumn8; }
            set { SetPropertyValue<decimal>("Column8", ref fColumn8, value); }
        }
        decimal fColumn9;
        public decimal Column9
        {
            get { return fColumn9; }
            set { SetPropertyValue<decimal>("Column9", ref fColumn9, value); }
        }
        decimal fColumn10;
        public decimal Column10
        {
            get { return fColumn10; }
            set { SetPropertyValue<decimal>("Column10", ref fColumn10, value); }
        }
        decimal fColumn11;
        public decimal Column11
        {
            get { return fColumn11; }
            set { SetPropertyValue<decimal>("Column11", ref fColumn11, value); }
        }
        decimal fColumn12;
        public decimal Column12
        {
            get { return fColumn12; }
            set { SetPropertyValue<decimal>("Column12", ref fColumn12, value); }
        }
        decimal fColumn13;
        public decimal Column13
        {
            get { return fColumn13; }
            set { SetPropertyValue<decimal>("Column13", ref fColumn13, value); }
        }
        decimal fColumn14;
        public decimal Column14
        {
            get { return fColumn14; }
            set { SetPropertyValue<decimal>("Column14", ref fColumn14, value); }
        }
        decimal fColumn15;
        public decimal Column15
        {
            get { return fColumn15; }
            set { SetPropertyValue<decimal>("Column15", ref fColumn15, value); }
        }
        decimal fColumn16;
        public decimal Column16
        {
            get { return fColumn16; }
            set { SetPropertyValue<decimal>("Column16", ref fColumn16, value); }
        }
        decimal fColumn17;
        public decimal Column17
        {
            get { return fColumn17; }
            set { SetPropertyValue<decimal>("Column17", ref fColumn17, value); }
        }
        decimal fColumn18;
        public decimal Column18
        {
            get { return fColumn18; }
            set { SetPropertyValue<decimal>("Column18", ref fColumn18, value); }
        }
        decimal fColumn19;
        public decimal Column19
        {
            get { return fColumn19; }
            set { SetPropertyValue<decimal>("Column19", ref fColumn19, value); }
        }
        decimal fColumn20;
        public decimal Column20
        {
            get { return fColumn20; }
            set { SetPropertyValue<decimal>("Column20", ref fColumn20, value); }
        }
        public GetPayJournalSumbyPayrollId(Session session) : base(session) { }
        public GetPayJournalSumbyPayrollId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID : PersistentBase
    {
        decimal fDays;
        public decimal Days
        {
            get { return fDays; }
            set { SetPropertyValue<decimal>("Days", ref fDays, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fHours;
        public decimal Hours
        {
            get { return fHours; }
            set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fManhour_ID;
        public int Manhour_ID
        {
            get { return fManhour_ID; }
            set { SetPropertyValue<int>("Manhour_ID", ref fManhour_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        public GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID(Session session) : base(session) { }
        public GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetManhourByEmployee_IDAndPayroll_ID : PersistentBase
    {
        decimal fDays;
        public decimal Days
        {
            get { return fDays; }
            set { SetPropertyValue<decimal>("Days", ref fDays, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fHours;
        public decimal Hours
        {
            get { return fHours; }
            set { SetPropertyValue<decimal>("Hours", ref fHours, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        int fManhour_ID;
        public int Manhour_ID
        {
            get { return fManhour_ID; }
            set { SetPropertyValue<int>("Manhour_ID", ref fManhour_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        public GetManhourByEmployee_IDAndPayroll_ID(Session session) : base(session) { }
        public GetManhourByEmployee_IDAndPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npTaxCode : PersistentBase
    {
        decimal fAmountOfExemption;
        public decimal AmountOfExemption
        {
            get { return fAmountOfExemption; }
            set { SetPropertyValue<decimal>("AmountOfExemption", ref fAmountOfExemption, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fTaxExemptionCode;
        public string TaxExemptionCode
        {
            get { return fTaxExemptionCode; }
            set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        }
        public npTaxCode(Session session) : base(session) { }
        public npTaxCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionByOfficeCodeAndDeductionId : PersistentBase
    {
        int fRecord_Id;
        public int Record_Id
        {
            get { return fRecord_Id; }
            set { SetPropertyValue<int>("Record_Id", ref fRecord_Id, value); }
        }
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        string fDeduction_Id;
        public string Deduction_Id
        {
            get { return fDeduction_Id; }
            set { SetPropertyValue<string>("Deduction_Id", ref fDeduction_Id, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        decimal fAmount_Balance;
        public decimal Amount_Balance
        {
            get { return fAmount_Balance; }
            set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
        }
        bool fIsExcluded;
        public bool IsExcluded
        {
            get { return fIsExcluded; }
            set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
        }
        public GetDeductionByOfficeCodeAndDeductionId(Session session) : base(session) { }
        public GetDeductionByOfficeCodeAndDeductionId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetTotalDeductionByEmployee_ID : PersistentBase
    {
        decimal fColumn0;
        public decimal Column0
        {
            get { return fColumn0; }
            set { SetPropertyValue<decimal>("Column0", ref fColumn0, value); }
        }
        public GetTotalDeductionByEmployee_ID(Session session) : base(session) { }
        public GetTotalDeductionByEmployee_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetIncomeJournalViewByEmployeeIdAndPayrollId : PersistentBase
    {
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        public GetIncomeJournalViewByEmployeeIdAndPayrollId(Session session) : base(session) { }
        public GetIncomeJournalViewByEmployeeIdAndPayrollId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npGSIS : PersistentBase
    {
        double fBaseEmployeeShareRate;
        public double BaseEmployeeShareRate
        {
            get { return fBaseEmployeeShareRate; }
            set { SetPropertyValue<double>("BaseEmployeeShareRate", ref fBaseEmployeeShareRate, value); }
        }
        decimal fBaseSalary;
        public decimal BaseSalary
        {
            get { return fBaseSalary; }
            set { SetPropertyValue<decimal>("BaseSalary", ref fBaseSalary, value); }
        }
        decimal fEmployeesCompensationShare;
        public decimal EmployeesCompensationShare
        {
            get { return fEmployeesCompensationShare; }
            set { SetPropertyValue<decimal>("EmployeesCompensationShare", ref fEmployeesCompensationShare, value); }
        }
        double fExcessEmployeeShareRate;
        public double ExcessEmployeeShareRate
        {
            get { return fExcessEmployeeShareRate; }
            set { SetPropertyValue<double>("ExcessEmployeeShareRate", ref fExcessEmployeeShareRate, value); }
        }
        double fGovernmentShareRate;
        public double GovernmentShareRate
        {
            get { return fGovernmentShareRate; }
            set { SetPropertyValue<double>("GovernmentShareRate", ref fGovernmentShareRate, value); }
        }
        decimal fMaximumSalary;
        public decimal MaximumSalary
        {
            get { return fMaximumSalary; }
            set { SetPropertyValue<decimal>("MaximumSalary", ref fMaximumSalary, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public npGSIS(Session session) : base(session) { }
        public npGSIS() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetManhourDeductionByEmployee_IDAndPayroll_ID : PersistentBase
    {
        int fManhourDeduction_Id;
        public int ManhourDeduction_Id
        {
            get { return fManhourDeduction_Id; }
            set { SetPropertyValue<int>("ManhourDeduction_Id", ref fManhourDeduction_Id, value); }
        }
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        decimal fAbsences_days;
        public decimal Absences_days
        {
            get { return fAbsences_days; }
            set { SetPropertyValue<decimal>("Absences_days", ref fAbsences_days, value); }
        }
        decimal fAbsences_hours;
        public decimal Absences_hours
        {
            get { return fAbsences_hours; }
            set { SetPropertyValue<decimal>("Absences_hours", ref fAbsences_hours, value); }
        }
        decimal fUndertime_days;
        public decimal Undertime_days
        {
            get { return fUndertime_days; }
            set { SetPropertyValue<decimal>("Undertime_days", ref fUndertime_days, value); }
        }
        decimal fUndertime_hours;
        public decimal Undertime_hours
        {
            get { return fUndertime_hours; }
            set { SetPropertyValue<decimal>("Undertime_hours", ref fUndertime_hours, value); }
        }
        public GetManhourDeductionByEmployee_IDAndPayroll_ID(Session session) : base(session) { }
        public GetManhourDeductionByEmployee_IDAndPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npDeduction : PersistentBase
    {
        decimal fAmount_Balance;
        public decimal Amount_Balance
        {
            get { return fAmount_Balance; }
            set { SetPropertyValue<decimal>("Amount_Balance", ref fAmount_Balance, value); }
        }
        decimal fAmount_Billed;
        public decimal Amount_Billed
        {
            get { return fAmount_Billed; }
            set { SetPropertyValue<decimal>("Amount_Billed", ref fAmount_Billed, value); }
        }
        decimal fAmount_Deducted;
        public decimal Amount_Deducted
        {
            get { return fAmount_Deducted; }
            set { SetPropertyValue<decimal>("Amount_Deducted", ref fAmount_Deducted, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        bool fIsExcluded;
        public bool IsExcluded
        {
            get { return fIsExcluded; }
            set { SetPropertyValue<bool>("IsExcluded", ref fIsExcluded, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public npDeduction(Session session) : base(session) { }
        public npDeduction() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollPeriodByPeriod : PersistentBase
    {
        bool fIs_Active;
        public bool Is_Active
        {
            get { return fIs_Active; }
            set { SetPropertyValue<bool>("Is_Active", ref fIs_Active, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        bool fProcessed_Flag;
        public bool Processed_Flag
        {
            get { return fProcessed_Flag; }
            set { SetPropertyValue<bool>("Processed_Flag", ref fProcessed_Flag, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        public GetPayrollPeriodByPeriod(Session session) : base(session) { }
        public GetPayrollPeriodByPeriod() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionJournalViewByEmployeeIdAndPayrollId : PersistentBase
    {
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fDeduction_Id;
        public string Deduction_Id
        {
            get { return fDeduction_Id; }
            set { SetPropertyValue<string>("Deduction_Id", ref fDeduction_Id, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        public GetDeductionJournalViewByEmployeeIdAndPayrollId(Session session) : base(session) { }
        public GetDeductionJournalViewByEmployeeIdAndPayrollId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npEmployee : PersistentBase
    {
        string fBankAcctNumber;
        public string BankAcctNumber
        {
            get { return fBankAcctNumber; }
            set { SetPropertyValue<string>("BankAcctNumber", ref fBankAcctNumber, value); }
        }
        string fBankCode;
        public string BankCode
        {
            get { return fBankCode; }
            set { SetPropertyValue<string>("BankCode", ref fBankCode, value); }
        }
        string fBatchCode;
        public string BatchCode
        {
            get { return fBatchCode; }
            set { SetPropertyValue<string>("BatchCode", ref fBatchCode, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        bool fGive13thMonth;
        public bool Give13thMonth
        {
            get { return fGive13thMonth; }
            set { SetPropertyValue<bool>("Give13thMonth", ref fGive13thMonth, value); }
        }
        string fGroupNumber;
        public string GroupNumber
        {
            get { return fGroupNumber; }
            set { SetPropertyValue<string>("GroupNumber", ref fGroupNumber, value); }
        }
        bool fHasACA;
        public bool HasACA
        {
            get { return fHasACA; }
            set { SetPropertyValue<bool>("HasACA", ref fHasACA, value); }
        }
        bool fHasBIR;
        public bool HasBIR
        {
            get { return fHasBIR; }
            set { SetPropertyValue<bool>("HasBIR", ref fHasBIR, value); }
        }
        bool fHasCoop;
        public bool HasCoop
        {
            get { return fHasCoop; }
            set { SetPropertyValue<bool>("HasCoop", ref fHasCoop, value); }
        }
        bool fHasGSIS;
        public bool HasGSIS
        {
            get { return fHasGSIS; }
            set { SetPropertyValue<bool>("HasGSIS", ref fHasGSIS, value); }
        }
        bool fHasPagIBIG1;
        public bool HasPagIBIG1
        {
            get { return fHasPagIBIG1; }
            set { SetPropertyValue<bool>("HasPagIBIG1", ref fHasPagIBIG1, value); }
        }
        bool fHasPagIBIG2;
        public bool HasPagIBIG2
        {
            get { return fHasPagIBIG2; }
            set { SetPropertyValue<bool>("HasPagIBIG2", ref fHasPagIBIG2, value); }
        }
        bool fHasPayroll;
        public bool HasPayroll
        {
            get { return fHasPayroll; }
            set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
        }
        bool fHasPERA;
        public bool HasPERA
        {
            get { return fHasPERA; }
            set { SetPropertyValue<bool>("HasPERA", ref fHasPERA, value); }
        }
        bool fHasPHIC;
        public bool HasPHIC
        {
            get { return fHasPHIC; }
            set { SetPropertyValue<bool>("HasPHIC", ref fHasPHIC, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        decimal fNetPayLimit;
        public decimal NetPayLimit
        {
            get { return fNetPayLimit; }
            set { SetPropertyValue<decimal>("NetPayLimit", ref fNetPayLimit, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        decimal fSalary;
        public decimal Salary
        {
            get { return fSalary; }
            set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
        }
        string fTaxExemptionCode;
        public string TaxExemptionCode
        {
            get { return fTaxExemptionCode; }
            set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        }
        bool fUnion_Member;
        public bool Union_Member
        {
            get { return fUnion_Member; }
            set { SetPropertyValue<bool>("Union_Member", ref fUnion_Member, value); }
        }
        public npEmployee(Session session) : base(session) { }
        public npEmployee() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollSessionViewByProcessedFlag : PersistentBase
    {
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fOfficeName;
        public string OfficeName
        {
            get { return fOfficeName; }
            set { SetPropertyValue<string>("OfficeName", ref fOfficeName, value); }
        }
        DateTime fPeriod;
        public DateTime Period
        {
            get { return fPeriod; }
            set { SetPropertyValue<DateTime>("Period", ref fPeriod, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        bool fProcess_Flag;
        public bool Process_Flag
        {
            get { return fProcess_Flag; }
            set { SetPropertyValue<bool>("Process_Flag", ref fProcess_Flag, value); }
        }
        public GetPayrollSessionViewByProcessedFlag(Session session) : base(session) { }
        public GetPayrollSessionViewByProcessedFlag() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npDeductionSetup : PersistentBase
    {
        bool fIsTaxExempted;
        public bool IsTaxExempted
        {
            get { return fIsTaxExempted; }
            set { SetPropertyValue<bool>("IsTaxExempted", ref fIsTaxExempted, value); }
        }
        byte fActiveFlag;
        public byte ActiveFlag
        {
            get { return fActiveFlag; }
            set { SetPropertyValue<byte>("ActiveFlag", ref fActiveFlag, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        string fDeductionCategory;
        public string DeductionCategory
        {
            get { return fDeductionCategory; }
            set { SetPropertyValue<string>("DeductionCategory", ref fDeductionCategory, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        int fOverDraftPriorityNumber;
        public int OverDraftPriorityNumber
        {
            get { return fOverDraftPriorityNumber; }
            set { SetPropertyValue<int>("OverDraftPriorityNumber", ref fOverDraftPriorityNumber, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        bool fResetFlag;
        public bool ResetFlag
        {
            get { return fResetFlag; }
            set { SetPropertyValue<bool>("ResetFlag", ref fResetFlag, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        bool fIs1stHalfDeduction;
        public bool Is1stHalfDeduction
        {
            get { return fIs1stHalfDeduction; }
            set { SetPropertyValue<bool>("Is1stHalfDeduction", ref fIs1stHalfDeduction, value); }
        }
        bool fIs2ndHalfDeduction;
        public bool Is2ndHalfDeduction
        {
            get { return fIs2ndHalfDeduction; }
            set { SetPropertyValue<bool>("Is2ndHalfDeduction", ref fIs2ndHalfDeduction, value); }
        }
        public npDeductionSetup(Session session) : base(session) { }
        public npDeductionSetup() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetSecurityLogByLogin_ID : PersistentBase
    {
        int fLog_ID;
        public int Log_ID
        {
            get { return fLog_ID; }
            set { SetPropertyValue<int>("Log_ID", ref fLog_ID, value); }
        }
        DateTime fLogin;
        public DateTime Login
        {
            get { return fLogin; }
            set { SetPropertyValue<DateTime>("Login", ref fLogin, value); }
        }
        string fLogin_ID;
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        DateTime fLogout;
        public DateTime Logout
        {
            get { return fLogout; }
            set { SetPropertyValue<DateTime>("Logout", ref fLogout, value); }
        }
        public GetSecurityLogByLogin_ID(Session session) : base(session) { }
        public GetSecurityLogByLogin_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByEmploymentStatusAndDivisionCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByEmploymentStatusAndDivisionCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByEmploymentStatusAndDivisionCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByPayTypeAndOfficeCode : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByPayTypeAndOfficeCode(Session session) : base(session) { }
        public GetEmployeeBenefitsByPayTypeAndOfficeCode() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npDivision : PersistentBase
    {
        string fApprovedBy;
        public string ApprovedBy
        {
            get { return fApprovedBy; }
            set { SetPropertyValue<string>("ApprovedBy", ref fApprovedBy, value); }
        }
        string fApprovedByPosition;
        public string ApprovedByPosition
        {
            get { return fApprovedByPosition; }
            set { SetPropertyValue<string>("ApprovedByPosition", ref fApprovedByPosition, value); }
        }
        string fCompanyCode;
        public string CompanyCode
        {
            get { return fCompanyCode; }
            set { SetPropertyValue<string>("CompanyCode", ref fCompanyCode, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        string fDivisionName;
        public string DivisionName
        {
            get { return fDivisionName; }
            set { SetPropertyValue<string>("DivisionName", ref fDivisionName, value); }
        }
        string fNotedBy;
        public string NotedBy
        {
            get { return fNotedBy; }
            set { SetPropertyValue<string>("NotedBy", ref fNotedBy, value); }
        }
        string fNotedByPosition;
        public string NotedByPosition
        {
            get { return fNotedByPosition; }
            set { SetPropertyValue<string>("NotedByPosition", ref fNotedByPosition, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPreparedBy;
        public string PreparedBy
        {
            get { return fPreparedBy; }
            set { SetPropertyValue<string>("PreparedBy", ref fPreparedBy, value); }
        }
        string fPreparedByPosition;
        public string PreparedByPosition
        {
            get { return fPreparedByPosition; }
            set { SetPropertyValue<string>("PreparedByPosition", ref fPreparedByPosition, value); }
        }
        public npDivision(Session session) : base(session) { }
        public npDivision() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetDeductionSetupByDeduction_ID : PersistentBase
    {
        byte fActiveFlag;
        public byte ActiveFlag
        {
            get { return fActiveFlag; }
            set { SetPropertyValue<byte>("ActiveFlag", ref fActiveFlag, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        string fDeductionCategory;
        public string DeductionCategory
        {
            get { return fDeductionCategory; }
            set { SetPropertyValue<string>("DeductionCategory", ref fDeductionCategory, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        int fOverDraftPriorityNumber;
        public int OverDraftPriorityNumber
        {
            get { return fOverDraftPriorityNumber; }
            set { SetPropertyValue<int>("OverDraftPriorityNumber", ref fOverDraftPriorityNumber, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        bool fResetFlag;
        public bool ResetFlag
        {
            get { return fResetFlag; }
            set { SetPropertyValue<bool>("ResetFlag", ref fResetFlag, value); }
        }
        string fShortname;
        public string Shortname
        {
            get { return fShortname; }
            set { SetPropertyValue<string>("Shortname", ref fShortname, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        public GetDeductionSetupByDeduction_ID(Session session) : base(session) { }
        public GetDeductionSetupByDeduction_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollJournalByEmployee_IDAndPayroll_ID : PersistentBase
    {
        decimal fECC;
        public decimal ECC
        {
            get { return fECC; }
            set { SetPropertyValue<decimal>("ECC", ref fECC, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        decimal fGrossDeduction;
        public decimal GrossDeduction
        {
            get { return fGrossDeduction; }
            set { SetPropertyValue<decimal>("GrossDeduction", ref fGrossDeduction, value); }
        }
        decimal fGrossIncome;
        public decimal GrossIncome
        {
            get { return fGrossIncome; }
            set { SetPropertyValue<decimal>("GrossIncome", ref fGrossIncome, value); }
        }
        decimal fGrossSalary;
        public decimal GrossSalary
        {
            get { return fGrossSalary; }
            set { SetPropertyValue<decimal>("GrossSalary", ref fGrossSalary, value); }
        }
        decimal fGSISSS_EmployeeShare;
        public decimal GSISSS_EmployeeShare
        {
            get { return fGSISSS_EmployeeShare; }
            set { SetPropertyValue<decimal>("GSISSS_EmployeeShare", ref fGSISSS_EmployeeShare, value); }
        }
        decimal fGSISSS_EmployerShare;
        public decimal GSISSS_EmployerShare
        {
            get { return fGSISSS_EmployerShare; }
            set { SetPropertyValue<decimal>("GSISSS_EmployerShare", ref fGSISSS_EmployerShare, value); }
        }
        decimal fHDMF_EmployeeShare;
        public decimal HDMF_EmployeeShare
        {
            get { return fHDMF_EmployeeShare; }
            set { SetPropertyValue<decimal>("HDMF_EmployeeShare", ref fHDMF_EmployeeShare, value); }
        }
        decimal fHDMF_EmployerShare;
        public decimal HDMF_EmployerShare
        {
            get { return fHDMF_EmployerShare; }
            set { SetPropertyValue<decimal>("HDMF_EmployerShare", ref fHDMF_EmployerShare, value); }
        }
        decimal fIncomeTaxWithHeld;
        public decimal IncomeTaxWithHeld
        {
            get { return fIncomeTaxWithHeld; }
            set { SetPropertyValue<decimal>("IncomeTaxWithHeld", ref fIncomeTaxWithHeld, value); }
        }
        decimal fManhourDeduction;
        public decimal ManhourDeduction
        {
            get { return fManhourDeduction; }
            set { SetPropertyValue<decimal>("ManhourDeduction", ref fManhourDeduction, value); }
        }
        decimal fNetPay;
        public decimal NetPay
        {
            get { return fNetPay; }
            set { SetPropertyValue<decimal>("NetPay", ref fNetPay, value); }
        }
        decimal fOtherIncome;
        public decimal OtherIncome
        {
            get { return fOtherIncome; }
            set { SetPropertyValue<decimal>("OtherIncome", ref fOtherIncome, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        decimal fPersonalDeduction;
        public decimal PersonalDeduction
        {
            get { return fPersonalDeduction; }
            set { SetPropertyValue<decimal>("PersonalDeduction", ref fPersonalDeduction, value); }
        }
        decimal fPHIC_EmployeeShare;
        public decimal PHIC_EmployeeShare
        {
            get { return fPHIC_EmployeeShare; }
            set { SetPropertyValue<decimal>("PHIC_EmployeeShare", ref fPHIC_EmployeeShare, value); }
        }
        decimal fPHIC_EmployerShare;
        public decimal PHIC_EmployerShare
        {
            get { return fPHIC_EmployerShare; }
            set { SetPropertyValue<decimal>("PHIC_EmployerShare", ref fPHIC_EmployerShare, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        decimal fThirteenthMonth;
        public decimal ThirteenthMonth
        {
            get { return fThirteenthMonth; }
            set { SetPropertyValue<decimal>("ThirteenthMonth", ref fThirteenthMonth, value); }
        }
        decimal fPERA;
        public decimal PERA
        {
            get { return fPERA; }
            set { SetPropertyValue<decimal>("PERA", ref fPERA, value); }
        }
        decimal fAdCom;
        public decimal AdCom
        {
            get { return fAdCom; }
            set { SetPropertyValue<decimal>("AdCom", ref fAdCom, value); }
        }
        decimal fNetPay1stHalf;
        public decimal NetPay1stHalf
        {
            get { return fNetPay1stHalf; }
            set { SetPropertyValue<decimal>("NetPay1stHalf", ref fNetPay1stHalf, value); }
        }
        decimal fNetPay2ndHalf;
        public decimal NetPay2ndHalf
        {
            get { return fNetPay2ndHalf; }
            set { SetPropertyValue<decimal>("NetPay2ndHalf", ref fNetPay2ndHalf, value); }
        }
        public GetPayrollJournalByEmployee_IDAndPayroll_ID(Session session) : base(session) { }
        public GetPayrollJournalByEmployee_IDAndPayroll_ID() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetPayrollJournalViewByPayrollId : PersistentBase
    {
        int fPayroll_Id;
        public int Payroll_Id
        {
            get { return fPayroll_Id; }
            set { SetPropertyValue<int>("Payroll_Id", ref fPayroll_Id, value); }
        }
        int fEmployee_Id;
        public int Employee_Id
        {
            get { return fEmployee_Id; }
            set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        }
        string fEmployeeName;
        public string EmployeeName
        {
            get { return fEmployeeName; }
            set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        decimal fGrossSalary;
        public decimal GrossSalary
        {
            get { return fGrossSalary; }
            set { SetPropertyValue<decimal>("GrossSalary", ref fGrossSalary, value); }
        }
        decimal fPERA;
        public decimal PERA
        {
            get { return fPERA; }
            set { SetPropertyValue<decimal>("PERA", ref fPERA, value); }
        }
        decimal fOtherIncome;
        public decimal OtherIncome
        {
            get { return fOtherIncome; }
            set { SetPropertyValue<decimal>("OtherIncome", ref fOtherIncome, value); }
        }
        decimal fGrossIncome;
        public decimal GrossIncome
        {
            get { return fGrossIncome; }
            set { SetPropertyValue<decimal>("GrossIncome", ref fGrossIncome, value); }
        }
        decimal fManhourDeduction;
        public decimal ManhourDeduction
        {
            get { return fManhourDeduction; }
            set { SetPropertyValue<decimal>("ManhourDeduction", ref fManhourDeduction, value); }
        }
        decimal fPersonalDeduction;
        public decimal PersonalDeduction
        {
            get { return fPersonalDeduction; }
            set { SetPropertyValue<decimal>("PersonalDeduction", ref fPersonalDeduction, value); }
        }
        decimal fGrossDeduction;
        public decimal GrossDeduction
        {
            get { return fGrossDeduction; }
            set { SetPropertyValue<decimal>("GrossDeduction", ref fGrossDeduction, value); }
        }
        decimal fNetPay;
        public decimal NetPay
        {
            get { return fNetPay; }
            set { SetPropertyValue<decimal>("NetPay", ref fNetPay, value); }
        }
        decimal fNetPay1stHalf;
        public decimal NetPay1stHalf
        {
            get { return fNetPay1stHalf; }
            set { SetPropertyValue<decimal>("NetPay1stHalf", ref fNetPay1stHalf, value); }
        }
        decimal fNetPay2ndHalf;
        public decimal NetPay2ndHalf
        {
            get { return fNetPay2ndHalf; }
            set { SetPropertyValue<decimal>("NetPay2ndHalf", ref fNetPay2ndHalf, value); }
        }
        public GetPayrollJournalViewByPayrollId(Session session) : base(session) { }
        public GetPayrollJournalViewByPayrollId() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npDeductionJournal : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fDeduction_ID;
        public string Deduction_ID
        {
            get { return fDeduction_ID; }
            set { SetPropertyValue<string>("Deduction_ID", ref fDeduction_ID, value); }
        }
        int fDJournal_ID;
        public int DJournal_ID
        {
            get { return fDJournal_ID; }
            set { SetPropertyValue<int>("DJournal_ID", ref fDJournal_ID, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        int fPayroll_ID;
        public int Payroll_ID
        {
            get { return fPayroll_ID; }
            set { SetPropertyValue<int>("Payroll_ID", ref fPayroll_ID, value); }
        }
        int fPJournal_ID;
        public int PJournal_ID
        {
            get { return fPJournal_ID; }
            set { SetPropertyValue<int>("PJournal_ID", ref fPJournal_ID, value); }
        }
        public npDeductionJournal(Session session) : base(session) { }
        public npDeductionJournal() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class npJobPosition : PersistentBase
    {
        decimal fDailyRate;
        public decimal DailyRate
        {
            get { return fDailyRate; }
            set { SetPropertyValue<decimal>("DailyRate", ref fDailyRate, value); }
        }
        decimal fExtraHazardPayRate;
        public decimal ExtraHazardPayRate
        {
            get { return fExtraHazardPayRate; }
            set { SetPropertyValue<decimal>("ExtraHazardPayRate", ref fExtraHazardPayRate, value); }
        }
        string fGenericPosition;
        public string GenericPosition
        {
            get { return fGenericPosition; }
            set { SetPropertyValue<string>("GenericPosition", ref fGenericPosition, value); }
        }
        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        string fJobPositionDescription;
        public string JobPositionDescription
        {
            get { return fJobPositionDescription; }
            set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
        }
        decimal fMonthlyRate;
        public decimal MonthlyRate
        {
            get { return fMonthlyRate; }
            set { SetPropertyValue<decimal>("MonthlyRate", ref fMonthlyRate, value); }
        }
        public npJobPosition(Session session) : base(session) { }
        public npJobPosition() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class GetEmployeeBenefitsByPayType : PersistentBase
    {
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fBenefitType;
        public string BenefitType
        {
            get { return fBenefitType; }
            set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
        }
        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        int fEmployee_ID;
        public int Employee_ID
        {
            get { return fEmployee_ID; }
            set { SetPropertyValue<int>("Employee_ID", ref fEmployee_ID, value); }
        }
        string fEmploymentStatus;
        public string EmploymentStatus
        {
            get { return fEmploymentStatus; }
            set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        }
        string fIncome_ID;
        public string Income_ID
        {
            get { return fIncome_ID; }
            set { SetPropertyValue<string>("Income_ID", ref fIncome_ID, value); }
        }
        string fOfficeCode;
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }
        string fPayType;
        public string PayType
        {
            get { return fPayType; }
            set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        }
        int fRecord_ID;
        public int Record_ID
        {
            get { return fRecord_ID; }
            set { SetPropertyValue<int>("Record_ID", ref fRecord_ID, value); }
        }
        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        public GetEmployeeBenefitsByPayType(Session session) : base(session) { }
        public GetEmployeeBenefitsByPayType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    #endregion
 
}
