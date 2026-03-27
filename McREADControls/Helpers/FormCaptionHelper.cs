using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.Helpers
{
    [Serializable]
    public class ApplicationLayoutData
    {
        public string FormCaption { get; set; }
        public Dictionary<string, string> PivotFieldTitles { get; set; }
        public byte[] PivotGridLayout { get; set; }

        public ApplicationLayoutData()
        {
            PivotFieldTitles = new Dictionary<string, string>();
        }
    }
}
