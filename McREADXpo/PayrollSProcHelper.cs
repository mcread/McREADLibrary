using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using Enterprise.Types.Generated.XPO;
using Enterprise.Types.Generated.XPO.Enterprise;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;
using Enterprise.Types.Generated.XPO.Enterprise.NonPersistent;
using DeductionView = Enterprise.Types.Generated.XPO.Enterprise.Payroll.DeductionView;

namespace Enterprise.Types.Generated.XPO.Enterprise.Helpers
{
    #region PayrollSProcHelper

    public static class PayrollSprocHelper
    {
        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromPayrollRegister(Session session)
        {
            return session.ExecuteSproc("GetAllFromPayrollRegister");
        }

        public static System.Collections.Generic.ICollection<PayrollRegister> ExecGetAllFromPayrollRegisterIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<PayrollRegister>("GetAllFromPayrollRegister");
        }

        public static XPDataView ExecGetAllFromPayrollRegisterIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollRegister");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PayrollRegister)), sprocData);
        }
        public static void ExecGetAllFromPayrollRegisterIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollRegister");
            dataView.PopulateProperties(session.GetClassInfo(typeof(PayrollRegister)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionViewByDeductionId(Session session, string Deduction_Id)
        {
            return session.ExecuteSproc("GetDeductionViewByDeductionId", new OperandValue(Deduction_Id));
        }

        public static System.Collections.Generic.ICollection<DeductionView> ExecGetDeductionViewByDeductionIdIntoObjects(Session session, string Deduction_Id)
        {
            return session.GetObjectsFromSproc<DeductionView>("GetDeductionViewByDeductionId", new OperandValue(Deduction_Id));
        }

        public static XPDataView ExecGetDeductionViewByDeductionIdIntoDataView(Session session, string Deduction_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionViewByDeductionId", new OperandValue(Deduction_Id));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(DeductionView)), sprocData);
        }
        public static void ExecGetDeductionViewByDeductionIdIntoDataView(XPDataView dataView, Session session, string Deduction_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionViewByDeductionId", new OperandValue(Deduction_Id));
            dataView.PopulateProperties(session.GetClassInfo(typeof(DeductionView)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromOffice(Session session)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.ExecuteSproc("GetAllFromOffice");
        }

        public static System.Collections.Generic.ICollection<Office> ExecGetAllFromOfficeIntoObjects(Session session)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectsFromSproc<Office>("GetAllFromOffice");
        }

        public static XPDataView ExecGetAllFromOfficeIntoDataView(Session session)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromOffice");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Office)), sprocData);
        }
        public static void ExecGetAllFromOfficeIntoDataView(XPDataView dataView, Session session)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromOffice");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Office)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeByEmployee_IDAndByIncome_ID(Session session, int employee_ID, string income_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.ExecuteSproc("GetIncomeByEmployee_IDAndByIncome_ID", new OperandValue(employee_ID), new OperandValue(income_ID));
        }

        public static System.Collections.Generic.ICollection<Income> ExecGetIncomeByEmployee_IDAndByIncome_IDIntoObjects(Session session, int employee_ID, string income_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectsFromSproc<Income>("GetIncomeByEmployee_IDAndByIncome_ID", new OperandValue(employee_ID), new OperandValue(income_ID));
        }

        public static XPDataView ExecGetIncomeByEmployee_IDAndByIncome_IDIntoDataView(Session session, int employee_ID, string income_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeByEmployee_IDAndByIncome_ID", new OperandValue(employee_ID), new OperandValue(income_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Income)), sprocData);
        }
        public static void ExecGetIncomeByEmployee_IDAndByIncome_IDIntoDataView(XPDataView dataView, Session session, int employee_ID, string income_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeByEmployee_IDAndByIncome_ID", new OperandValue(employee_ID), new OperandValue(income_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(Income)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetALOBSDetailByALOBSId(Session session, int alobs_Id)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.ExecuteSproc("GetALOBSDetailByALOBSId", new OperandValue(alobs_Id));
        }

        public static System.Collections.Generic.ICollection<ALOBSDetail> ExecGetALOBSDetailByALOBSIdIntoObjects(Session session, int alobs_Id)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectsFromSproc<ALOBSDetail>("GetALOBSDetailByALOBSId", new OperandValue(alobs_Id));
        }

        public static XPDataView ExecGetALOBSDetailByALOBSIdIntoDataView(Session session, int alobs_Id)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetALOBSDetailByALOBSId", new OperandValue(alobs_Id));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(ALOBSDetail)), sprocData);
        }
        public static void ExecGetALOBSDetailByALOBSIdIntoDataView(XPDataView dataView, Session session, int alobs_Id)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetALOBSDetailByALOBSId", new OperandValue(alobs_Id));
            dataView.PopulateProperties(session.GetClassInfo(typeof(ALOBSDetail)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetByPayroll_ID(Session session, int Payroll_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.ExecuteSproc("GetByPayroll_ID", new OperandValue(Payroll_ID));
        }

        public static System.Collections.Generic.ICollection<GetByPayroll_ID> ExecGetByPayroll_IDIntoObjects(Session session, int Payroll_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectsFromSproc<GetByPayroll_ID>("GetByPayroll_ID", new OperandValue(Payroll_ID));
        }

        public static XPDataView ExecGetByPayroll_IDIntoDataView(Session session, int Payroll_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetByPayroll_ID", new OperandValue(Payroll_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetByPayroll_ID)), sprocData);
        }
        public static void ExecGetByPayroll_IDIntoDataView(XPDataView dataView, Session session, int Payroll_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetByPayroll_ID", new OperandValue(Payroll_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetByPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetSecurityTagBySecurityTag_ID(Session session, int securityTag_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.ExecuteSproc("GetSecurityTagBySecurityTag_ID", new OperandValue(securityTag_ID));
        }

        public static System.Collections.Generic.ICollection<GetSecurityTagBySecurityTag_ID> ExecGetSecurityTagBySecurityTag_IDIntoObjects(Session session, int securityTag_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectsFromSproc<GetSecurityTagBySecurityTag_ID>("GetSecurityTagBySecurityTag_ID", new OperandValue(securityTag_ID));
        }

        public static XPDataView ExecGetSecurityTagBySecurityTag_IDIntoDataView(Session session, int securityTag_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityTagBySecurityTag_ID", new OperandValue(securityTag_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetSecurityTagBySecurityTag_ID)), sprocData);
        }
        public static void ExecGetSecurityTagBySecurityTag_IDIntoDataView(XPDataView dataView, Session session, int securityTag_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityTagBySecurityTag_ID", new OperandValue(securityTag_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetSecurityTagBySecurityTag_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeNameByEmployeeId(Session session, int Employee_Id)
        {
            return session.ExecuteSproc("GetEmployeeNameByEmployeeId", new OperandValue(Employee_Id));
        }

        public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetEmployeeNameByEmployeeIdIntoObjects(Session session, int Employee_Id)
        {
            return session.GetObjectsFromSproc<EmployeeNames>("GetEmployeeNameByEmployeeId", new OperandValue(Employee_Id));
        }

        public static XPDataView ExecGetEmployeeNameByEmployeeIdIntoDataView(Session session, int Employee_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNameByEmployeeId", new OperandValue(Employee_Id));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeNames)), sprocData);
        }
        public static void ExecGetEmployeeNameByEmployeeIdIntoDataView(XPDataView dataView, Session session, int Employee_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNameByEmployeeId", new OperandValue(Employee_Id));
            dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeNames)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionByEmployeeIdAndDeductionId(Session session, int EmployeeId, string DeductionId)
        {
            return session.ExecuteSproc("GetDeductionByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
        }

        public static System.Collections.Generic.ICollection<Deduction> ExecGetDeductionByEmployeeIdAndDeductionIdIntoObjects(Session session, int EmployeeId, string DeductionId)
        {
            return session.GetObjectsFromSproc<Deduction>("GetDeductionByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
        }

        public static XPDataView ExecGetDeductionByEmployeeIdAndDeductionIdIntoDataView(Session session, int EmployeeId, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Deduction)), sprocData);
        }
        public static void ExecGetDeductionByEmployeeIdAndDeductionIdIntoDataView(XPDataView dataView, Session session, int EmployeeId, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(Deduction)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeNamesBySearchString(Session session, string SearchString)
        {
            return session.ExecuteSproc("GetEmployeeNamesBySearchString", new OperandValue(SearchString));
        }

        public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetEmployeeNamesBySearchStringIntoObjects(Session session, string SearchString)
        {
           var list = session.GetObjectsFromSproc<EmployeeNames>("GetEmployeeNamesBySearchString", new OperandValue(SearchString));
           return list;
        }

        public static XPDataView ExecGetEmployeeNamesBySearchStringIntoDataView(Session session, string SearchString)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesBySearchString", new OperandValue(SearchString));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeNames)), sprocData);
        }
        public static void ExecGetEmployeeNamesBySearchStringIntoDataView(XPDataView dataView, Session session, string SearchString)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesBySearchString", new OperandValue(SearchString));
            dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeNames)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayListByOfficeCode(Session session, string officeCode, string payType)
        {
            return session.ExecuteSproc("GetPayListByOfficeCode", new OperandValue(officeCode), new OperandValue(payType));
        }

        public static System.Collections.Generic.ICollection<GetPayListByOfficeCode> ExecGetPayListByOfficeCodeIntoObjects(Session session, string officeCode, string payType)
        {
            return session.GetObjectsFromSproc<GetPayListByOfficeCode>("GetPayListByOfficeCode", new OperandValue(officeCode), new OperandValue(payType));
        }

        public static XPDataView ExecGetPayListByOfficeCodeIntoDataView(Session session, string officeCode, string payType)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayListByOfficeCode", new OperandValue(officeCode), new OperandValue(payType));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayListByOfficeCode)), sprocData);
        }
        public static void ExecGetPayListByOfficeCodeIntoDataView(XPDataView dataView, Session session, string officeCode, string payType)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayListByOfficeCode", new OperandValue(officeCode), new OperandValue(payType));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayListByOfficeCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeNamesByOfficeCodeAndPayType(Session session, string OfficeCode, string PayType)
        {
            return session.ExecuteSproc("GetEmployeeNamesByOfficeCodeAndPayType", new OperandValue(OfficeCode), new OperandValue(PayType));
        }

        public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetEmployeeNamesByOfficeCodeAndPayTypeIntoObjects(Session session, string OfficeCode, string PayType)
        {
            return session.GetObjectsFromSproc<EmployeeNames>("GetEmployeeNamesByOfficeCodeAndPayType", new OperandValue(OfficeCode), new OperandValue(PayType));
        }

        public static XPDataView ExecGetEmployeeNamesByOfficeCodeAndPayTypeIntoDataView(Session session, string OfficeCode, string PayType)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesByOfficeCodeAndPayType", new OperandValue(OfficeCode), new OperandValue(PayType));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeNames)), sprocData);
        }
        public static void ExecGetEmployeeNamesByOfficeCodeAndPayTypeIntoDataView(XPDataView dataView, Session session, string OfficeCode, string PayType)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesByOfficeCodeAndPayType", new OperandValue(OfficeCode), new OperandValue(PayType));
            dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeNames)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeNamesByOfficeCode(Session session, string OfficeCode)
        {
            return session.ExecuteSproc("GetEmployeeNamesByOfficeCode", new OperandValue(OfficeCode));
        }

        public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetEmployeeNamesByOfficeCodeIntoObjects(Session session, string OfficeCode)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var nameList = session.GetObjectsFromSproc<EmployeeNames>("GetEmployeeNamesByOfficeCode", new OperandValue(OfficeCode));
            return nameList;
        }
  //public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetEmployeeNamesByOfficeCodeIntoObjects(Session session, string OfficeCode)
  //      {
  //    string strSQL="SELECT EmployeeName, Employee_ID, JobPositionDescription, OfficeCode, DivisionCode, JobPositionCode, hasPayroll, EmploymentStatus, SalaryGrade_ID, StepIncrement, PayType, Photo, Salary FROM EmployeeNamesView2  ORDER BY EmployeeName";

  //          var list= session.GetObjectsFromQuery<EmployeeNames>(strSQL);
  //          return list;
  
  //      }


        public static XPDataView ExecGetEmployeeNamesByOfficeCodeIntoDataView(Session session, string OfficeCode)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesByOfficeCode", new OperandValue(OfficeCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeNames)), sprocData);
        }
        public static void ExecGetEmployeeNamesByOfficeCodeIntoDataView(XPDataView dataView, Session session, string OfficeCode)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesByOfficeCode", new OperandValue(OfficeCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeNames)));
            dataView.LoadData(sprocData);
        }

        //public static DevExpress.Xpo.DB.SelectedData ExecGetAllEmployeeNames(Session session)
        //{
        //    return session.ExecuteSproc("GetAllEmployeeNames");
        //}

        //public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetAllEmployeeNamesIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<EmployeeNames>("GetAllEmployeeNames");
        //}

        //public static XPDataView ExecGetAllEmployeeNamesIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllEmployeeNames");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeNames)), sprocData);
        //}
        //public static void ExecGetAllEmployeeNamesIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllEmployeeNames");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeNames)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeNamesByPayType(Session session, string PayType)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.ExecuteSproc("GetEmployeeNamesByPayType", new OperandValue(PayType));
        }

        public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetEmployeeNamesByPayTypeIntoObjects(Session session, string PayType)
        {
            return session.GetObjectsFromSproc<EmployeeNames>("GetEmployeeNamesByPayType", new OperandValue(PayType)); ;
        }

        public static XPDataView ExecGetEmployeeNamesByPayTypeIntoDataView(Session session, string PayType)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesByPayType", new OperandValue(PayType));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeNames)), sprocData);
        }
        public static void ExecGetEmployeeNamesByPayTypeIntoDataView(XPDataView dataView, Session session, string PayType)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesByPayType", new OperandValue(PayType));
            dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeNames)));
            dataView.LoadData(sprocData);
        }
        public static DevExpress.Xpo.DB.SelectedData ExecGetManhourByEmployee_ID(Session session, int employee_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.ExecuteSproc("GetManhourByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<ManhourInput> ExecGetManhourByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectsFromSproc<ManhourInput>("GetManhourByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetManhourByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(ManhourInput)), sprocData);
        }
        public static void ExecGetManhourByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(ManhourInput)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeDeductionByEmployee_ID(Session session, int employee_ID)
        {
            return session.ExecuteSproc("GetEmployeeDeductionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<Deduction> ExecGetEmployeeDeductionByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            return session.GetObjectsFromSproc<Deduction>("GetEmployeeDeductionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetEmployeeDeductionByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeDeductionByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Deduction)), sprocData);
        }
        public static void ExecGetEmployeeDeductionByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeDeductionByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(Deduction)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount(Session session, decimal maximumTaxableAmount, decimal minimumTaxableAmount)
        {
            return session.ExecuteSproc("GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount", new OperandValue(maximumTaxableAmount), new OperandValue(minimumTaxableAmount));
        }

        public static System.Collections.Generic.ICollection<GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount> ExecGetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmountIntoObjects(Session session, decimal maximumTaxableAmount, decimal minimumTaxableAmount)
        {
            return session.GetObjectsFromSproc<GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount>("GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount", new OperandValue(maximumTaxableAmount), new OperandValue(minimumTaxableAmount));
        }

        public static XPDataView ExecGetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmountIntoDataView(Session session, decimal maximumTaxableAmount, decimal minimumTaxableAmount)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount", new OperandValue(maximumTaxableAmount), new OperandValue(minimumTaxableAmount));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount)), sprocData);
        }
        public static void ExecGetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmountIntoDataView(XPDataView dataView, Session session, decimal maximumTaxableAmount, decimal minimumTaxableAmount)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount", new OperandValue(maximumTaxableAmount), new OperandValue(minimumTaxableAmount));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmount)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromPayrollSession(Session session)
        {
            return session.ExecuteSproc("GetAllFromPayrollSession");
        }

        public static System.Collections.Generic.ICollection<PayrollSession> ExecGetAllFromPayrollSessionIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<PayrollSession>("GetAllFromPayrollSession");
        }

        public static XPDataView ExecGetAllFromPayrollSessionIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollSession");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PayrollSession)), sprocData);
        }
        public static void ExecGetAllFromPayrollSessionIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollSession");
            dataView.PopulateProperties(session.GetClassInfo(typeof(PayrollSession)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPHICBySalaryRange(Session session, decimal salary)
        {
            return session.ExecuteSproc("GetPHICBySalaryRange", new OperandValue(salary));
        }

        //public static System.Collections.Generic.ICollection<PHIC> ExecGetPHICBySalaryRangeIntoObjects(Session session, decimal salary)
        //{
        //    return session.GetObjectsFromSproc<PHIC>("GetPHICBySalaryRange", new OperandValue(salary));
        //}

        //public static XPDataView ExecGetPHICBySalaryRangeIntoDataView(Session session, decimal salary)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPHICBySalaryRange", new OperandValue(salary));
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PHIC)), sprocData);
        //}
        //public static void ExecGetPHICBySalaryRangeIntoDataView(XPDataView dataView, Session session, decimal salary)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPHICBySalaryRange", new OperandValue(salary));
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(PHIC)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetDivisionByDepartmentCode(Session session, string departmentCode)
        {
            return session.ExecuteSproc("GetDivisionByDepartmentCode", new OperandValue(departmentCode));
        }

        public static System.Collections.Generic.ICollection<Division> ExecGetDivisionByDepartmentCodeIntoObjects(Session session, string departmentCode)
        {
            return session.GetObjectsFromSproc<Division>("GetDivisionByDepartmentCode", new OperandValue(departmentCode));
        }

        public static XPDataView ExecGetDivisionByDepartmentCodeIntoDataView(Session session, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDivisionByDepartmentCode", new OperandValue(departmentCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Division)), sprocData);
        }
        public static void ExecGetDivisionByDepartmentCodeIntoDataView(XPDataView dataView, Session session, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDivisionByDepartmentCode", new OperandValue(departmentCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(Division)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionSetupByActiveOnly(Session session)
        {
            return session.ExecuteSproc("GetDeductionSetupByActiveOnly");
        }

        public static System.Collections.Generic.ICollection<DeductionSetup> ExecGetDeductionSetupByActiveOnlyIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<DeductionSetup>("GetDeductionSetupByActiveOnly");
        }

        public static XPDataView ExecGetDeductionSetupByActiveOnlyIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionSetupByActiveOnly");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(DeductionSetup)), sprocData);
        }
        public static void ExecGetDeductionSetupByActiveOnlyIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionSetupByActiveOnly");
            dataView.PopulateProperties(session.GetClassInfo(typeof(DeductionSetup)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollJournalByPJournal_ID(Session session, int pJournal_ID)
        {
            return session.ExecuteSproc("GetPayrollJournalByPJournal_ID", new OperandValue(pJournal_ID));
        }

        public static System.Collections.Generic.ICollection<PayrollJournal> ExecGetPayrollJournalByPJournal_IDIntoObjects(Session session, int pJournal_ID)
        {
            return session.GetObjectsFromSproc<PayrollJournal>("GetPayrollJournalByPJournal_ID", new OperandValue(pJournal_ID));
        }

        public static XPDataView ExecGetPayrollJournalByPJournal_IDIntoDataView(Session session, int pJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalByPJournal_ID", new OperandValue(pJournal_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PayrollJournal)), sprocData);
        }
        public static void ExecGetPayrollJournalByPJournal_IDIntoDataView(XPDataView dataView, Session session, int pJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalByPJournal_ID", new OperandValue(pJournal_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(PayrollJournal)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetUserSecurityLevelBySecurityLevel(Session session, byte securityLevel)
        {
            return session.ExecuteSproc("GetUserSecurityLevelBySecurityLevel", new OperandValue(securityLevel));
        }

        public static System.Collections.Generic.ICollection<GetUserSecurityLevelBySecurityLevel> ExecGetUserSecurityLevelBySecurityLevelIntoObjects(Session session, byte securityLevel)
        {
            return session.GetObjectsFromSproc<GetUserSecurityLevelBySecurityLevel>("GetUserSecurityLevelBySecurityLevel", new OperandValue(securityLevel));
        }

        public static XPDataView ExecGetUserSecurityLevelBySecurityLevelIntoDataView(Session session, byte securityLevel)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetUserSecurityLevelBySecurityLevel", new OperandValue(securityLevel));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetUserSecurityLevelBySecurityLevel)), sprocData);
        }
        public static void ExecGetUserSecurityLevelBySecurityLevelIntoDataView(XPDataView dataView, Session session, byte securityLevel)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetUserSecurityLevelBySecurityLevel", new OperandValue(securityLevel));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetUserSecurityLevelBySecurityLevel)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromSection(Session session)
        {
            return session.ExecuteSproc("GetAllFromSection");
        }

        public static System.Collections.Generic.ICollection<Section> ExecGetAllFromSectionIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Section>("GetAllFromSection");
        }

        public static XPDataView ExecGetAllFromSectionIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSection");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Section)), sprocData);
        }
        public static void ExecGetAllFromSectionIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSection");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Section)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_ID(Session session, int employee_ID, string income_ID, int pJournal_ID)
        {
            return session.ExecuteSproc("GetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(pJournal_ID));
        }

        public static System.Collections.Generic.ICollection<IncomeJournal> ExecGetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_IDIntoObjects(Session session, int employee_ID, string income_ID, int pJournal_ID)
        {
            return session.GetObjectsFromSproc<IncomeJournal>("GetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(pJournal_ID));
        }

        public static XPDataView ExecGetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_IDIntoDataView(Session session, int employee_ID, string income_ID, int pJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(pJournal_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(IncomeJournal)), sprocData);
        }
        public static void ExecGetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_IDIntoDataView(XPDataView dataView, Session session, int employee_ID, string income_ID, int pJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(pJournal_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(IncomeJournal)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromBatch(Session session)
        {
            return session.ExecuteSproc("GetAllFromBatch");
        }

        public static System.Collections.Generic.ICollection<Batch> ExecGetAllFromBatchIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Batch>("GetAllFromBatch");
        }

        public static XPDataView ExecGetAllFromBatchIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromBatch");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Batch)), sprocData);
        }
        public static void ExecGetAllFromBatchIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromBatch");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Batch)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollJournalByPayroll_ID(Session session, int payroll_ID)
        {
            return session.ExecuteSproc("GetPayrollJournalByPayroll_ID", new OperandValue(payroll_ID));
        }

        public static System.Collections.Generic.ICollection<PayrollJournal> ExecGetPayrollJournalByPayroll_IDIntoObjects(Session session, int payroll_ID)
        {
            return session.GetObjectsFromSproc<PayrollJournal>("GetPayrollJournalByPayroll_ID", new OperandValue(payroll_ID));
        }

        public static XPDataView ExecGetPayrollJournalByPayroll_IDIntoDataView(Session session, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalByPayroll_ID", new OperandValue(payroll_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PayrollJournal)), sprocData);
        }
        public static void ExecGetPayrollJournalByPayroll_IDIntoDataView(XPDataView dataView, Session session, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalByPayroll_ID", new OperandValue(payroll_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(PayrollJournal)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromLeaveLedger(Session session)
        {
            return session.ExecuteSproc("GetAllFromLeaveLedger");
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetLeaveLedgerByLeaveLedger_ID(Session session, string leaveLedger_ID)
        {
            return session.ExecuteSproc("GetLeaveLedgerByLeaveLedger_ID", new OperandValue(leaveLedger_ID));
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetLeaveLedgerByEmployee_IDAndByLeave_IDAndByPayroll_ID(Session session, int employee_ID, string leave_ID, int payroll_ID)
        {
            return session.ExecuteSproc("GetLeaveLedgerByEmployee_IDAndByLeave_IDAndByPayroll_ID", new OperandValue(employee_ID), new OperandValue(leave_ID), new OperandValue(payroll_ID));
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalByDJournal_ID(Session session, int dJournal_ID)
        {
            return session.ExecuteSproc("GetDeductionJournalByDJournal_ID", new OperandValue(dJournal_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalByDJournal_ID> ExecGetDeductionJournalByDJournal_IDIntoObjects(Session session, int dJournal_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalByDJournal_ID>("GetDeductionJournalByDJournal_ID", new OperandValue(dJournal_ID));
        }

        public static XPDataView ExecGetDeductionJournalByDJournal_IDIntoDataView(Session session, int dJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByDJournal_ID", new OperandValue(dJournal_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalByDJournal_ID)), sprocData);
        }
        public static void ExecGetDeductionJournalByDJournal_IDIntoDataView(XPDataView dataView, Session session, int dJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByDJournal_ID", new OperandValue(dJournal_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalByDJournal_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromPayrollJournal(Session session)
        {
            return session.ExecuteSproc("GetAllFromPayrollJournal");
        }

        public static System.Collections.Generic.ICollection<PayrollJournal> ExecGetAllFromPayrollJournalIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<PayrollJournal>("GetAllFromPayrollJournal");
        }

        public static XPDataView ExecGetAllFromPayrollJournalIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollJournal");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PayrollJournal)), sprocData);
        }
        public static void ExecGetAllFromPayrollJournalIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollJournal");
            dataView.PopulateProperties(session.GetClassInfo(typeof(PayrollJournal)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayroll_ItemsByPayroll_Item_ID(Session session, string payroll_Item_ID)
        {
            return session.ExecuteSproc("GetPayroll_ItemsByPayroll_Item_ID", new OperandValue(payroll_Item_ID));
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromIncome(Session session)
        {
            return session.ExecuteSproc("GetAllFromIncome");
        }

        public static System.Collections.Generic.ICollection<Income> ExecGetAllFromIncomeIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Income>("GetAllFromIncome");
        }

        public static XPDataView ExecGetAllFromIncomeIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromIncome");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Income)), sprocData);
        }
        public static void ExecGetAllFromIncomeIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromIncome");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Income)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromUser(Session session)
        {
            return session.ExecuteSproc("GetAllFromUser");
        }

        //public static System.Collections.Generic.ICollection<User> ExecGetAllFromUserIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<User>("GetAllFromUser");
        //}

        //public static XPDataView ExecGetAllFromUserIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromUser");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(User)), sprocData);
        //}
        //public static void ExecGetAllFromUserIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromUser");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(User)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromUserSecurityLevel(Session session)
        {
            return session.ExecuteSproc("GetAllFromUserSecurityLevel");
        }

        //public static System.Collections.Generic.ICollection<UserSecurityLevel> ExecGetAllFromUserSecurityLevelIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<UserSecurityLevel>("GetAllFromUserSecurityLevel");
        //}

        //public static XPDataView ExecGetAllFromUserSecurityLevelIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromUserSecurityLevel");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(UserSecurityLevel)), sprocData);
        //}
        //public static void ExecGetAllFromUserSecurityLevelIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromUserSecurityLevel");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(UserSecurityLevel)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromDeductionAuthorization(Session session)
        {
            return session.ExecuteSproc("GetAllFromDeductionAuthorization");
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromPHIC(Session session)
        {
            return session.ExecuteSproc("GetAllFromPHIC");
        }

        //public static System.Collections.Generic.ICollection<PHIC> ExecGetAllFromPHICIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<PHIC>("GetAllFromPHIC");
        //}

        //public static XPDataView ExecGetAllFromPHICIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPHIC");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PHIC)), sprocData);
        //}

        //public static void ExecGetAllFromPHICIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPHIC");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(PHIC)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionAuthorizationByAuthorization_ID(Session session, int authorization_ID)
        {
            return session.ExecuteSproc("GetDeductionAuthorizationByAuthorization_ID", new OperandValue(authorization_ID));
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetOfficebyOfficeCode(Session session, char OfficeCode)
        {
            return session.ExecuteSproc("GetOfficebyOfficeCode", new OperandValue(OfficeCode));
        }

        public static System.Collections.Generic.ICollection<GetOfficebyOfficeCode> ExecGetOfficebyOfficeCodeIntoObjects(Session session, char OfficeCode)
        {
            return session.GetObjectsFromSproc<GetOfficebyOfficeCode>("GetOfficebyOfficeCode", new OperandValue(OfficeCode));
        }

        public static XPDataView ExecGetOfficebyOfficeCodeIntoDataView(Session session, char OfficeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetOfficebyOfficeCode", new OperandValue(OfficeCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetOfficebyOfficeCode)), sprocData);
        }
        public static void ExecGetOfficebyOfficeCodeIntoDataView(XPDataView dataView, Session session, char OfficeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetOfficebyOfficeCode", new OperandValue(OfficeCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetOfficebyOfficeCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromFinalTaxSetup(Session session)
        {
            return session.ExecuteSproc("GetAllFromFinalTaxSetup");
        }

        public static System.Collections.Generic.ICollection<FinalTaxSetup> ExecGetAllFromFinalTaxSetupIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<FinalTaxSetup>("GetAllFromFinalTaxSetup");
        }

        public static XPDataView ExecGetAllFromFinalTaxSetupIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromFinalTaxSetup");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(FinalTaxSetup)), sprocData);
        }
        public static void ExecGetAllFromFinalTaxSetupIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromFinalTaxSetup");
            dataView.PopulateProperties(session.GetClassInfo(typeof(FinalTaxSetup)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetHDMFBySalaryRange(Session session, decimal salary)
        {
            return session.ExecuteSproc("GetHDMFBySalaryRange", new OperandValue(salary));
        }

        public static System.Collections.Generic.ICollection<GetHDMFBySalaryRange> ExecGetHDMFBySalaryRangeIntoObjects(Session session, decimal salary)
        {
            return session.GetObjectsFromSproc<GetHDMFBySalaryRange>("GetHDMFBySalaryRange", new OperandValue(salary));
        }

        public static XPDataView ExecGetHDMFBySalaryRangeIntoDataView(Session session, decimal salary)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetHDMFBySalaryRange", new OperandValue(salary));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetHDMFBySalaryRange)), sprocData);
        }
        public static void ExecGetHDMFBySalaryRangeIntoDataView(XPDataView dataView, Session session, decimal salary)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetHDMFBySalaryRange", new OperandValue(salary));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetHDMFBySalaryRange)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionAuthorizationByDeduction_ID(Session session, string deduction_ID)
        {
            return session.ExecuteSproc("GetDeductionAuthorizationByDeduction_ID", new OperandValue(deduction_ID));
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeByEmployee_ID(Session session, int employee_ID)
        {
            return session.ExecuteSproc("GetEmployeeByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeByEmployee_ID> ExecGetEmployeeByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            return session.GetObjectsFromSproc<GetEmployeeByEmployee_ID>("GetEmployeeByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetEmployeeByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeByEmployee_ID)), sprocData);
        }
        public static void ExecGetEmployeeByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeByEmployee_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetUserByLogin_ID(Session session, string login_ID)
        {
            return session.ExecuteSproc("GetUserByLogin_ID", new OperandValue(login_ID));
        }

        public static System.Collections.Generic.ICollection<GetUserByLogin_ID> ExecGetUserByLogin_IDIntoObjects(Session session, string login_ID)
        {
            return session.GetObjectsFromSproc<GetUserByLogin_ID>("GetUserByLogin_ID", new OperandValue(login_ID));
        }

        public static XPDataView ExecGetUserByLogin_IDIntoDataView(Session session, string login_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetUserByLogin_ID", new OperandValue(login_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetUserByLogin_ID)), sprocData);
        }
        public static void ExecGetUserByLogin_IDIntoDataView(XPDataView dataView, Session session, string login_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetUserByLogin_ID", new OperandValue(login_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetUserByLogin_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByEmploymentStatusAndSectionCode(Session session, string employmentStatus, string sectionCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndSectionCode", new OperandValue(employmentStatus), new OperandValue(sectionCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByEmploymentStatusAndSectionCode> ExecGetEmployeeBenefitsByEmploymentStatusAndSectionCodeIntoObjects(Session session, string employmentStatus, string sectionCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByEmploymentStatusAndSectionCode>("GetEmployeeBenefitsByEmploymentStatusAndSectionCode", new OperandValue(employmentStatus), new OperandValue(sectionCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByEmploymentStatusAndSectionCodeIntoDataView(Session session, string employmentStatus, string sectionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndSectionCode", new OperandValue(employmentStatus), new OperandValue(sectionCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndSectionCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByEmploymentStatusAndSectionCodeIntoDataView(XPDataView dataView, Session session, string employmentStatus, string sectionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndSectionCode", new OperandValue(employmentStatus), new OperandValue(sectionCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndSectionCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetHealthCareTaxExemptionByEmployee_ID(Session session, int employee_ID)
        {
            return session.ExecuteSproc("GetHealthCareTaxExemptionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<GetHealthCareTaxExemptionByEmployee_ID> ExecGetHealthCareTaxExemptionByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            return session.GetObjectsFromSproc<GetHealthCareTaxExemptionByEmployee_ID>("GetHealthCareTaxExemptionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetHealthCareTaxExemptionByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetHealthCareTaxExemptionByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetHealthCareTaxExemptionByEmployee_ID)), sprocData);
        }
        public static void ExecGetHealthCareTaxExemptionByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetHealthCareTaxExemptionByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetHealthCareTaxExemptionByEmployee_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeJournalByPayroll_ID(Session session, int payroll_ID)
        {
            return session.ExecuteSproc("GetIncomeJournalByPayroll_ID", new OperandValue(payroll_ID));
        }

        public static System.Collections.Generic.ICollection<GetIncomeJournalByPayroll_ID> ExecGetIncomeJournalByPayroll_IDIntoObjects(Session session, int payroll_ID)
        {
            return session.GetObjectsFromSproc<GetIncomeJournalByPayroll_ID>("GetIncomeJournalByPayroll_ID", new OperandValue(payroll_ID));
        }

        public static XPDataView ExecGetIncomeJournalByPayroll_IDIntoDataView(Session session, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalByPayroll_ID", new OperandValue(payroll_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetIncomeJournalByPayroll_ID)), sprocData);
        }
        public static void ExecGetIncomeJournalByPayroll_IDIntoDataView(XPDataView dataView, Session session, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalByPayroll_ID", new OperandValue(payroll_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetIncomeJournalByPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetITWSetupByPayTypeAndExemptionCodeAndSalary(Session session, string PayType, string TaxExemptionCode, decimal Salary)
        {
            return session.ExecuteSproc("GetITWSetupByPayTypeAndExemptionCodeAndSalary", new OperandValue(PayType), new OperandValue(TaxExemptionCode), new OperandValue(Salary));
        }

        public static System.Collections.Generic.ICollection<GetITWSetupByPayTypeAndExemptionCodeAndSalary> ExecGetITWSetupByPayTypeAndExemptionCodeAndSalaryIntoObjects(Session session, string PayType, string TaxExemptionCode, decimal Salary)
        {
            return session.GetObjectsFromSproc<GetITWSetupByPayTypeAndExemptionCodeAndSalary>("GetITWSetupByPayTypeAndExemptionCodeAndSalary", new OperandValue(PayType), new OperandValue(TaxExemptionCode), new OperandValue(Salary));
        }

        public static XPDataView ExecGetITWSetupByPayTypeAndExemptionCodeAndSalaryIntoDataView(Session session, string PayType, string TaxExemptionCode, decimal Salary)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetITWSetupByPayTypeAndExemptionCodeAndSalary", new OperandValue(PayType), new OperandValue(TaxExemptionCode), new OperandValue(Salary));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetITWSetupByPayTypeAndExemptionCodeAndSalary)), sprocData);
        }
        public static void ExecGetITWSetupByPayTypeAndExemptionCodeAndSalaryIntoDataView(XPDataView dataView, Session session, string PayType, string TaxExemptionCode, decimal Salary)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetITWSetupByPayTypeAndExemptionCodeAndSalary", new OperandValue(PayType), new OperandValue(TaxExemptionCode), new OperandValue(Salary));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetITWSetupByPayTypeAndExemptionCodeAndSalary)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromITWSetup(Session session)
        {
            return session.ExecuteSproc("GetAllFromITWSetup");
        }

        public static System.Collections.Generic.ICollection<ITWSetup> ExecGetAllFromITWSetupIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<ITWSetup>("GetAllFromITWSetup");
        }

        public static XPDataView ExecGetAllFromITWSetupIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromITWSetup");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(ITWSetup)), sprocData);
        }
        public static void ExecGetAllFromITWSetupIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromITWSetup");
            dataView.PopulateProperties(session.GetClassInfo(typeof(ITWSetup)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromEmployeeBenefits(Session session)
        {
            return session.ExecuteSproc("GetAllFromEmployeeBenefits");
        }

        public static System.Collections.Generic.ICollection<EmployeeBenefits> ExecGetAllFromEmployeeBenefitsIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<EmployeeBenefits>("GetAllFromEmployeeBenefits");
        }

        public static XPDataView ExecGetAllFromEmployeeBenefitsIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromEmployeeBenefits");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeBenefits)), sprocData);
        }
        public static void ExecGetAllFromEmployeeBenefitsIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromEmployeeBenefits");
            dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeBenefits)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromEmployment(Session session)
        {
            return session.ExecuteSproc("GetAllFromEmployment");
        }

        public static System.Collections.Generic.ICollection<Employment> ExecGetAllFromEmploymentIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Employment>("GetAllFromEmployment");
        }

        public static XPDataView ExecGetAllFromEmploymentIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromEmployment");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Employment)), sprocData);
        }
        public static void ExecGetAllFromEmploymentIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromEmployment");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Employment)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalByDeductionIdAndOfficeCode(Session session, char OfficeCode, string Deduction_Id)
        {
            return session.ExecuteSproc("GetDeductionJournalByDeductionIdAndOfficeCode", new OperandValue(OfficeCode), new OperandValue(Deduction_Id));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalByDeductionIdAndOfficeCode> ExecGetDeductionJournalByDeductionIdAndOfficeCodeIntoObjects(Session session, char OfficeCode, string Deduction_Id)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalByDeductionIdAndOfficeCode>("GetDeductionJournalByDeductionIdAndOfficeCode", new OperandValue(OfficeCode), new OperandValue(Deduction_Id));
        }

        public static XPDataView ExecGetDeductionJournalByDeductionIdAndOfficeCodeIntoDataView(Session session, char OfficeCode, string Deduction_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByDeductionIdAndOfficeCode", new OperandValue(OfficeCode), new OperandValue(Deduction_Id));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalByDeductionIdAndOfficeCode)), sprocData);
        }
        public static void ExecGetDeductionJournalByDeductionIdAndOfficeCodeIntoDataView(XPDataView dataView, Session session, char OfficeCode, string Deduction_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByDeductionIdAndOfficeCode", new OperandValue(OfficeCode), new OperandValue(Deduction_Id));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalByDeductionIdAndOfficeCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromManhourJournal(Session session)
        {
            return session.ExecuteSproc("GetAllFromManhourJournal");
        }

        public static System.Collections.Generic.ICollection<ManhourJournal> ExecGetAllFromManhourJournalIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<ManhourJournal>("GetAllFromManhourJournal");
        }

        public static XPDataView ExecGetAllFromManhourJournalIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromManhourJournal");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(ManhourJournal)), sprocData);
        }
        public static void ExecGetAllFromManhourJournalIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromManhourJournal");
            dataView.PopulateProperties(session.GetClassInfo(typeof(ManhourJournal)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByEmploymentStatusAndOfficeCode(Session session, string employmentStatus, char officeCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndOfficeCode", new OperandValue(employmentStatus), new OperandValue(officeCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByEmploymentStatusAndOfficeCode> ExecGetEmployeeBenefitsByEmploymentStatusAndOfficeCodeIntoObjects(Session session, string employmentStatus, char officeCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByEmploymentStatusAndOfficeCode>("GetEmployeeBenefitsByEmploymentStatusAndOfficeCode", new OperandValue(employmentStatus), new OperandValue(officeCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByEmploymentStatusAndOfficeCodeIntoDataView(Session session, string employmentStatus, char officeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndOfficeCode", new OperandValue(employmentStatus), new OperandValue(officeCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndOfficeCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByEmploymentStatusAndOfficeCodeIntoDataView(XPDataView dataView, Session session, string employmentStatus, char officeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndOfficeCode", new OperandValue(employmentStatus), new OperandValue(officeCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndOfficeCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromHDMF(Session session)
        {
            return session.ExecuteSproc("GetAllFromHDMF");
        }

        public static System.Collections.Generic.ICollection<HDMF> ExecGetAllFromHDMFIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<HDMF>("GetAllFromHDMF");
        }

        public static XPDataView ExecGetAllFromHDMFIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromHDMF");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(HDMF)), sprocData);
        }
        public static void ExecGetAllFromHDMFIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromHDMF");
            dataView.PopulateProperties(session.GetClassInfo(typeof(HDMF)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId(Session session, char officeCode, string DeductionId, int PayrollId)
        {
            return session.ExecuteSproc("GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(officeCode), new OperandValue(DeductionId), new OperandValue(PayrollId));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId> ExecGetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionIdIntoObjects(Session session, char officeCode, string DeductionId, int PayrollId)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId>("GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(officeCode), new OperandValue(DeductionId), new OperandValue(PayrollId));
        }

        public static XPDataView ExecGetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionIdIntoDataView(Session session, char officeCode, string DeductionId, int PayrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(officeCode), new OperandValue(DeductionId), new OperandValue(PayrollId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId)), sprocData);
        }
        public static void ExecGetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionIdIntoDataView(XPDataView dataView, Session session, char officeCode, string DeductionId, int PayrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(officeCode), new OperandValue(DeductionId), new OperandValue(PayrollId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalByPayrollIdAndOfficeCodeAndDeductionId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromIncomeJournal(Session session)
        {
            return session.ExecuteSproc("GetAllFromIncomeJournal");
        }

        public static System.Collections.Generic.ICollection<IncomeJournal> ExecGetAllFromIncomeJournalIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<IncomeJournal>("GetAllFromIncomeJournal");
        }

        public static XPDataView ExecGetAllFromIncomeJournalIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromIncomeJournal");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(IncomeJournal)), sprocData);
        }
        public static void ExecGetAllFromIncomeJournalIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromIncomeJournal");
            dataView.PopulateProperties(session.GetClassInfo(typeof(IncomeJournal)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetSalaryGradeBySalaryGrade_ID(Session session, int salaryGrade_ID)
        {
            return session.ExecuteSproc("GetSalaryGradeBySalaryGrade_ID", new OperandValue(salaryGrade_ID));
        }

        public static System.Collections.Generic.ICollection<GetSalaryGradeBySalaryGrade_ID> ExecGetSalaryGradeBySalaryGrade_IDIntoObjects(Session session, int salaryGrade_ID)
        {
            return session.GetObjectsFromSproc<GetSalaryGradeBySalaryGrade_ID>("GetSalaryGradeBySalaryGrade_ID", new OperandValue(salaryGrade_ID));
        }

        public static XPDataView ExecGetSalaryGradeBySalaryGrade_IDIntoDataView(Session session, int salaryGrade_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSalaryGradeBySalaryGrade_ID", new OperandValue(salaryGrade_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetSalaryGradeBySalaryGrade_ID)), sprocData);
        }
        public static void ExecGetSalaryGradeBySalaryGrade_IDIntoDataView(XPDataView dataView, Session session, int salaryGrade_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSalaryGradeBySalaryGrade_ID", new OperandValue(salaryGrade_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetSalaryGradeBySalaryGrade_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeJournalByIJournal_ID(Session session, int iJournal_ID)
        {
            return session.ExecuteSproc("GetIncomeJournalByIJournal_ID", new OperandValue(iJournal_ID));
        }

        public static System.Collections.Generic.ICollection<GetIncomeJournalByIJournal_ID> ExecGetIncomeJournalByIJournal_IDIntoObjects(Session session, int iJournal_ID)
        {
            return session.GetObjectsFromSproc<GetIncomeJournalByIJournal_ID>("GetIncomeJournalByIJournal_ID", new OperandValue(iJournal_ID));
        }

        public static XPDataView ExecGetIncomeJournalByIJournal_IDIntoDataView(Session session, int iJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalByIJournal_ID", new OperandValue(iJournal_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetIncomeJournalByIJournal_ID)), sprocData);
        }
        public static void ExecGetIncomeJournalByIJournal_IDIntoDataView(XPDataView dataView, Session session, int iJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalByIJournal_ID", new OperandValue(iJournal_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetIncomeJournalByIJournal_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPersonalServicesExpenseByPayrollIdAndAccountCode(Session session, int payrollId, char accountCode)
        {
            return session.ExecuteSproc("GetPersonalServicesExpenseByPayrollIdAndAccountCode", new OperandValue(payrollId), new OperandValue(accountCode));
        }

        public static System.Collections.Generic.ICollection<GetPersonalServicesExpenseByPayrollIdAndAccountCode> ExecGetPersonalServicesExpenseByPayrollIdAndAccountCodeIntoObjects(Session session, int payrollId, char accountCode)
        {
            return session.GetObjectsFromSproc<GetPersonalServicesExpenseByPayrollIdAndAccountCode>("GetPersonalServicesExpenseByPayrollIdAndAccountCode", new OperandValue(payrollId), new OperandValue(accountCode));
        }

        public static XPDataView ExecGetPersonalServicesExpenseByPayrollIdAndAccountCodeIntoDataView(Session session, int payrollId, char accountCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPersonalServicesExpenseByPayrollIdAndAccountCode", new OperandValue(payrollId), new OperandValue(accountCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPersonalServicesExpenseByPayrollIdAndAccountCode)), sprocData);
        }
        public static void ExecGetPersonalServicesExpenseByPayrollIdAndAccountCodeIntoDataView(XPDataView dataView, Session session, int payrollId, char accountCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPersonalServicesExpenseByPayrollIdAndAccountCode", new OperandValue(payrollId), new OperandValue(accountCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPersonalServicesExpenseByPayrollIdAndAccountCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByPayTypeAndDepartmentCode(Session session, string payType, string departmentCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndDepartmentCode", new OperandValue(payType), new OperandValue(departmentCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByPayTypeAndDepartmentCode> ExecGetEmployeeBenefitsByPayTypeAndDepartmentCodeIntoObjects(Session session, string payType, string departmentCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByPayTypeAndDepartmentCode>("GetEmployeeBenefitsByPayTypeAndDepartmentCode", new OperandValue(payType), new OperandValue(departmentCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByPayTypeAndDepartmentCodeIntoDataView(Session session, string payType, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndDepartmentCode", new OperandValue(payType), new OperandValue(departmentCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndDepartmentCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByPayTypeAndDepartmentCodeIntoDataView(XPDataView dataView, Session session, string payType, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndDepartmentCode", new OperandValue(payType), new OperandValue(departmentCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndDepartmentCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetGSISBySalaryRange(Session session, decimal salary)
        {
            return session.ExecuteSproc("GetGSISBySalaryRange", new OperandValue(salary));
        }

        public static System.Collections.Generic.ICollection<GetGSISBySalaryRange> ExecGetGSISBySalaryRangeIntoObjects(Session session, decimal salary)
        {
            return session.GetObjectsFromSproc<GetGSISBySalaryRange>("GetGSISBySalaryRange", new OperandValue(salary));
        }

        public static XPDataView ExecGetGSISBySalaryRangeIntoDataView(Session session, decimal salary)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetGSISBySalaryRange", new OperandValue(salary));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetGSISBySalaryRange)), sprocData);
        }
        public static void ExecGetGSISBySalaryRangeIntoDataView(XPDataView dataView, Session session, decimal salary)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetGSISBySalaryRange", new OperandValue(salary));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetGSISBySalaryRange)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPersonalServicesExpenseByPayrollId(Session session, int payrollId)
        {
            return session.ExecuteSproc("GetPersonalServicesExpenseByPayrollId", new OperandValue(payrollId));
        }

        public static System.Collections.Generic.ICollection<GetPersonalServicesExpenseByPayrollId> ExecGetPersonalServicesExpenseByPayrollIdIntoObjects(Session session, int payrollId)
        {
            return session.GetObjectsFromSproc<GetPersonalServicesExpenseByPayrollId>("GetPersonalServicesExpenseByPayrollId", new OperandValue(payrollId));
        }

        public static XPDataView ExecGetPersonalServicesExpenseByPayrollIdIntoDataView(Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPersonalServicesExpenseByPayrollId", new OperandValue(payrollId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPersonalServicesExpenseByPayrollId)), sprocData);
        }
        public static void ExecGetPersonalServicesExpenseByPayrollIdIntoDataView(XPDataView dataView, Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPersonalServicesExpenseByPayrollId", new OperandValue(payrollId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPersonalServicesExpenseByPayrollId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionAmountByEmployeeIdAndDeductionId(Session session, int EmployeeId, string DeductionId)
        {
            return session.ExecuteSproc("GetDeductionAmountByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
        }

        public static System.Collections.Generic.ICollection<GetDeductionAmountByEmployeeIdAndDeductionId> ExecGetDeductionAmountByEmployeeIdAndDeductionIdIntoObjects(Session session, int EmployeeId, string DeductionId)
        {
            return session.GetObjectsFromSproc<GetDeductionAmountByEmployeeIdAndDeductionId>("GetDeductionAmountByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
        }

        public static XPDataView ExecGetDeductionAmountByEmployeeIdAndDeductionIdIntoDataView(Session session, int EmployeeId, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionAmountByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionAmountByEmployeeIdAndDeductionId)), sprocData);
        }
        public static void ExecGetDeductionAmountByEmployeeIdAndDeductionIdIntoDataView(XPDataView dataView, Session session, int EmployeeId, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionAmountByEmployeeIdAndDeductionId", new OperandValue(EmployeeId), new OperandValue(DeductionId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionAmountByEmployeeIdAndDeductionId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetManhourByManhour_ID(Session session, int manhour_ID)
        {
            return session.ExecuteSproc("GetManhourByManhour_ID", new OperandValue(manhour_ID));
        }

        public static System.Collections.Generic.ICollection<GetManhourByManhour_ID> ExecGetManhourByManhour_IDIntoObjects(Session session, int manhour_ID)
        {
            return session.GetObjectsFromSproc<GetManhourByManhour_ID>("GetManhourByManhour_ID", new OperandValue(manhour_ID));
        }

        public static XPDataView ExecGetManhourByManhour_IDIntoDataView(Session session, int manhour_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByManhour_ID", new OperandValue(manhour_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetManhourByManhour_ID)), sprocData);
        }
        public static void ExecGetManhourByManhour_IDIntoDataView(XPDataView dataView, Session session, int manhour_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByManhour_ID", new OperandValue(manhour_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetManhourByManhour_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromPosition(Session session)
        {
            return session.ExecuteSproc("GetAllFromPosition");
        }

        public static System.Collections.Generic.ICollection<Position> ExecGetAllFromPositionIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Position>("GetAllFromPosition");
        }

        public static XPDataView ExecGetAllFromPositionIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPosition");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Position)), sprocData);
        }
        public static void ExecGetAllFromPositionIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPosition");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Position)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetManhourJournalByPayrol_ID(Session session, int payrol_ID)
        {
            return session.ExecuteSproc("GetManhourJournalByPayrol_ID", new OperandValue(payrol_ID));
        }

        public static System.Collections.Generic.ICollection<GetManhourJournalByPayrol_ID> ExecGetManhourJournalByPayrol_IDIntoObjects(Session session, int payrol_ID)
        {
            return session.GetObjectsFromSproc<GetManhourJournalByPayrol_ID>("GetManhourJournalByPayrol_ID", new OperandValue(payrol_ID));
        }

        public static XPDataView ExecGetManhourJournalByPayrol_IDIntoDataView(Session session, int payrol_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourJournalByPayrol_ID", new OperandValue(payrol_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetManhourJournalByPayrol_ID)), sprocData);
        }
        public static void ExecGetManhourJournalByPayrol_IDIntoDataView(XPDataView dataView, Session session, int payrol_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourJournalByPayrol_ID", new OperandValue(payrol_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetManhourJournalByPayrol_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmploymentByEmploymentStatus(Session session, string employmentStatus)
        {
            return session.ExecuteSproc("GetEmploymentByEmploymentStatus", new OperandValue(employmentStatus));
        }

        public static System.Collections.Generic.ICollection<GetEmploymentByEmploymentStatus> ExecGetEmploymentByEmploymentStatusIntoObjects(Session session, string employmentStatus)
        {
            return session.GetObjectsFromSproc<GetEmploymentByEmploymentStatus>("GetEmploymentByEmploymentStatus", new OperandValue(employmentStatus));
        }

        public static XPDataView ExecGetEmploymentByEmploymentStatusIntoDataView(Session session, string employmentStatus)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmploymentByEmploymentStatus", new OperandValue(employmentStatus));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmploymentByEmploymentStatus)), sprocData);
        }
        public static void ExecGetEmploymentByEmploymentStatusIntoDataView(XPDataView dataView, Session session, string employmentStatus)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmploymentByEmploymentStatus", new OperandValue(employmentStatus));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmploymentByEmploymentStatus)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByPayTypeAndDivisionCode(Session session, string payType, string divisionCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndDivisionCode", new OperandValue(payType), new OperandValue(divisionCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByPayTypeAndDivisionCode> ExecGetEmployeeBenefitsByPayTypeAndDivisionCodeIntoObjects(Session session, string payType, string divisionCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByPayTypeAndDivisionCode>("GetEmployeeBenefitsByPayTypeAndDivisionCode", new OperandValue(payType), new OperandValue(divisionCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByPayTypeAndDivisionCodeIntoDataView(Session session, string payType, string divisionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndDivisionCode", new OperandValue(payType), new OperandValue(divisionCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndDivisionCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByPayTypeAndDivisionCodeIntoDataView(XPDataView dataView, Session session, string payType, string divisionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndDivisionCode", new OperandValue(payType), new OperandValue(divisionCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndDivisionCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromHealthCareTaxExemption(Session session)
        {
            return session.ExecuteSproc("GetAllFromHealthCareTaxExemption");
        }

        public static System.Collections.Generic.ICollection<HealthCareTaxExemption> ExecGetAllFromHealthCareTaxExemptionIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<HealthCareTaxExemption>("GetAllFromHealthCareTaxExemption");
        }

        public static XPDataView ExecGetAllFromHealthCareTaxExemptionIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromHealthCareTaxExemption");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(HealthCareTaxExemption)), sprocData);
        }
        public static void ExecGetAllFromHealthCareTaxExemptionIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromHealthCareTaxExemption");
            dataView.PopulateProperties(session.GetClassInfo(typeof(HealthCareTaxExemption)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalByPJournal_ID(Session session, int pJournal_ID)
        {
            return session.ExecuteSproc("GetDeductionJournalByPJournal_ID", new OperandValue(pJournal_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalByPJournal_ID> ExecGetDeductionJournalByPJournal_IDIntoObjects(Session session, int pJournal_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalByPJournal_ID>("GetDeductionJournalByPJournal_ID", new OperandValue(pJournal_ID));
        }

        public static XPDataView ExecGetDeductionJournalByPJournal_IDIntoDataView(Session session, int pJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByPJournal_ID", new OperandValue(pJournal_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalByPJournal_ID)), sprocData);
        }
        public static void ExecGetDeductionJournalByPJournal_IDIntoDataView(XPDataView dataView, Session session, int pJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByPJournal_ID", new OperandValue(pJournal_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalByPJournal_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetALOBSByPayrollId(Session session, int payrollId)
        {
            return session.ExecuteSproc("GetALOBSByPayrollId", new OperandValue(payrollId));
        }

        public static System.Collections.Generic.ICollection<GetALOBSByPayrollId> ExecGetALOBSByPayrollIdIntoObjects(Session session, int payrollId)
        {
            return session.GetObjectsFromSproc<GetALOBSByPayrollId>("GetALOBSByPayrollId", new OperandValue(payrollId));
        }

        public static XPDataView ExecGetALOBSByPayrollIdIntoDataView(Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetALOBSByPayrollId", new OperandValue(payrollId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetALOBSByPayrollId)), sprocData);
        }
        public static void ExecGetALOBSByPayrollIdIntoDataView(XPDataView dataView, Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetALOBSByPayrollId", new OperandValue(payrollId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetALOBSByPayrollId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByEmploymentStatusAndDepartmentCode(Session session, string employmentStatus, string departmentCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode", new OperandValue(employmentStatus), new OperandValue(departmentCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode> ExecGetEmployeeBenefitsByEmploymentStatusAndDepartmentCodeIntoObjects(Session session, string employmentStatus, string departmentCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode>("GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode", new OperandValue(employmentStatus), new OperandValue(departmentCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByEmploymentStatusAndDepartmentCodeIntoDataView(Session session, string employmentStatus, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode", new OperandValue(employmentStatus), new OperandValue(departmentCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByEmploymentStatusAndDepartmentCodeIntoDataView(XPDataView dataView, Session session, string employmentStatus, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode", new OperandValue(employmentStatus), new OperandValue(departmentCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndDepartmentCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetSecurityLogByLog_ID(Session session, int log_ID)
        {
            return session.ExecuteSproc("GetSecurityLogByLog_ID", new OperandValue(log_ID));
        }

        public static System.Collections.Generic.ICollection<GetSecurityLogByLog_ID> ExecGetSecurityLogByLog_IDIntoObjects(Session session, int log_ID)
        {
            return session.GetObjectsFromSproc<GetSecurityLogByLog_ID>("GetSecurityLogByLog_ID", new OperandValue(log_ID));
        }

        public static XPDataView ExecGetSecurityLogByLog_IDIntoDataView(Session session, int log_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityLogByLog_ID", new OperandValue(log_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetSecurityLogByLog_ID)), sprocData);
        }
        public static void ExecGetSecurityLogByLog_IDIntoDataView(XPDataView dataView, Session session, int log_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityLogByLog_ID", new OperandValue(log_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetSecurityLogByLog_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetGovExpenseByPayrollId(Session session, int payrollId)
        {
            return session.ExecuteSproc("GetGovExpenseByPayrollId", new OperandValue(payrollId));
        }

        public static System.Collections.Generic.ICollection<GetGovExpenseByPayrollId> ExecGetGovExpenseByPayrollIdIntoObjects(Session session, int payrollId)
        {
            return session.GetObjectsFromSproc<GetGovExpenseByPayrollId>("GetGovExpenseByPayrollId", new OperandValue(payrollId));
        }

        public static XPDataView ExecGetGovExpenseByPayrollIdIntoDataView(Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetGovExpenseByPayrollId", new OperandValue(payrollId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetGovExpenseByPayrollId)), sprocData);
        }
        public static void ExecGetGovExpenseByPayrollIdIntoDataView(XPDataView dataView, Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetGovExpenseByPayrollId", new OperandValue(payrollId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetGovExpenseByPayrollId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollSessionByPeriod(Session session, DateTime period)
        {
            return session.ExecuteSproc("GetPayrollSessionByPeriod", new OperandValue(period));
        }

        public static System.Collections.Generic.ICollection<GetPayrollSessionByPeriod> ExecGetPayrollSessionByPeriodIntoObjects(Session session, DateTime period)
        {
            return session.GetObjectsFromSproc<GetPayrollSessionByPeriod>("GetPayrollSessionByPeriod", new OperandValue(period));
        }

        public static XPDataView ExecGetPayrollSessionByPeriodIntoDataView(Session session, DateTime period)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionByPeriod", new OperandValue(period));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollSessionByPeriod)), sprocData);
        }
        public static void ExecGetPayrollSessionByPeriodIntoDataView(XPDataView dataView, Session session, DateTime period)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionByPeriod", new OperandValue(period));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollSessionByPeriod)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromSecurityTag(Session session)
        {
            return session.ExecuteSproc("GetAllFromSecurityTag");
        }

        //public static System.Collections.Generic.ICollection<SecurityTag> ExecGetAllFromSecurityTagIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<SecurityTag>("GetAllFromSecurityTag");
        //}

        //public static XPDataView ExecGetAllFromSecurityTagIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSecurityTag");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(SecurityTag)), sprocData);
        //}
        //public static void ExecGetAllFromSecurityTagIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSecurityTag");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(SecurityTag)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionViewByOfficeCodeAndDeductionId(Session session, string Deduction_Id, char OfficeCode)
        {
            return session.ExecuteSproc("GetDeductionViewByOfficeCodeAndDeductionId", new OperandValue(Deduction_Id), new OperandValue(OfficeCode));
        }

        public static System.Collections.Generic.ICollection<GetDeductionViewByOfficeCodeAndDeductionId> ExecGetDeductionViewByOfficeCodeAndDeductionIdIntoObjects(Session session, string Deduction_Id, char OfficeCode)
        {
            return session.GetObjectsFromSproc<GetDeductionViewByOfficeCodeAndDeductionId>("GetDeductionViewByOfficeCodeAndDeductionId", new OperandValue(Deduction_Id), new OperandValue(OfficeCode));
        }

        public static XPDataView ExecGetDeductionViewByOfficeCodeAndDeductionIdIntoDataView(Session session, string Deduction_Id, char OfficeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionViewByOfficeCodeAndDeductionId", new OperandValue(Deduction_Id), new OperandValue(OfficeCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionViewByOfficeCodeAndDeductionId)), sprocData);
        }
        public static void ExecGetDeductionViewByOfficeCodeAndDeductionIdIntoDataView(XPDataView dataView, Session session, string Deduction_Id, char OfficeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionViewByOfficeCodeAndDeductionId", new OperandValue(Deduction_Id), new OperandValue(OfficeCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionViewByOfficeCodeAndDeductionId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetTaxCodeByTaxExemptionCode(Session session, string taxExemptionCode)
        {
            return session.ExecuteSproc("GetTaxCodeByTaxExemptionCode", new OperandValue(taxExemptionCode));
        }

        public static System.Collections.Generic.ICollection<GetTaxCodeByTaxExemptionCode> ExecGetTaxCodeByTaxExemptionCodeIntoObjects(Session session, string taxExemptionCode)
        {
            return session.GetObjectsFromSproc<GetTaxCodeByTaxExemptionCode>("GetTaxCodeByTaxExemptionCode", new OperandValue(taxExemptionCode));
        }

        public static XPDataView ExecGetTaxCodeByTaxExemptionCodeIntoDataView(Session session, string taxExemptionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetTaxCodeByTaxExemptionCode", new OperandValue(taxExemptionCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetTaxCodeByTaxExemptionCode)), sprocData);
        }
        public static void ExecGetTaxCodeByTaxExemptionCodeIntoDataView(XPDataView dataView, Session session, string taxExemptionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetTaxCodeByTaxExemptionCode", new OperandValue(taxExemptionCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetTaxCodeByTaxExemptionCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromIncomeSetup(Session session)
        {
            return session.ExecuteSproc("GetAllFromIncomeSetup");
        }
    
        public static System.Collections.Generic.ICollection<IncomeSetup> ExecGetAllFromIncomeSetupIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<IncomeSetup>("GetAllFromIncomeSetup");
        }

        public static XPDataView ExecGetAllFromIncomeSetupIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromIncomeSetup");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(IncomeSetup)), sprocData);
        }
        public static void ExecGetAllFromIncomeSetupIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromIncomeSetup");
            dataView.PopulateProperties(session.GetClassInfo(typeof(IncomeSetup)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetJobPositionByJobPositionCode(Session session, int jobPositionCode)
        {
            return session.ExecuteSproc("GetJobPositionByJobPositionCode", new OperandValue(jobPositionCode));
        }

        public static System.Collections.Generic.ICollection<GetJobPositionByJobPositionCode> ExecGetJobPositionByJobPositionCodeIntoObjects(Session session, int jobPositionCode)
        {
            return session.GetObjectsFromSproc<GetJobPositionByJobPositionCode>("GetJobPositionByJobPositionCode", new OperandValue(jobPositionCode));
        }

        public static XPDataView ExecGetJobPositionByJobPositionCodeIntoDataView(Session session, int jobPositionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetJobPositionByJobPositionCode", new OperandValue(jobPositionCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetJobPositionByJobPositionCode)), sprocData);
        }
        public static void ExecGetJobPositionByJobPositionCodeIntoDataView(XPDataView dataView, Session session, int jobPositionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetJobPositionByJobPositionCode", new OperandValue(jobPositionCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetJobPositionByJobPositionCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollSessionByPayroll_ID(Session session, int payroll_Id)
        {
            return session.ExecuteSproc("GetPayrollSessionByPayroll_ID", new OperandValue(payroll_Id));
        }

        public static System.Collections.Generic.ICollection<GetPayrollSessionByPayroll_ID> ExecGetPayrollSessionByPayroll_IDIntoObjects(Session session, int payroll_Id)
        {
            return session.GetObjectsFromSproc<GetPayrollSessionByPayroll_ID>("GetPayrollSessionByPayroll_ID", new OperandValue(payroll_Id));
        }

        public static XPDataView ExecGetPayrollSessionByPayroll_IDIntoDataView(Session session, int payroll_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionByPayroll_ID", new OperandValue(payroll_Id));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollSessionByPayroll_ID)), sprocData);
        }
        public static void ExecGetPayrollSessionByPayroll_IDIntoDataView(XPDataView dataView, Session session, int payroll_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionByPayroll_ID", new OperandValue(payroll_Id));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollSessionByPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeSetupByIncome_ID(Session session, string income_ID)
        {
            return session.ExecuteSproc("GetIncomeSetupByIncome_ID", new OperandValue(income_ID));
        }

        public static System.Collections.Generic.ICollection<GetIncomeSetupByIncome_ID> ExecGetIncomeSetupByIncome_IDIntoObjects(Session session, string income_ID)
        {
            return session.GetObjectsFromSproc<GetIncomeSetupByIncome_ID>("GetIncomeSetupByIncome_ID", new OperandValue(income_ID));
        }

        public static XPDataView ExecGetIncomeSetupByIncome_IDIntoDataView(Session session, string income_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeSetupByIncome_ID", new OperandValue(income_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetIncomeSetupByIncome_ID)), sprocData);
        }
        public static void ExecGetIncomeSetupByIncome_IDIntoDataView(XPDataView dataView, Session session, string income_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeSetupByIncome_ID", new OperandValue(income_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetIncomeSetupByIncome_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromPayrollPeriod(Session session)
        {
            return session.ExecuteSproc("GetAllFromPayrollPeriod");
        }

        public static System.Collections.Generic.ICollection<PayrollPeriod> ExecGetAllFromPayrollPeriodIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<PayrollPeriod>("GetAllFromPayrollPeriod");
        }

        public static XPDataView ExecGetAllFromPayrollPeriodIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollPeriod");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PayrollPeriod)), sprocData);
        }
        public static void ExecGetAllFromPayrollPeriodIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayrollPeriod");
            dataView.PopulateProperties(session.GetClassInfo(typeof(PayrollPeriod)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetManhourJournalByManhourJournal_ID(Session session, int manhourJournal_ID)
        {
            return session.ExecuteSproc("GetManhourJournalByManhourJournal_ID", new OperandValue(manhourJournal_ID));
        }

        public static System.Collections.Generic.ICollection<GetManhourJournalByManhourJournal_ID> ExecGetManhourJournalByManhourJournal_IDIntoObjects(Session session, int manhourJournal_ID)
        {
            return session.GetObjectsFromSproc<GetManhourJournalByManhourJournal_ID>("GetManhourJournalByManhourJournal_ID", new OperandValue(manhourJournal_ID));
        }

        public static XPDataView ExecGetManhourJournalByManhourJournal_IDIntoDataView(Session session, int manhourJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourJournalByManhourJournal_ID", new OperandValue(manhourJournal_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetManhourJournalByManhourJournal_ID)), sprocData);
        }
        public static void ExecGetManhourJournalByManhourJournal_IDIntoDataView(XPDataView dataView, Session session, int manhourJournal_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourJournalByManhourJournal_ID", new OperandValue(manhourJournal_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetManhourJournalByManhourJournal_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionByRecord_ID(Session session, int record_ID)
        {
            return session.ExecuteSproc("GetDeductionByRecord_ID", new OperandValue(record_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionByRecord_ID> ExecGetDeductionByRecord_IDIntoObjects(Session session, int record_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionByRecord_ID>("GetDeductionByRecord_ID", new OperandValue(record_ID));
        }

        public static XPDataView ExecGetDeductionByRecord_IDIntoDataView(Session session, int record_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByRecord_ID", new OperandValue(record_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionByRecord_ID)), sprocData);
        }
        public static void ExecGetDeductionByRecord_IDIntoDataView(XPDataView dataView, Session session, int record_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByRecord_ID", new OperandValue(record_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionByRecord_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetSecurityTagByLogin_IDAndBySecurityLevel(Session session, string login_ID, byte securityLevel)
        {
            return session.ExecuteSproc("GetSecurityTagByLogin_IDAndBySecurityLevel", new OperandValue(login_ID), new OperandValue(securityLevel));
        }

        public static System.Collections.Generic.ICollection<GetSecurityTagByLogin_IDAndBySecurityLevel> ExecGetSecurityTagByLogin_IDAndBySecurityLevelIntoObjects(Session session, string login_ID, byte securityLevel)
        {
            return session.GetObjectsFromSproc<GetSecurityTagByLogin_IDAndBySecurityLevel>("GetSecurityTagByLogin_IDAndBySecurityLevel", new OperandValue(login_ID), new OperandValue(securityLevel));
        }

        public static XPDataView ExecGetSecurityTagByLogin_IDAndBySecurityLevelIntoDataView(Session session, string login_ID, byte securityLevel)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityTagByLogin_IDAndBySecurityLevel", new OperandValue(login_ID), new OperandValue(securityLevel));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetSecurityTagByLogin_IDAndBySecurityLevel)), sprocData);
        }
        public static void ExecGetSecurityTagByLogin_IDAndBySecurityLevelIntoDataView(XPDataView dataView, Session session, string login_ID, byte securityLevel)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityTagByLogin_IDAndBySecurityLevel", new OperandValue(login_ID), new OperandValue(securityLevel));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetSecurityTagByLogin_IDAndBySecurityLevel)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionByEmployee_ID(Session session, int employee_ID)
        {
            return session.ExecuteSproc("GetDeductionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionByEmployee_ID> ExecGetDeductionByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionByEmployee_ID>("GetDeductionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetDeductionByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionByEmployee_ID)), sprocData);
        }
        public static void ExecGetDeductionByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionByEmployee_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionByDeduction_ID(Session session, string deduction_ID)
        {
            return session.ExecuteSproc("GetDeductionByDeduction_ID", new OperandValue(deduction_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionByDeduction_ID> ExecGetDeductionByDeduction_IDIntoObjects(Session session, string deduction_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionByDeduction_ID>("GetDeductionByDeduction_ID", new OperandValue(deduction_ID));
        }

        public static XPDataView ExecGetDeductionByDeduction_IDIntoDataView(Session session, string deduction_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByDeduction_ID", new OperandValue(deduction_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionByDeduction_ID)), sprocData);
        }
        public static void ExecGetDeductionByDeduction_IDIntoDataView(XPDataView dataView, Session session, string deduction_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByDeduction_ID", new OperandValue(deduction_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionByDeduction_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByPayTypeAndSectionCode(Session session, string payType, string sectionCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndSectionCode", new OperandValue(payType), new OperandValue(sectionCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByPayTypeAndSectionCode> ExecGetEmployeeBenefitsByPayTypeAndSectionCodeIntoObjects(Session session, string payType, string sectionCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByPayTypeAndSectionCode>("GetEmployeeBenefitsByPayTypeAndSectionCode", new OperandValue(payType), new OperandValue(sectionCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByPayTypeAndSectionCodeIntoDataView(Session session, string payType, string sectionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndSectionCode", new OperandValue(payType), new OperandValue(sectionCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndSectionCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByPayTypeAndSectionCodeIntoDataView(XPDataView dataView, Session session, string payType, string sectionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndSectionCode", new OperandValue(payType), new OperandValue(sectionCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndSectionCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllEmployeeNames(Session session)
        {
            return session.ExecuteSproc("GetAllEmployeeNames");
        }

        public static System.Collections.Generic.ICollection<EmployeeNames> ExecGetAllEmployeeNamesIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<EmployeeNames>("GetAllEmployeeNames");
        }

        public static XPDataView ExecGetAllEmployeeNamesIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllEmployeeNames");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetAllEmployeeNames)), sprocData);
        }
        public static void ExecGetAllEmployeeNamesIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllEmployeeNames");
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetAllEmployeeNames)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromSecurityLog(Session session)
        {
            return session.ExecuteSproc("GetAllFromSecurityLog");
        }

        //public static System.Collections.Generic.ICollection<SecurityLog> ExecGetAllFromSecurityLogIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<SecurityLog>("GetAllFromSecurityLog");
        //}

        //public static XPDataView ExecGetAllFromSecurityLogIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSecurityLog");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(SecurityLog)), sprocData);
        //}
        //public static void ExecGetAllFromSecurityLogIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSecurityLog");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(SecurityLog)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollSessionViewByPeriodAndProcessFlag(Session session, DateTime Period, bool IsProcessed)
        {
            return session.ExecuteSproc("GetPayrollSessionViewByPeriodAndProcessFlag", new OperandValue(Period), new OperandValue(IsProcessed));
        }

        public static System.Collections.Generic.ICollection<GetPayrollSessionViewByPeriodAndProcessFlag> ExecGetPayrollSessionViewByPeriodAndProcessFlagIntoObjects(Session session, DateTime Period, bool IsProcessed)
        {
            return session.GetObjectsFromSproc<GetPayrollSessionViewByPeriodAndProcessFlag>("GetPayrollSessionViewByPeriodAndProcessFlag", new OperandValue(Period), new OperandValue(IsProcessed));
        }

        public static XPDataView ExecGetPayrollSessionViewByPeriodAndProcessFlagIntoDataView(Session session, DateTime Period, bool IsProcessed)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionViewByPeriodAndProcessFlag", new OperandValue(Period), new OperandValue(IsProcessed));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollSessionViewByPeriodAndProcessFlag)), sprocData);
        }
        public static void ExecGetPayrollSessionViewByPeriodAndProcessFlagIntoDataView(XPDataView dataView, Session session, DateTime Period, bool IsProcessed)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionViewByPeriodAndProcessFlag", new OperandValue(Period), new OperandValue(IsProcessed));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollSessionViewByPeriodAndProcessFlag)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalByPayroll_ID(Session session, int payroll_ID)
        {
            return session.ExecuteSproc("GetDeductionJournalByPayroll_ID", new OperandValue(payroll_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalByPayroll_ID> ExecGetDeductionJournalByPayroll_IDIntoObjects(Session session, int payroll_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalByPayroll_ID>("GetDeductionJournalByPayroll_ID", new OperandValue(payroll_ID));
        }

        public static XPDataView ExecGetDeductionJournalByPayroll_IDIntoDataView(Session session, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByPayroll_ID", new OperandValue(payroll_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalByPayroll_ID)), sprocData);
        }
        public static void ExecGetDeductionJournalByPayroll_IDIntoDataView(XPDataView dataView, Session session, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalByPayroll_ID", new OperandValue(payroll_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalByPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionSetupByDeductionCategory(Session session, string deductionCategory)
        {
            return session.ExecuteSproc("GetDeductionSetupByDeductionCategory", new OperandValue(deductionCategory));
        }

        public static System.Collections.Generic.ICollection<GetDeductionSetupByDeductionCategory> ExecGetDeductionSetupByDeductionCategoryIntoObjects(Session session, string deductionCategory)
        {
            return session.GetObjectsFromSproc<GetDeductionSetupByDeductionCategory>("GetDeductionSetupByDeductionCategory", new OperandValue(deductionCategory));
        }

        public static XPDataView ExecGetDeductionSetupByDeductionCategoryIntoDataView(Session session, string deductionCategory)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionSetupByDeductionCategory", new OperandValue(deductionCategory));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionSetupByDeductionCategory)), sprocData);
        }
        public static void ExecGetDeductionSetupByDeductionCategoryIntoDataView(XPDataView dataView, Session session, string deductionCategory)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionSetupByDeductionCategory", new OperandValue(deductionCategory));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionSetupByDeductionCategory)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollJournalViewByEmployeeId(Session session, int EmployeeId)
        {
            return session.ExecuteSproc("GetPayrollJournalViewByEmployeeId", new OperandValue(EmployeeId));
        }

        public static System.Collections.Generic.ICollection<GetPayrollJournalViewByEmployeeId> ExecGetPayrollJournalViewByEmployeeIdIntoObjects(Session session, int EmployeeId)
        {
            return session.GetObjectsFromSproc<GetPayrollJournalViewByEmployeeId>("GetPayrollJournalViewByEmployeeId", new OperandValue(EmployeeId));
        }

        public static XPDataView ExecGetPayrollJournalViewByEmployeeIdIntoDataView(Session session, int EmployeeId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalViewByEmployeeId", new OperandValue(EmployeeId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollJournalViewByEmployeeId)), sprocData);
        }
        public static void ExecGetPayrollJournalViewByEmployeeIdIntoDataView(XPDataView dataView, Session session, int EmployeeId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalViewByEmployeeId", new OperandValue(EmployeeId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollJournalViewByEmployeeId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByPayTypeAndEmploymentStatus(Session session, string payType, string employmentStatus)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndEmploymentStatus", new OperandValue(payType), new OperandValue(employmentStatus));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByPayTypeAndEmploymentStatus> ExecGetEmployeeBenefitsByPayTypeAndEmploymentStatusIntoObjects(Session session, string payType, string employmentStatus)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByPayTypeAndEmploymentStatus>("GetEmployeeBenefitsByPayTypeAndEmploymentStatus", new OperandValue(payType), new OperandValue(employmentStatus));
        }

        public static XPDataView ExecGetEmployeeBenefitsByPayTypeAndEmploymentStatusIntoDataView(Session session, string payType, string employmentStatus)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndEmploymentStatus", new OperandValue(payType), new OperandValue(employmentStatus));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndEmploymentStatus)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByPayTypeAndEmploymentStatusIntoDataView(XPDataView dataView, Session session, string payType, string employmentStatus)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndEmploymentStatus", new OperandValue(payType), new OperandValue(employmentStatus));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndEmploymentStatus)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId(Session session, char OfficeCode, int PayrollId, string DeductionId)
        {
            return session.ExecuteSproc("GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(PayrollId), new OperandValue(DeductionId));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId> ExecGetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionIdIntoObjects(Session session, char OfficeCode, int PayrollId, string DeductionId)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId>("GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(PayrollId), new OperandValue(DeductionId));
        }

        public static XPDataView ExecGetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionIdIntoDataView(Session session, char OfficeCode, int PayrollId, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(PayrollId), new OperandValue(DeductionId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId)), sprocData);
        }
        public static void ExecGetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionIdIntoDataView(XPDataView dataView, Session session, char OfficeCode, int PayrollId, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(PayrollId), new OperandValue(DeductionId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalViewByPayrollIdAndOfficeCodeAndDeductionId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionLedgerHeaderViewByEmployeeId(Session session, int EmployeeId)
        {
            return session.ExecuteSproc("GetDeductionLedgerHeaderViewByEmployeeId", new OperandValue(EmployeeId));
        }

        public static System.Collections.Generic.ICollection<GetDeductionLedgerHeaderViewByEmployeeId> ExecGetDeductionLedgerHeaderViewByEmployeeIdIntoObjects(Session session, int EmployeeId)
        {
            return session.GetObjectsFromSproc<GetDeductionLedgerHeaderViewByEmployeeId>("GetDeductionLedgerHeaderViewByEmployeeId", new OperandValue(EmployeeId));
        }

        public static XPDataView ExecGetDeductionLedgerHeaderViewByEmployeeIdIntoDataView(Session session, int EmployeeId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionLedgerHeaderViewByEmployeeId", new OperandValue(EmployeeId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionLedgerHeaderViewByEmployeeId)), sprocData);
        }
        public static void ExecGetDeductionLedgerHeaderViewByEmployeeIdIntoDataView(XPDataView dataView, Session session, int EmployeeId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionLedgerHeaderViewByEmployeeId", new OperandValue(EmployeeId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionLedgerHeaderViewByEmployeeId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromPayType(Session session)
        {
            return session.ExecuteSproc("GetAllFromPayType");
        }

        public static System.Collections.Generic.ICollection<PayType> ExecGetAllFromPayTypeIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<PayType>("GetAllFromPayType");
        }

        public static XPDataView ExecGetAllFromPayTypeIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayType");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(PayType)), sprocData);
        }
        public static void ExecGetAllFromPayTypeIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromPayType");
            dataView.PopulateProperties(session.GetClassInfo(typeof(PayType)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID(Session session, int employee_ID, string income_ID, int payroll_ID)
        {
            return session.ExecuteSproc("GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(payroll_ID));
        }

        public static System.Collections.Generic.ICollection<GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID> ExecGetIncomeByEmployee_IDAndByIncome_IDAndPayroll_IDIntoObjects(Session session, int employee_ID, string income_ID, int payroll_ID)
        {
            return session.GetObjectsFromSproc<GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID>("GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(payroll_ID));
        }

        public static XPDataView ExecGetIncomeByEmployee_IDAndByIncome_IDAndPayroll_IDIntoDataView(Session session, int employee_ID, string income_ID, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(payroll_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID)), sprocData);
        }
        public static void ExecGetIncomeByEmployee_IDAndByIncome_IDAndPayroll_IDIntoDataView(XPDataView dataView, Session session, int employee_ID, string income_ID, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(income_ID), new OperandValue(payroll_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetIncomeByEmployee_IDAndByIncome_IDAndPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeNamesDetailedViewByOfficeCode(Session session, string OfficeCode)
        {
            return session.ExecuteSproc("GetEmployeeNamesDetailedViewByOfficeCode", new OperandValue(OfficeCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeNamesDetailedViewByOfficeCode> ExecGetEmployeeNamesDetailedViewByOfficeCodeIntoObjects(Session session, string OfficeCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeNamesDetailedViewByOfficeCode>("GetEmployeeNamesDetailedViewByOfficeCode", new OperandValue(OfficeCode));
        }

        public static XPDataView ExecGetEmployeeNamesDetailedViewByOfficeCodeIntoDataView(Session session, string OfficeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesDetailedViewByOfficeCode", new OperandValue(OfficeCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeNamesDetailedViewByOfficeCode)), sprocData);
        }
        public static void ExecGetEmployeeNamesDetailedViewByOfficeCodeIntoDataView(XPDataView dataView, Session session, string OfficeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeNamesDetailedViewByOfficeCode", new OperandValue(OfficeCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeNamesDetailedViewByOfficeCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByEmploymentStatus(Session session, string employmentStatus)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatus", new OperandValue(employmentStatus));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByEmploymentStatus> ExecGetEmployeeBenefitsByEmploymentStatusIntoObjects(Session session, string employmentStatus)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByEmploymentStatus>("GetEmployeeBenefitsByEmploymentStatus", new OperandValue(employmentStatus));
        }

        public static XPDataView ExecGetEmployeeBenefitsByEmploymentStatusIntoDataView(Session session, string employmentStatus)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatus", new OperandValue(employmentStatus));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatus)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByEmploymentStatusIntoDataView(XPDataView dataView, Session session, string employmentStatus)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatus", new OperandValue(employmentStatus));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatus)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromSalaryGrade(Session session)
        {
            return session.ExecuteSproc("GetAllFromSalaryGrade");
        }

        //public static System.Collections.Generic.ICollection<SalaryGrade> ExecGetAllFromSalaryGradeIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<SalaryGrade>("GetAllFromSalaryGrade");
        //}

        //public static XPDataView ExecGetAllFromSalaryGradeIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSalaryGrade");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(SalaryGrade)), sprocData);
        //}
        //public static void ExecGetAllFromSalaryGradeIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromSalaryGrade");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(SalaryGrade)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetDivisionByDivisionCode(Session session, string divisionCode)
        {
            return session.ExecuteSproc("GetDivisionByDivisionCode", new OperandValue(divisionCode));
        }

        public static System.Collections.Generic.ICollection<GetDivisionByDivisionCode> ExecGetDivisionByDivisionCodeIntoObjects(Session session, string divisionCode)
        {
            return session.GetObjectsFromSproc<GetDivisionByDivisionCode>("GetDivisionByDivisionCode", new OperandValue(divisionCode));
        }

        public static XPDataView ExecGetDivisionByDivisionCodeIntoDataView(Session session, string divisionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDivisionByDivisionCode", new OperandValue(divisionCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDivisionByDivisionCode)), sprocData);
        }
        public static void ExecGetDivisionByDivisionCodeIntoDataView(XPDataView dataView, Session session, string divisionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDivisionByDivisionCode", new OperandValue(divisionCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDivisionByDivisionCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionTotalByEmployeeId(Session session, int Employee_Id)
        {
            return session.ExecuteSproc("GetDeductionTotalByEmployeeId", new OperandValue(Employee_Id));
        }

        public static System.Collections.Generic.ICollection<GetDeductionTotalByEmployeeId> ExecGetDeductionTotalByEmployeeIdIntoObjects(Session session, int Employee_Id)
        {
            return session.GetObjectsFromSproc<GetDeductionTotalByEmployeeId>("GetDeductionTotalByEmployeeId", new OperandValue(Employee_Id));
        }

        public static XPDataView ExecGetDeductionTotalByEmployeeIdIntoDataView(Session session, int Employee_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionTotalByEmployeeId", new OperandValue(Employee_Id));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionTotalByEmployeeId)), sprocData);
        }
        public static void ExecGetDeductionTotalByEmployeeIdIntoDataView(XPDataView dataView, Session session, int Employee_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionTotalByEmployeeId", new OperandValue(Employee_Id));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionTotalByEmployeeId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetBatchByBatchCode(Session session, string batchCode)
        {
            return session.ExecuteSproc("GetBatchByBatchCode", new OperandValue(batchCode));
        }

        public static System.Collections.Generic.ICollection<GetBatchByBatchCode> ExecGetBatchByBatchCodeIntoObjects(Session session, string batchCode)
        {
            return session.GetObjectsFromSproc<GetBatchByBatchCode>("GetBatchByBatchCode", new OperandValue(batchCode));
        }

        public static XPDataView ExecGetBatchByBatchCodeIntoDataView(Session session, string batchCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetBatchByBatchCode", new OperandValue(batchCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetBatchByBatchCode)), sprocData);
        }
        public static void ExecGetBatchByBatchCodeIntoDataView(XPDataView dataView, Session session, string batchCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetBatchByBatchCode", new OperandValue(batchCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetBatchByBatchCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDepartmentByDepartmentCode(Session session, string departmentCode)
        {
            return session.ExecuteSproc("GetDepartmentByDepartmentCode", new OperandValue(departmentCode));
        }

        public static System.Collections.Generic.ICollection<GetDepartmentByDepartmentCode> ExecGetDepartmentByDepartmentCodeIntoObjects(Session session, string departmentCode)
        {
            return session.GetObjectsFromSproc<GetDepartmentByDepartmentCode>("GetDepartmentByDepartmentCode", new OperandValue(departmentCode));
        }

        public static XPDataView ExecGetDepartmentByDepartmentCodeIntoDataView(Session session, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDepartmentByDepartmentCode", new OperandValue(departmentCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDepartmentByDepartmentCode)), sprocData);
        }
        public static void ExecGetDepartmentByDepartmentCodeIntoDataView(XPDataView dataView, Session session, string departmentCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDepartmentByDepartmentCode", new OperandValue(departmentCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDepartmentByDepartmentCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromManhour(Session session)
        {
            return session.ExecuteSproc("GetAllFromManhour");
        }

        public static System.Collections.Generic.ICollection<ManhourInput> ExecGetAllFromManhourIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<ManhourInput>("GetAllFromManhour");
        }

        public static XPDataView ExecGetAllFromManhourIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromManhour");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(ManhourInput)), sprocData);
        }
        public static void ExecGetAllFromManhourIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromManhour");
            dataView.PopulateProperties(session.GetClassInfo(typeof(ManhourInput)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalViewByPayroll_IDAndEmployee_ID(Session session, int Payroll_ID, int Employee_ID)
        {
            return session.ExecuteSproc("GetDeductionJournalViewByPayroll_IDAndEmployee_ID", new OperandValue(Payroll_ID), new OperandValue(Employee_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalViewByPayroll_IDAndEmployee_ID> ExecGetDeductionJournalViewByPayroll_IDAndEmployee_IDIntoObjects(Session session, int Payroll_ID, int Employee_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalViewByPayroll_IDAndEmployee_ID>("GetDeductionJournalViewByPayroll_IDAndEmployee_ID", new OperandValue(Payroll_ID), new OperandValue(Employee_ID));
        }

        public static XPDataView ExecGetDeductionJournalViewByPayroll_IDAndEmployee_IDIntoDataView(Session session, int Payroll_ID, int Employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalViewByPayroll_IDAndEmployee_ID", new OperandValue(Payroll_ID), new OperandValue(Employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalViewByPayroll_IDAndEmployee_ID)), sprocData);
        }
        public static void ExecGetDeductionJournalViewByPayroll_IDAndEmployee_IDIntoDataView(XPDataView dataView, Session session, int Payroll_ID, int Employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalViewByPayroll_IDAndEmployee_ID", new OperandValue(Payroll_ID), new OperandValue(Employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalViewByPayroll_IDAndEmployee_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromDepartment(Session session)
        {
            return session.ExecuteSproc("GetAllFromDepartment");
        }

        public static System.Collections.Generic.ICollection<Department> ExecGetAllFromDepartmentIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Department>("GetAllFromDepartment");
        }

        public static XPDataView ExecGetAllFromDepartmentIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDepartment");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Department)), sprocData);
        }
        public static void ExecGetAllFromDepartmentIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDepartment");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Department)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeByEmployee_ID(Session session, int employee_ID)
        {
            return session.ExecuteSproc("GetIncomeByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<GetIncomeByEmployee_ID> ExecGetIncomeByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            return session.GetObjectsFromSproc<GetIncomeByEmployee_ID>("GetIncomeByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetIncomeByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetIncomeByEmployee_ID)), sprocData);
        }
        public static void ExecGetIncomeByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetIncomeByEmployee_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByEmployee_ID(Session session, int employee_ID)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByEmployee_ID> ExecGetEmployeeBenefitsByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByEmployee_ID>("GetEmployeeBenefitsByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetEmployeeBenefitsByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByEmployee_ID)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByEmployee_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayJournalSumbyPayrollId(Session session, int payrollId)
        {
            return session.ExecuteSproc("GetPayJournalSumbyPayrollId", new OperandValue(payrollId));
        }

        public static System.Collections.Generic.ICollection<GetPayJournalSumbyPayrollId> ExecGetPayJournalSumbyPayrollIdIntoObjects(Session session, int payrollId)
        {
            return session.GetObjectsFromSproc<GetPayJournalSumbyPayrollId>("GetPayJournalSumbyPayrollId", new OperandValue(payrollId));
        }

        public static XPDataView ExecGetPayJournalSumbyPayrollIdIntoDataView(Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayJournalSumbyPayrollId", new OperandValue(payrollId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayJournalSumbyPayrollId)), sprocData);
        }
        public static void ExecGetPayJournalSumbyPayrollIdIntoDataView(XPDataView dataView, Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayJournalSumbyPayrollId", new OperandValue(payrollId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayJournalSumbyPayrollId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetManhourByEmployee_IDAndPayroll_IDAndIncome_ID(Session session, int employee_ID, int payroll_ID, string income_ID)
        {
            return session.ExecuteSproc("GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID), new OperandValue(income_ID));
        }

        public static System.Collections.Generic.ICollection<GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID> ExecGetManhourByEmployee_IDAndPayroll_IDAndIncome_IDIntoObjects(Session session, int employee_ID, int payroll_ID, string income_ID)
        {
            return session.GetObjectsFromSproc<GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID>("GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID), new OperandValue(income_ID));
        }

        public static XPDataView ExecGetManhourByEmployee_IDAndPayroll_IDAndIncome_IDIntoDataView(Session session, int employee_ID, int payroll_ID, string income_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID), new OperandValue(income_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID)), sprocData);
        }
        public static void ExecGetManhourByEmployee_IDAndPayroll_IDAndIncome_IDIntoDataView(XPDataView dataView, Session session, int employee_ID, int payroll_ID, string income_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID), new OperandValue(income_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetManhourByEmployee_IDAndPayroll_IDAndIncome_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetManhourByEmployee_IDAndPayroll_ID(Session session, int employee_ID, int payroll_ID)
        {
            return session.ExecuteSproc("GetManhourByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
        }

        public static System.Collections.Generic.ICollection<GetManhourByEmployee_IDAndPayroll_ID> ExecGetManhourByEmployee_IDAndPayroll_IDIntoObjects(Session session, int employee_ID, int payroll_ID)
        {
            return session.GetObjectsFromSproc<GetManhourByEmployee_IDAndPayroll_ID>("GetManhourByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
        }

        public static XPDataView ExecGetManhourByEmployee_IDAndPayroll_IDIntoDataView(Session session, int employee_ID, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetManhourByEmployee_IDAndPayroll_ID)), sprocData);
        }
        public static void ExecGetManhourByEmployee_IDAndPayroll_IDIntoDataView(XPDataView dataView, Session session, int employee_ID, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetManhourByEmployee_IDAndPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromTaxCode(Session session)
        {
            return session.ExecuteSproc("GetAllFromTaxCode");
        }

        //public static System.Collections.Generic.ICollection<TaxCode> ExecGetAllFromTaxCodeIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<TaxCode>("GetAllFromTaxCode");
        //}

        //public static XPDataView ExecGetAllFromTaxCodeIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromTaxCode");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(TaxCode)), sprocData);
        //}
        //public static void ExecGetAllFromTaxCodeIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromTaxCode");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(TaxCode)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionByOfficeCodeAndDeductionId(Session session, char OfficeCode, string DeductionId)
        {
            return session.ExecuteSproc("GetDeductionByOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(DeductionId));
        }

        public static System.Collections.Generic.ICollection<GetDeductionByOfficeCodeAndDeductionId> ExecGetDeductionByOfficeCodeAndDeductionIdIntoObjects(Session session, char OfficeCode, string DeductionId)
        {
            return session.GetObjectsFromSproc<GetDeductionByOfficeCodeAndDeductionId>("GetDeductionByOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(DeductionId));
        }

        public static XPDataView ExecGetDeductionByOfficeCodeAndDeductionIdIntoDataView(Session session, char OfficeCode, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(DeductionId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionByOfficeCodeAndDeductionId)), sprocData);
        }
        public static void ExecGetDeductionByOfficeCodeAndDeductionIdIntoDataView(XPDataView dataView, Session session, char OfficeCode, string DeductionId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionByOfficeCodeAndDeductionId", new OperandValue(OfficeCode), new OperandValue(DeductionId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionByOfficeCodeAndDeductionId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetTotalDeductionByEmployee_ID(Session session, int employee_ID)
        {
            return session.ExecuteSproc("GetTotalDeductionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static System.Collections.Generic.ICollection<GetTotalDeductionByEmployee_ID> ExecGetTotalDeductionByEmployee_IDIntoObjects(Session session, int employee_ID)
        {
            return session.GetObjectsFromSproc<GetTotalDeductionByEmployee_ID>("GetTotalDeductionByEmployee_ID", new OperandValue(employee_ID));
        }

        public static XPDataView ExecGetTotalDeductionByEmployee_IDIntoDataView(Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetTotalDeductionByEmployee_ID", new OperandValue(employee_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetTotalDeductionByEmployee_ID)), sprocData);
        }
        public static void ExecGetTotalDeductionByEmployee_IDIntoDataView(XPDataView dataView, Session session, int employee_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetTotalDeductionByEmployee_ID", new OperandValue(employee_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetTotalDeductionByEmployee_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetIncomeJournalViewByEmployeeIdAndPayrollId(Session session, int PayrollId, int EmployeeId)
        {
            return session.ExecuteSproc("GetIncomeJournalViewByEmployeeIdAndPayrollId", new OperandValue(PayrollId), new OperandValue(EmployeeId));
        }

        public static System.Collections.Generic.ICollection<GetIncomeJournalViewByEmployeeIdAndPayrollId> ExecGetIncomeJournalViewByEmployeeIdAndPayrollIdIntoObjects(Session session, int PayrollId, int EmployeeId)
        {
            return session.GetObjectsFromSproc<GetIncomeJournalViewByEmployeeIdAndPayrollId>("GetIncomeJournalViewByEmployeeIdAndPayrollId", new OperandValue(PayrollId), new OperandValue(EmployeeId));
        }

        public static XPDataView ExecGetIncomeJournalViewByEmployeeIdAndPayrollIdIntoDataView(Session session, int PayrollId, int EmployeeId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalViewByEmployeeIdAndPayrollId", new OperandValue(PayrollId), new OperandValue(EmployeeId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetIncomeJournalViewByEmployeeIdAndPayrollId)), sprocData);
        }
        public static void ExecGetIncomeJournalViewByEmployeeIdAndPayrollIdIntoDataView(XPDataView dataView, Session session, int PayrollId, int EmployeeId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetIncomeJournalViewByEmployeeIdAndPayrollId", new OperandValue(PayrollId), new OperandValue(EmployeeId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetIncomeJournalViewByEmployeeIdAndPayrollId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromGSIS(Session session)
        {
            return session.ExecuteSproc("GetAllFromGSIS");
        }

        public static System.Collections.Generic.ICollection<GSIS> ExecGetAllFromGSISIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<GSIS>("GetAllFromGSIS");
        }

        public static XPDataView ExecGetAllFromGSISIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromGSIS");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GSIS)), sprocData);
        }
        public static void ExecGetAllFromGSISIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromGSIS");
            dataView.PopulateProperties(session.GetClassInfo(typeof(GSIS)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetManhourDeductionByEmployee_IDAndPayroll_ID(Session session, int employee_Id, int payroll_Id)
        {
            return session.ExecuteSproc("GetManhourDeductionByEmployee_IDAndPayroll_ID", new OperandValue(employee_Id), new OperandValue(payroll_Id));
        }

        public static System.Collections.Generic.ICollection<GetManhourDeductionByEmployee_IDAndPayroll_ID> ExecGetManhourDeductionByEmployee_IDAndPayroll_IDIntoObjects(Session session, int employee_Id, int payroll_Id)
        {
            return session.GetObjectsFromSproc<GetManhourDeductionByEmployee_IDAndPayroll_ID>("GetManhourDeductionByEmployee_IDAndPayroll_ID", new OperandValue(employee_Id), new OperandValue(payroll_Id));
        }

        public static XPDataView ExecGetManhourDeductionByEmployee_IDAndPayroll_IDIntoDataView(Session session, int employee_Id, int payroll_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourDeductionByEmployee_IDAndPayroll_ID", new OperandValue(employee_Id), new OperandValue(payroll_Id));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetManhourDeductionByEmployee_IDAndPayroll_ID)), sprocData);
        }
        public static void ExecGetManhourDeductionByEmployee_IDAndPayroll_IDIntoDataView(XPDataView dataView, Session session, int employee_Id, int payroll_Id)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetManhourDeductionByEmployee_IDAndPayroll_ID", new OperandValue(employee_Id), new OperandValue(payroll_Id));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetManhourDeductionByEmployee_IDAndPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromDeduction(Session session)
        {
            return session.ExecuteSproc("GetAllFromDeduction");
        }

        public static System.Collections.Generic.ICollection<Deduction> ExecGetAllFromDeductionIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Deduction>("GetAllFromDeduction");
        }

        public static XPDataView ExecGetAllFromDeductionIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDeduction");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Deduction)), sprocData);
        }
        public static void ExecGetAllFromDeductionIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDeduction");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Deduction)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollPeriodByPeriod(Session session, DateTime period)
        {
            return session.ExecuteSproc("GetPayrollPeriodByPeriod", new OperandValue(period));
        }

        public static System.Collections.Generic.ICollection<GetPayrollPeriodByPeriod> ExecGetPayrollPeriodByPeriodIntoObjects(Session session, DateTime period)
        {
            return session.GetObjectsFromSproc<GetPayrollPeriodByPeriod>("GetPayrollPeriodByPeriod", new OperandValue(period));
        }

        public static XPDataView ExecGetPayrollPeriodByPeriodIntoDataView(Session session, DateTime period)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollPeriodByPeriod", new OperandValue(period));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollPeriodByPeriod)), sprocData);
        }
        public static void ExecGetPayrollPeriodByPeriodIntoDataView(XPDataView dataView, Session session, DateTime period)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollPeriodByPeriod", new OperandValue(period));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollPeriodByPeriod)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionJournalViewByEmployeeIdAndPayrollId(Session session, int EmployeeId, int PayrollId)
        {
            return session.ExecuteSproc("GetDeductionJournalViewByEmployeeIdAndPayrollId", new OperandValue(EmployeeId), new OperandValue(PayrollId));
        }

        public static System.Collections.Generic.ICollection<GetDeductionJournalViewByEmployeeIdAndPayrollId> ExecGetDeductionJournalViewByEmployeeIdAndPayrollIdIntoObjects(Session session, int EmployeeId, int PayrollId)
        {
            return session.GetObjectsFromSproc<GetDeductionJournalViewByEmployeeIdAndPayrollId>("GetDeductionJournalViewByEmployeeIdAndPayrollId", new OperandValue(EmployeeId), new OperandValue(PayrollId));
        }

        public static XPDataView ExecGetDeductionJournalViewByEmployeeIdAndPayrollIdIntoDataView(Session session, int EmployeeId, int PayrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalViewByEmployeeIdAndPayrollId", new OperandValue(EmployeeId), new OperandValue(PayrollId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionJournalViewByEmployeeIdAndPayrollId)), sprocData);
        }
        public static void ExecGetDeductionJournalViewByEmployeeIdAndPayrollIdIntoDataView(XPDataView dataView, Session session, int EmployeeId, int PayrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionJournalViewByEmployeeIdAndPayrollId", new OperandValue(EmployeeId), new OperandValue(PayrollId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionJournalViewByEmployeeIdAndPayrollId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromEmployee(Session session)
        {
            return session.ExecuteSproc("GetAllFromEmployee");
        }

        //public static System.Collections.Generic.ICollection<Employee> ExecGetAllFromEmployeeIntoObjects(Session session)
        //{
        //    return session.GetObjectsFromSproc<Employee>("GetAllFromEmployee");
        //}

        //public static XPDataView ExecGetAllFromEmployeeIntoDataView(Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromEmployee");
        //    return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Employee)), sprocData);
        //}

        //public static void ExecGetAllFromEmployeeIntoDataView(XPDataView dataView, Session session)
        //{
        //    DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromEmployee");
        //    dataView.PopulateProperties(session.GetClassInfo(typeof(Employee)));
        //    dataView.LoadData(sprocData);
        //}

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollSessionViewByProcessedFlag(Session session, bool IsProcessed)
        {
            return session.ExecuteSproc("GetPayrollSessionViewByProcessedFlag", new OperandValue(IsProcessed));
        }

        public static System.Collections.Generic.ICollection<GetPayrollSessionViewByProcessedFlag> ExecGetPayrollSessionViewByProcessedFlagIntoObjects(Session session, bool IsProcessed)
        {
            return session.GetObjectsFromSproc<GetPayrollSessionViewByProcessedFlag>("GetPayrollSessionViewByProcessedFlag", new OperandValue(IsProcessed));
        }

        public static XPDataView ExecGetPayrollSessionViewByProcessedFlagIntoDataView(Session session, bool IsProcessed)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionViewByProcessedFlag", new OperandValue(IsProcessed));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollSessionViewByProcessedFlag)), sprocData);
        }
        public static void ExecGetPayrollSessionViewByProcessedFlagIntoDataView(XPDataView dataView, Session session, bool IsProcessed)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollSessionViewByProcessedFlag", new OperandValue(IsProcessed));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollSessionViewByProcessedFlag)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromDeductionSetup(Session session)
        {
            return session.ExecuteSproc("GetAllFromDeductionSetup");
        }

        public static System.Collections.Generic.ICollection<DeductionSetup> ExecGetAllFromDeductionSetupIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<DeductionSetup>("GetAllFromDeductionSetup");
        }

        public static XPDataView ExecGetAllFromDeductionSetupIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDeductionSetup");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(DeductionSetup)), sprocData);
        }
        public static void ExecGetAllFromDeductionSetupIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDeductionSetup");
            dataView.PopulateProperties(session.GetClassInfo(typeof(DeductionSetup)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetSecurityLogByLogin_ID(Session session, string login_ID)
        {
            return session.ExecuteSproc("GetSecurityLogByLogin_ID", new OperandValue(login_ID));
        }

        public static System.Collections.Generic.ICollection<GetSecurityLogByLogin_ID> ExecGetSecurityLogByLogin_IDIntoObjects(Session session, string login_ID)
        {
            return session.GetObjectsFromSproc<GetSecurityLogByLogin_ID>("GetSecurityLogByLogin_ID", new OperandValue(login_ID));
        }

        public static XPDataView ExecGetSecurityLogByLogin_IDIntoDataView(Session session, string login_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityLogByLogin_ID", new OperandValue(login_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetSecurityLogByLogin_ID)), sprocData);
        }
        public static void ExecGetSecurityLogByLogin_IDIntoDataView(XPDataView dataView, Session session, string login_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetSecurityLogByLogin_ID", new OperandValue(login_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetSecurityLogByLogin_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByEmploymentStatusAndDivisionCode(Session session, string employmentStatus, string divisionCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndDivisionCode", new OperandValue(employmentStatus), new OperandValue(divisionCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByEmploymentStatusAndDivisionCode> ExecGetEmployeeBenefitsByEmploymentStatusAndDivisionCodeIntoObjects(Session session, string employmentStatus, string divisionCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByEmploymentStatusAndDivisionCode>("GetEmployeeBenefitsByEmploymentStatusAndDivisionCode", new OperandValue(employmentStatus), new OperandValue(divisionCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByEmploymentStatusAndDivisionCodeIntoDataView(Session session, string employmentStatus, string divisionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndDivisionCode", new OperandValue(employmentStatus), new OperandValue(divisionCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndDivisionCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByEmploymentStatusAndDivisionCodeIntoDataView(XPDataView dataView, Session session, string employmentStatus, string divisionCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByEmploymentStatusAndDivisionCode", new OperandValue(employmentStatus), new OperandValue(divisionCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByEmploymentStatusAndDivisionCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByPayTypeAndOfficeCode(Session session, string payType, char officeCode)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndOfficeCode", new OperandValue(payType), new OperandValue(officeCode));
        }

        public static System.Collections.Generic.ICollection<GetEmployeeBenefitsByPayTypeAndOfficeCode> ExecGetEmployeeBenefitsByPayTypeAndOfficeCodeIntoObjects(Session session, string payType, char officeCode)
        {
            return session.GetObjectsFromSproc<GetEmployeeBenefitsByPayTypeAndOfficeCode>("GetEmployeeBenefitsByPayTypeAndOfficeCode", new OperandValue(payType), new OperandValue(officeCode));
        }

        public static XPDataView ExecGetEmployeeBenefitsByPayTypeAndOfficeCodeIntoDataView(Session session, string payType, char officeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndOfficeCode", new OperandValue(payType), new OperandValue(officeCode));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndOfficeCode)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByPayTypeAndOfficeCodeIntoDataView(XPDataView dataView, Session session, string payType, char officeCode)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayTypeAndOfficeCode", new OperandValue(payType), new OperandValue(officeCode));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetEmployeeBenefitsByPayTypeAndOfficeCode)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromDivision(Session session)
        {
            return session.ExecuteSproc("GetAllFromDivision");
        }

        public static System.Collections.Generic.ICollection<Division> ExecGetAllFromDivisionIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<Division>("GetAllFromDivision");
        }

        public static XPDataView ExecGetAllFromDivisionIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDivision");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(Division)), sprocData);
        }
        public static void ExecGetAllFromDivisionIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDivision");
            dataView.PopulateProperties(session.GetClassInfo(typeof(Division)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetDeductionSetupByDeduction_ID(Session session, string deduction_ID)
        {
            return session.ExecuteSproc("GetDeductionSetupByDeduction_ID", new OperandValue(deduction_ID));
        }

        public static System.Collections.Generic.ICollection<GetDeductionSetupByDeduction_ID> ExecGetDeductionSetupByDeduction_IDIntoObjects(Session session, string deduction_ID)
        {
            return session.GetObjectsFromSproc<GetDeductionSetupByDeduction_ID>("GetDeductionSetupByDeduction_ID", new OperandValue(deduction_ID));
        }

        public static XPDataView ExecGetDeductionSetupByDeduction_IDIntoDataView(Session session, string deduction_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionSetupByDeduction_ID", new OperandValue(deduction_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetDeductionSetupByDeduction_ID)), sprocData);
        }
        public static void ExecGetDeductionSetupByDeduction_IDIntoDataView(XPDataView dataView, Session session, string deduction_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetDeductionSetupByDeduction_ID", new OperandValue(deduction_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetDeductionSetupByDeduction_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollJournalByEmployee_IDAndPayroll_ID(Session session, int employee_ID, int payroll_ID)
        {
            return session.ExecuteSproc("GetPayrollJournalByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
        }

        public static System.Collections.Generic.ICollection<GetPayrollJournalByEmployee_IDAndPayroll_ID> ExecGetPayrollJournalByEmployee_IDAndPayroll_IDIntoObjects(Session session, int employee_ID, int payroll_ID)
        {
            return session.GetObjectsFromSproc<GetPayrollJournalByEmployee_IDAndPayroll_ID>("GetPayrollJournalByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
        }

        public static XPDataView ExecGetPayrollJournalByEmployee_IDAndPayroll_IDIntoDataView(Session session, int employee_ID, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollJournalByEmployee_IDAndPayroll_ID)), sprocData);
        }
        public static void ExecGetPayrollJournalByEmployee_IDAndPayroll_IDIntoDataView(XPDataView dataView, Session session, int employee_ID, int payroll_ID)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalByEmployee_IDAndPayroll_ID", new OperandValue(employee_ID), new OperandValue(payroll_ID));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollJournalByEmployee_IDAndPayroll_ID)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetPayrollJournalViewByPayrollId(Session session, int payrollId)
        {
            return session.ExecuteSproc("GetPayrollJournalViewByPayrollId", new OperandValue(payrollId));
        }

        public static System.Collections.Generic.ICollection<GetPayrollJournalViewByPayrollId> ExecGetPayrollJournalViewByPayrollIdIntoObjects(Session session, int payrollId)
        {
            return session.GetObjectsFromSproc<GetPayrollJournalViewByPayrollId>("GetPayrollJournalViewByPayrollId", new OperandValue(payrollId));
        }

        public static XPDataView ExecGetPayrollJournalViewByPayrollIdIntoDataView(Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalViewByPayrollId", new OperandValue(payrollId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(GetPayrollJournalViewByPayrollId)), sprocData);
        }
        public static void ExecGetPayrollJournalViewByPayrollIdIntoDataView(XPDataView dataView, Session session, int payrollId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetPayrollJournalViewByPayrollId", new OperandValue(payrollId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(GetPayrollJournalViewByPayrollId)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromDeductionJournal(Session session)
        {
            return session.ExecuteSproc("GetAllFromDeductionJournal");
        }

        public static System.Collections.Generic.ICollection<DeductionJournal> ExecGetAllFromDeductionJournalIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<DeductionJournal>("GetAllFromDeductionJournal");
        }

        public static XPDataView ExecGetAllFromDeductionJournalIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDeductionJournal");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(DeductionJournal)), sprocData);
        }
        public static void ExecGetAllFromDeductionJournalIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromDeductionJournal");
            dataView.PopulateProperties(session.GetClassInfo(typeof(DeductionJournal)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetAllFromJobPosition(Session session)
        {
            return session.ExecuteSproc("GetAllFromJobPosition");
        }

        public static System.Collections.Generic.ICollection<JobPosition> ExecGetAllFromJobPositionIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<JobPosition>("GetAllFromJobPosition");
        }

        public static XPDataView ExecGetAllFromJobPositionIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromJobPosition");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(JobPosition)), sprocData);
        }
        public static void ExecGetAllFromJobPositionIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetAllFromJobPosition");
            dataView.PopulateProperties(session.GetClassInfo(typeof(JobPosition)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData ExecGetEmployeeBenefitsByPayType(Session session, string payType)
        {
            return session.ExecuteSproc("GetEmployeeBenefitsByPayType", new OperandValue(payType));
        }

        public static System.Collections.Generic.ICollection<EmployeeBenefits> ExecGetEmployeeBenefitsByPayTypeIntoObjects(Session session, string payType)
        {
            return session.GetObjectsFromSproc<EmployeeBenefits>("GetEmployeeBenefitsByPayType", new OperandValue(payType));
        }

        public static XPDataView ExecGetEmployeeBenefitsByPayTypeIntoDataView(Session session, string payType)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayType", new OperandValue(payType));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeBenefits)), sprocData);
        }
        public static void ExecGetEmployeeBenefitsByPayTypeIntoDataView(XPDataView dataView, Session session, string payType)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetEmployeeBenefitsByPayType", new OperandValue(payType));
            dataView.PopulateProperties(session.GetClassInfo(typeof(EmployeeBenefits)));
            dataView.LoadData(sprocData);
        }
    }
    #endregion

}
