using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO.Billing;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using Enterprise.Controls.DerivedClasses;

namespace Enterprise.Controls
{
    public partial class xctlSubscriberHeader : Enterprise.Controls.DerivedClasses.McControl
    {
        public xctlSubscriberHeader()
        {
            InitializeComponent();
            this.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        }
        private int _CustomerId;

        private Subscriber _Subscriber;

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSubscriberSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSubscriberSelectedEventHandler OnSubscriberSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSubscriberSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSubscriberSelectedEvent != null)
                OnSubscriberSelectedEvent(this, new EventArgs());
        }


        public Subscriber Subscriber
        {
            get { return _Subscriber; }
            set
            {
                _Subscriber = value;
            }
        }



        public int CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
                ////if (Convert.ToInt32(lookUpEditSubscriber.EditValue) != Convert.ToInt32(value))
                ////{
                ////    Subscriber= Subscriber.GetByCustomerId(Convert.ToInt32(value));
                ////    lookUpEditSubscriber.EditValue = Convert.ToInt32(Subscriber.SubscriberId);
                ////}
            }
        }

        public void LoadRefs()
        {
            string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSubscribers) + " FROM SubscribersView Where BranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString();

            
            SelectedData subscribers = new Session().ExecuteQuery(strSQL);

            this.xpDataViewSubscribers.LoadData(subscribers);
            this.xpDataViewDistrict.LoadData(District.GetDistricts());
            this.xpDataViewStatus.LoadData(SubscriberStatus.GetStatusItems());
            this.lookUpEditSubscriber.Properties.DataSource = this.xpDataViewSubscribers;

            this.lookUpEditSubscriber.Properties.DisplayMember = "SubscriberName";
            this.lookUpEditSubscriber.Properties.ValueMember = "SubscriberId";

            strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSubscriberClass) + " FROM EntityType "; 

            
            var subscriberClass = new Session().ExecuteQuery(strSQL);
            this.xpDataViewSubscriberClass.LoadData(subscriberClass);

            //this.lookUpEditStatus.Properties.DataSource = this.xpDataViewStatus;
            //this.lookUpEditStatus.Properties.DisplayMember = "Description";
            //this.lookUpEditStatus.Properties.ValueMember = "StatusId";

            ////this.lookUpEditDistrict.Properties.DataSource = this.xpDataViewDistrict;
            ////this.lookUpEditDistrict.Properties.DisplayMember = "DistrictName";
            ////this.lookUpEditDistrict.Properties.ValueMember = "DistrictId";
            this.lookUpEditStatus.Properties.ReadOnly = false;
        }

        public void LoadControls(Subscriber subscriber = null)
        {
            if (this.Subscriber != null)
            {
                if (subscriber != null)
                {
                    Subscriber = subscriber;
                }

                if (this.lookUpEditSubscriber.EditValue == null)
                {
                    this.lookUpEditSubscriber.EditValue = Subscriber.SubscriberId;
                }
                else
                {
                    if (Convert.ToInt32(this.lookUpEditSubscriber.EditValue) != Subscriber.SubscriberId)
                        this.lookUpEditSubscriber.EditValue = Subscriber.SubscriberId;
                }

                this.lookUpEditStatus.EditValue = Subscriber.StatusId;
                this.lookUpEditDistrict.EditValue = Subscriber.DistrictId;
                this.lookUpEditSubscriberClass.EditValue = Subscriber.SubscriberClassCode;
                this.textEditSubscriberId.EditValue = Subscriber.SubscriberId;
                this.textEditMeterNo.EditValue = Subscriber.MeterNumber;
                this.dateEditDateInstalled.EditValue = Subscriber.DateInstalled;
                this.textEditPhase.EditValue = Subscriber.Phase;
                this.textEditBlock.EditValue = Subscriber.Block;
                this.textEditLot.EditValue = Subscriber.Lot;
                this.checkEditIsSeniorCitizenDiscount.EditValue = Subscriber.IsAllowDiscount;
                this.radioGroupWaterSource.EditValue = Subscriber.WaterSourceCode;
                this.spinEditDiscountRate.EditValue = Subscriber.DiscountRate;
                if (Subscriber.WaterSourceCode == "G")
                    this.radioGroupWaterSource.SelectedIndex=0;
                else
                    this.radioGroupWaterSource.SelectedIndex=1;

                //this.radioGroupWaterSource.Select();
                this.radioGroupWaterSource.Refresh();
                this.comboBoxEditPipeSize.EditValue = Subscriber.PipeSize;

                if (Subscriber.ContactInfoId != null)
                {
                    this.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(Subscriber.ContactInfoId));

                }


            }

        }

        public void Save()
        {
            this.xctlContactInfo1.SaveContactInfo();
            // Subscriber.CustomerId = Convert.ToInt32(this.lookUpEditSubscriber.EditValue);
            if (this.dateEditDateInstalled.EditValue != null)
                Subscriber.DateInstalled = Convert.ToDateTime(this.dateEditDateInstalled.EditValue);
            if (this.textEditMeterNo.EditValue != null)
                Subscriber.MeterNumber = this.textEditMeterNo.EditValue.ToString();
            if (this.lookUpEditDistrict.EditValue != null)
                Subscriber.DistrictId = Convert.ToInt32(this.lookUpEditDistrict.EditValue);
            if (this.lookUpEditStatus.EditValue != null)
                Subscriber.StatusId = Convert.ToInt32(this.lookUpEditStatus.EditValue);
            if (this.xctlContactInfo1.contactInfo != null)
                Subscriber.ContactInfoId = this.xctlContactInfo1.contactInfo.ContactInfoId;
            if (this.textEditBlock.EditValue != null)
                Subscriber.Block = this.textEditBlock.EditValue.ToString();
            if (this.textEditPhase.EditValue != null)
                Subscriber.Phase = this.textEditPhase.EditValue.ToString();
            if (this.textEditLot.EditValue != null)
                Subscriber.Lot = this.textEditLot.EditValue.ToString();
            Subscriber.IsAllowDiscount = this.checkEditIsSeniorCitizenDiscount.Checked;
            Subscriber.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            Subscriber.WaterSourceCode = Convert.ToString(this.radioGroupWaterSource.EditValue);
            Subscriber.PipeSize = Convert.ToString(this.comboBoxEditPipeSize.EditValue);
            if (this.spinEditDiscountRate.EditValue != null)
                Subscriber.DiscountRate = Convert.ToDecimal(this.spinEditDiscountRate.EditValue);
            if (this.Subscriber.SubscriberClassCode == Convert.ToString(this.lookUpEditSubscriberClass.EditValue))
            { }
            else
                Subscriber.SubscriberClassCode = Convert.ToString(this.lookUpEditSubscriberClass.EditValue);
            SubsidiaryAccount subAccount = null;

            if (Subscriber.SubsidiaryAccountId == null)
            {
                subAccount = SubsidiaryAccount.CreateNewSubsidiaryAccount(Customer.GetByCustomerId(Subscriber.CustomerId).CustomerName, ChartOfAccount.GetByAccountId(Convert.ToInt32(Globals.CompanyAccountSetup.AccountsReceivableTradeId)), accountCode: string.Empty, typeName: Subscriber.GetType().Name, typeNameId: Subscriber.SubscriberId, remarks: string.Empty, hostBranchId: Globals.DefaultBranch.BranchId);
            }
            else
            {
                subAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(Subscriber.SubsidiaryAccountId));
            }

            Subscriber.Save();
            if (subAccount != null)
            {
                if (Subscriber.SubsidiaryAccountId != subAccount.SubsidiaryAccountId)
                {
                    Subscriber.SubsidiaryAccountId = subAccount.SubsidiaryAccountId;
                    subAccount.Remarks = "Subscriber.SubscriberId=" + Subscriber.SubscriberId + ", Customer.CustomerId=" + Subscriber.CustomerId;
                    subAccount.Save();
                    Subscriber.Save();
                }
                if (subAccount.AccountName != this.lookUpEditSubscriber.Text)
                {
                    subAccount.AccountName = this.lookUpEditSubscriber.Text;
                    subAccount.Save();
                }
                if (subAccount.ContactInfoId != Subscriber.ContactInfoId)
                {
                    subAccount.ContactInfoId = Subscriber.ContactInfoId;
                    subAccount.Save();
                }
                // Subscriber.Save();
            }

            Subscriber.Reload();


        }

        private void lookUpEditStatus_EditValueChanged(object sender, EventArgs e)
        {
            //LookUpEdit lok = sender as LookUpEdit;
            //if ((lok.EditValue != null))
            //  MessageBox.Show(lok.Text);
        }

        bool IsControlsLoaded = false;
        private void lookUpEditSubscriber_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if ((lok.EditValue != null))
            {
                //  Subscriber subscriber = new Subscriber();
                var subscriber = Subscriber.Load(Convert.ToInt32(lok.EditValue));
                if (subscriber.ContactInfoId != null)
                    this.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(subscriber.ContactInfoId));
                this.CustomerId = subscriber.CustomerId;
                this.Subscriber = subscriber;
                this.LoadControls(subscriber);
                RaiseOnSubscriberSelectedEvent();
            }
        }

      //  public McREAD.Utilities.CFunctions cfunc = new McREAD.Utilities.CFunctions();


        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            this.xctlContactInfo1.RestoreLayout(name + "Location", IsRestoreFromCommon: IsRestoreFromCommon);
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "SubscriberHeader", this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControl.RestoreLayout(name + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public void SaveLayout(string name, bool IsSaveToCommon = false)
        {
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            this.xctlContactInfo1.SaveLayout(name + "Location", IsSaveToCommon: IsSaveToCommon);

           // McREAD.Utilities.CFunctions.SaveLayoutToXML(name + "SubscriberHeader", this.layoutControl,  HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            this.layoutControl.SaveLayout(name + this.Name, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);


        }

        public void ClearEntries()
        {
            this.lookUpEditSubscriber.EditValue = null;
            this.lookUpEditSubscriber.EditValue = null;
            this.lookUpEditStatus.EditValue = null;
            this.lookUpEditDistrict.EditValue = null;
            this.textEditSubscriberId.EditValue = null;
            this.textEditMeterNo.EditValue = null;
            this.dateEditDateInstalled.EditValue = null;
            this.textEditPhase.EditValue =null;
            this.textEditBlock.EditValue = null;
            this.textEditLot.EditValue = null;
            this.spinEditDiscountRate.EditValue = null;
            this.checkEditIsSeniorCitizenDiscount.EditValue = null;
            this.xctlContactInfo1.Clear();
            this.CustomerId = 0;
            this.Subscriber = null;

        }

        private void lookUpEditSubscriberClass_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit sndr = sender as LookUpEdit;
            if (sndr.EditValue != null)
            {
                if (this.Subscriber != null)
                    if (this.Subscriber.SubscriberClassCode == Convert.ToString(sndr.EditValue))
                    { }
                    else
                        this.Subscriber.SubscriberClassCode = Convert.ToString(sndr.EditValue);
            }
        }

        private void radioGroupWaterSource_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lookUpEditSubscriber_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            McSearchLookUpEdit searchLookUp = (sender as McSearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);

        }

        private void lookUpEditSubscriber_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit searchLookUp = (sender as McSearchLookUpEdit);
            searchLookUp.RestoreGridLayout(this.Name);
        }

       

        private void xctlSubscriberHeader_Resize(object sender, EventArgs e)
        {
            base.McControl_Resize(sender, e);
        }
    }
}
