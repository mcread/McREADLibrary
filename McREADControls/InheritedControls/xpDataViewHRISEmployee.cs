using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Controls.InheritedControls
{
   public  class xpDataViewHRISEmployee : DevExpress.Xpo.XPDataView
    {

        public xpDataViewHRISEmployee()
        {
            // InitializeComponent();
            LoadProperties();
        }

        public void LoadProperties()
        {
            if (!this.IsInDesignMode())
            {
                this.Properties.Clear();
                this.PopulateProperties();
              //  this.PopulateProperties(new Session().GetClassInfo(typeof(HRIS_Employee)));
            }
        }

        

        public void LoadDataByECode(int eCode, DevExpress.Xpo.Session session = null)
        {
            if (session == null)
                session = DevExpress.Xpo.XpoDefault.Session;
            try
            {

                string strSQL = "SELECT[Ecode] as Employee_Id,[LastName],[FirstName],[MiddleName],[Suffix],[OfficeCode],[Office]";
                strSQL += ",[PostCode] as JobPositionCode,[PositionTitle],[Status] as JobStatus,[Grade],[Step],[Salary],[Term],[DateHired],[DateOut],[Remarks],";
                strSQL += " CAST(  CASE WHEN isnull([DateOut], DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0)) >= DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0) THEN 1 ELSE 0  END AS bit) as IsActive";
                strSQL += " FROM[dbo].[EmployeeView] WHERE Ecode=" + eCode;

                var emps = session.ExecuteQuery(strSQL); //, new OperandValue(eCode));
                if (emps != null)
                    this.LoadData(emps);
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return;
        }

        public  void LoadAllHRISEmployee( DevExpress.Xpo.Session session = null)
        {
           // EmployeeView Emp = new EmployeeView();
            if (session == null)
                session = DevExpress.Xpo.XpoDefault.Session;
            try
            {
                string strSQL = "SELECT[Ecode] as Employee_Id,[LastName],[FirstName],[MiddleName],[Suffix] as NameSuffix,[OfficeCode],[Office]";
                strSQL += ",[PostCode] as JobPositionCode,[PositionTitle] as Designation,[Status] as JobStatus,[Grade],[Step],[Salary],[Term],[DateHired],[DateOut],[Remarks]";
                strSQL += " CAST(  CASE WHEN isnull([DateOut], DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0)) >= DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0) THEN 1 ELSE 0  END AS bit) as IsActive";
                strSQL += " FROM[dbo].[EmployeeView]";
                //System.Collections.Generic.ICollection<EmployeeNames>
                var emps = session.ExecuteQuery(strSQL); //, new OperandValue(eCode));
                if (emps != null)
                    this.LoadData(emps);            

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return;
        }



        private void PopulateProperties()
        {
            // 
            // xpDataView2
            // 

            DevExpress.Xpo.DataViewProperty dataViewProperty8 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty9 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty10 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty11 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty12 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty13 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty14 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty15 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty16 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty17 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty18 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty19 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty20 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty21 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty22 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty23 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty24 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty25 = new DevExpress.Xpo.DataViewProperty();


            dataViewProperty8.Name = "Employee_Id";
            dataViewProperty8.ValueType = typeof(int);
            dataViewProperty9.Name = "LastName";
            dataViewProperty9.ValueType = typeof(string);
            dataViewProperty10.Name = "FirstName";
            dataViewProperty10.ValueType = typeof(string);
            dataViewProperty11.Name = "MiddleName";
            dataViewProperty11.ValueType = typeof(string);
            dataViewProperty12.Name = "NameSuffix";
            dataViewProperty12.ValueType = typeof(string);
            dataViewProperty13.Name = "OfficeCode";
            dataViewProperty13.ValueType = typeof(string);
            dataViewProperty14.Name = "Office";
            dataViewProperty14.ValueType = typeof(string);
            dataViewProperty15.Name = "JobPositionCode";
            dataViewProperty15.ValueType = typeof(int);
            dataViewProperty16.Name = "Designation";
            dataViewProperty16.ValueType = typeof(string);
            dataViewProperty17.Name = "JobStatus";
            dataViewProperty17.ValueType = typeof(string);
            dataViewProperty18.Name = "Grade";
            dataViewProperty18.ValueType = typeof(short);
            dataViewProperty19.Name = "Step";
            dataViewProperty19.ValueType = typeof(short);
            dataViewProperty20.Name = "Salary";
            dataViewProperty20.ValueType = typeof(double);
            dataViewProperty21.Name = "Term";
            dataViewProperty21.ValueType = typeof(string);
            dataViewProperty22.Name = "DateHired";
            dataViewProperty22.ValueType = typeof(System.DateTime);
            dataViewProperty23.Name = "DateOut";
            dataViewProperty23.ValueType = typeof(System.DateTime);
            dataViewProperty24.Name = "Remarks";
            dataViewProperty24.ValueType = typeof(string);
            dataViewProperty25.Name = "IsActive";
            dataViewProperty25.ValueType = typeof(bool);
            this.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty8,
            dataViewProperty9,
            dataViewProperty10,
            dataViewProperty11,
            dataViewProperty12,
            dataViewProperty13,
            dataViewProperty14,
            dataViewProperty15,
            dataViewProperty16,
            dataViewProperty17,
            dataViewProperty18,
            dataViewProperty19,
            dataViewProperty20,
            dataViewProperty21,
            dataViewProperty22,
            dataViewProperty23,
            dataViewProperty24,
            dataViewProperty25});

        }
    }
}
