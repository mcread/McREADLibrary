using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities.GlobalClasses
{
    [Serializable]
    public class SearchLookupSettings
    {    
        public Dictionary<string, Size> ControlSizes { get; set; }
    }
}
