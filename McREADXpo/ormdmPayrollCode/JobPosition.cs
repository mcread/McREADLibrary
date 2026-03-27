using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class JobPosition
    {
        public JobPosition AddIfNotExist(string JobPositionDescription, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            JobPosition jobPosition = new JobPosition(session);
            XPCollection JobPositionDescriptions = new XPCollection(jobPosition.Session, typeof(JobPosition), CriteriaOperator.Parse("Upper(JobPositionDescription)='" + JobPositionDescription.ToUpper() + "'"));
            if (JobPositionDescriptions.Count == 0)
            {
                jobPosition.JobPositionDescription = JobPositionDescription;
                jobPosition.PositionTitle = JobPositionDescription;
                jobPosition.Save();
                return jobPosition;

            }
            else
            {
                foreach (JobPosition st in JobPositionDescriptions)
                {
                    return st;
                }

            }
            return null;
        }


        public static bool HasDuplicate(string description, string uom, out int? jobPositionId)
        {
            bool retval = false;
            JobPosition jobPosition = null;
            jobPositionId = null;
            description = description.Replace("'", " ");
            description = description.Replace('"', Convert.ToChar(" "));
            XPCollection jobPositions = new XPCollection(new Session(), typeof(JobPosition), CriteriaOperator.Parse("JobPositionDescription='" + description + "' "));
            if (jobPositions.Count > 0)
            {
                retval = true;
                jobPosition = jobPositions[0] as JobPosition;
                jobPositionId = jobPosition.JobPositionCode;
                jobPosition = null;
            }
            jobPositions = null;
            return retval;
        }


        public static string GetJobPositionDescriptionByJobCode(int jobCode, DataViewRecord userInformation = null, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            JobPosition jobPosition = session.GetObjectByKey(typeof(JobPosition), jobCode) as JobPosition;
            if (jobPosition == null)
            {
                string jobPositionDescription = "";

                if (userInformation != null)
                    jobPositionDescription = Convert.ToString(userInformation["Designation"]);

                jobPosition = JobPosition.AddJobPositionDescription(jobPositionDescription, jobCode, session);
                if (jobPosition == null)
                    return "";
            }
            return jobPosition.JobPositionDescription;
        }

        public static JobPosition AddJobPositionDescription(string jobPositionDescription, int jobCode, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            if (jobPositionDescription != "")
            {

                var jobPosition = JobPosition.GetByJobPositionDescription(jobPositionDescription, session);

                if (jobPosition == null)
                {
                    jobPosition = new JobPosition(session);
                    jobPosition.JobPositionDescription = jobPositionDescription;
                    jobPosition.JobPositionCode = jobCode;
                    jobPosition.Save();
                    return jobPosition;
                }
            }
            return null;
        }

        public static JobPosition GetByJobPositionDescription(string jobPositionDescription, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection jobPosition = new XPCollection(new Session(), typeof(JobPosition), CriteriaOperator.Parse("JobPositionDescription='" + jobPositionDescription + "'"));
            if (jobPosition.Count == 1)
                return jobPosition[0] as JobPosition;
            return null;
        }



        public JobPosition(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
