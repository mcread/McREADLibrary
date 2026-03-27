using DevExpress.Xpo.DB;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities.Database
{
    public class DynamicDataContext
    {
        private Dictionary<string, IDataLayer> _dataLayers = new Dictionary<string, IDataLayer>();

        public void AddDataLayer(string key, string connectionString)
        {
            if (!_dataLayers.ContainsKey(key))
            {
                _dataLayers[key] = XpoDefault.GetDataLayer(connectionString, AutoCreateOption.None);
            }
        }

        public Session GetSession(string dataLayerKey)
        {
            if (_dataLayers.TryGetValue(dataLayerKey, out IDataLayer dataLayer))
            {
                return new Session(dataLayer);
            }
            throw new KeyNotFoundException($"DataLayer {dataLayerKey} not found");
        }
    }
}
