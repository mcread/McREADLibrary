using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities
{
    public class KeyboardInputEventArgs: EventArgs
    {
        public KeyboardInputEventArgs() { }

        public string KeyboardStringValue
        { get; set; }   
    }
}
