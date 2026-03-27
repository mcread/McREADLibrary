using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using System.Threading;
using System.Reflection;
using System.Threading.Tasks;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class TransactionLog
    {
        public static TransactionLog GetByTransactionLogId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(TransactionLog), id) as TransactionLog;
        }

        public int GetTransactionLogId(Int32 personnelId, DateTime transactionDate, String description, String action, Branch hostBranch, string formCaption = null, int? documentId = null, string MACAddress=null, Session session= null)
        {
            if (session == null)
                session = new Session();

            this.PersonnelId = personnelId;
            this.TransactionDate = transactionDate;
            this.Description = description;
            this.Action = action.Substring(0, Math.Min(50, action.Length));
            if (hostBranch != null)
            {
                this.CompanyId = hostBranch.CompanyId;
                this.BranchId = hostBranch.BranchId;
            }

            if (formCaption != null)
                this.FormCaption = formCaption;

            if (documentId != null)
                this.DocumentId = documentId;

            this.MAC_Address = MACAddress;
            this.Save();
            this.Reload();

            if (documentId != null)
            {
                DocumentLog.UpdateTransactionIds(documentId: Convert.ToInt32(documentId), transactionId: this.TransactionId, session: session);
            }

            return this.TransactionId;
        }

        public async Task<int> GetTransLogId(Int32 personnelId, DateTime transactionDate, String description, String action, Branch hostBranch, string formCaption = null, string MACAddress= null, int? documentId=null, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.PersonnelId = personnelId;
            this.TransactionDate = transactionDate;
            this.Description = description;
            this.Action = action.Substring(0, Math.Min(50, action.Length));

            if (hostBranch != null)
            {
                this.CompanyId = hostBranch.CompanyId;
                this.BranchId = hostBranch.BranchId;
            }


            if (formCaption != null)
                this.FormCaption = formCaption;

            this.MAC_Address = MACAddress;

            this.DocumentId = documentId;

            await Task.Run(() =>
                      {
                          this.Save();
                          this.Reload();
                          if (documentId != null)
                          {
                              DocumentLog.UpdateTransactionIds(documentId: Convert.ToInt32(documentId), transactionId: this.TransactionId, session: session);
                          }
                      });
            return this.TransactionId;
        }


        public static TransactionLog MirrorSave(TransactionLog transLog, Session session)
        {
            TransactionLog cloudRow = new TransactionLog(session);

            // Get the type handle of a specified class.
            Type myType = typeof(TransactionLog);
           
            // Get the fields of the specified class.
            PropertyInfo[] myField = myType.GetProperties();

            Console.WriteLine("\nDisplaying fields that have SpecialName attributes:\n");
            for (int i = 0; i < myField.Length; i++)
            {
                // Determine whether or not each field is a special name.
                if (myField[i].IsSpecialName)
                {
                    Console.WriteLine("The field {0} has a SpecialName attribute.",
                        myField[i].Name);
                }

                Console.WriteLine("   {0}:\t'{1}'",
               myField[i].Name, myField[i].GetValue(transLog));
                if (myField[i].CanWrite)
                cloudRow.SetMemberValue(myField[i].Name, myField[i].GetValue(transLog));
            }

            cloudRow.Save();
            cloudRow.Reload();
            return cloudRow;
        }



    }
}
