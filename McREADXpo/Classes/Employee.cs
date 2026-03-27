using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class Employee
    {

        #region "Properties"
        //// int fRecord_Id;
        // public int Record_Id
        // {
        //     get { return fRecord_Id; }
        //     set { SetPropertyValue<int>("Record_Id", ref fRecord_Id, value); }
        // }
        // int fEmployee_Id;
        // [Key(true)]
        // public int Employee_Id
        // {
        //     get { return fEmployee_Id; }
        //     set { SetPropertyValue<int>("Employee_Id", ref fEmployee_Id, value); }
        // }
        // int fPersonnelId;
        // public int PersonnelId
        // {
        //     get { return fPersonnelId; }
        //     set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
        // }
        // string fEmployeeName;
        // [Size(128)]
        // public string EmployeeName
        // {
        //     get { return fEmployeeName; }
        //     set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
        // }
        // string fLastName;
        // [Size(50)]
        // public string LastName
        // {
        //     get { return fLastName; }
        //     set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        // }
        // string fFirstName;
        // [Size(50)]
        // public string FirstName
        // {
        //     get { return fFirstName; }
        //     set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        // }
        // string fMiddleName;
        // [Size(50)]
        // public string MiddleName
        // {
        //     get { return fMiddleName; }
        //     set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        // }
        // string fSuffix;
        // [Size(50)]
        // public string Suffix
        // {
        //     get { return fSuffix; }
        //     set { SetPropertyValue<string>("Suffix", ref fSuffix, value); }
        // }
        // DateTime fBirthDate;
        // public DateTime BirthDate
        // {
        //     get { return fBirthDate; }
        //     set { SetPropertyValue<DateTime>("BirthDate", ref fBirthDate, value); }
        // }
        // DateTime fDateHired;
        // public DateTime DateHired
        // {
        //     get { return fDateHired; }
        //     set { SetPropertyValue<DateTime>("DateHired", ref fDateHired, value); }
        // }
        // JobPosition fJobPositionCode;
        // [Association(@"EmployeeReferencesJobPosition")]
        // public JobPosition JobPositionCode
        // {
        //     get { return fJobPositionCode; }
        //     set { SetPropertyValue<JobPosition>("JobPositionCode", ref fJobPositionCode, value); }
        // }
        // string fEmploymentStatus;
        // [Size(15)]
        // public string EmploymentStatus
        // {
        //     get { return fEmploymentStatus; }
        //     set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
        // }
        // string fSSSNo;
        // [Size(15)]
        // public string SSSNo
        // {
        //     get { return fSSSNo; }
        //     set { SetPropertyValue<string>("SSSNo", ref fSSSNo, value); }
        // }
        // string fGSISNo;
        // [Size(15)]
        // public string GSISNo
        // {
        //     get { return fGSISNo; }
        //     set { SetPropertyValue<string>("GSISNo", ref fGSISNo, value); }
        // }
        // string fHDMFNo;
        // [Size(15)]
        // public string HDMFNo
        // {
        //     get { return fHDMFNo; }
        //     set { SetPropertyValue<string>("HDMFNo", ref fHDMFNo, value); }
        // }
        // string fPHICNo;
        // [Size(15)]
        // public string PHICNo
        // {
        //     get { return fPHICNo; }
        //     set { SetPropertyValue<string>("PHICNo", ref fPHICNo, value); }
        // }
        // string fTIN;
        // [Size(15)]
        // public string TIN
        // {
        //     get { return fTIN; }
        //     set { SetPropertyValue<string>("TIN", ref fTIN, value); }
        // }
        // int fCompanyId;
        // public int CompanyId
        // {
        //     get { return fCompanyId; }
        //     set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        // }
        // int fDepartmentId;
        // public int DepartmentId
        // {
        //     get { return fDepartmentId; }
        //     set { SetPropertyValue<int>("DepartmentId", ref fDepartmentId, value); }
        // }
        // int fDivisionId;
        // public int DivisionId
        // {
        //     get { return fDivisionId; }
        //     set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
        // }
        // int fSectionId;
        // public int SectionId
        // {
        //     get { return fSectionId; }
        //     set { SetPropertyValue<int>("SectionId", ref fSectionId, value); }
        // }
        // bool fHasPayroll;
        // public bool HasPayroll
        // {
        //     get { return fHasPayroll; }
        //     set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
        // }
        // bool fHasPHIC;
        // public bool HasPHIC
        // {
        //     get { return fHasPHIC; }
        //     set { SetPropertyValue<bool>("HasPHIC", ref fHasPHIC, value); }
        // }
        // bool fHasBIR;
        // public bool HasBIR
        // {
        //     get { return fHasBIR; }
        //     set { SetPropertyValue<bool>("HasBIR", ref fHasBIR, value); }
        // }
        // bool fHasHDMF;
        // public bool HasHDMF
        // {
        //     get { return fHasHDMF; }
        //     set { SetPropertyValue<bool>("HasHDMF", ref fHasHDMF, value); }
        // }
        // bool fHasSSS;
        // public bool HasSSS
        // {
        //     get { return fHasSSS; }
        //     set { SetPropertyValue<bool>("HasSSS", ref fHasSSS, value); }
        // }
        // string fOfficeCode;
        // [Size(3)]
        // public string OfficeCode
        // {
        //     get { return fOfficeCode; }
        //     set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        // }
        // string fDivisionCode;
        // [Size(25)]
        // public string DivisionCode
        // {
        //     get { return fDivisionCode; }
        //     set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        // }
        // decimal fSalary;
        // public decimal Salary
        // {
        //     get { return fSalary; }
        //     set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
        // }

        // string fPayType;
        // [Size(15)]
        // //[Association(@"EmployeeReferencesPayType")]
        // public string PayType
        // {
        //     get { return fPayType; }
        //     set { SetPropertyValue<string>("PayType", ref fPayType, value); }
        // }
        // string fBankAcctNumber;
        // [Size(15)]
        // public string BankAcctNumber
        // {
        //     get { return fBankAcctNumber; }
        //     set { SetPropertyValue<string>("BankAcctNumber", ref fBankAcctNumber, value); }
        // }
        // string fTaxExemptionCode;
        // [Size(15)]
        // public string TaxExemptionCode
        // {
        //     get { return fTaxExemptionCode; }
        //     set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
        // }
        // string fGroupNumber;
        // [Size(1)]
        // public string GroupNumber
        // {
        //     get { return fGroupNumber; }
        //     set { SetPropertyValue<string>("GroupNumber", ref fGroupNumber, value); }
        // }
        // string fBankCode;
        // [Size(15)]
        // public string BankCode
        // {
        //     get { return fBankCode; }
        //     set { SetPropertyValue<string>("BankCode", ref fBankCode, value); }
        // }
        // bool fIsActive;
        // public bool IsActive
        // {
        //     get { return fIsActive; }
        //     set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        // }
        // bool fhasPagIBIG2;
        // public bool hasPagIBIG2
        // {
        //     get { return fhasPagIBIG2; }
        //     set { SetPropertyValue<bool>("hasPagIBIG2", ref fhasPagIBIG2, value); }
        // }
        // bool fhasPagIBIG1;
        // public bool hasPagIBIG1
        // {
        //     get { return fhasPagIBIG1; }
        //     set { SetPropertyValue<bool>("hasPagIBIG1", ref fhasPagIBIG1, value); }
        // }
        // bool fhasGSIS;
        // public bool hasGSIS
        // {
        //     get { return fhasGSIS; }
        //     set { SetPropertyValue<bool>("hasGSIS", ref fhasGSIS, value); }
        // }
        // bool fhasACA;
        // public bool hasACA
        // {
        //     get { return fhasACA; }
        //     set { SetPropertyValue<bool>("hasACA", ref fhasACA, value); }
        // }
        // bool fhasPERA;
        // public bool hasPERA
        // {
        //     get { return fhasPERA; }
        //     set { SetPropertyValue<bool>("hasPERA", ref fhasPERA, value); }
        // }
        // bool fhasCoop;
        // public bool hasCoop
        // {
        //     get { return fhasCoop; }
        //     set { SetPropertyValue<bool>("hasCoop", ref fhasCoop, value); }
        // }
        // bool fUnion_Member;
        // public bool Union_Member
        // {
        //     get { return fUnion_Member; }
        //     set { SetPropertyValue<bool>("Union_Member", ref fUnion_Member, value); }
        // }
        // string fBatchCode;
        // [Size(3)]
        // public string BatchCode
        // {
        //     get { return fBatchCode; }
        //     set { SetPropertyValue<string>("BatchCode", ref fBatchCode, value); }
        // }
        // decimal fNetPayLimit;
        // public decimal NetPayLimit
        // {
        //     get { return fNetPayLimit; }
        //     set { SetPropertyValue<decimal>("NetPayLimit", ref fNetPayLimit, value); }
        // }
        // short fSalaryGrade_ID;
        // public short SalaryGrade_ID
        // {
        //     get { return fSalaryGrade_ID; }
        //     set { SetPropertyValue<short>("SalaryGrade_ID", ref fSalaryGrade_ID, value); }
        // }
        // short fStepIncrement;
        // public short StepIncrement
        // {
        //     get { return fStepIncrement; }
        //     set { SetPropertyValue<short>("StepIncrement", ref fStepIncrement, value); }
        // }
        // byte[] fPhoto;
        // [Size(SizeAttribute.Unlimited)]
        // [MemberDesignTimeVisibility(true)]
        // public byte[] Photo
        // {
        //     get { return fPhoto; }
        //     set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
        // }
        // DateTime fEmploymentDate;
        // public DateTime EmploymentDate
        // {
        //     get { return fEmploymentDate; }
        //     set { SetPropertyValue<DateTime>("EmploymentDate", ref fEmploymentDate, value); }
        // }
        // string fGSISNumber;
        // [Size(15)]
        // public string GSISNumber
        // {
        //     get { return fGSISNumber; }
        //     set { SetPropertyValue<string>("GSISNumber", ref fGSISNumber, value); }
        // }
        // string fSSSNumber;
        // [Size(15)]
        // public string SSSNumber
        // {
        //     get { return fSSSNumber; }
        //     set { SetPropertyValue<string>("SSSNumber", ref fSSSNumber, value); }
        // }
        // string fPHICNumber;
        // [Size(15)]
        // public string PHICNumber
        // {
        //     get { return fPHICNumber; }
        //     set { SetPropertyValue<string>("PHICNumber", ref fPHICNumber, value); }
        // }
        // string fHDMFNumber;
        // [Size(15)]
        // public string HDMFNumber
        // {
        //     get { return fHDMFNumber; }
        //     set { SetPropertyValue<string>("HDMFNumber", ref fHDMFNumber, value); }
        // }
        // string fDepartmentCode;
        // [Size(25)]
        // public string DepartmentCode
        // {
        //     get { return fDepartmentCode; }
        //     set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        // }
        // bool fGive13thMonth;
        // public bool Give13thMonth
        // {
        //     get { return fGive13thMonth; }
        //     set { SetPropertyValue<bool>("Give13thMonth", ref fGive13thMonth, value); }
        // }

        #endregion "Properties"


        #region "Methods"


        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Employee));
        }

        public Employee getEmployeeByEmployee_ID(int id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Employee), id) as Employee;
        }

        public Employee Load(Int32 Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Employee), Id) as Employee;

        }

        public static Employee GetByEmployeeId(Session session, Int32 Id)
        {
            return session.GetObjectByKey(typeof(Employee), Id) as Employee;
        }
        public static Employee GetByEmployeeId(Int32 Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(Employee), Id) as Employee;
        }

        public static XPCollection GetByLastNameAndFirstName(Session session, string lastName, string firstName)
        {

            XPCollection employee = new XPCollection(session, typeof(Employee), CriteriaOperator.Parse("LastName='" + lastName + "' and FirstName='" + firstName + "'"));
            return employee;
        }

        public static Employee ByEmployeeId(Session session, System.Int32 employeeId)
        {
            return (Employee)session.GetObjectByKey(typeof(Employee), employeeId);
        }

        public static bool HasDuplicate(string firstName, string lastName, out int? personnelId)
        {
            bool retval = false;
            Employee emp = null;
            personnelId = null;
            XPCollection names = new XPCollection(new Session(), typeof(Employee), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {
                retval = true;
                foreach (Employee empl in names)
                {

                    personnelId = empl.EmployeeId;
                    break;
                }

                emp = null;
            }
            names = null;
            return retval;
        }

        public String FullNameWithMiddleInitial()
        {
            String _Name = "";

            //if (this.TitleOfCourtesy != null)
            //{
            //    if (this.TitleOfCourtesy != "")
            //        _Name = this.TitleOfCourtesy;
            //}
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                {
                    if (this.MiddleName == string.Empty)
                    {

                    }
                    else
                        _Name += " " + this.MiddleName.Substring(0, 1) + ".";
                }
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    if (this.Suffix == string.Empty)
                    { }
                    else
                        _Name += ", " + this.Suffix;
            }
            return _Name;

        }
        public String FullNameWithMiddleName()
        {
            String _Name = "";

            //if (this.TitleOfCourtesy != null)
            //{
            //    if (this.TitleOfCourtesy != "")
            //        _Name = this.TitleOfCourtesy;
            //}
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    if (this.MiddleName == string.Empty) { }
                    else
                        _Name += " " + this.MiddleName;
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    if (this.Suffix == string.Empty) { }
                    else
                        _Name += ", " + this.Suffix;
            }
            return _Name;

        }
        public String FullNameWithLastNameFirstMiddleInitital()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    if (this.Suffix == string.Empty) { }
                    else
                        _Name += " " + this.Suffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    if (this.MiddleName == string.Empty) { }
                    else
                        _Name += " " + this.MiddleName.Substring(0, 1) + ".";
            }
            return _Name;

        }
        public String FullNameWithLastNameFirstFullMiddle()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    _Name += " " + this.Suffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName;
            }
            return _Name;

        }


        #endregion "Methods"




        public Employee() : base(new Session()) { }
        public Employee(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public virtual Employee getEmployeeByEmployee_ID(int id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as Employee;
        }

        public Employee Load(Int32 Id)
        {

            return this.Session.GetObjectByKey(this.ClassInfo, Id) as Employee;

        }

        //public virtual Employee GetByEmployeeId(int Id)
        //{
        //    return this.Session.GetObjectByKey(typeof(Employee), Id) as Employee;
        //}
        //public static Employee GetByEmployeeId(Int32 Id, Session session=null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
        //    return session.GetObjectByKey(typeof(Employee), Id) as Employee;
        //}

        public static XPCollection GetByLastNameAndFirstName(string lastName, string firstName, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            XPCollection employee = new XPCollection(session, typeof(Employee), CriteriaOperator.Parse("LastName='" + lastName + "' and FirstName='" + firstName + "'"));
            return employee;
        }
        /*
        public static Employee ByEmployeeId(Session session, System.Int32 employeeId)
        {
           return (Employee) session.GetObjectByKey(typeof(Employee), employeeId);        
        }
        
        public  static bool HasDuplicate(string firstName, string lastName, out int? personnelId)
        {
            bool retval = false;
            Employee emp = null;
            personnelId = null;
            XPCollection names = new XPCollection(new Session(), typeof(Employee), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {
                retval = true;
                emp = names[0] as Employee;
                personnelId = emp.EmployeeId;
                emp = null;
            }
            names = null;
            return retval;
        }
        */
        
    }

}
