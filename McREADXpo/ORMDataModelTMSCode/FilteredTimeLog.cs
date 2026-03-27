using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class FilteredTimeLog
    {
        public static FilteredTimeLog GetByUserIdCheckTimeAndCheckType(int employeeId, DateTime checkDate, DateTime checkTime, string trantype, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            CompoundKey1Struct key1 = new CompoundKey1Struct();
            key1.empno = employeeId.ToString();
            key1.date = checkDate.Date;
            key1.time = checkTime.ToString("HHmm");
            key1.trantype = trantype;

            FilteredTimeLog filtered = session.GetObjectByKey(typeof(FilteredTimeLog), key1) as FilteredTimeLog;
            //string strQry = "CompoundKey1.empno=" + employeeId + " AND CompoundKey1.date='" + checkDate.Date.ToString("MM/dd/yyyy") + "' AND CompoundKey1.time='" + checkTime.ToString("HHmm") + "' And CompoundKey1.trantype='" + trantype + "'";
            //XPCollection FilteredTimeLogs = new XPCollection(new Session(), typeof(FilteredTimeLog), CriteriaOperator.Parse(strQry));
            //foreach (FilteredTimeLog filteredTimeLog in FilteredTimeLogs)
            //    filtered = filteredTimeLog;
            return filtered;
        }

        public static FilteredTimeLog GetByUserIdCheckTimeAndCheckType(int employeeId, DateTime checkDate, string checkTime, string trantype, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            CompoundKey1Struct key1 = new CompoundKey1Struct();
            key1.empno = employeeId.ToString();
            key1.date = checkDate.Date;
            key1.time = checkTime.ToString();
            key1.trantype = trantype;

            FilteredTimeLog filtered = session.GetObjectByKey(typeof(FilteredTimeLog), key1) as FilteredTimeLog;
            //string strQry = "CompoundKey1.empno=" + employeeId + " AND CompoundKey1.date='" + checkDate.Date.ToString("MM/dd/yyyy") + "' AND CompoundKey1.time='" + checkTime.ToString("HHmm") + "' And CompoundKey1.trantype='" + trantype + "'";
            //XPCollection FilteredTimeLogs = new XPCollection(new Session(), typeof(FilteredTimeLog), CriteriaOperator.Parse(strQry));
            //foreach (FilteredTimeLog filteredTimeLog in FilteredTimeLogs)
            //    filtered = filteredTimeLog;
            return filtered;
        }

        public static XPCollection<FilteredTimeLog> GetByNotExported(int? userId = null, int? deviceId = null, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //   CompoundKey1Struct key1 = new CompoundKey1Struct();
            //key1.empno = employeeId.ToString();
            //key1.date = checkDate.Date;
            //key1.time = checkTime.ToString("HHmm");
            //key1.trantype = trantype;
            string strWhere = "";
            if (userId != null)
                strWhere = " AND CompoundKey1.empno=" + userId;
            if (deviceId != null)
                strWhere += " AND node=" + deviceId;

            string strSQL = "ExportStatus=0 " + strWhere;
            //FilteredTimeLog filtered = session.GetObjectByKey(typeof(FilteredTimeLog), key1) as FilteredTimeLog ;
            //string strQry = "CompoundKey1.empno=" + employeeId + " AND CompoundKey1.date='" + checkDate.Date.ToString("MM/dd/yyyy") + "' AND CompoundKey1.time='" + checkTime.ToString("HHmm") + "' And CompoundKey1.trantype='" + trantype + "'";
            XPCollection<FilteredTimeLog> FilteredTimeLogs = new XPCollection<FilteredTimeLog>(PersistentCriteriaEvaluationBehavior.BeforeTransaction, session, CriteriaOperator.Parse(strSQL));
            //foreach (FilteredTimeLog filteredTimeLog in FilteredTimeLogs)
            //    filtered = filteredTimeLog;
            return FilteredTimeLogs;
        }


        public static FilteredTimeLog GetByRecordId(int recordId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //   CompoundKey1Struct key1 = new CompoundKey1Struct();
            //key1.empno = employeeId.ToString();
            //key1.date = checkDate.Date;
            //key1.time = checkTime.ToString("HHmm");
            //key1.trantype = trantype;
            //string strWhere = "";
            //strWhere = " AND Record_Id=" + recordId;

            //string strSQL = "ExportStatus=0 " + strWhere;
            //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("Record_ID", recordId, BinaryOperatorType.Equal), new BinaryOperator("ExportStatus",false, BinaryOperatorType.Equal));
            CriteriaOperator filter = CriteriaOperator.Parse("Record_ID=" + recordId);
            //FilteredTimeLog filtered = session.GetObjectByKey(typeof(FilteredTimeLog), key1) as FilteredTimeLog ;
            //string strQry = "CompoundKey1.empno=" + employeeId + " AND CompoundKey1.date='" + checkDate.Date.ToString("MM/dd/yyyy") + "' AND CompoundKey1.time='" + checkTime.ToString("HHmm") + "' And CompoundKey1.trantype='" + trantype + "'";
            XPCollection FilteredTimeLogs = new XPCollection(new Session(), typeof(FilteredTimeLog), filter);
            if (FilteredTimeLogs.Count == 1)
            {
                return FilteredTimeLogs[0] as FilteredTimeLog;
            }
            else
                return null;
            //FilteredTimeLog ftl = new FilteredTimeLog();

        }

        public static bool IsExist(int? userId = null, Session session = null)
        {
            bool retVal = false;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = "";
            if (userId != null)
                strWhere = " empno=" + userId;


            string strSQL = "SELECT Count(*) FROM FilteredTimeLog WHERE " + strWhere;
            var count = session.ExecuteScalar(strSQL);
            if (Convert.ToInt32(count) > 0)
                retVal = true;

            return retVal;
        }


        //public static XPCollection GetTimeEntriesByEmployeeIdAndDate(int employeeId, DateTime targetDate, Session session)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
        //    string dat1;
        //    string dat2;
        //    var month = targetDate.Month;
        //    var year = targetDate.Year;
        //    var day = targetDate.Day;
        //    dat1 = month.ToString() + "/" + day.ToString() + "/" + year.ToString() + " 12:00:00 AM";
        //    dat2 = month.ToString() + "/" + day.ToString() + "/" + year.ToString() + " 11:59:59 PM";

        //    return new XPCollection(session, typeof(FilteredTimeLog), CriteriaOperator.Parse("EmpNo=" + employeeId + " AND CheckTime BETWEEN '" + dat1 + "' AND '" + dat2 + "'"));

        //}


        public static FilteredTimeLog AppendTimeEntry(int employeeId, string timeMode, DateTime targetDate, DateTime targetTime, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var timeEntry = new FilteredTimeLog(session);
            timeEntry.CompoundKey1.empno = employeeId.ToString();
            timeEntry.CompoundKey1.date = targetDate.Date;
            timeEntry.CompoundKey1.time = targetTime.ToString("HHmm");
            timeEntry.CompoundKey1.trantype = timeMode;
            timeEntry.Save();

            return timeEntry;
        }



        public static object CheckInOUT(ManualTime userLog)
        {
            try
            {
                DateTime dTimeLog = userLog.CompoundKey.CheckTime;
                Types.Generated.XPO.Enterprise.Employee drEmp;
                object ReturnObject = null;
                string strEmpNo = "";
                string strPIN_No = "";
                //'find by user ID
                // drEmp = Global.TLS.TimeLoggingDataSet.EmployeeView.FindByEmployee_ID(userLog.CompoundKey1.User_ID);
                drEmp = Generated.XPO.Enterprise.Employee.GetByEmployeeId(userLog.CompoundKey.User_Id);
                if (drEmp != null)
                {
                    FilteredTimeLog drScantk = null; // Nothing ' TimekeepingDataSet.FilteredTimeLogDataTable
                    int strCheckType = userLog.CompoundKey.CheckType;
                    strEmpNo = drEmp.EmployeeId.ToString();
                    if (strCheckType <= 1 || strCheckType == 3)
                    {
                        if (strCheckType == 0 || strCheckType == 5)// || strCheckType == "I")
                        {
                            drScantk = FilteredTimeLog.GetByUserIdCheckTimeAndCheckType(Convert.ToInt32((drEmp.EmployeeId)), dTimeLog.Date, new DateTime(dTimeLog.Ticks - dTimeLog.Date.Ticks), "7");

                        }
                    }
                    if (strCheckType == 1 || strCheckType == 5)// || strCheckType == "O")
                    {
                        drScantk = FilteredTimeLog.GetByUserIdCheckTimeAndCheckType(Convert.ToInt32((drEmp.EmployeeId)), dTimeLog.Date, new DateTime(dTimeLog.Ticks - dTimeLog.Date.Ticks), "8");
                    }

                    if (drScantk == null)
                    {
                        if (strCheckType == 0 || strCheckType == 1 || strCheckType == 5 || strCheckType == 3) //|| strCheckType == "O" || strCheckType == "I")
                            try
                            {
                                FilteredTimeLog filteredTimeLog = new FilteredTimeLog(XpoDefault.Session);
                                filteredTimeLog.CompoundKey1.empno = strEmpNo;
                                filteredTimeLog.pin_no = strPIN_No;
                                filteredTimeLog.serial_no = userLog.ManualTimeId;
                                filteredTimeLog.CompoundKey1.date = dTimeLog.Date;

                                filteredTimeLog.CompoundKey1.time = dTimeLog.ToString("HHmm");
                                filteredTimeLog.sec = dTimeLog.Second.ToString();
                                //filteredTimeLog.finger = userLog.VerifyCode;
                                filteredTimeLog.day = dTimeLog.Day.ToString();
                                //filteredTimeLog.node = userLog.Machine_ID;
                                if (strCheckType == 0 || strCheckType == 3) // Or strCheckType = "I" Then
                                {
                                    filteredTimeLog.CompoundKey1.trantype = "7";
                                    filteredTimeLog.remarks = "IN";
                                    filteredTimeLog.iomark = "I";
                                }
                                else if (strCheckType == 1 || strCheckType == 5)
                                {
                                    filteredTimeLog.CompoundKey1.trantype = "8";
                                    filteredTimeLog.remarks = "OUT";
                                    filteredTimeLog.iomark = "O";
                                }

                                filteredTimeLog.ExportStatus = false;
                                filteredTimeLog.Save();

                            }
                            catch (System.Data.SqlClient.SqlException ex)
                            {
                                // Enterprise.
                            }
                            catch (System.Data.Odbc.OdbcException ex)
                            {
                                ReturnObject = ex.Message;
                                // 'MsgBox(ex.InnerException.InnerException.Message)
                            }
                            catch (System.Exception ex)
                            {
                                ReturnObject = ex.Message;
                                // 'MsgBox(ex.InnerException.InnerException.Message)
                            }
                    }
                    else
                    {
                        if (drScantk.pin_no != strPIN_No)
                        {
                            drScantk.pin_no = strPIN_No;
                            drScantk.ExportStatus = false;

                            drScantk.Save();
                        }
                    }

                    drScantk = null;
                }
                drEmp = null;

                return ReturnObject;
            }
            catch (Exception exx)
            {
                //  Enterprise.Controls.Globals.LogError(exx);
                //MessageBox.Show(exx.Message);
            }
            return null;

        }



        public FilteredTimeLog(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
