using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class JobPosition
    {
        public static JobPosition GetByJobPositionCode(Int32 Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(JobPosition), Id) as JobPosition;
        }
        public JobPosition AddIfNotExist(string JobPositionDescription)
        {
            JobPosition jobPosition = new JobPosition();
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


        public JobPosition() : base(Session.DefaultSession) { }

        public JobPosition(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
