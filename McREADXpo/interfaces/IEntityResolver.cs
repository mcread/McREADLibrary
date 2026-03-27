using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types
{
    public interface IEntityResolver
    {
        T Resolve<T>(int id) where T : class;
    }
}
