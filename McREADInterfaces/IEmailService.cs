using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces
{
    [ServiceContract]
   public interface IEmailService
    {
        [OperationContract]
        [WebInvoke(Method = "GETT", UriTemplate = "StartEmailService", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool StartEmailService();

        [OperationContract]
        [WebInvoke(Method = "GET", UriTemplate = "GetInboxConfig", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped)]
        Enterprise.Types.Generated.XPO.Payroll.EmailInboxConfig GetInboxConfig(string emailAddress);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "OpenEmailInbox", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped)]
        void OpenEmailInbox(string emailAddress, string password, string displayName, string userName);

        [OperationContract]
        [WebInvoke(Method = "GET", UriTemplate = "CheckEmailRequest", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped)]
        int CheckEmailRequest();

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "ProcessMessageRequest", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped)]
        void ProcessMessageRequest();

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "DeleteMessageByMessageId", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool DeleteMessageByMessageId(string messageId);


    }
}
