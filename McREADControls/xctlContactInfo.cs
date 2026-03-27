using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using DevExpress.Xpo;
using DevExpress.Xpo.DB ;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.Metadata;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlContactInfo : Enterprise.Controls.DerivedClasses.McControl
    {
        public xctlContactInfo()
        {

            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();

            this.SubDivisions = null;

        }


        bool isEditMode;
        int barangayID;
        int cityTownID;
        int provinceID;
        private XPDataView _SubDivisions;
        private Session _Session;
        private XPDataView _Barangays;
        private XPDataView _TownCities;
        private XPDataView _Provinces;
        //  McREAD.Utilities.CFunctions cfunc = new CFunctions();

        public bool IsAppendMode
        {
            get;
            set;
        }


        public bool IsEditMode
        {
            get { return isEditMode; }
            set
            {
                isEditMode = value;
            }
        }




        public int ProvinceID
        {
            get { return provinceID; }
            set
            {
                provinceID = value;
            }
        }


        public int CityTownID
        {
            get { return cityTownID; }
            set
            {
                cityTownID = value;
            }
        }
        public int BarangayID
        {
            get { return barangayID; }
            set
            {
                barangayID = value;
            }
        }


        public Session Session
        {
            get { return _Session; }
            set
            {
                _Session = value;
            }
        }


        public XPDataView Barangays
        {
            get { return _Barangays; }
            set
            {
                _Barangays = value;
            }
        }


        public XPDataView TownCities
        {
            get { return _TownCities; }
            set
            {
                _TownCities = value;
            }
        }


        public XPDataView Provinces
        {
            get { return _Provinces; }
            set
            {
                _Provinces = value;
            }
        }


        public XPDataView SubDivisions
        {
            get { return _SubDivisions; }
            set
            {
                _SubDivisions = value;
            }
        }


        private Boolean bolIsNotEmpty = false;
        public Boolean IsNotEmpty
        {
            get
            {
                return bolIsNotEmpty;
            }
            set
            {
                bolIsNotEmpty = value;
            }
        }
        public ContactInfo contactInfo
        {
            get;
            set;
        }

        public ContactInfo SaveContactInfo(int? customerId=null,int? providerId=null)
        {
            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
            try
            {

                if (IsNotEmpty)
                {
                    if (contactInfo == null)
                    {
                        contactInfo = new ContactInfo();
                    }
                    if (customerId != null)
                        contactInfo.CustomerId = customerId.Value;
                    if (providerId != null)
                        contactInfo.ProviderId = providerId.Value;

                    if (this.textEditHouseStreet.EditValue != null)
                        contactInfo.HouseStreet = this.textEditHouseStreet.EditValue.ToString();
                    if (this.textEditAddress1.EditValue != null)
                        contactInfo.Address1 = this.textEditAddress1.EditValue.ToString();
                    if (this.textEditAddress2.EditValue != null)
                        contactInfo.Address2 = this.textEditAddress2.EditValue.ToString();
                    if (this.textEditFax.EditValue != null)
                        contactInfo.Fax = this.textEditFax.EditValue.ToString();
                    if (this.textEditPhone.EditValue != null)
                        contactInfo.Phone = this.textEditPhone.EditValue.ToString();
                    if (this.textEditGlobe.EditValue != null)
                        contactInfo.PhoneGlb = this.textEditGlobe.EditValue.ToString();
                    if (this.textEditSun.EditValue != null)
                        contactInfo.PhoneSun = this.textEditSun.EditValue.ToString();
                    if (this.textEditEmail.EditValue != null)
                        contactInfo.Email = this.textEditEmail.EditValue.ToString();
                    if (this.textEditPostalCode.EditValue != null)
                        contactInfo.PostalCode = this.textEditPostalCode.EditValue.ToString();

                    if (this.textEditEmailPassword.EditValue != null)
                        contactInfo.EmailPassword = McREAD.Utilities.Security.StringCipher.Encrypt(Convert.ToString(this.textEditEmailPassword.Text).Trim());

                    if (this.textEditFacebook.EditValue != null)
                        contactInfo.FacebookId = this.textEditFacebook.EditValue.ToString();
                    if (this.lookUpEditProvince.EditValue != null)
                    {
                        contactInfo.ProvinceID = Convert.ToInt32(this.lookUpEditProvince.EditValue);
                    }
                    if (this.LookUpEditTownCity.EditValue != null)
                    {
                        contactInfo.CityTownID = Convert.ToInt32(this.LookUpEditTownCity.EditValue);
                    }
                    if (this.lookUpEditBarangay.EditValue != null)
                    {
                        contactInfo.BarangayID = Convert.ToInt32(this.lookUpEditBarangay.EditValue);
                    }
                    if (this.lookUpEditSubdivision.EditValue != null)
                        contactInfo.SubdivisionId = Convert.ToInt32(this.lookUpEditSubdivision.EditValue);
                    if (this.textEditPhaseNo.EditValue != null)
                        contactInfo.Phase = Convert.ToString(this.textEditPhaseNo.EditValue.ToString());
                    if (this.textEditBlockNo.EditValue != null)
                        contactInfo.BlockNo = Convert.ToString(this.textEditBlockNo.EditValue.ToString());
                    if (this.textEditLotNo.EditValue != null)
                        contactInfo.LotNo = Convert.ToString(this.textEditLotNo.EditValue.ToString());
                    contactInfo.Save();
                    contactInfo.Reload();
                }



                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                Enterprise.Controls.Globals.LogError(err);

                if (err is System.Data.SqlClient.SqlException)
                {
                    var ex = (System.Data.SqlClient.SqlException)err;
                     if (ex.Number == 1205)
                          MessageBox.Show("TRANSACTION ABORTED: " +ex.Message);
                }
                 MessageBox.Show("TRANSACTION ABORTED: " +err.Message);
            }
            finally
            {

            }

        
            return contactInfo;
        }

        public void DisplayContactInfo(Int32 contactInfoId)
        {
            if (contactInfoId > 0)
            {
                contactInfo = new ContactInfo();
                contactInfo = contactInfo.Load(contactInfoId);
                if (contactInfo != null)
                {
                    this.textEditHouseStreet.Text = contactInfo.HouseStreet;
                    this.textEditFax.Text = contactInfo.Fax;
                    this.LookUpEditTownCity.EditValue = contactInfo.CityTownID;
                    this.textEditPhone.Text = contactInfo.Phone;
                    this.textEditSun.Text = contactInfo.PhoneSun;
                    this.textEditGlobe.Text = contactInfo.PhoneGlb;
                    this.textEditEmail.Text = contactInfo.Email;
                    this.textEditFacebook.Text = contactInfo.FacebookId;
                    this.lookUpEditProvince.EditValue = contactInfo.ProvinceID; 
                    this.LookUpEditTownCity.EditValue = contactInfo.CityTownID;
                    this.lookUpEditBarangay.EditValue = contactInfo.BarangayID;
                    this.lookUpEditSubdivision.EditValue = contactInfo.SubdivisionId;
                    this.textEditPhaseNo.EditValue = contactInfo.Phase;
                    this.textEditBlockNo.EditValue = contactInfo.BlockNo;
                    this.textEditLotNo.EditValue = contactInfo.LotNo;
                    this.textEditPostalCode.EditValue = contactInfo.PostalCode;
                    this.textEditAddress1.Text = contactInfo.Address1;
                    this.textEditAddress2.Text = contactInfo.Address2;

                }
            }
        }
   public void DisplayContactInfo(ContactInfo contactInfo)
        {
            //if (contactInfo!=null)
            //{
            //   // contactInfo = new ContactInfo();
               // contactInfo = contactInfo.Load(contactInfoId);
                if (contactInfo != null)
                {
                    this.textEditHouseStreet.Text = contactInfo.HouseStreet;
                    this.textEditFax.Text = contactInfo.Fax;
                    this.LookUpEditTownCity.EditValue = contactInfo.CityTownID;
                    this.textEditPhone.Text = contactInfo.Phone;
                    this.textEditSun.Text = contactInfo.PhoneSun;
                    this.textEditGlobe.Text = contactInfo.PhoneGlb;
                    this.textEditEmail.Text = contactInfo.Email;
                    this.textEditFacebook.Text = contactInfo.FacebookId;
                    this.lookUpEditProvince.EditValue = contactInfo.ProvinceID; 
                    this.LookUpEditTownCity.EditValue = contactInfo.CityTownID;
                    this.lookUpEditBarangay.EditValue = contactInfo.BarangayID;
                    this.lookUpEditSubdivision.EditValue = contactInfo.SubdivisionId;
                    this.textEditPhaseNo.EditValue = contactInfo.Phase;
                    this.textEditBlockNo.EditValue = contactInfo.BlockNo;
                    this.textEditLotNo.EditValue = contactInfo.LotNo;
                    this.textEditPostalCode.EditValue = contactInfo.PostalCode;
                    this.textEditAddress1.Text = contactInfo.Address1;
                    this.textEditAddress2.Text = contactInfo.Address2;

                }
           // }
        }
        public void DisplayContactInfo()
        {
            
           contactInfo = new ContactInfo();
            //contactInfo.Load(contactInfoId);
            if (contactInfo != null)
            {
                this.textEditHouseStreet.Text = contactInfo.HouseStreet;
                this.textEditAddress1.Text = contactInfo.Address1;
                this.textEditAddress2.Text = contactInfo.Address2;
                this.textEditFax.Text = contactInfo.Fax;
                this.LookUpEditTownCity.EditValue = contactInfo.CityTownID;
                this.textEditPhone.Text = contactInfo.Phone;
                this.textEditGlobe.Text = contactInfo.PhoneGlb;
                this.textEditSun.Text = contactInfo.PhoneSun;
                this.textEditEmail.Text = contactInfo.Email;
                this.textEditFacebook.Text = contactInfo.FacebookId;
                this.lookUpEditProvince.EditValue = contactInfo.ProvinceID; ;
                this.LookUpEditTownCity.EditValue = contactInfo.CityTownID;
                this.lookUpEditBarangay.EditValue = contactInfo.BarangayID;
                this.lookUpEditSubdivision.EditValue = contactInfo.SubdivisionId;
                this.textEditPhaseNo.EditValue = contactInfo.Phase;
                this.textEditBlockNo.EditValue = contactInfo.BlockNo;
                this.textEditLotNo.EditValue = contactInfo.LotNo;

                contactInfo = null;
            }
        }

        private void textEditAddress2_EditValueChanged(object sender, EventArgs e)
        {

            if (this.textEditAddress2.EditValue != null)
            {
                if (this.textEditAddress2.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }
        }

        private void textEditPhone_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditPhone.EditValue != null)
            {
                if (this.textEditPhone.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }

        }

        private void textEditFax_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditFax.EditValue != null)
            {
                if (this.textEditFax.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }

        }

        private void textEditEmail_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditEmail.EditValue != null)
            {
                if (this.textEditEmail.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }

        }

        private void LookUpEditTownCity_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                this.IsNotEmpty = true;
                this.CityTownID = Convert.ToInt32(lok.EditValue);
                this.LoadBarangays();
                this.lookUpEditBarangay.Properties.DataSource = this.Barangays;
                PutAddress1();

            }

        }

        private void textEditAddress1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditAddress1.EditValue != null)
            {
                if (this.textEditAddress1.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }
        }

        private void xctlContactInfo_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
                LoadRefs();
        }


        public void LoadRefs()
        {

            if (!this.IsInDesignMode())
            {

                // Design time logic
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControl);
                this.RestoreLayout(this.Name);
                // if (this.layoutControlItemSubdivision.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                //   this.SubDivisions = Enterprise.Types.Generated.XPO.Enterprise.Housing.SubDivision.GetSubDivisionLookUp();

                if (this.layoutControlItemProvince.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                {
                    this.LoadProvinces();

                    if (IsAppendMode || IsEditMode)
                    {
                        if (ConfigurationManager.AppSettings["DefaultProvinceID"] != null)
                        {
                            this.lookUpEditProvince.EditValue = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultProvinceID"]);
                        }
                    }
                }
                // if (this.layoutControlItemCityTown.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                //     this.LoadCityTowns();

                //if (this.layoutControlItemBarangay.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                //    this.LoadBarangays();    

                //this.lookUpEditBarangay.Properties.DataSource = this.Barangays;
                //this.lookUpEditBarangay.Properties.DisplayMember = "BarangayName";
                //this.lookUpEditBarangay.Properties.ValueMember = "BarangayID";

                this.lookUpEditProvince.Properties.DataSource = this.Provinces;
                this.lookUpEditProvince.Properties.DisplayMember = "ProvinceName";
                this.lookUpEditProvince.Properties.ValueMember = "ProvinceID";

                //this.lookUpEditSubdivision.Properties.DataSource = this.SubDivisions;
                //this.lookUpEditSubdivision.Properties.DisplayMember = "SubDivisionName";
                //this.lookUpEditSubdivision.Properties.ValueMember = "SubDivisionId";

                //this.LookUpEditTownCity.Properties.DataSource = this.TownCities;
                //this.LookUpEditTownCity.Properties.DisplayMember = "CityTownName";
                //this.LookUpEditTownCity.Properties.ValueMember = "CityTownID";


            }
            else
            {

                //this.xpViewSubdivision = null;

                this.Provinces = null;
                this.TownCities = null;
                this.Barangays = null;
            }


        }



        public void LoadProvinces()
        {
            this.Provinces = Globals.ProvinceLookUp;

        }

        public void LoadCityTowns()
        {
            if (ProvinceID > 0)
            {
                TownCities = CityTown.GetCityTownsByProvinceId(Convert.ToInt32(provinceID));
                this.IsNotEmpty = true;
            }

        }

        public void LoadBarangays()
        {
            if (CityTownID > 0)
            {
                this.Barangays = Barangay.GetBarangaysByCityId(CityTownID);
                this.IsNotEmpty = true;
            }

        }

        private void lookUpEditProvince_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if ((lok.EditValue != null))
            {
                this.ProvinceID = Convert.ToInt32(lok.EditValue);
                this.LoadCityTowns();
                this.LookUpEditTownCity.Properties.DataSource = this.TownCities;
                if (IsAppendMode || IsEditMode)
                {
                    if (this.layoutControlItemCityTown.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                        if (ConfigurationManager.AppSettings["DefaultTownCityID"] != null)
                        {
                            this.LookUpEditTownCity.EditValue = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultTownCityID"]);
                        }
                }
                this.lookUpEditBarangay.EditValue = null;
                // this.textEditAddress1.Text = "";
                this.IsNotEmpty = true;
                // this.LoadBarangays();
                PutAddress1();

            }
        }

        private void lookUpEditBarangay_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if ((lok.EditValue != null))
            {
                barangayID = Convert.ToInt32(lok.EditValue);
            }
            this.IsNotEmpty = true;
            PutAddress1();
        }

        private void textEditGlobe_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditGlobe.EditValue != null)
            {
                if (this.textEditGlobe.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }

        }

        private void textEditSun_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditSun.EditValue != null)
            {
                if (this.textEditSun.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }

        }

        public void Clear()
        {
            this.textEditHouseStreet.Text = null;
            this.textEditAddress1.Text = "";
            this.textEditAddress1.EditValue = null;
            this.textEditAddress2.Text = "";
            this.textEditAddress2.EditValue = null;
            this.textEditFax.Text = "";
            this.textEditEmail.EditValue = null;
            this.textEditFax.EditValue = null;
            this.LookUpEditTownCity.EditValue = null;
            this.textEditPhone.Text = "";
            this.textEditSun.Text = "";
            this.textEditGlobe.Text = "";
            this.textEditEmail.Text = "";
            this.textEditPhone.EditValue = "";
            this.textEditSun.EditValue = "";
            this.textEditGlobe.EditValue = "";
            this.textEditEmail.EditValue = "";
            this.textEditFacebook.EditValue = "";
            this.lookUpEditProvince.EditValue = null;
            this.LookUpEditTownCity.EditValue = null;
            this.lookUpEditBarangay.EditValue = null;
            this.lookUpEditSubdivision.EditValue = null;
            this.textEditPhaseNo.EditValue = "";
            this.textEditBlockNo.EditValue = "";
            this.textEditLotNo.EditValue = "";

        }

        private void textEditFacebook_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditFacebook.EditValue != null)
            {
                if (this.textEditFacebook.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }

        }

        private void layoutControlItemSubdivision_Showing(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                // this.xpViewSubdivision = Enterprise.Types.Generated.XPO.Enterprise.Housing.SubDivision.GetSubDivisions();

            }
        }

        private void layoutControlItemSubdivision_Hiding(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                //this.xpViewSubdivision = null;

            }
        }

        public void RestoreLayout(XtraForm frm)
        {
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
       
        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            // FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControlContactInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControl.RestoreLayout(frmName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            // FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            //McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlContactInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            this.layoutControl.SaveLayout(frmName + this.Name, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frmName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

        public void SaveLayout(XtraForm frm, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }



        private void layoutControlItemProvince_Hiding(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                //his.xpViewProvince = null;

            }
        }

        private void layoutControlItemProvince_Showing(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                this.LoadProvinces();

            }
        }

        private void lookUpEditProvince_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue != null)
            {
                Province province = new Province();
                province = province.GetByName(e.DisplayValue.ToString());
                if (province == null)
                {
                    if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the provinces list ", "Update Province List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        province = new Province();
                        province.ProvinceName = e.DisplayValue.ToString();
                        province.Save();
                        this.LoadProvinces();
                        e.Handled = true;
                    }
                }
            }


        }

        private void LookUpEditTownCity_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue != null)
            {
                CityTown cityTown = new CityTown();
                cityTown = cityTown.GetByName(e.DisplayValue.ToString(), Convert.ToInt32(this.lookUpEditProvince.EditValue));

                if (cityTown == null)
                {
                    if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the cityTowns list ", "Update cityTown List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {

                        cityTown = new CityTown();
                        cityTown.CityTownName = e.DisplayValue.ToString();
                        cityTown.ProvinceID = Convert.ToInt32(this.lookUpEditProvince.EditValue);
                        cityTown.Save();
                        this.LoadCityTowns();
                        e.Handled = true;
                    }
                }
            }
        }

        private void lookUpEditBarangay_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue != null)
            {
                Barangay barangay = new Barangay();
                barangay = barangay.GetByName(e.DisplayValue.ToString(), Convert.ToInt32(this.LookUpEditTownCity.EditValue));
                if (barangay == null)
                {
                    if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the barangays list ", "Update barangay List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {

                        barangay = new Barangay();
                        barangay.BarangayName = e.DisplayValue.ToString();
                        barangay.CityTownID = Convert.ToInt32(this.LookUpEditTownCity.EditValue);
                        barangay.Save();
                        this.LoadBarangays();
                        e.Handled = true;
                    }
                }
            }
        }

        private void layoutControlItemCityTown_Hiding(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                //this.xpDataViewCityTown = null;

            }
        }

        private void layoutControlItemCityTown_Showing(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                this.LoadCityTowns();

            }
        }

        private void layoutControlItemBarangay_Hiding(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                //this.xpDataViewBarangay = null;

            }
        }

        private void layoutControlItemBarangay_Showing(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                this.LoadBarangays();

            }
        }

        private void PutAddress1()
        {
            if (IsEditMode || IsAppendMode)
            {
                textEditAddress1.EditValue = "";
                if (this.textEditHouseStreet.EditValue != null)
                    if (this.textEditHouseStreet.EditValue != null)
                        if (this.textEditHouseStreet.Text != "")
                            if (this.textEditAddress1.EditValue != null)
                                this.textEditAddress1.EditValue = this.textEditHouseStreet.Text.Trim();
                //else
                //    this.textEditAddress1.EditValue = this.textEditHouseStreet.Text.Trim();

                if (this.lookUpEditBarangay.EditValue != null)
                    if (this.lookUpEditBarangay.EditValue != null)
                        if (this.lookUpEditBarangay.Text != "")
                            if (this.textEditAddress1.EditValue != null)
                                this.textEditAddress1.EditValue += ", " + this.lookUpEditBarangay.Text.Trim();
                            else
                                this.textEditAddress1.EditValue += this.lookUpEditBarangay.Text.Trim();

                if (this.LookUpEditTownCity.EditValue != null)
                    if (this.LookUpEditTownCity.EditValue != null)
                        if (this.LookUpEditTownCity.Text != "")
                            if (this.textEditAddress1.EditValue != null)
                                this.textEditAddress1.EditValue += ", " + this.LookUpEditTownCity.Text.Trim();
                            else
                                this.textEditAddress1.EditValue += this.LookUpEditTownCity.Text.Trim();

                if (this.lookUpEditProvince.EditValue != null)
                    if (this.lookUpEditProvince.EditValue != null)
                        if (this.lookUpEditProvince.Text != "")
                            if (this.textEditAddress1.EditValue != null)
                                this.textEditAddress1.EditValue += ", " + this.lookUpEditProvince.Text.Trim();
                            else
                                this.textEditAddress1.EditValue += this.lookUpEditProvince.Text.Trim();

            }
        }

        private void lookUpEditSubdivision_EditValueChanged(object sender, EventArgs e)
        {
            if (this.lookUpEditSubdivision.EditValue != null)
            {
                if (this.lookUpEditSubdivision.EditValue.ToString() != "")
                    this.IsNotEmpty = true;
            }
        }


        public void RestoreDefaultLayout()
        {

            this.layoutControl.RestoreDefaultLayout();


        }
        public void ResetLayout()
        {
            if (MessageBox.Show("Do you want to Reset layout to Default?", "Reset Layout", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.layoutControl.RestoreDefaultLayout();
        }

        private void textEditHouseStreet_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditHouseStreet.EditValue != null)
            {
                if (this.textEditHouseStreet.EditValue.ToString() != "")
                {
                    this.IsNotEmpty = true;
                    PutAddress1();
                }
            }
        }

        private void textEditHouseStreet_Click(object sender, EventArgs e)
        {
            IsEditMode = true;
        }

    }
}
