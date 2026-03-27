using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities.GlobalClasses
{
    public class GenericClass<T>
    {
        public T Value { get; set; }

        public GenericClass(T value)
        {
            Value = value;
        }
    }
}
