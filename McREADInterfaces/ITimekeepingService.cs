using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Enterprise.DataService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ITimekeepingService" in both code and config file together.
    [ServiceContract]
    public interface ITimekeepingService
    {
        [OperationContract]
        void DoWork();
    }
}
