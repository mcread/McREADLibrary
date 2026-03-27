using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
  using System;
    using System.Data;
   // using System.Data.OleDb;

namespace Enterprise.Types
{
  
    public class NameInfo
    {
        private string pLastName;
        private string pFirstName;
        private string pMiddleName;
        private string pFullName;
        private string pNamePrefix;
        private string pNameSuffix;
        private string pConnectionString;
        private string pCommandText;
        //private DataSet pdsNames = new DataSet();
        //private OleDbDataAdapter pdaNames = new OleDbDataAdapter();

        public string LastName
        {
            get { return pLastName; }
            set { pLastName = value; }
        }

        public string FirstName
        {
            get { return pFirstName; }
            set { pFirstName = value; }
        }

        public string MiddleName
        {
            get { return pMiddleName; }
            set { pMiddleName = value; }
        }

        public string NamePrefix
        {
            get { return pNamePrefix; }
            set { pNamePrefix = value; }
        }

        public string NameSuffix
        {
            get { return pNameSuffix; }
            set { pNameSuffix = value; }
        }

        public string FullName
        {
            get
            {
                return pNamePrefix + " " + pFirstName + (!string.IsNullOrEmpty(pMiddleName) ? " " + pMiddleName.Substring(0, 1) + ". " : " ") + pLastName + (!string.IsNullOrEmpty(pNameSuffix) ? ", " + pNameSuffix : "");
            }
        }

        public string NameLastFirstMI
        {
            get
            {
                return ( !string.IsNullOrEmpty(pLastName) ? pLastName + ", " : "") + pFirstName + (!string.IsNullOrEmpty(pNameSuffix) ? " " + pNameSuffix : "") + (!string.IsNullOrEmpty(pMiddleName) ? " " + pMiddleName.Substring(0, 1) + ". " : " ");
            }
        }

        public string NameLastFirstMiddle
        {
            get
            {
                return (!string.IsNullOrEmpty(pLastName) ? pLastName + ", " : "") + pFirstName + (!string.IsNullOrEmpty(pNameSuffix) ? " " + pNameSuffix : "") + " " + pMiddleName;
            }
        }

        public string ConnectionString
        {
            get { return pConnectionString; }
            set { pConnectionString = value; }
        }

        public string CommandText
        {
            get { return pCommandText; }
            set { pCommandText = value; }
        }

        public void Append()
        {
            // Add your implementation for the Append method here
        }
    }

}
