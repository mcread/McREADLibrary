using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraRichEdit.Model;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.ATT2000;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ShiftSchedule
    {
        public static ShiftSchedule GetByShiftScheduleId(string ShiftScheduleId, Session session = null)
        {
            ShiftSchedule shiftSched = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {

                shiftSched = session.GetObjectByKey(typeof(ShiftSchedule), ShiftScheduleId) as ShiftSchedule;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return shiftSched;
        }

        public static XPCollection<ShiftSchedule> GetAllShiftSchedules(Session session = null)
        {
            XPCollection<ShiftSchedule> shiftScheds = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                BinaryOperator filter = new BinaryOperator("IsActive", true, BinaryOperatorType.Equal);

                // enrollEntries = new XPCollection(new Session(), typeof(EnrollData), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));

                SortingCollection sort = new SortingCollection(new SortProperty("Session1TimeIN", SortingDirection.Ascending));
                shiftScheds = new XPCollection<ShiftSchedule>(session); //,typeof(ShiftSchedule),filter);
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return shiftScheds;
        }


        public static ShiftSchedule GetByCheckType(Timekeeping_UserLog userLog, Session session = null)
        {
            if (userLog.CompoundKey1.CheckType == 0)
                return ShiftSchedule.GetEstimatedShiftScheduleByTimeIN(userLog.CompoundKey1.CheckTime, session);
            else if (userLog.CompoundKey1.CheckType == 1)
                return ShiftSchedule.GetEstimatedShiftScheduleByTimeOUT(userLog.CompoundKey1.CheckTime, session);

            return null;
        }

        public static ShiftSchedule GetEstimatedShiftScheduleByTimeIN(DateTime CheckTime, Session session = null)
        {
            XPCollection<ShiftSchedule> shiftScheds = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                shiftScheds = new XPCollection<ShiftSchedule>(session); //.GetObjectByKey(typeof(ShiftSchedule), ShiftScheduleId) as ShiftSchedule;
                bool hasShiftAssigned = false;
                foreach (ShiftSchedule shiftSched in shiftScheds)
                {

                    if (shiftSched.IsTimeINWithINSession1TimeINRange(CheckTime))
                    {
                        hasShiftAssigned = true;
                        return shiftSched;
                    }
                    else
                    {

                    }


                }
                if (!hasShiftAssigned)
                {

                }

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }



        public static ShiftSchedule GetEstimatedShiftScheduleByTimeOUT(DateTime CheckTime, Session session = null)
        {
            XPCollection<ShiftSchedule> shiftScheds = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                // Define criteria (e.g., "Age > 20")
                CriteriaOperator criteria = CriteriaOperator.Parse("Session1TimeIN IS Not Null AND Session1TimeOUT IS Not Null");

                shiftScheds = new XPCollection<ShiftSchedule>(session, criteria); //.GetObjectByKey(typeof(ShiftSchedule), ShiftScheduleId) as ShiftSchedule;
                bool hasShiftAssigned = false;
                int timeAllowance = 15;
                int count = 0;
                while (!hasShiftAssigned && count < shiftScheds.Count)
                {
                    for (int i = 0; i < shiftScheds.Count; i++)
                    {
                        ShiftSchedule nextShiftSched = null;
                        ShiftSchedule shiftSched = shiftScheds[i] as ShiftSchedule;
                        if (i + 1 < shiftScheds.Count)
                            nextShiftSched = shiftScheds[i + 1] as ShiftSchedule;

                        //foreach (ShiftSchedule shiftSched in shiftScheds)
                        // {

                        if (nextShiftSched != null)
                            if (nextShiftSched.Session1TimeIN != null && nextShiftSched.Session1TimeOUT != null)
                            {

                            }

                        if (shiftSched.IsTimeOUTWithINSession1TimeOUTRange(CheckTime, minutesTimeOUTAllowance: timeAllowance))
                        {
                            hasShiftAssigned = true;
                            return shiftSched;
                        }
                        else
                        {
                            hasShiftAssigned = false;
                        }


                    }
                    if (!hasShiftAssigned)
                    {
                        timeAllowance += 15;
                    }
                    count++;
                }
                return null;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }

        public static ShiftSchedule GetNextShiftByTimeOUT(DateTime refTimeIN, Session session = null)
        {
            XPCollection<ShiftSchedule> shiftScheds = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                ShiftSchedule timeINNextShift = null;
                ShiftSchedule timeOUTPreviousShift = null;


                var shiftByTimeIN = new XPCollection<ShiftSchedule>(session, CriteriaOperator.Parse("Session1TimeIN > '" + refTimeIN + "'"), new SortProperty("Session1TimeIN", DevExpress.Xpo.DB.SortingDirection.Ascending)); //.GetObjectByKey(typeof(ShiftSchedule), ShiftScheduleId) as ShiftSchedule;
                var shiftByTimeOUT = new XPCollection<ShiftSchedule>(session, CriteriaOperator.Parse("Session1TimeOUT < '" + refTimeIN + "'"), new SortProperty("Session1TimeOUT", DevExpress.Xpo.DB.SortingDirection.Descending)); //.GetObjectByKey(typeof(ShiftSchedule), ShiftScheduleId) as ShiftSchedule;
                if (shiftByTimeIN.Count > 0)
                {
                    timeINNextShift = shiftByTimeIN[0] as ShiftSchedule;
                }
                if (shiftByTimeOUT.Count > 0)
                {
                    timeOUTPreviousShift = shiftByTimeOUT[0] as ShiftSchedule;
                }

                if (timeOUTPreviousShift != null && timeINNextShift != null)
                {

                }
                else
                    return null;

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }

        public static ShiftSchedule GetShiftByTimeOUT(DateTime refTimeIN, Session session = null)
        {
            XPCollection<ShiftSchedule> shiftScheds = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {


                shiftScheds = new XPCollection<ShiftSchedule>(session, CriteriaOperator.Parse("Session1TimeOUT <= " + refTimeIN), new SortProperty("Session1TimeOUT", DevExpress.Xpo.DB.SortingDirection.Descending)); //.GetObjectByKey(typeof(ShiftSchedule), ShiftScheduleId) as ShiftSchedule;

                if (shiftScheds.Count > 0)
                    return shiftScheds[0] as ShiftSchedule;
                else
                    return null;

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }




        /// <summary>
        /// Uses : check if with in session 1 time range
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsWithInTimeSession1Range(DateTime checkTime, out bool IsOnTime, bool IsNextDayOut = false)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            DateTime refTimeOUT = DateTime.MinValue;

            IsOnTime = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var refTimeIN = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN));
            if (this.Session1TimeOUT == null || this.Session1TimeOUT == DateTime.MinValue)
            {

            }
            else
            {

                refTimeOUT = TypeHelper.MergeDateTime(IsNextDayOut ? checkTime.AddDays(1) : checkTime, Convert.ToDateTime(this.Session1TimeOUT));
            }
            var compareResult1 = checkTime.CompareTo(refTimeIN); //.CompareTo(checkTime);
            var compareResult2 = checkTime.CompareTo(Convert.ToDateTime(refTimeOUT));

            if (compareResult1 == 0)
                IsOnTime = true;

            if (compareResult1 >= 0 && compareResult2 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }




        /// <summary>
        /// Uses : check if with in session 1 time range, maybe with in session 1 or before time IN
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsWithSession1Range(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN))); //.CompareTo(checkTime);
            var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(1)));

            if (compareResult1 <= 0 || compareResult2 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }


        public bool IsWithSession1TimeINRange(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN).AddMinutes(-15))); //.CompareTo(checkTime);

            var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN).AddMinutes(15)));

            if (compareResult1 <= 0 || compareResult2 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }

        /// <summary>
        /// Uses : check if time falls in the session 2 range, maybe with in session or beyond time OUT
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsWithSession2Range(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);

            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN))); //.CompareTo(checkTime);
            var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeOUT)));

            if (compareResult1 <= 0 || compareResult2 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }
        /// <summary>
        /// Uses : checks if with in session 2 time range
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsWithInTimeSession2Range(DateTime checkTime, out bool IsOnTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);

            bool retVal = false;
            IsOnTime = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN))); //.CompareTo(checkTime);
            var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeOUT)));

            if (compareResult1 == 0 || compareResult2 == 0)
                IsOnTime = true;

            if (compareResult1 >= 0 && compareResult2 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }

        /// <summary>
        /// Uses : check if with break time range
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsBetweenBreakTime(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);

            bool retVal = false;
            if (this.Session2TimeIN == null)
                return retVal;

            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT))); //.CompareTo(checkTime);
            var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN).AddMinutes(-1)));

            if (compareResult1 >= 0 && compareResult2 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }
        /// <summary>
        /// Uses :  check if before schedule Time IN in session 1
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsBeforeSession1Range(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN))); //.CompareTo(checkTime);
                                                                                                                                                        // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

            if (compareResult1 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }



        public bool IsTimeINWithINSession1TimeINRange(DateTime checkTime, int minutesTimeINAllowance = 15)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;

            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN))); //.CompareTo(checkTime);
            var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN).AddMinutes(minutesTimeINAllowance)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

            if ((compareResult1 <= 0 || compareResult2 < 0))
            {
                retVal = true;
                //var checkIN = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN));
                //if (compareResult1 <= 0)
                //{
                //    var timeDiff = checkIN.Subtract(checkTime);
                //    if (timeDiff.Hours >= (this.WorkHours - 1))
                //        retVal = true;
                //}
                //else
                //{
                //    var timeDiff = checkIN.Subtract(checkTime);
                //    if (timeDiff.Hours >= this.WorkHours)
                //        retVal = true;
                //}
            }
            else
            {
                if ((compareResult1 == 1 && compareResult2 == 1))
                {
                    var projectTimeOUT = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT));
                    var timeDifference = projectTimeOUT - checkTime;
                    if (timeDifference.TotalHours < this.WorkHours - 1)
                        return false;

                    compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT))); //.CompareTo(checkTime);
                    compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(minutesTimeINAllowance)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));



                    compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(240)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));
                    if (compareResult2 <= 0)
                        retVal = true;
                }
            }

            return retVal;
        }




        public bool IsTimeOUTWithINSession1TimeOUTRange(DateTime checkTime, int minutesTimeOUTAllowance = 15)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            if (this.Session1TimeIN != null && this.Session1TimeOUT != null)
            {
                var timeOUTstart = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN).AddHours((this.WorkHours - 1)));
                var timeOUTend = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(minutesTimeOUTAllowance));
                if (checkTime >= timeOUTstart && checkTime <= timeOUTend)
                {
                    var timeIN = TypeHelper.MergeDateTime(this.IsNextDayOut ? checkTime.AddDays(-1) : checkTime, Convert.ToDateTime(this.Session1TimeIN));
                    var timeDiff = checkTime.Subtract(timeIN);
                    if (timeDiff.TotalHours >= (this.WorkHours - 1))
                        retVal = true;


                }
                else
                {
                    timeOUTstart = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN).AddHours(1));

                    if (checkTime >= timeOUTstart && checkTime <= timeOUTend)
                    {
                        var timeIN1 = TypeHelper.MergeDateTime(this.IsNextDayOut ? checkTime.AddDays(-1) : checkTime, Convert.ToDateTime(this.Session1TimeIN));
                        var timeDiff = checkTime.Subtract(timeIN1);
                        //  if (timeDiff.TotalHours >= (this.WorkHours - 1))
                        retVal = true;

                    }
                }
            }
            //var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT))); //.CompareTo(checkTime);
            //var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(minutesTimeOUTAllowance)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

            //if ((compareResult1 <= 0 || compareResult2 < 0))
            //{
            //    var checkIN = TypeHelper.MergeDateTime(this.IsNextDayOut ? checkTime.AddDays(-1) : checkTime, Convert.ToDateTime(this.Session1TimeIN));
            //    if (compareResult1 <= 0)
            //    {
            //        var timeDiff = checkTime.Subtract(checkIN);
            //        if (timeDiff.Hours >= (this.WorkHours - 1))
            //            retVal = true;
            //    }
            //    else
            //    {
            //        var timeDiff = checkTime.Subtract(checkIN);
            //        if (timeDiff.Hours >= this.WorkHours)
            //            retVal = true;
            //    }
            //}
            //else
            //{
            //    if ((compareResult1 == 1 && compareResult2 == 1))
            //    {
            //        compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(240)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));
            //        if (compareResult2 <= 0)
            //            retVal = true;
            //    }
            //}

            return retVal;
        }


        public bool IsTimeOUTWithOUTSession1TimeOUTRange(DateTime checkTime, int minutesTimeOUTAllowance = 15)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            if (this.Session1TimeIN != null && this.Session1TimeOUT != null)
            {
                var timeOUTstart = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN).AddHours((this.WorkHours - 1)));
                var timeOUTend = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(minutesTimeOUTAllowance));
                if (checkTime >= timeOUTstart && checkTime <= timeOUTend)
                {
                    var timeIN = TypeHelper.MergeDateTime(this.IsNextDayOut ? checkTime.AddDays(-1) : checkTime, Convert.ToDateTime(this.Session1TimeIN));
                    var timeDiff = checkTime.Subtract(timeIN);
                    if (timeDiff.TotalHours >= (this.WorkHours - 1))
                        retVal = true;


                }
                else
                {
                    timeOUTstart = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN).AddHours(1));

                    if (checkTime >= timeOUTstart && checkTime <= timeOUTend)
                    {
                        var timeIN1 = TypeHelper.MergeDateTime(this.IsNextDayOut ? checkTime.AddDays(-1) : checkTime, Convert.ToDateTime(this.Session1TimeIN));
                        var timeDiff = checkTime.Subtract(timeIN1);
                        if (timeDiff.TotalHours >= (this.WorkHours - 1))
                            retVal = true;

                    }
                }
                {

                }
            }
            //var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT))); //.CompareTo(checkTime);
            //var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(minutesTimeOUTAllowance)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

            //if ((compareResult1 <= 0 || compareResult2 < 0))
            //{
            //    var checkIN = TypeHelper.MergeDateTime(this.IsNextDayOut ? checkTime.AddDays(-1) : checkTime, Convert.ToDateTime(this.Session1TimeIN));
            //    if (compareResult1 <= 0)
            //    {
            //        var timeDiff = checkTime.Subtract(checkIN);
            //        if (timeDiff.Hours >= (this.WorkHours - 1))
            //            retVal = true;
            //    }
            //    else
            //    {
            //        var timeDiff = checkTime.Subtract(checkIN);
            //        if (timeDiff.Hours >= this.WorkHours)
            //            retVal = true;
            //    }
            //}
            //else
            //{
            //    if ((compareResult1 == 1 && compareResult2 == 1))
            //    {
            //        compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(240)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));
            //        if (compareResult2 <= 0)
            //            retVal = true;
            //    }
            //}

            return retVal;
        }



        public bool IsTimeOUTWithINSession1OvertimeRange(DateTime checkTime, int minutesTimeOUTAllowance = 15)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);
            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            if (this.Session1TimeIN != null && this.Session1TimeOUT != null)
            {
                var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT))); //.CompareTo(checkTime);
                var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(minutesTimeOUTAllowance)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

                if ((compareResult1 <= 0 || compareResult2 < 0))
                {
                    var checkIN = TypeHelper.MergeDateTime(this.IsNextDayOut ? checkTime.AddDays(-1) : checkTime, Convert.ToDateTime(this.Session1TimeIN));
                    if (compareResult1 <= 0)
                    {
                        var timeDiff = checkTime.Subtract(checkIN);
                        if (timeDiff.Hours >= (this.WorkHours - 1))
                            retVal = true;
                    }
                    else
                    {
                        var timeDiff = checkTime.Subtract(checkIN);
                        if (timeDiff.Hours >= this.WorkHours)
                            retVal = true;
                    }
                }
                else
                {
                    if ((compareResult1 == 1 && compareResult2 == 1))
                    {
                        compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT).AddMinutes(120)));                                                                                                                                   // var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));
                        if (compareResult2 <= 0)
                            retVal = true;
                    }
                }
            }

            return retVal;
        }



        /// <summary>
        /// Uses : Check if beyond time out in Session1
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsBeyondSession1(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);

            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeOUT))); //.CompareTo(checkTime);
            //  var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

            if (compareResult1 >= 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }

        /// <summary>
        /// Uses : Check if beyond time out in Session2
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsBeyondSession2(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);

            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var compareResult1 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeOUT))); //.CompareTo(checkTime);
                                                                                                                                                         //  var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

            if (compareResult1 >= 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }
        /// <summary>
        /// Check if Before scheduled time IN in session1
        /// </summary>
        /// <param name="checkTime"></param>
        /// <returns></returns>
        public bool IsBeforeSession1(DateTime checkTime)
        {
            checkTime = checkTime.AddSeconds(-checkTime.Second);

            bool retVal = false;
            //int hourStart = Convert.ToDateTime(shiftSched.Session1TimeIN).Hour;
            var date1 = TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session1TimeIN));
            var compareResult1 = checkTime.CompareTo(date1); //.CompareTo(checkTime);
            //var compareResult2 = checkTime.CompareTo(TypeHelper.MergeDateTime(checkTime, Convert.ToDateTime(this.Session2TimeIN)));

            if (compareResult1 < 0)
            {
                //within time range
                retVal = true;
            }

            return retVal;
        }

        public static ShiftSchedule GetShiftScheduleByEmployeeAndDayOfMonth(Employee_tk employee, int day)
        {
            PropertyInfo pinfo = typeof(Employee_tk).GetProperty("Day" + day.ToString("00"));
            object value = employee.GetType().GetProperty("Day" + day.ToString("00")).GetValue(employee);
            if (value != null)
                return ShiftSchedule.GetByShiftScheduleId(value.ToString());
            else
                //{
                //    if (deviceUser.ShiftCode != null)
                //    {
                //        if (!string.IsNullOrEmpty(deviceUser.ShiftCode))
                //            return ShiftSchedule.GetByTypeCode(deviceUser.ShiftCode);
                //    }
                //}
                return null;
        }


        public static ShiftSchedule GetShiftScheduleByEmployeeAndDayOfMonth(Timekeeping_User deviceUser, int day)
        {
            PropertyInfo pinfo = typeof(Employee_tk).GetProperty("Day" + day.ToString("00"));
            object value = deviceUser.GetType().GetProperty("Day" + day.ToString("00")).GetValue(deviceUser);
            if (value != null)
                return ShiftSchedule.GetByShiftScheduleId(value.ToString());
            else
                //{
                //    if (deviceUser.ShiftCode != null)
                //    {
                //        if (!string.IsNullOrEmpty(deviceUser.ShiftCode))
                //            return ShiftSchedule.GetByTypeCode(deviceUser.ShiftCode);
                //    }
                //}
                return null;
        }



        public static ShiftSchedule GetShiftScheduleByEmployeeAndDayOfMonth(Timekeeping_User deviceUser, DateTime date)
        {
            date = new DateTime(year: date.Year, month: date.Month, day: date.Day, hour: 0, minute: 0, second: 0);
            Timekeeping_UserSchedule userSched = Timekeeping_UserSchedule.GetByUserIdAndShiftDate(deviceUser.User_Id, date);
            if (userSched == null) return null;

            if (userSched.ShiftCode != null)
                return ShiftSchedule.GetByShiftScheduleId(userSched.ShiftCode);

            return null;

        }



        public static ShiftSchedule GetShiftScheduleByDeviceUserIdAndDayOfMonth(Timekeeping_User employee, int day)
        {
            PropertyInfo pinfo = typeof(Timekeeping_User).GetProperty("Day" + day.ToString("00"));
            object value = employee.GetType().GetProperty("Day" + day.ToString("00")).GetValue(employee);
            if (value != null)
                return ShiftSchedule.GetByShiftScheduleId(value.ToString());
            else
                //{
                //    if (deviceUser.ShiftCode != null)
                //    {
                //        if (!string.IsNullOrEmpty(deviceUser.ShiftCode))
                //            return ShiftSchedule.GetByTypeCode(deviceUser.ShiftCode);
                //    }
                //}
                return null;
        }

        public static void SetShiftScheduleByDeviceUserIdAndDayOfMonth(Timekeeping_User employee, int day, string shiftCode)
        {
            PropertyInfo pinfo = typeof(Timekeeping_User).GetProperty("Day" + day.ToString("00"));
            if (pinfo != null)
            {
                pinfo.SetValue(employee, shiftCode, null);
                employee.Save();
                employee.Reload();
            }
            //object value = deviceUser.GetType().GetProperty("Day" + day.ToString("00")).SetValue(shiftCode);
            //if (value != null)
            //    return ShiftSchedule.GetByTypeCode(value.ToString());
            //else
            //    //{
            //    if (deviceUser.ShiftCode != null)
            //    {
            //        if (!string.IsNullOrEmpty(deviceUser.ShiftCode))
            //            return ShiftSchedule.GetByTypeCode(deviceUser.ShiftCode);
            //    }
            //}
            return;
        }


        public static ShiftSchedule GetByTimeINTimeOUT(DateTime timeIN, DateTime timeOUT, Session session = null)
        {
            var op1 = new BinaryOperator("Session1TimeIN", timeIN, BinaryOperatorType.LessOrEqual);
            var op2 = new BinaryOperator("Session1TimeOUT", timeOUT, BinaryOperatorType.GreaterOrEqual);

            var result = new XPCollection(session, typeof(ShiftSchedule), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (result.Count == 1)
                return result[0] as ShiftSchedule;
            else
                return null;
        }

        public ShiftSchedule() : base(new Session()) { }
        public ShiftSchedule(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
