using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;
using System.Data;

namespace Enterprise.Types.GeneratedTypes.XPO
{
   public partial class DocumentMedia
    {
        public static XPCollection GetByDocumentId(int DocumentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return new XPCollection(session, typeof(DocumentMedia), CriteriaOperator.Parse("DocumentId=" + DocumentId.ToString()));

        }

        public static DocumentMedia GetByDocumentMediaId(int documentMediaId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(DocumentMedia), documentMediaId, true) as DocumentMedia;
        }

        public DocumentMedia UpdateReferencedByDocumentIds(int? referencedByDocumentId, bool isRemove = false)
        {
            if (referencedByDocumentId != null)
            {
                if (this.ReferencedByDocumentIds == null)
                    this.ReferencedByDocumentIds = referencedByDocumentId.ToString();
                else
                {
                    bool isReferencedByDocumentIdExists = false;
                    int[] nums = Array.ConvertAll(this.ReferencedByDocumentIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == referencedByDocumentId)
                        {
                            isReferencedByDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isReferencedByDocumentIdExists && !isRemove)
                        this.ReferencedByDocumentIds += "," + referencedByDocumentId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, referencedByDocumentId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != referencedByDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.ReferencedByDocumentIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.ReferencedByDocumentIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }


    }
}
