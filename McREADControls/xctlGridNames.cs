using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Timekeeping;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraSplashScreen;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlGridNames : DevExpress.XtraEditors.XtraUserControl
    {
        //private Enterprise.Controls.ServiceReferencePayroll.EmployeeNamesRequest employeeNamesRequest;
        //private Enterprise.Controls.ServiceReferencePayroll.EmployeeNamesResponse employeeNamesResponse;
        //private Enterprise.Controls.ServiceReferencePayroll.PayrollServiceClient PayService = new Enterprise.Controls.ServiceReferencePayroll.PayrollServiceClient();
     
        public int CompanyId
        {
            get;
            set;
        }

        public string OfficeCode
        { get; set; }

        public XPCollection DataSource
        {
            get;
            set;
        }

        public int DeviceDeptId
        {
            get;
            set;
        }

        public int DepartmentId
        {
            get;
            set;
        }

        public int DivisionId
        {
            get;
            set;
        }

        public int SectionId
        {
            get;
            set;
        }
        public XPCollection<Timekeeping_User> SelectedUser
        {
            get; set;

        }

        public int HostBranchId
        {
            get;
            set;
        }
        public bool IsSourceFromHRIS
        {
            get;
            set;
        }
        public DataViewRecord UserDataViewRecord
        {
            get;
            set;
        }

        public bool IsFaceOnly
        {
            get;
            set;
        }

        public bool IsCardOnly
        {
            get;
            set;
        }
        public bool IsFingerOnly
        {
            get;
            set;
        }

        public Session session;

        public void AppendToSelectedUsers(XPCollection userList)
        {
            if (SelectedUser == null)
                SelectedUser = new XPCollection<Timekeeping_User>(session, false);
            //else
            //{
            //    SelectedEmployees = null;
            //    SelectedEmployees = new XPCollection<Employee>(session, false);
            //}
            if (userList.Count > 0)
            {
                foreach (Timekeeping_User user in userList)
                {
                    SelectedUser.Add(user);

                }
            }

        }

        public void GetSelectedUsers()
        {
            int[] selectedRows = this.gridView1.GetSelectedRows();
            if (SelectedUser == null)
                SelectedUser = new XPCollection<Timekeeping_User>(session, false);
            else
            {
                SelectedUser = null;
                SelectedUser = new XPCollection<Timekeeping_User>(session, false);
            }
            for (int i = 0; i < selectedRows.Length; i++)
            {
                DataViewRecord xpDataViewRow = gridView1.GetRow(selectedRows[i]) as DataViewRecord;
                if (xpDataViewRow != null)
                {
                    int userId = Convert.ToInt32(xpDataViewRow["User_Id"]);
                    // Enterprise.Types.Generated.XPO.Timekeeping.Employee drv = gridView1.GetRow(selectedRows[i]) as Enterprise.Types.Generated.XPO.Timekeeping.Employee;
                    Timekeeping_User deviceUser = Timekeeping_User.GetByUserId(userId, session:session);
                    if (deviceUser != null)
                    {
                        SelectedUser.Add(deviceUser);
                    }
                    xpDataViewRow = null;
                }
            }
        }
        public xctlGridNames()
        {
            InitializeComponent();
            this.gridControl1.SetDefaultOptions(this, this.gridView1);
            this.session = new Session();
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnEmployeeSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnEmployeeSelectedEventHandler OnEmployeeSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnEmployeeSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnEmployeeSelectedEvent != null)
                OnEmployeeSelectedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnDeviceUserSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDeviceUserSelectedEventHandler OnDeviceUserSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDeviceUserSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDeviceUserSelectedEvent != null)
                OnDeviceUserSelectedEvent(this, new EventArgs());
        }




        public void GetNamesByDeviceDeptId()
        {
            this.gridControl1.DataSource = Timekeeping_User.GetByDeviceDeptId(DeviceDeptId);
        }


        public void GetNamesByDepartmentId()
        {
            this.gridControl1.DataSource = Timekeeping_User.GetByDepartmentId(DepartmentId);
        }


        public Timekeeping_User UserSelected;
        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (this.gridControl1.MainView is GridView)
                this.UserDataViewRecord = this.gridView1.GetFocusedRow() as DataViewRecord;
            else if (this.gridControl1.MainView is DevExpress.XtraGrid.Views.WinExplorer.WinExplorerView)
                this.UserDataViewRecord = this.winExplorerView1.GetFocusedRow() as DataViewRecord;
            if (this.UserDataViewRecord != null)
            {
                UserSelected = Timekeeping_User.GetByUserId(Convert.ToInt32(UserDataViewRecord["User_Id"]));
                if (UserSelected != null)
                    RaiseOnDeviceUserSelectedEvent();
            }
        }

        public void FillFromHRIS()
        {
            if (Enterprise.Controls.Globals.DataSessions.SessionHRIS != null)
                if (this.OfficeCode.Trim()=="")
                    this.xpDataViewUsers.LoadData(EmployeeView.GetAllUsers(Enterprise.Controls.Globals.DataSessions.SessionHRIS));
                else
                    this.xpDataViewUsers.LoadData(EmployeeView.GetUsersByOfficeCode(this.OfficeCode, Enterprise.Controls.Globals.DataSessions.SessionHRIS));
            else
                this.xpDataViewUsers.LoadData(EmployeeView.GetUsersByOfficeCode(this.OfficeCode));
        }

        public void UpdateActiveStatus()
        {
            //
            SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
            SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
            SplashScreenManager.Default.SetWaitFormCaption("Updating...");
            SplashScreenManager.Default.SetWaitFormDescription("Updating Active Status ...");

            FillFromHRIS();
            foreach (DataViewRecord dvr in this.xpDataViewUsers)
            {
                SplashScreenManager.Default.SetWaitFormDescription("Updating user : " + dvr["UserName"].ToString().Trim() + "...");

                Timekeeping_User user = Timekeeping_User.GetByUserId(Convert.ToInt32(dvr["User_Id"]));
                if (user != null)
                {
                    user.DateHired = Convert.ToDateTime(dvr["DateHired"]);
                    user.DateOut = Convert.ToDateTime(dvr["DateOut"]);
                    if (user.IsActive != Convert.ToBoolean(dvr["IsActive"]))
                    {
                        user.IsActive = Convert.ToBoolean(dvr["IsActive"]);

                    }
                    user.Save();
                }
            } 
            DevExpress.XtraSplashScreen.SplashScreenManager.CloseForm(false);
        }

        public void FillUsersByDeviceDeptId()
        {
            //   this.colDateOut.Visible = false;
            if (this.OfficeCode.Trim() != "")
            {
                string officeCode = this.OfficeCode.Trim();
                this.xpDataViewUsers.WhereClause = $"Officecode='{officeCode}'";
                this.xpDataViewUsers.LoadData();// Timekeeping_User.GetUsersByDeviceDeptId(this.DeviceDeptId,this.IsFaceOnly,this.IsCardOnly ));

                //  if (this.xpDataView1.Properties.Count==0)
                //  {
                //      McREAD.Utilities.Database.CFunctions.PopulateProperties(this.xpDataView1, McREAD.Utilities.Database.CFunctions.GetViewSchema("DeviceUsersView", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
                //      this.gridControl1.DataSource = this.xpDataView1;
                //  }
                //  string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields2(ref this.xpDataView1, sourceTableOrView: McREAD.Utilities.Database.CFunctions.GetTableSchema("DeviceUsersView", sqlConn: Globals.DefaultSqlConnection)) + " FROM DeviceUsersView ";

                ////  if (WhereClause != null)
                //      strSQL += " WHERE " + this.xpDataViewUsers.WhereClause;

                // // if (this.session == null)
                //   var  session = new Session();

                //  var data = session.ExecuteQuery(strSQL);

                //  this.xpDataView1.LoadData(data);

            }
            else
            {
                this.xpDataViewUsers.WhereClause = "";
                this.xpDataViewUsers.LoadData(); // Timekeeping_User.GetUsersByDeviceDeptId(0, this.IsFaceOnly, IsCardOnly));
            }
        }



        public void FillUsersByCompanyId()
        {
            //   this.colDateOut.Visible = false;
            //if (this.OfficeCode.Trim() != "")
            this.xpDataViewUsers.WhereClause = " CompanyId=" + this.CompanyId;

            this.xpDataViewUsers.LoadData();// (_Timekeeping_User.GetUsersByCompanyId(this.CompanyId, this.IsFaceOnly, this.IsCardOnly)); ;
            // else
            //   this.xpDataView1.LoadData(Timekeeping_User.GetUsersByCompanyId(0, this.IsFaceOnly, IsCardOnly));

        }


        public void FillUsersByDepartmentId()
        {
            //   this.colDateOut.Visible = false;
            //if (this.OfficeCode.Trim() != "")
                this.xpDataViewUsers.LoadData(Timekeeping_User.GetUsersByDepartmentId(this.DepartmentId, this.IsFaceOnly, this.IsCardOnly));
            // else
            //   this.xpDataView1.LoadData(Timekeeping_User.GetUsersByDepartmentId(0, this.IsFaceOnly, IsCardOnly));
            this.xpDataViewUsers.WhereClause = " DepartmentId=" + this.DepartmentId;

            this.xpDataViewUsers.LoadData();
        }

        public void FillUsersByDivisionId()
        {
            //   this.colDateOut.Visible = false;
            //if (this.OfficeCode.Trim() != "")
            this.xpDataViewUsers.WhereClause = " DivisionId=" + this.DivisionId;

            this.xpDataViewUsers.LoadData();// (_Timekeeping_User.GetUsersByDivisionId(this.DivisionId, this.IsFaceOnly, this.IsCardOnly)); ;
            // else
            //   this.xpDataView1.LoadData(Timekeeping_User.GetUsersByDivisionId(0, this.IsFaceOnly, IsCardOnly));

        }


        public void FillUsersBySectionId()
        {
            //   this.colDateOut.Visible = false;
            //if (this.OfficeCode.Trim() != "")
           // this.xpDataViewUsers.LoadData(Timekeeping_User.GetUsersBySectionId(this.SectionId, this.IsFaceOnly, this.IsCardOnly));
            // else
            //   this.xpDataView1.LoadData(Timekeeping_User.GetUsersBySectionId(0, this.IsFaceOnly, IsCardOnly));
            this.xpDataViewUsers.WhereClause = " SectionId=" + this.SectionId;

            this.xpDataViewUsers.LoadData();
        }

        public void FillUsersByHostBranchId()
        {
            //   this.colDateOut.Visible = false;
            //if (this.OfficeCode.Trim() != "")
            // this.xpDataViewUsers.LoadData(Timekeeping_User.GetUsersByHostBranchId(this.HostBranchId, this.IsFaceOnly, this.IsCardOnly));
            // else
            //   this.xpDataView1.LoadData(Timekeeping_User.GetUsersByHostBranchId(0, this.IsFaceOnly, IsCardOnly));
            this.xpDataViewUsers.WhereClause = " HostBranchId=" + this.HostBranchId;

            this.xpDataViewUsers.LoadData();
        }

        public void FillAllUsers()
        {
            string strSQL = McREAD.Utilities.Database.CFunctions.GetViewDefinition(sqlConnection: Enterprise.Controls.Globals.DefaultSqlConnection, viewName: "DeviceUsersView");
          
            this.xpDataViewUsers.LoadData();
        }


        public void ReadUsersFromDevice(int machineId)
        {
            this.xpDataViewUsers.LoadData(Timekeeping_User.GetUserByMachineId(machineId));
        }


        public void RestoreLayout(string formName,bool isRestoreFromCommon = false)
        {
            this.gridView1.RestoreLayout(formName + this.Name, IsRestoreFromCommon: isRestoreFromCommon);
        }

     public void DeleteLayout()
        {
            McREAD.Utilities.CFunctions.DeleteLayoutFromXML(this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }
        public void SaveLayout(string formName,bool isSaveToCommon = false)
        {
            this.gridView1.SaveLayout(formName+this.Name, IsSaveToCommon: isSaveToCommon);
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(formName+this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: isSaveToCommon);
        }
        public void SaveAppearanceLayout(bool isSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: isSaveToCommon);
        }

        public void RestoreAppearanceLayout(bool isRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: isRestoreFromCommon);
        }

        public void SavePrintAppearance(bool isSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: isSaveToCommon);

        }
        public void RestorePrintAppearance(bool isRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: isRestoreFromCommon);

        }

        public void RestoreDefaultLayout()
        {
            this.gridView1.ResetGridView();
        }

        private void gridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            GridView View = sender as GridView;
            if (e.RowHandle >= 0)
            {
                float currentHeaderSize = gridView1.Appearance.HeaderPanel.Font.Size;
                float currentRowSize = gridView1.Appearance.Row.Font.Size;
                float currentFocusedRowSize = gridView1.Appearance.FocusedRow.Font.Size;

                //if (IsGrow)
                //{
                //    currentRowSize += 1.0F;
                //    currentHeaderSize += 1.0F;
                //    currentFocusedRowSize += 1.0F;
                //}
                //else
                //{
                //    currentRowSize -= 1.0F;
                //    currentHeaderSize -= 1.0F;
                //    currentFocusedRowSize -= 1.0F;
                //}

                Font headerFont = gridView1.Appearance.HeaderPanel.Font;
                Font rowFont = gridView1.Appearance.Row.Font;
                Font focusedFont = gridView1.Appearance.FocusedRow.Font;

                int enrollNumber = Convert.ToInt32(View.GetRowCellValue(e.RowHandle, View.Columns["EnrollNumber"]));
                bool isActive = Convert.ToBoolean(View.GetRowCellValue(e.RowHandle, View.Columns["IsActive"]));
                if (Convert.ToBoolean(!isActive))
                    e.Appearance.Font = new Font(rowFont.Name, currentHeaderSize,  FontStyle.Strikeout , rowFont.Unit);

                //if (Convert.ToBoolean(isOnLine))
               // e.Appearance.BackColor = Color.LawnGreen;

            }
        }

        public void UpdateSelectedUserInfo()
        {
            int[] selectedRows = this.gridView1.GetSelectedRows();
         
            for (int i = 0; i < selectedRows.Length; i++)
            {
                DataViewRecord xpDataViewRow = gridView1.GetRow(selectedRows[i]) as DataViewRecord;
                Enterprise.Controls.InheritedControls.xpDataViewHRISEmployee xpd = new InheritedControls.xpDataViewHRISEmployee();
                xpd.LoadDataByECode((int)xpDataViewRow["User_Id"], Enterprise.Controls.Globals.DataSessions.SessionHRIS);
                if (xpd.Count == 1)
                {
                    Timekeeping_User user = Timekeeping_User.GetByUserId((int)xpDataViewRow["User_Id"]);
                    if (user == null)
                    {
                        user = new Timekeeping_User();
                        user.User_Id = (int)xpDataViewRow["User_Id"];
                    }
                    UpdateUserInfo(user, xpd);

                    UpdateEmployee(user);
                }

            }
        }

        public void AppendSelectedUser(int UserId, Session session=null)
        {
            if (session == null)
                session = new Session();

            Enterprise.Controls.InheritedControls.xpDataViewHRISEmployee xpd = new InheritedControls.xpDataViewHRISEmployee();
            xpd.LoadDataByECode(UserId,session);
            if (xpd.Count == 1)
            {
               Timekeeping_User user = Timekeeping_User.GetByUserId(UserId);
                if (user == null)
                {
                    user = new Timekeeping_User();
                    user.User_Id = UserId;
                }

                UpdateUserInfo(user, xpd);

                UpdateEmployee(user);
            }

        }
   public void AppendSelectedUserFromFile(int UserId, Session session=null)
        {
            if (session == null)
                session = new Session();

            Enterprise.Controls.InheritedControls.xpDataViewHRISEmployee xpd = new InheritedControls.xpDataViewHRISEmployee();
            xpd.LoadDataByECode(UserId,session);
            if (xpd.Count == 1)
            {
                Timekeeping_User user = Timekeeping_User.GetByUserId(UserId);
                if (user == null)
                {
                    user = new Timekeeping_User();
                    user.User_Id = UserId;
                }

                UpdateUserInfo(user, xpd);

                UpdateEmployee(user);
            }

        }
        public void UpdateEmployee(Timekeeping_User user)
        {
            if (user != null)
                if (user.User_Id > 0)
                {
                    bool IsModified = false;
                    var drEmp = Enterprise.Types.Generated.XPO.Timekeeping.Employee_tk.GetByEmployeeId(user.User_Id);
                    if (drEmp == null)
                    {
                        drEmp = new Employee_tk();
                        drEmp.EmployeeId = user.User_Id;


                    }
                    if (drEmp.FirstName != user.FirstName)
                    {
                        drEmp.FirstName = user.FirstName;
                        IsModified = true;
                    }
                    if (drEmp.LastName != user.LastName)
                    {
                        drEmp.LastName = user.LastName;
                        IsModified = true;
                    }
                    if (drEmp.MiddleName != user.MiddleName)
                    {
                        drEmp.MiddleName = user.MiddleName;
                        IsModified = true;
                    }
                    if (drEmp.Suffix != user.NameSuffix)
                    {
                        drEmp.Suffix = user.NameSuffix;
                        IsModified = true;
                    }
                    if (drEmp.JobPositionCode != user.JobPositionCode)
                    {
                        drEmp.JobPositionCode = (int)user.JobPositionCode;
                        IsModified = true;
                    }
                    if (drEmp.JobStatus != user.JobStatus)
                    {
                        drEmp.JobStatus = user.JobStatus;
                        IsModified = true;
                    }

                    //drEmp.OfficeCode = user..OfficeCode;
                    //rEmp.BirthDate= user.DateAdded
                    if (IsModified)
                        drEmp.Save();


                    drEmp = null;

                }

        }
        public  static void UpdateUserInfo(Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User user,XPDataView xpd, Session session=null)
        {
            if (session == null)
                session = new Session();

            foreach (DataViewRecord emp in xpd)
            {
                user.Employee_Id = Convert.ToInt32(emp["Employee_Id"]);
                user.FirstName = emp["FirstName"].ToString();
                user.LastName = emp["LastName"].ToString();
                if (emp["NameSuffix"] != null)
                    user.NameSuffix = emp["NameSuffix"].ToString();
                if (emp["MiddleName"] != null)
                    user.MiddleName = emp["MiddleName"].ToString();
                user.JobPositionCode = (int)emp["JobPositionCode"];


                user.JobStatus = emp["JobStatus"].ToString();
                user.DateHired = Convert.ToDateTime(emp["DateHired"]);
                user.DateOut = Convert.ToDateTime(emp["DateOut"]);
                if (user.IsActive != Convert.ToBoolean(emp["IsActive"]))
                {
                    user.IsActive = Convert.ToBoolean(emp["IsActive"]);

                }
                //user.IsActive = Convert.ToBoolean(emp["IsActive"]);

                user.DateAdded = DateTime.Now;
                Office_tk ofc = Office_tk.GetByOfficeCode(emp["OfficeCode"].ToString());

                if (ofc != null)
                {
                    if (ofc.DeviceDeptId != 0)
                        user.DeviceDeptId = ofc.DeviceDeptId;
                }
                else
                {

                    string strSQL = "select top 1 DeviceDeptId from Office order by DeviceDeptId DESC";
                    var tbl = session.ExecuteScalar(strSQL);
                    strSQL = "SET IDENTITY_INSERT Office ON";
                    var result = session.ExecuteNonQuery(strSQL);
                    ofc = new Office_tk();
                    ofc.OfficeCode = emp["OfficeCode"].ToString();
                    ofc.OfficeName = emp["Office"].ToString();
                    ofc.DeviceDeptId = Convert.ToInt32(tbl)+1;
                    ofc.Save();
                    strSQL = "SET IDENTITY_INSERT Office OFF";
                    result = session.ExecuteNonQuery(strSQL);
                    ofc = Office_tk.GetByOfficeCode(emp["OfficeCode"].ToString());
                    user.DeviceDeptId = ofc.DeviceDeptId;
                }



                user.Save();
            }
        }

        private void winExplorerView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (this.gridControl1.MainView is GridView)
                this.UserDataViewRecord = this.gridView1.GetFocusedRow() as DataViewRecord;
            else if (this.gridControl1.MainView is DevExpress.XtraGrid.Views.WinExplorer.WinExplorerView)
                this.UserDataViewRecord = this.winExplorerView1.GetFocusedRow() as DataViewRecord;
            if (UserDataViewRecord != null)
            {
                UserSelected = Timekeeping_User.GetByUserId(Convert.ToInt32(UserDataViewRecord["User_Id"]));
                if (UserSelected != null)
                    RaiseOnDeviceUserSelectedEvent();
            }
        }

        public void SetGridView()
        {
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.PerformLayout();


        }

        public void SetExpTileView()
        {

            this.gridControl1.MainView = this.winExplorerView1;
            this.gridControl1.PerformLayout();

        }

        private void winExplorerView1_FocusedRowChanged_1(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (this.gridControl1.MainView is GridView)
                this.UserDataViewRecord = this.gridView1.GetFocusedRow() as DataViewRecord;
            else if (this.gridControl1.MainView is DevExpress.XtraGrid.Views.WinExplorer.WinExplorerView)
                this.UserDataViewRecord = this.winExplorerView1.GetFocusedRow() as DataViewRecord;
            if (this.UserDataViewRecord != null)
            {
                UserSelected = Timekeeping_User.GetByUserId(Convert.ToInt32(UserDataViewRecord["User_Id"]));
                if (UserSelected != null)
                    RaiseOnDeviceUserSelectedEvent();
            }
        }

        private void xctlGridNames_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.xpDataViewNames.Properties.Clear();
                this.xpDataViewUsers.Properties.Clear();
                ////System.Data.SqlClient.SqlConnection conn=null;
                ////if (Enterprise.Controls.Globals.ExternalDataSession!=null)
                ////{
                ////    conn = new System.Data.SqlClient.SqlConnection();
                ////    conn.ConnectionString = Enterprise.Controls.Globals.ExternalDataSession.Connection.ConnectionString;
                ////    conn.Open();
                ////}
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this.xpDataViewNames, McREAD.Utilities.Database.CFunctions.GetViewSchema("DeviceUsersView", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this.xpDataViewUsers, McREAD.Utilities.Database.CFunctions.GetViewSchema("DeviceUsersView", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
                //// LoadData(Enterprise.Controls.Globals.ExternalDataSession);
                //this.gridControl1.DataSource = this.xpDataView1;
            }
        }
    }
}
