using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlCustomerHeader
    {
        void LoadSalesPersons();
        void LoadSalesOrders();
        void LoadCostCenter();
        void LoadPRHeaders();
        void LoadJobOrders();
        void LoadDeliveryReceipts();
        SalesHeader SaveSalesHeader(Session session = null);
        SalesOrder SaveSalesOrder(Session session = null);
        void ClearEntries(bool IsExcludeTransactionDate = false);
        bool IsValid();
        SalesHeader SaveEditedSalesHeader(Session session);
        SalesOrder SaveEditedSalesOrder(Session session = null);
        void GetSalesDocNo();
        void LoadRef();
        void RestoreLayout(string nameSpace, bool IsRestoreFromCommon = false);
        void SaveLayout(string nameSpace, bool IsSaveToCommon = false);
        void LoadSales();
        void SetSalesHeaderId(int salesHeaderId);
        void LoadSalesOrder(SalesOrder salesOrder);
        void SetCustomerId(int customerId);
        void GetNextDocNo();
    }
}
