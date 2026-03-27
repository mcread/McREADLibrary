using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class DocumentType
    {

        public String GetDocNo(String docCode, string lastDocReference = null)
        {         
            DocumentType doctype = this.Load(docCode);         

            String assignedDocNo;
            String nextSeries = Convert.ToString(doctype.LastSeries + 1);

            nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');

            assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;

            if (lastDocReference != null)
                doctype.LastDocReference = lastDocReference;
            doctype.LastSeries++;
            doctype.Save();
            return assignedDocNo;
        }

        public String GetDocNo(DocumentType doctype, string lastDocReference = null)
        {
            doctype = this.Load(doctype.DocCode);

            String assignedDocNo;
            String nextSeries = Convert.ToString(doctype.LastSeries + 1);

            nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');

            assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
            doctype.LastSeries++;
            if (lastDocReference != null)
                doctype.LastDocReference = lastDocReference;

            doctype.Save();
            return assignedDocNo;

        }

        public String GetNextDocNo(String docCode, int currentSeries = 0, bool IsDonotSaveSeries = false)
        {
            String assignedDocNo = null;
            DocumentType doctype = DocumentType.GetByDocCode(docCode);
            if (doctype != null)
            {
                string nextSeries;
                if (currentSeries > 0)
                {
                    if (!IsDonotSaveSeries)                  
                        doctype.LastSeries = currentSeries;
                    nextSeries = Convert.ToString(currentSeries);

                    nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');

                }
                else
                {

                    nextSeries = Convert.ToString(doctype.LastSeries + 1);

                    nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');
                    doctype.LastSeries++;

                }

                assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
            }
            return assignedDocNo;

        }
        public String GetNextDocNo(ref DocumentType doctype, int suggestedNextSeries = 0)
        {
            String assignedDocNo = "";
            if ((doctype != null))
            {
                //  doctype = null;
                doctype = DocumentType.GetByDocCode(doctype.DocCode);


                String nextSeries = Convert.ToString(doctype.LastSeries + 1);

                if (suggestedNextSeries > 0)
                {
                    nextSeries = Convert.ToString(suggestedNextSeries);
                    doctype.LastSeries = suggestedNextSeries;
                }
                else
                    doctype.LastSeries++;

                nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');

                assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
                //doctype.LastSeries++;
            }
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

        public DocumentType Load(string docCode)
        {
            DocumentType doctype = this.Session.GetObjectByKey(this.ClassInfo, docCode) as DocumentType;
            if (doctype == null)
            {
                doctype = new DocumentType(this.Session);
                doctype.DocCode = docCode;
                doctype.DocumentTitle = docCode + "Document";
                doctype.LastSeries = 0;
                doctype.NumDigits = 4;
                doctype.Prefix = "#";
                doctype.Save();
            }
            return doctype;
        }
        public static DocumentType GetByDocCode(string docCode, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(DocumentType), docCode) as DocumentType;
        }

        public static bool IsDocumentCheckRequired(string docCode, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var docType = session.GetObjectByKey(typeof(DocumentType), docCode) as DocumentType;
            
            if (docType!=null)
                return docType.IsAllowCheckForCorrectnessOfEntry;
            return false;

        }

        public String SetDocNo(String docCode, int currentSeries, string lastDocReference = null, bool IsSaveSeries = true)
        {
            String assignedDocNo = "";
            DocumentType doctype = this.Load(docCode);
            if (IsSaveSeries)
                doctype.LastSeries = currentSeries==0?doctype.LastSeries : currentSeries;
            String nextSeries = Convert.ToString(doctype.LastSeries);
            nextSeries = nextSeries.PadLeft(Convert.ToInt32(doctype.NumDigits), '0');


            assignedDocNo = doctype.DocCode + doctype.Prefix + nextSeries;
            if (lastDocReference != null)
                doctype.LastDocReference = lastDocReference;
            doctype.Save();
            return assignedDocNo;

        }


        public static XPDataView GetLookUpDocumentTypes(bool IsVoucherOnly=false)
        {
            string strWhere = "";
            if (IsVoucherOnly)
                strWhere = " WHERE IsVoucher=1";
            var xpDataViewLookup = new XPDataView();
            var xpDataViewPropertyDocumentTypeCode = new DataViewProperty();
            var xpDataViewPropertyDocumentTitle = new DataViewProperty();

            xpDataViewPropertyDocumentTypeCode.Name = "DocCode";
            xpDataViewPropertyDocumentTypeCode.ValueType = typeof(string);
            xpDataViewPropertyDocumentTitle.Name = "DocumentTitle";
            xpDataViewPropertyDocumentTitle.ValueType = typeof(string);

            xpDataViewLookup.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] { xpDataViewPropertyDocumentTypeCode, xpDataViewPropertyDocumentTitle });

            SelectedData resultSet = new Session().ExecuteQuery(" SELECT DocumentType.DocCode,DocumentType.DocumentTitle FROM DocumentType " + strWhere);

            xpDataViewLookup.LoadData(resultSet);
            return xpDataViewLookup;

        }


        //public string GenerateDocumentNumber(DocumentNumberOptions options)
        //{
        //    if (string.IsNullOrEmpty(this.DocCode))
        //        throw new InvalidOperationException("Document code is required");

        //    if (this.NumDigits <= 0)
        //        throw new InvalidOperationException("NumDigits must be positive");

        //    var nextSeries = options.UseSuggestedSeries && options.SuggestedSeries.HasValue
        //        ? options.SuggestedSeries.Value
        //        : this.LastSeries + 1;

        //    if (this.EndSeries > 0 && nextSeries > this.EndSeries)
        //        throw new InvalidOperationException("Series range exceeded");

        //    var formattedSeries = nextSeries.ToString().PadLeft(this.NumDigits, '0');
        //    var docNumber = $"{this.DocCode}{this.Prefix}{formattedSeries}";

        //    if (options.UpdateSeries)
        //    {
        //        this.LastSeries = nextSeries;
        //        if (!string.IsNullOrEmpty(options.LastDocReference))
        //            this.LastDocReference = options.LastDocReference;
        //        this.Save();
        //    }

        //    return docNumber;
        //}

        //public void ValidateSeriesRange(int series)
        //{
        //    if (this.StartSeries > 0 && series < this.StartSeries)
        //        throw new BIRComplianceException("Series number below minimum");

        //    if (this.EndSeries > 0 && series > this.EndSeries)
        //        throw new BIRComplianceException("Series number above maximum");
        //}


    }

}
