using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Enterprise.DataService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IPersonnelService" in both code and config file together.
    [ServiceContract(SessionMode = SessionMode.Required, CallbackContract = typeof(IPersonnelCallback))]
    public interface IPersonnelService
    {
        [OperationContract]
        int SavePersonnel(string lastName, string firstName, string middleName = null, string suffixName = null, string prefixName=null, string titleOfCoutesy=null,string nickName=null, int? contactInfoId=null);

        [OperationContract]
        void GetPersonnelList();

    }

    public interface IPersonnelCallback
    {
        [OperationContract(IsOneWay = true)]
        void SendPersonnelList(List<PersonnelList> personelList);
    }

    [DataContract]
    public class PersonnelList
    {
        [DataMember]
        public string PersonName
        {
            get;
            set;
        }

        [DataMember]
        public int PersonnelId { get; set; }    
    
    }
}
