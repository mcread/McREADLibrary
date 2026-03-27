using DevExpress.Xpo;
using McREAD.Utilities.GlobalClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Controls.Resolver
{
    public  class XpoEntityResolver : McREAD.Types.IEntityResolver
    {
        private readonly Session _session;

        public XpoEntityResolver(Session session)
        {
            if (session == null)
                session = new Session();
            _session = session;
        }

        public T Resolve<T>(int id) where T : class
        {
            return _session.GetObjectByKey<T>(id);
        }
    }
}
