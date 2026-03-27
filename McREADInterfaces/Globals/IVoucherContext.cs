using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces.Globals
{
    public interface IVoucherContext
    {
        IEnumerable<object> Attachments { get; }

        void Attach(object attachment);

        bool TryAttach(object attachment);

        IEnumerable<T> GetAttachments<T>();
        T GetSingle<T>() where T : class;
    }
}
