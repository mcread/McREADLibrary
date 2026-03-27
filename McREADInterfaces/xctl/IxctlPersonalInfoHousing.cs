using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using McREAD.Interfaces.ParameterClasses;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlPersonalInfoHousing
    {
        void RestoreLayout(string name);
        void SaveAsCustomer(int customerId, Session session = null);
        void PostToARTrade(int customer);
        void PostToEquityARTrade(int customer);
        void PostToARNonTrade(int customer);
        void PostToLedgers(int CustomerId, int HousingUnitId, Session session = null);
        void PostCommissionToAP(int CustomerId, int HousingUnitId, Session session = null);
        void PostComm(APParameter app, Contact contact);
        void PostAdjustment(int CustomerId, int HousingUnitId, Session session = null);
        void SaveLayout(string name);
        void RestoreDefaultLayout(string name);
        void Display(int customerId, int? HousingUnitId = null, Session session = null);
        void SetHousingApp(bool IsEnabled);
    }
}
