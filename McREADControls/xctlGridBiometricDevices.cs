using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Enterprise.ControlsV171
{
    public partial class xctlGridBiometricDevices : DevExpress.XtraEditors.XtraUserControl
    {

        //private Enterprise.Controls.ServiceReferenceBiometricDevices.BiometricDevicessRequest BiometricDevicessRequest;
        //private Enterprise.Controls.ServiceReferenceBiometricDevices.BiometricDevicessResponse BiometricDevicessResponse;
        //private Enterprise.Controls.ServiceReferenceBiometricDevices.BiometricDevicesServiceClient BiometricDevicesService = new Enterprise.Controls.ServiceReferenceBiometricDevices.BiometricDevicesServiceClient();
        public xctlGridBiometricDevices()
        {
            InitializeComponent();
            FillBiometricDevices();
        }
      //  public McREAD.Utilities.BiometricDevice.FaceReader.FaceReader faceReader;


        public delegate void OnBiometricDeviceSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnBiometricDeviceSelectedEventHandler OnBiometricDeviceSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnBiometricDeviceSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnBiometricDeviceSelectedEvent != null)
                OnBiometricDeviceSelectedEvent(this, new EventArgs());
        }

        private void FillBiometricDevices()
        {
            //BiometricDevicessRequest = new Enterprise.Controls.ServiceReferenceBiometricDevices.BiometricDevicessRequest();
            //BiometricDevicessRequest.Sorted =true;
            //BiometricDevicessResponse = BiometricDevicesService.GetAllBiometricDevices(BiometricDevicessRequest);
            var machines  = Enterprise.Types.Generated.XPO.Timekeeping.Machine.GetMachines();
            this.gridControl1.DataSource = machines;
            if (machines.Count == 1)
            {
                BiometricDevicesSelected = machines[0] as Enterprise.Types.Generated.XPO.Timekeeping.Machine;             
                RaiseOnBiometricDeviceSelectedEvent();
                
            }
        }

        public Enterprise.Types.Generated.XPO.Timekeeping.Machine BiometricDevicesSelected
        {
            get;
            set;
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            BiometricDevicesSelected = this.gridView1.GetFocusedRow() as Enterprise.Types.Generated.XPO.Timekeeping.Machine;
            RaiseOnBiometricDeviceSelectedEvent();
        }

        public void DownloadTimeLogs()
        {


        }

        public void EditBiometricDevice()
        {
            
        }
    }
}
