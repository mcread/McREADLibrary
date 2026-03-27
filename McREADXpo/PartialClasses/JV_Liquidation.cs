using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class JV_Liquidation
    {

        public JV_Liquidation UpdateReferenceServiceDetailIds(int? ReferenceServiceDetailId, bool isRemove = false)
        {
            if (ReferenceServiceDetailId != null)
            {
                if (this.ReferenceServiceDetailIds == null)
                    this.ReferenceServiceDetailIds = ReferenceServiceDetailId.ToString();
                else
                {
                    bool isReferenceServiceDetailIdExists = false;
                    int[] nums = Array.ConvertAll(this.ReferenceServiceDetailIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == ReferenceServiceDetailId)
                        {
                            isReferenceServiceDetailIdExists = true;
                            break;
                        }
                    }
                    if (!isReferenceServiceDetailIdExists && !isRemove)
                        this.ReferenceServiceDetailIds += "," + ReferenceServiceDetailId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, ReferenceServiceDetailId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != ReferenceServiceDetailId).ToArray();

                        if (nums.Length > 0)
                            this.ReferenceServiceDetailIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.ReferenceServiceDetailIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }

        public static XPCollection GetByMotherVoucherId(int voucherId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("Mother_VoucherId", voucherId, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(JV_Liquidation), CriteriaOperator.And(criteria, criteria2));
        }

        public static JV_Liquidation GetByReferenceDocumentIdAndServiceDocumentId(int refDocId, int serviceDocId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("ReferenceDocumentId", refDocId, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("ReferenceServiceDocumentId", serviceDocId, BinaryOperatorType.Equal);
            var criteria = CriteriaOperator.And(criteria1, criteria2);
            var xp = new XPCollection(session, typeof(JV_Liquidation), criteria);

            if (xp.Count == 1)
            {
                return xp[0] as JV_Liquidation;
            }

            return null;

        }

        public static JV_Liquidation GetByJV_LiquidationId(int jv_LiquidationId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(JV_Liquidation), jv_LiquidationId) as JV_Liquidation;
        }

        public static XPCollection GetByReferenceDocumentIdAndReferenceServiceDetailId(int refDocId, int referenceServiceDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("ReferenceDocumentId", refDocId, BinaryOperatorType.Equal);
            CriteriaOperator criteria2 = new FunctionOperator(
    FunctionOperatorType.Contains,
    new OperandProperty("ReferenceServiceDetailIds"),
    new OperandValue(referenceServiceDetailId.ToString("#########"))
);
            //var criteria2 = new BinaryOperator("ReferenceServiceDetailIds", referenceServiceDetailId.ToString("#########"), BinaryOperatorType.Equal);
            var criteria = CriteriaOperator.And(criteria1, criteria2);
            var xp = new XPCollection(session, typeof(JV_Liquidation), criteria);

            return xp;
          

        }

        public static XPCollection GetCollectionByReferenceDocumentIdAndServiceDocumentId(int refDocId, int serviceDocId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("ReferenceDocumentId", refDocId, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("ReferenceServiceDocumentId", serviceDocId, BinaryOperatorType.Equal);
            var criteria = CriteriaOperator.And(criteria1, criteria2);
            var xp = new XPCollection(session, typeof(JV_Liquidation), criteria);

            if (xp.Count > 0)
            {
                return xp;
            }
            else
                return null;

        }

        public static XPCollection GetByReferenceServiceDocumentId(int refDocId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("ReferenceServiceDocumentId", refDocId, BinaryOperatorType.Equal);

            // var criteria2 = new BinaryOperator("ReferenceServiceDocumentId", serviceDocId, BinaryOperatorType.Equal);
            // var criteria = CriteriaOperator.And(criteria1, criteria2);

            return new XPCollection(session, typeof(JV_Liquidation), criteria1);


        }

        public static JV_Liquidation GetByLiquidationVoucherId(int liquidationVoucherId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("Liquidation_VoucherId", liquidationVoucherId, BinaryOperatorType.Equal);

            // var criteria2 = new BinaryOperator("ReferenceServiceDocumentId", serviceDocId, BinaryOperatorType.Equal);
            // var criteria = CriteriaOperator.And(criteria1, criteria2);

            var xp = new XPCollection(session, typeof(JV_Liquidation), criteria1);

            if (xp.Count == 1)
            {
                return xp[0] as JV_Liquidation;
            }

            return null;

        }

    }
}
