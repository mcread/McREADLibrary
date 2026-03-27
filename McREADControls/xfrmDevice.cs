using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.Generated.XPO.Timekeeping;
using DevExpress.Xpo;

namespace McREAD.Utilities.BiometricDevice.Forms
{
    public partial class xfrmBiometricDevice : McREAD.Utilities.xfrmBaseForm
    {
        public xfrmBiometricDevice()
        {
            InitializeComponent();
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
        }


        public Machine Device
        { get; set; }
        private void xfrmDevice_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            Machine device = new Machine();
            if (!Convert.IsDBNull(this.textEditDeviceId.EditValue))
                device.Machine_Id = Convert.ToInt32(this.textEditDeviceId.EditValue);
            if (!Convert.IsDBNull(this.textEditIPAddress.EditValue))
                device.IP_Address = Convert.ToString(this.textEditIPAddress.EditValue);
            if (!Convert.IsDBNull(this.textEditPortNumber.EditValue))
                device.TCP_PortNumber = Convert.ToInt32(this.textEditPortNumber.EditValue);
            if (!Convert.IsDBNull(this.textEditLocation.EditValue))
                device.Location = Convert.ToString(this.textEditLocation.EditValue);
            if (!Convert.IsDBNull(this.radioGroupDeviceType.EditValue))
                device.SDK = Convert.ToString(this.radioGroupDeviceType.EditValue);
            //if (!Convert.IsDBNull(this.radioGroupDeviceType.EditValue))
            //    device.SDK = Convert.ToString(this.radioGroupDeviceType.EditValue);
            if (!Convert.IsDBNull(this.radioGroupDeviceUsage.EditValue))
                device.DeviceUsage = Convert.ToString(this.radioGroupDeviceUsage.EditValue);

        }

        private void xfrmDevice_OnNewEntryActivatedEvent(object sender, EventArgs e)
        {
            this.ClearEntries();
        }

        public void ClearEntries()
        {

            this.textEditDeviceId.EditValue = null;
            this.textEditIPAddress.EditValue = null;
            this.textEditPortNumber.EditValue = null;
            this.textEditLocation.EditValue = null;
            this.radioGroupDeviceType.EditValue = null;
            //this.radioGroupDeviceType.EditValue = null;
            this.radioGroupDeviceUsage.EditValue = null;
            //device.Machine_Id = Convert.ToInt32(this.textEditDeviceId.EditValue);
            //   device.IP_Address = Convert.ToString(this.textEditIPAddress.EditValue);
            //   device.TCP_PortNumber = Convert.ToInt32(this.textEditPortNumber.EditValue);
            //   device.Location = Convert.ToString(this.textEditLocation.EditValue);
            //   device.SDK = Convert.ToString(this.radioGroupDeviceType.EditValue);
            //   device.SDK = Convert.ToString(this.radioGroupDeviceType.EditValue);
            //   device.DeviceUsage = Convert.ToString(this.radioGroupDeviceUsage.EditValue);

        }

        public void LoadControls(Machine device)
        {
            if (device != null)
            {
                this.textEditDeviceId.EditValue = device.Machine_Id;
                this.textEditIPAddress.EditValue = device.IP_Address;
                this.textEditPortNumber.EditValue = device.TCP_PortNumber;
                this.textEditLocation.EditValue = device.Location;
                this.radioGroupDeviceType.EditValue = device.SDK;
                //this.radioGroupDeviceType.EditValue = null
                this.radioGroupDeviceUsage.EditValue = device.DeviceUsage;
            }
        }

        public void SetEditMode(bool editMode)
        {
            this.textEditDeviceId.ReadOnly = editMode;
            this.textEditIPAddress.ReadOnly = editMode;
            this.textEditPortNumber.ReadOnly = editMode;
            this.textEditLocation.ReadOnly = editMode;
            this.radioGroupDeviceType.ReadOnly = editMode;
            //this.radioGroupDeviceType.EditValue = null
            this.radioGroupDeviceUsage.ReadOnly = editMode;
        }
    }
}