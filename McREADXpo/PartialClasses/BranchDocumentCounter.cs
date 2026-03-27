using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class BranchDocumentCounter
    {
        public String GetDocNo(String docCode, int branchId, string lastDocReference=null)
        {
            BranchDocumentCounter doctype = this.GetByDocCodeAndBranchId(docCode, branchId);
            DocumentType docType = DocumentType.GetByDocCode(docCode);

            String assignedDocNo;
            String nextSeries = Convert.ToString(doctype.LastSeries + 1);

            nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');

            assignedDocNo = (docType.DocCodeAlias==null? doctype.DocCode : docType.DocCodeAlias) + doctype.Prefix + nextSeries;
            doctype.LastSeries++;
            if (lastDocReference != null)
                doctype.LastDocReference = lastDocReference;

            doctype.Save();
            return assignedDocNo;
        }
        public String GetDocNo(BranchDocumentCounter doctype, int branchId, string lastDocReference = null)
        {
            String assignedDocNo = null;
            doctype = this.GetByDocCodeAndBranchId(doctype.DocCode, branchId);
            if (doctype != null)
            {
                var docType = DocumentType.GetByDocCode(doctype.DocCode);

                String nextSeries = Convert.ToString(doctype.LastSeries + 1);

                nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');

                assignedDocNo = (docType.DocCodeAlias == null ? doctype.DocCode : docType.DocCodeAlias) + doctype.Prefix + nextSeries;

               // assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
                if (lastDocReference != null)
                    this.LastDocReference = lastDocReference;

                doctype.LastSeries++;
                doctype.Save();
            }
            return assignedDocNo;


        }
        public String GetNextDocNo(String docCode, int branchId, int NextSeries = 0)
        {
            BranchDocumentCounter doctype = this.GetByDocCodeAndBranchId(docCode, branchId);
            var docType = DocumentType.GetByDocCode(doctype.DocCode);

            String assignedDocNo;
            String nextSeries = Convert.ToString(doctype.LastSeries + 1);
            if (NextSeries > 0)
                nextSeries = Convert.ToString(NextSeries);

            nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');

           // assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
            assignedDocNo = (docType.DocCodeAlias == null ? doctype.DocCode : docType.DocCodeAlias) + doctype.Prefix + nextSeries;
            doctype.LastSeries++;
            return assignedDocNo;

        }
        public String GetNextDocNo(ref BranchDocumentCounter doctype, int branchId)
        {
            String assignedDocNo = "";
            if ((doctype != null))
            {
                doctype = null;
                doctype = this.GetByDocCodeAndBranchId(doctype.DocCode, branchId);
                var docType = DocumentType.GetByDocCode(doctype.DocCode);

                String nextSeries = Convert.ToString(doctype.LastSeries + 1);

                nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');
                assignedDocNo = (docType.DocCodeAlias == null ? doctype.DocCode : docType.DocCodeAlias) + doctype.Prefix + nextSeries;

               // assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
                doctype.LastSeries++;
            }
            return assignedDocNo;
        }
        public BranchDocumentCounter GetByDocCodeAndBranchId(string docCode, int branchId)
        {
            if (docCode!=null)
            {
                string criteria = "DocCode='" + docCode.ToString() + "' AND BranchId=" + branchId.ToString();
                XPCollection branchDocs = new XPCollection(this.Session, typeof(BranchDocumentCounter), CriteriaOperator.Parse(criteria));
                if (branchDocs.Count == 0)
                {
                    DocumentType docType = new DocumentType(this.Session);
                    docType = docType.Load(docCode);
                    BranchDocumentCounter branchDocCounter = new BranchDocumentCounter(this.Session);
                    branchDocCounter.DocCode = docCode;
                    branchDocCounter.BranchId = branchId;
                    branchDocCounter.IsActive = true;
                    branchDocCounter.NumDigits = docType.NumDigits;
                    branchDocCounter.Prefix = docType.Prefix;
                    branchDocCounter.EndSeries = docType.EndSeries;
                 
                    //if (branchId == 1)
                    //{
                    //    branchDocCounter.StartSeries = docType.StartSeries;
                    //    branchDocCounter.LastSeries = docType.LastSeries - 1;
                    //}
                    //else
                    //{
                
                    branchDocCounter.StartSeries = 0;
                        branchDocCounter.LastSeries = 0;
                    //}

                    branchDocCounter.Save();
                    return branchDocCounter;
                }
                else
                    return branchDocs[0] as BranchDocumentCounter;
            }
      
            return null;
        }
        public String SetDocNo(String docCode, int branchId, int currentSeries, bool IsSaveSeries = true)
        {
            BranchDocumentCounter doctype = this.GetByDocCodeAndBranchId(docCode, branchId);
            var docType = DocumentType.GetByDocCode(doctype.DocCode);

            String assignedDocNo;
            if (IsSaveSeries)
                doctype.LastSeries = currentSeries;
            String nextSeries = Convert.ToString(doctype.LastSeries);
            nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');
            if (doctype.Prefix != null)
            {
                assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
                assignedDocNo = (docType.DocCodeAlias == null ? doctype.DocCode : docType.DocCodeAlias) + doctype.Prefix + nextSeries;
            }
            else
            {
                assignedDocNo = doctype.DocCode + nextSeries;
                assignedDocNo = (docType.DocCodeAlias == null ? doctype.DocCode : docType.DocCodeAlias)  + nextSeries;
            }

            doctype.Save();

            return assignedDocNo;
        }
        public String SetDocNo(String docCode, int branchId, int currentSeries, ref Dictionary<int, XPCustomObject> xpDict)
        {
            BranchDocumentCounter doctype = this.GetByDocCodeAndBranchId(docCode, branchId);
            var docType = DocumentType.GetByDocCode(doctype.DocCode);

            String assignedDocNo;
            doctype.LastSeries = currentSeries;
            String nextSeries = Convert.ToString(doctype.LastSeries);
            nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');
            if (doctype.Prefix != null)
            {
               // assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
                assignedDocNo = (docType.DocCodeAlias == null ? doctype.DocCode : docType.DocCodeAlias) + doctype.Prefix + nextSeries;
            }
            else
            {
              //  assignedDocNo = doctype.DocCode + nextSeries;
                assignedDocNo = (docType.DocCodeAlias == null ? doctype.DocCode : docType.DocCodeAlias) + nextSeries;
            }
            doctype.Save();
            xpDict.Add(doctype.BranchDocumenTypeId, doctype);
            return assignedDocNo;
        }
        public string GetNextDocReference()
        {
            if (this.LastDocReference != null && this.IsAutoIncrementDocReference)
            {
                char[] lastSeries = this.LastDocReference.ToCharArray();
                string numSeries = "";
                string charSeries = "";
                bool IsPrefixed = false;
                // bool IsContagious = true;
                int i = 0;
                foreach (char item in lastSeries)
                {

                    if (Char.IsDigit(item))
                        numSeries += item;
                    else
                    {
                        charSeries += item;
                        if (i == 0)
                            IsPrefixed = true;
                    }
                    i++;
                }

                string nextSeries = "";
                int nextNumSeries = 0;

                if (numSeries != "")
                {
                    nextNumSeries = Convert.ToInt32(numSeries);
                    nextNumSeries++;
                    if (IsPrefixed)
                        nextSeries = Convert.ToString(charSeries) + Convert.ToString(nextNumSeries).PadLeft(Convert.ToInt32(this.NumDigits), '0');
                    else
                        nextSeries = Convert.ToString(nextNumSeries).PadLeft(Convert.ToInt32(this.NumDigits), '0') + Convert.ToString(charSeries);
                }

                return nextSeries;
            }
            return null;
        }

        //public DocumentNumberInfo GenerateBranchDocumentNumber(DocumentNumberOptions options)
        //{
        //    var docType = DocumentType.GetByDocCode(this.DocCode);
        //    var nextSeries = options.UseSuggestedSeries && options.SuggestedSeries.HasValue
        //        ? options.SuggestedSeries.Value
        //        : this.LastSeries + 1;

        //    // Validate series range
        //    if (this.EndSeries > 0 && nextSeries > this.EndSeries)
        //        throw new InvalidOperationException("Branch document series range exceeded");

        //    var formattedSeries = nextSeries.ToString().PadLeft(this.NumDigits, '0');
        //    var displayCode = docType?.DocCodeAlias ?? this.DocCode;
        //    var docNumber = $"{displayCode}{this.Prefix}{formattedSeries}";

        //    if (options.UpdateSeries)
        //    {
        //        this.LastSeries = nextSeries;
        //        if (!string.IsNullOrEmpty(options.LastDocReference))
        //            this.LastDocReference = options.LastDocReference;
        //        this.Save();
        //    }

        //    return new DocumentNumberInfo
        //    {
        //        DocumentNumber = docNumber,
        //        SeriesNumber = nextSeries,
        //        IsBranchSeries = true
        //    };
        //}

    }

}
