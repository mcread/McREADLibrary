using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.IO;
using System.Linq;
//using DocumentFormat.OpenXml.Packaging;
//using DocumentFormat.OpenXml.Wordprocessing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Excel=Microsoft.Office.Interop.Excel;
using Word=Microsoft.Office.Interop.Word;
using DevExpress.Data.Filtering;
using Enterprise.Types.Generated.XPO.PersonalData;
using Enterprise.Types.GeneratedTypes.XPO;
//using Enterprise.Types.GeneratedTypes.XPO.Housing;
using housing=Enterprise.Types.Generated.XPO.Enterprise.Housing;
using McREAD.Utilities;

namespace Enterprise.Controls
{
    public partial class xctlPersonalInfoHousing : DevExpress.XtraEditors.XtraUserControl
    {
        private Nullable<int> _ResumeId;
        private Nullable<int> _PersonnelId;
        private Nullable<int> _ContactId;
        private Nullable<int> _CustomerId;

        private Session session;
        protected Biodata persData;

        public xctlPersonalInfoHousing()
        {
            InitializeComponent();
            this.spinEditTermsOfPayment.Enabled = false;
            this.spinEditEquityInterest.Enabled = false;

        }


        public delegate void OnCommissionSetupEventHandler(object sender, EventArgs e);

        public event OnCommissionSetupEventHandler OnCommissionSetupEvent;

        protected virtual void RaiseOnCommissionSetupEvent()
        {
            if (OnCommissionSetupEvent != null)
            {
                OnCommissionSetupEvent(this, new EventArgs());
            }
        }

        public delegate void OnARAccountAlreadySetupEventHandler(object sender, EventArgs e);

        public event OnARAccountAlreadySetupEventHandler OnARAccountAlreadySetupEvent;

        protected virtual void RaiseOnARAccountAlreadySetupEvent()
        {
            if (OnARAccountAlreadySetupEvent != null)
            {
                OnARAccountAlreadySetupEvent(this, new EventArgs());
            }
        }

        public delegate void OnAdjustmentAlreadySetupEventHandler(object sender, EventArgs e);

        public event OnAdjustmentAlreadySetupEventHandler OnAdjustmentAlreadySetupEvent;

        protected virtual void RaiseOnAdjustmentAlreadySetupEvent()
        {
            if (OnAdjustmentAlreadySetupEvent != null)
            {
                OnAdjustmentAlreadySetupEvent(this, new EventArgs());
            }
        }

        public Nullable<int> ResumeId
        {
            get { return _ResumeId; }
            set
            {
                _ResumeId = value;
            }
        }


        public Nullable<int> CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
            }
        }



        public Nullable<int> ContactId
        {
            get { return _ContactId; }
            set
            {
                _ContactId = value;
            }
        }


        public Nullable<int> PersonnelId
        {
            get { return _PersonnelId; }
            set
            {
                _PersonnelId = value;
            }
        }



        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private housing.HouseModel HouseModel;

        //   private McREAD.Utilities.CFunctions fnc = new McREAD.Utilities.CFunctions();
        private void xctlPersonalInfo_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                //this.subDivisionTableAdapter.Fill(this.enterpriseDataset.SubDivision);
                this.houseModelTableAdapter.Fill(this.enterpriseDataset.HouseModel);
                this.contactViewTableAdapter.Fill(this.enterpriseDataset.ContactView);
              //  this.customerTableAdapter.FillByCustomerType(this.enterpriseDataset.Customer, "F");
                this.spinEditCommssionPercentage.EditValue = 5;


                LoadxpDataViewCustomers();
                LoadxpDataViewSubDivision();
                if (persData != null)
                    if (persData.ResumeID > 0)
                    {
                        this.simpleButtonBankAdd.Enabled = true;
                        this.simpleButtonBankEdit.Enabled = true;
                        this.simpleButton_BankDelete.Enabled = true;
                        LoadBankInfo(persData.ResumeID);
                    }
                    else
                    {
                        this.simpleButtonBankAdd.Enabled = false;
                        this.simpleButtonBankEdit.Enabled = false;
                        this.simpleButton_BankDelete.Enabled = false;
                    }
            }

        }

        private void LoadxpDataViewCustomers()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
    McREAD.Utilities.MoreFunctions.GetFields(xpDataViewCustomers) + " FROM Customer WHERE CustomerType='F' OR CustomerId=" + CustomerId.ToString();
                SelectedData Customer = new Session().ExecuteQuery(strSQL);
                xpDataViewCustomers.LoadData(Customer);

                strSQL = "";
            }
        }
        private void LoadxpDataViewSubDivision()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSubDivision) + " FROM SubDivision";
                SelectedData subd = new Session().ExecuteQuery(strSQL);
                xpDataViewSubDivision.LoadData(subd);

                strSQL = "";
            }
        }

        private void LoadBankInfo(int ResumeId)
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
                   McREAD.Utilities.MoreFunctions.GetFields(xpDataViewBankInfo) + " FROM PersonalBankInfo WHERE ResumeId=" + persData.ResumeID.ToString();
                SelectedData BankInfo = new Session().ExecuteQuery(strSQL);
                xpDataViewBankInfo.LoadData(BankInfo);
            }
        }
        public void RestoreLayout(string name)
        {

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlPageBasicInfo);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlPageEmploymentInfo);
            //  McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlPageHousingInfo);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlPageSpouseInfo);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlCharacterReference);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlParentInfo);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridViewPersonalBankInfo);
            this.xctlContactInfoApplicant.RestoreLayout(this.Name);
            this.xctlContactInfoEmployer.RestoreLayout(this.Name);
            this.xctlContactInfoSpouse.RestoreLayout(this.Name);
            this.xctlContactInfoCustomerContact.RestoreLayout(this.Name);
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.RestoreLayout(this.Name);
            this.xctlNameInfoApplicant.RestoreLayout(this.Name);
            this.xctlNameInfoFather.RestoreLayout(this.Name);
            this.xctlNameInfoMother.RestoreLayout(this.Name);
            this.xctlNameInfoSpouse.RestoreLayout(this.Name);
            this.xctlNameInfoDependent1.RestoreLayout(this.Name);
            this.xctlNameInfoDependent2.RestoreLayout(this.Name);
            this.xctlNameInfoDependent3.RestoreLayout(this.Name);
            this.xctlNameInfoDependent4.RestoreLayout(this.Name);
            this.xctlNameInfoDependent5.RestoreLayout(this.Name);

        }

        private void lookUpEditHouseUnit_EditValueChanged(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                SearchLookUpEdit lookup = sender as SearchLookUpEdit;
                if (lookup.EditValue != null)
                {
                    int[] ints = lookup.EditValue.ToString().Split(',').Select(int.Parse).ToArray();
                    string lots = "";
                    double lotArea = 0;
                    foreach (int n in ints)
                    {
                        housing.HousingUnit house = housing.HousingUnit.Load(Convert.ToInt32(n));
                        if (lots == "")
                            lots = house.LotNo.ToString();
                        else
                            lots += "," + house.LotNo.ToString();

                        this.textEditHouseModel.EditValue = house.HouseModelId;
                        this.spinEditBlockNo.EditValue = house.BlockNo;
                        this.checkEditLotNos.EditValue = lots;
                        lotArea += Convert.ToDouble(house.LotArea);
                        this.calcEditLotArea.EditValue = lotArea;
                        this.calcEditPackagePrice.EditValue = house.UnitPrice;
                        this.calcEditReservedAmount.EditValue = house.ReservationAmount;
                        this.radioGroupIsCornerLot.EditValue = house.IsCornerLot;
                        HouseModel = housing.HouseModel.Load(house.HouseModelId);
                    }
                }
            }
        }

        private void lookUpEditSubDivision_EditValueChanged(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                LookUpEdit lookup = sender as LookUpEdit;
                if (lookup.EditValue != null)
                    this.housingUnitsViewTableAdapter.FillByVacantBySubdivisionId(this.enterpriseDataset.HousingUnitsView, Convert.ToInt32(lookup.EditValue));
                else
                    this.enterpriseDataset.HousingUnitsView.Clear();
            }
        }

        private Customer customer;

        private Dependent dep1;
        private Dependent dep2;
        private Dependent dep3;
        private Dependent dep4;
        private Dependent dep5;

        public void SaveAsCustomer(int customerId, Session session = null)
        {
            if (session == null)
                session = new Session();
            if (persData == null)
            {
                persData = new Biodata(session);
            }
            customer = (Customer)session.GetObjectByKey(typeof(Customer), Convert.ToInt32(customerId));

            persData.CustomerId = customerId;
            persData.ContactId = ContactId;
            persData.PersonnelId = PersonnelId;
            if (IsPhotoChanged)
                if (pictureEditApplicant.Image != null)
                    persData.Photograph = McREAD.Utilities.MoreFunctions.ImageToByteArray(pictureEditApplicant.Image);
            this.xctlContactInfoApplicant.SaveContactInfo();
            if (this.xctlContactInfoApplicant.contactInfo != null)
            {
                persData.ContactInfoId = this.xctlContactInfoApplicant.contactInfo.ContactInfoId;
                customer.ContactInfoId = Convert.ToInt32(persData.ContactInfoId);
                customer.Save();
            }

            if (this.textEditCustomerContactName.EditValue != null)
            {
                customer.ContactPerson = this.textEditCustomerContactName.EditValue.ToString();
                if (this.textEditCustomerContactTitle.EditValue != null)
                    customer.ContactTitle = Convert.ToString(this.textEditCustomerContactTitle.EditValue);
                if (this.xctlContactInfoCustomerContact.contactInfo != null)
                {
                    customer.ContactPersonContactId = xctlContactInfoCustomerContact.contactInfo.ContactInfoId;
                }
                customer.Save();
            }

            //persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
            persData.LastName = this.xctlNameInfoApplicant.LastName;
            persData.FirstName = this.xctlNameInfoApplicant.FirstName;
            persData.MiddleName = this.xctlNameInfoApplicant.MiddleName;

            persData.Sex = Convert.ToChar(this.radioGroupSex.EditValue);
            persData.CivilStatus = Convert.ToChar(this.radioGroupCivilStatus.EditValue);
            persData.Citizenship = Convert.ToString(this.textEditCitizenship.EditValue);
            persData.ResidenceDuration = Convert.ToDouble(this.spinEditYearsOfStay.EditValue);
            if (this.dateEditBirthDate.EditValue != null)
                persData.Birthdate = Convert.ToDateTime(this.dateEditBirthDate.EditValue);
            persData.BirthPlace = Convert.ToString(this.textEditBirthPlace.EditValue);
            if (this.dateEditCTCIssueDate.EditValue != null)
                persData.CTCIssueDate = Convert.ToDateTime(this.dateEditCTCIssueDate.EditValue);
            persData.CTCIssuePlace = Convert.ToString(textEditCTCIssuePlace.EditValue);
            persData.CTCNo = Convert.ToString(this.textEditCommTaxCertNo.EditValue);
            //employment info
            persData.TIN = Convert.ToString(this.textEditApplicantTIN.EditValue);
            persData.SSS = Convert.ToString(this.textEditApplicantSSNo.EditValue);

            persData.GSISNo = Convert.ToString(this.textEditApplicantGSISNo.EditValue);
            persData.PassportNo = Convert.ToString(this.textEditPassportNo.EditValue);
            persData.HDMFNo = Convert.ToString(this.textEditHDMFNo.EditValue);
            persData.Occupation = Convert.ToString(this.textEditApplicantOccupation.EditValue);
            persData.EmployerBusinessName = Convert.ToString(this.textEditEmployerOrBusinessName.EditValue);
            this.xctlContactInfoEmployer.SaveContactInfo();
            if (this.xctlContactInfoEmployer.contactInfo != null)
                persData.EmployerBusinessContactInfoId = this.xctlContactInfoEmployer.contactInfo.ContactInfoId;
            persData.Salary = Convert.ToDouble(this.calcEditIncomePerMonth.EditValue);
            persData.OtherIncome = Convert.ToDouble(this.calcEditOtherIncome.EditValue);
            persData.EmploymentDuration = Convert.ToDouble(this.spinEditLengthOfStay.EditValue);
            if (this.textEditDesignation.EditValue != null)
                persData.Designation = Convert.ToString(this.textEditDesignation.EditValue);
            if (this.textEditAssignedDepartment.EditValue != null)
                persData.AssignedDepartment = Convert.ToString(this.textEditAssignedDepartment.EditValue);

            string ecoAct = "";
            foreach (DevExpress.XtraEditors.Controls.CheckedListBoxItem item in this.checkedListBoxControlEconomicActivity.Items)
            {
                if (item.CheckState == CheckState.Checked)
                    if (ecoAct != "")
                        ecoAct += "," + item.Value.ToString();
                    else
                        ecoAct = item.Value.ToString();
            }
            if (ecoAct != "")
                persData.EconomicActivity = ecoAct;

            //spouse info
            persData.SpouseName = this.xctlNameInfoSpouse.NameDetails.FullName;
            persData.SpouseLastName = this.xctlNameInfoSpouse.LastName;
            persData.SpouseFirstName = this.xctlNameInfoSpouse.FirstName;
            persData.SpouseMiddleName = this.xctlNameInfoSpouse.MiddleName;
            persData.SpouseNameSuffix = this.xctlNameInfoSpouse.NameSuffix;

            if (this.dateEditSpouseDateOfBirth.EditValue != null)
                persData.SpouseDateOfBirth = Convert.ToDateTime(this.dateEditSpouseDateOfBirth.EditValue);
            persData.SpouseBirthPlace = Convert.ToString(this.textEditSpouseBirthPlace.EditValue);
            persData.SpouseCitizenship = Convert.ToString(this.textEditSpouseCitizenship.EditValue);
            persData.SpouseTIN = Convert.ToString(this.textEditSpouseTIN.EditValue);
            this.xctlContactInfoSpouse.SaveContactInfo();
            if (this.xctlContactInfoSpouse.contactInfo != null)
                persData.SpouseContactInfoId = this.xctlContactInfoSpouse.contactInfo.ContactInfoId;
            persData.SpouseEmployerOrBusinessName = Convert.ToString(this.textEditSpouseEmployerOrBusinessName.EditValue);
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.SaveContactInfo();
            if (this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo != null)
                persData.SpouseEmployerBusinessContactInfoId = this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo.ContactInfoId;
            persData.SpouseOccupation = Convert.ToString(this.textEditSpouseOccupation.EditValue);
            persData.SpouseDesignation = Convert.ToString(this.textEditSpouseDesignation.EditValue);
            persData.SpouseSalary = Convert.ToDouble(this.calcEditSpouseSalary.EditValue);
            persData.SpouseOtherIncome = Convert.ToDouble(this.calcEditSpouseOtherIncome.EditValue);
            if (this.textEditSpouseDesignation.EditValue != null)
                persData.SpouseDesignation = Convert.ToString(this.textEditSpouseDesignation.EditValue);


            //parentsinfo
            persData.FatherLastName = this.xctlNameInfoFather.LastName;
            persData.FatherFirstName = this.xctlNameInfoFather.FirstName;
            persData.FatherMiddleName = this.xctlNameInfoFather.MiddleName;
            persData.FatherNameSuffix = this.xctlNameInfoFather.NameSuffix;
            persData.MotherLastName = this.xctlNameInfoMother.LastName;
            persData.MotherFirstName = this.xctlNameInfoMother.FirstName;
            persData.MotherMiddleName = this.xctlNameInfoMother.MiddleName;

            //ReferenceInfo
            persData.Refer1Name = Convert.ToString(this.textEditReference1Name.EditValue);
            persData.Refer2Name = Convert.ToString(this.textEditReference2Name.EditValue);
            persData.Refer3Name = Convert.ToString(this.textEditReference3Name.EditValue);

            persData.Refer1Address = Convert.ToString(this.textEditReference1Address.EditValue);
            persData.Refer2Address = Convert.ToString(this.textEditReference2Address.EditValue);
            persData.Refer3Address = Convert.ToString(this.textEditReference3Address.EditValue);

            persData.Refer1Phone = Convert.ToString(this.textEditReference1Phone.EditValue);
            persData.Refer2Phone = Convert.ToString(this.textEditReference2Phone.EditValue);
            persData.Refer3Phone = Convert.ToString(this.textEditReference3Phone.EditValue);



            //persData.EmployerBusinessContactInfoId = Convert.ToInt32(this.xctlContactInfoEmployer.contactInfo.ContactInfoId);
            //persData.SpouseEmployerBusinessContactInfoId  = Convert.ToInt32(this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo.ContactInfoId);

            persData.Save();

            ResumeId = persData.ResumeID;
            bool isChanged = false;

            if (this.xpCollectionPersonalBankInfo.Count > 0)
                foreach (PersonalBankInfo item in xpCollectionPersonalBankInfo)
                {
                    if (item.ResumeId == 0)
                        item.ResumeId = persData.ResumeID;
                    item.Save();
                }


            //Dependent info

            if (this.xctlNameInfoDependent1.LastName != null)
            {
                if (persData.Dependent1Id > 0)
                    dep1 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent1Id)) as Dependent;
                else
                    dep1 = new Dependent(session);
                dep1.Lastname = this.xctlNameInfoDependent1.LastName;
                dep1.Firstname = this.xctlNameInfoDependent1.FirstName;
                dep1.Middlename = this.xctlNameInfoDependent1.MiddleName;
                dep1.NameSuffix = this.xctlNameInfoDependent1.NameSuffix;
                dep1.ResumeId = persData.ResumeID;
                dep1.Save();
                persData.Dependent1Id = dep1.DependentId;
                isChanged = true;
            }
            if (this.xctlNameInfoDependent2.LastName != null)
            {
                if (persData.Dependent2Id > 0)
                    dep2 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent2Id)) as Dependent;
                else
                    dep2 = new Dependent(session);
                dep2.Lastname = this.xctlNameInfoDependent2.LastName;
                dep2.Firstname = this.xctlNameInfoDependent2.FirstName;
                dep2.Middlename = this.xctlNameInfoDependent2.MiddleName;
                dep2.NameSuffix = this.xctlNameInfoDependent2.NameSuffix;
                dep2.ResumeId = persData.ResumeID;
                dep2.Save();
                persData.Dependent2Id = dep2.DependentId;
                isChanged = true;
            }
            if (this.xctlNameInfoDependent3.LastName != null)
            {
                if (persData.Dependent3Id > 0)
                    dep3 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent3Id)) as Dependent;
                else
                    dep3 = new Dependent(session);
                dep3.Lastname = this.xctlNameInfoDependent3.LastName;
                dep3.Firstname = this.xctlNameInfoDependent3.FirstName;
                dep3.Middlename = this.xctlNameInfoDependent3.MiddleName;
                dep3.NameSuffix = this.xctlNameInfoDependent3.NameSuffix;
                dep3.ResumeId = persData.ResumeID;
                dep3.Save();
                persData.Dependent3Id = dep3.DependentId;
                isChanged = true;
            }

            if (this.xctlNameInfoDependent4.LastName != null)
            {
                if (persData.Dependent4Id > 0)
                    dep4 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent4Id)) as Dependent;
                else
                    dep4 = new Dependent(session);
                dep4.Lastname = this.xctlNameInfoDependent4.LastName;
                dep4.Firstname = this.xctlNameInfoDependent4.FirstName;
                dep4.Middlename = this.xctlNameInfoDependent4.MiddleName;
                dep4.NameSuffix = this.xctlNameInfoDependent4.NameSuffix;
                dep4.ResumeId = persData.ResumeID;
                dep4.Save();
                persData.Dependent4Id = dep4.DependentId;
                isChanged = true;
            }
            if (this.xctlNameInfoDependent5.LastName != null)
            {
                if (persData.Dependent5Id > 0)
                    dep5 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent5Id)) as Dependent;
                else
                    dep5 = new Dependent(session);
                dep5.Lastname = this.xctlNameInfoDependent5.LastName;
                dep5.Firstname = this.xctlNameInfoDependent5.FirstName;
                dep5.Middlename = this.xctlNameInfoDependent5.MiddleName;
                dep5.NameSuffix = this.xctlNameInfoDependent5.NameSuffix;
                dep5.ResumeId = persData.ResumeID;
                dep5.Save();
                persData.Dependent5Id = dep5.DependentId;
                isChanged = true;
            }
            if (isChanged)
                persData.Save();

            if (this.lookUpEditHouseUnit.EditValue != null)
                if (Convert.ToInt32(this.lookUpEditHouseUnit.EditValue) > 0)
                {
                    customer.HousingUnitId = Convert.ToInt32(this.lookUpEditHouseUnit.EditValue);
                    customer.Save();

                    //HousingUnit house = new HousingUnit();
                    housing.HousingUnit house = (housing.HousingUnit)session.GetObjectByKey(typeof(housing.HousingUnit), Convert.ToInt32(customer.HousingUnitId));
                    house.CustomerId = customer.CustomerId;
                    house.UnitPrice = Convert.ToDecimal(this.calcEditPackagePrice.EditValue);

                    house.LoanAmount = Convert.ToDecimal(this.calcEditLoanAmount.EditValue);
                    house.LoanAmountApproved = Convert.ToDecimal(this.calcEditAmountLoanApproved.EditValue);
                    house.ReservationAmount = Convert.ToDecimal(this.calcEditReservedAmount.EditValue);
                    house.ProcessingAmount = Convert.ToDecimal(this.calcEditProcessingAmount.EditValue);
                    house.EquityAmount = Convert.ToDecimal(this.calcEditEquityAmount.EditValue);
                    house.ContactId = Convert.ToInt32(this.lookUpEditContact.EditValue);
                    house.IsAddOnProcessingFee = Convert.ToBoolean(this.checkEditProcessingFeeIsAddOn.EditValue);
                    house.IsAddOnReservationFee = Convert.ToBoolean(this.checkEditIsReservationFeeAddOn.EditValue);
                    house.PaymentMethod = Convert.ToInt32(this.radioGroupPaymentMethod.EditValue);
                    house.EquityPaymentTerm = Convert.ToInt32(this.spinEditTermsOfPayment.EditValue);
                    house.TotalContractPrice = Convert.ToDouble(this.calcEditTotalContractPrice.EditValue);
                    house.EquityInterest = Convert.ToDouble(this.spinEditEquityInterest.EditValue);
                    house.TotalEquityAmount = Convert.ToDouble(this.calcEdittoBePaidAmount.EditValue);
                    house.EquityInstallment = Convert.ToDouble(this.calcEditInstallmentAmount.EditValue);
                    house.PlaceOfContract = Convert.ToString(this.textEditPlaceOfContract.EditValue);
                    house.PlaceOfLitigation = Convert.ToString(this.textEditPlaceOfLitigation.EditValue);
                    house.DesignName = Convert.ToString(this.textEditDesignName.EditValue);
                    house.GracePeriod = Convert.ToInt32(this.spinEditGracePeriod.EditValue);
                    house.ProjectDuration = Convert.ToInt32(this.spinEditProjectDuration.EditValue);

                    if (this.textEditSalesContractWitness1.EditValue != null)
                        house.SalesContractWitness1 = Convert.ToString(this.textEditSalesContractWitness1.EditValue);
                    if (this.textEditSalesContractWitness2.EditValue != null)
                        house.SalesContractWitness2 = Convert.ToString(this.textEditSalesContractWitness2.EditValue);

                    if (this.dateEditProjectStart.IsModified)
                        house.ProjectStartDate = Convert.ToDateTime(this.dateEditProjectStart.EditValue);

                    if (this.dateEditDateOfContract.IsModified)
                        house.SalesContractDate = Convert.ToDateTime(this.dateEditDateOfContract.EditValue);

                    if (this.textEditReservationContractWitness1.EditValue != null) house.ReservationContractWitness1 = this.textEditReservationContractWitness1.EditValue.ToString();

                    if (this.textEditReservationContractWitness2.EditValue != null)
                        house.ReservationContractWitness2 = this.textEditReservationContractWitness2.EditValue.ToString();

                    //  if (this.dateEditTransactionDate.IsModified)
                    house.DateOfReservation = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
                    //if (this.dateEditDateLoanApproved.IsModified)
                    house.DateLoanApproved = Convert.ToDateTime(this.dateEditDateLoanApproved.EditValue);
                    //if (this.dateEditDateOfTakeOut.IsModified)
                    house.DateOfTakeOut = Convert.ToDateTime(this.dateEditDateOfTakeOut.EditValue);

                    house.DiscountAmount = Convert.ToDouble(this.calcEditDiscount.EditValue);
                    house.ExcessLotAmount = Convert.ToDouble(this.calcEditExcessLotAmount.EditValue);
                    house.CornerLotFee = Convert.ToDouble(this.calcEditCornerLotFee.EditValue);
                    if (this.lookUpEditFinancingInstitution.EditValue != null)
                        house.FinancingInstitutionCustomerId = Convert.ToInt32(this.lookUpEditFinancingInstitution.EditValue);
                    if (this.calcEditCommissionAmount.EditValue != null)
                        house.CommissionAmount = Convert.ToDouble(this.calcEditCommissionAmount.EditValue);

                    house.Save();
                }
        }
        public void PostToARTrade(int customer)
        {
          //  var accSetup = new Types.GeneratedTypes.XPO.CompanyAccountingSetup();
         //   accSetup = accSetup.Load(Convert.ToInt32(global::Enterprise.Controls.Properties.Settings.Default.DefaultCompanyId));
            var arp = new Enterprise.Controls.ARParameter();
            arp.CustomerId = Convert.ToInt32(CustomerId);
            //arp.ARAccountId = accSetup.AccountsReceivableNonTradeId;
            arp.DebitAccountId = HouseModel.AccountsReceivableAccountId;

            //arp.DueDate = this.xctlCustomerHeader1.DueDate;
            if (dateEditTransactionDate.EditValue != null)
                arp.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);

            arp.ReferenceDoc = this.lookUpEditHouseUnit.Text;
            arp.SessionUser = this.Tag as Enterprise.Types.GeneratedTypes.XPO.Personnel;
            arp.TotalAmount = Convert.ToDouble(this.calcEditLoanAmount.EditValue);
            //if (this.lookUpEditContact.EditValue != null)
            //    arp.ContactId = Convert.ToInt32(this.lookUpEditContact.EditValue);
            arp.CreditAccountId = HouseModel.SalesAccountId;

            var arx = new Controls.xctlAREntry();
            arx.Tag = this.Tag;
            arx.SaveARTradeEntry(arp);
            //arx = null;
            arp = null;

        }
        public void PostToEquityARTrade(int customer)
        {
           // var accSetup = new Types.GeneratedTypes.XPO.CompanyAccountingSetup();
           // accSetup = accSetup.Load(Convert.ToInt32(global::Enterprise.Controls.Properties.Settings.Default.DefaultCompanyId));
            var arp = new Enterprise.Controls.ARParameter();
            arp.CustomerId = Convert.ToInt32(CustomerId);
            //arp.ARAccountId = accSetup.AccountsReceivableNonTradeId;
            arp.DebitAccountId = HouseModel.EquityReceivableAccountId;

            //arp.DueDate = this.xctlCustomerHeader1.DueDate;
            if (dateEditTransactionDate.EditValue != null)
                arp.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);

            arp.ReferenceDoc = this.lookUpEditHouseUnit.Text;

            arp.SessionUser = this.Tag as Enterprise.Types.GeneratedTypes.XPO.Personnel;
            arp.TotalAmount = Convert.ToDouble(this.calcEditEquityAmount.EditValue);
            //if (this.lookUpEditContact.EditValue != null)
            //    arp.ContactId = Convert.ToInt32(this.lookUpEditContact.EditValue);
            arp.CreditAccountId = HouseModel.SalesAccountId;

            var arx = new Controls.xctlAREntry();
            arx.Tag = this.Tag;
            arx.SaveARTradeEntry(arp);
            //arx = null;
            arp = null;

        }
        public void PostToARNonTrade(int customer)
        {
            var accSetup = new Types.GeneratedTypes.XPO.CompanyAccountingSetup();
            accSetup = Enterprise.Controls.Globals.CompanyAccountSetup;
            var arp = new Enterprise.Controls.ARParameter();
            arp.CustomerId = Convert.ToInt32(CustomerId);
            //arp.ARAccountId = accSetup.AccountsReceivableNonTradeId;
            arp.DebitAccountId = accSetup.AccountsReceivableNonTradeId;
            //arp.DueDate = this.xctlCustomerHeader1.DueDate;
            if (dateEditTransactionDate.EditValue != null)
                arp.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);

            arp.ReferenceDoc = this.lookUpEditHouseUnit.Text;
            arp.SessionUser = this.Tag as Enterprise.Types.GeneratedTypes.XPO.Personnel;
            arp.TotalAmount = Convert.ToDouble(this.calcEditEquityAmount.EditValue);
            if (this.lookUpEditContact.EditValue != null)
                arp.ContactId = Convert.ToInt32(this.lookUpEditContact.EditValue);
            arp.CreditAccountId = HouseModel.SalesAccountId;

            var arx = new Controls.xctlAREntry();
            arx.Tag = this.Tag;
            arx.SaveARNonTradeEntry(arp);
            //arx = null;
            arp = null;

        }

        public void PostToLedgers(int CustomerId, int HousingUnitId, Session session = null)
        {
            if (session == null)
                session = new Session();
            if (Convert.ToDecimal(this.calcEditAmountLoanApproved.EditValue) == 0)
                if (this.dateEditTransactionDate.EditValue != null)
                    if (Convert.ToInt32(this.lookUpEditFinancingInstitution.EditValue) > 0)
                        PostCommissionToAP(CustomerId, HousingUnitId);

        }

        private void PostEquityToAR(int CustomerId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //var thisCustomer = new Customer(session);
            Customer thisCustomer = (Customer)session.GetObjectByKey(typeof(Customer), Convert.ToInt32(CustomerId));
            // Customer financingInstitutionCustomer = new Customer(session);
            Customer financingInstitutionCustomer = (Customer)session.GetObjectByKey(typeof(Customer), Convert.ToInt32(this.lookUpEditFinancingInstitution.EditValue));
            housing.HousingUnit house = null;
            housing.SubDivision subDivision = null;
            housing.HouseModel houseModel = null;
            //ContactInfo customerContactInfo = null;
            Contact agentBroker = null;
            // Customer applicant = Customer.GetByCustomerId(Convert.ToInt32(this.CustomerId));
            house = (housing.HousingUnit)new Session().GetObjectByKey(typeof(housing.HousingUnit), Convert.ToInt32(thisCustomer.HousingUnitId));
            if (house != null)
            {
                if (house.SubdivisionId > 0)
                    subDivision = (housing.SubDivision)session.GetObjectByKey(typeof(housing.SubDivision), Convert.ToInt32(house.SubdivisionId));
                if (house.HouseModelId > 0)
                    houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));
                if (house.ContactId > 0)
                    agentBroker = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(house.ContactId));
            }

            var frmCV = new xfrmVoucher() { Tag = this.Tag };
            frmCV.xctlVoucherHeader1.DocCode = "ARV";

            frmCV.xctlVoucherHeader1.VoucherHeaderName = thisCustomer.CustomerName;
            frmCV.xctlVoucherHeader1.CustomerId = CustomerId;
            frmCV.xctlVoucherHeader1.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
            frmCV.xctlVoucherHeader1.TotalAmount = Convert.ToDouble(this.calcEditPackagePrice.EditValue);
            frmCV.xctlVoucherHeader1.Tag = this.Tag as Enterprise.Types.GeneratedTypes.XPO.Personnel;
            frmCV.xctlVoucherHeader1.PutParticulars("To post equity receivable for real estate unit situated  in " + subDivision.SubDivisionName + ", Block: " + house.BlockNo.ToString() + ", LotNo: " + house.LotNo + ", House Model: " + houseModel.HouseModelName + ", Title No: " + house.TitleNo);

            frmCV.xctlAccountDetails1.AddDebitItem(HouseModel.AccountsReceivableAccountId, Convert.ToDecimal(this.calcEditLoanAmount.EditValue), financingInstitutionCustomer.CustomerName, customerId: Convert.ToInt32(this.lookUpEditFinancingInstitution.EditValue));

            frmCV.xctlAccountDetails1.AddDebitItem(HouseModel.EquityReceivableAccountId, Convert.ToDecimal(this.calcEditEquityAmount.EditValue), thisCustomer.CustomerName, customerId: Convert.ToInt32(CustomerId));

            frmCV.xctlAccountDetails1.AddCreditItem(HouseModel.SalesAccountId, Convert.ToDecimal(this.calcEditPackagePrice.EditValue));

            frmCV.SaveVoucher(true, true);
            var VH = frmCV.xctlVoucherHeader1.VoucherHeader;
            frmCV.xctlAccountDetails1.UpdateSubsidiaryLedgers(ref VH);
            frmCV = null;

        }

        public void PostCommissionToAP(int CustomerId, int HousingUnitId, Session session = null)
        {
            if (session == null)
                session = new Session();

            if (Convert.ToInt32(this.lookUpEditContact.EditValue) > 0)

            // if (MessageBox.Show("About to post commission payable tovalidate housing sale transaction, continue?", "Validate Real Estate Transaction", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Customer thisCustomer = (Customer)session.GetObjectByKey(typeof(Customer), Convert.ToInt32(CustomerId));
                housing.HousingUnit house = null;
                housing.SubDivision subDivision = null;
                housing.HouseModel houseModel = null;
                //ContactInfo customerContactInfo = null;
                Contact agentBroker = null;
                // Customer applicant = Customer.GetByCustomerId(Convert.ToInt32(this.CustomerId));
                house = (housing.HousingUnit)new Session().GetObjectByKey(typeof(housing.HousingUnit), Convert.ToInt32(HousingUnitId));
                if (house != null)
                {
                    if (house.SubdivisionId > 0)
                        subDivision = (housing.SubDivision)session.GetObjectByKey(typeof(housing.SubDivision), Convert.ToInt32(house.SubdivisionId));
                    if (house.HouseModelId > 0)
                        houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));
                    if (house.ContactId > 0)
                        agentBroker = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(house.ContactId));
                }

                //if (Convert.ToBoolean(this.checkEditSetCommission.EditValue))
                //{
                //var thisAgent = new Contact();
                //   Contact thisAgent = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(this.lookUpEditContact.EditValue));

                if (MessageBox.Show("About to post commission payable to " + agentBroker.ContactName + " in the amount of " + house.CommissionAmount.ToString("PhP #,###.00") + " for real estate unit situated  in " + subDivision.SubDivisionName + ", Block: " + house.BlockNo.ToString() + ", LotNo: " + house.LotNo + ", House Model: " + houseModel.HouseModelName + ", Title No: " + house.TitleNo, "Post Commission tp A/P", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    APParameter arp = new APParameter();
                    arp.ContactId = agentBroker.ContactId;
                    arp.TransactionDate = DateTime.Now;

                    arp.CreditAccountId = houseModel.CommissionsPayableAccountId;
                    arp.DebitAccountId = HouseModel.CommissionsAccountId;
                    arp.APAccountId = houseModel.CommissionsPayableAccountId;

                    //arp.DueDate = this.xctlCustomerHeader1.DueDate;
                    // if (dateEditTransactionDate.EditValue != null)
                    //    arp.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);

                    arp.ReferenceDoc = subDivision.SubDivisionName + "-P" + house.PhaseNo.ToString() + "-B" + house.BlockNo.ToString() + "-L" + house.LotNo.ToString() + "-" + houseModel.HouseModelName;

                    arp.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
                    arp.TotalAmount = Convert.ToDouble(this.calcEditCommissionAmount.EditValue);
                    //if (this.lookUpEditContact.EditValue != null)
                    //    arp.ContactId = Convert.ToInt32(this.lookUpEditContact.EditValue);
                    arp.Particulars = "To post agent/broker commission payable for real estate unit situated  in " + subDivision.SubDivisionName + ", Block: " + house.BlockNo.ToString() + ", LotNo: " + house.LotNo + ", House Model: " + houseModel.HouseModelName + ", Title No: " + house.TitleNo;

                    var arx = new xctlAPEntry();
                    int? liquidationVoucherId = null;
                    arx.SaveAPTradeEntry(liquidationVoucherId: out liquidationVoucherId, app:arp);
                    //   this.PostComm(arp,thisAgent);

                    arp = null;


                    RaiseOnARAccountAlreadySetupEvent();
                    //}
                }
            }
        }

        public void PostComm(APParameter2 app, Contact contact)
        {
            var ctlVoucherHeader = new xctlVoucherHeader();

            ctlVoucherHeader.DocCode = "APV";
            ctlVoucherHeader.ContactId = contact.ContactId;
            //var contact = new housing.Contact();
            //contact = contact.Load(app.ContactId);
            ctlVoucherHeader.Name = contact.ContactName;
            ctlVoucherHeader.TransactionDate = app.TransactionDate;
            ctlVoucherHeader.TotalAmount = app.TotalAmount;
            ctlVoucherHeader.Tag = Globals.LoggedPersonnel;
            ctlVoucherHeader.Particulars = app.Particulars;

            var voucherHeader = ctlVoucherHeader.Save("A/P Entry", true);

            var APTrade = new AccountsPayableNonTrade();
            APTrade.TransactionDate = voucherHeader.TransactionDate;
            APTrade.ContactId = voucherHeader.ContactId;
            APTrade.DocumentId = voucherHeader.DocumentId;
            APTrade.IsCancelled = false;
            APTrade.AccountId = Convert.ToInt32(app.CreditAccountId);
            APTrade.Amount = Convert.ToDecimal(app.TotalAmount);
            APTrade.Balance = APTrade.Amount;
            APTrade.DueDate = app.DueDate;
            if (app.ReferenceDoc != null)
            {
                APTrade.Reference = app.ReferenceDoc;
            }
            APTrade.Save();

            var APTradeLedger = new AccountsPayableNonTradeLedger();
            APTradeLedger.TransactionDate = voucherHeader.TransactionDate;
            APTradeLedger.AccountId = APTrade.AccountId;
            APTradeLedger.AccountsPayableNonTradeId = APTrade.AccountsPayableNonTradeId;
            APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount);
            APTradeLedger.AccountId = app.APAccountId;
            if (app.ReferenceDoc != null)
                APTradeLedger.ReferenceDoc = APTrade.Reference.Trim();
            if (app.Particulars != null)
                APTradeLedger.Remarks = app.Particulars;
            APTradeLedger.Save();


            var voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = app.DebitAccountId;
            voucherDetail.Debit = Convert.ToDecimal(APTradeLedger.Credit);
            voucherDetail.ContactId = APTrade.ContactId;
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.Save();

            voucherDetail = null;

            voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = app.CreditAccountId;
            voucherDetail.Credit = Convert.ToDecimal(APTradeLedger.Credit);
            voucherDetail.ContactId = APTrade.ContactId;
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.AccountsPayableNonTradeId = APTrade.AccountsPayableNonTradeId;
            voucherDetail.Save();

            var lastEntry = new ContactLedger();
            if (contact.LastContactLedgerId != null)
            {
                lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
            }
            var ContactLedger = new ContactLedger();
            ContactLedger.ContactId = app.ContactId;
            ContactLedger.TransactionDate = voucherHeader.TransactionDate;
            ContactLedger.DocumentId = voucherHeader.DocumentId;
            ContactLedger.DocReference = APTrade.Reference;
            if (app.Particulars != null)
                ContactLedger.Remarks += app.Particulars;

            if (lastEntry != null)
            {
                ContactLedger.PreviousBalance = lastEntry.CurrentBalance;
            }
            ContactLedger.Credit = APTrade.Amount;
            ContactLedger.CurrentBalance = ContactLedger.PreviousBalance + ContactLedger.Credit;
            ContactLedger.Posted = DateTime.Now;
            ContactLedger.PostedBy = Globals.LoggedPersonnel.PersonnelId;
            if (lastEntry != null)
            {
                ContactLedger.LastContactLedgerId = lastEntry.LastContactLedgerId;
            }
            ContactLedger.Save();

            contact.LastContactLedgerId = ContactLedger.ContactLedgerId;
            contact.Save();

        }


        public void PostAdjustment(int CustomerId, int HousingUnitId, Session session = null)
        {
            if (session == null)
                session = new Session();
            if (Convert.ToDecimal(this.calcEditAmountLoanApproved.EditValue) > 0)
                if (Convert.ToDecimal(this.calcEditAmountLoanApproved.EditValue) != Convert.ToDecimal(this.calcEditLoanAmount.EditValue))
                    if (MessageBox.Show("About to validate adjustment transaction, continue?", "Validate Real Estate Transaction", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        // var thisCustomer = new Customer();
                        Customer thisCustomer = (Customer)session.GetObjectByKey(typeof(Customer), Convert.ToInt32(CustomerId));
                        housing.HousingUnit house = null;
                        housing.SubDivision subDivision = null;
                        housing.HouseModel houseModel = null;
                        //ContactInfo customerContactInfo = null;
                        Contact agentBroker = null;
                        // Customer applicant = Customer.GetByCustomerId(Convert.ToInt32(this.CustomerId));
                        house = (housing.HousingUnit)new Session().GetObjectByKey(typeof(housing.HousingUnit), Convert.ToInt32(HousingUnitId));
                        if (house != null)
                        {
                            if (house.SubdivisionId > 0)
                                subDivision = (housing.SubDivision)session.GetObjectByKey(typeof(housing.SubDivision), Convert.ToInt32(house.SubdivisionId));
                            if (house.HouseModelId > 0)
                                houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));
                            if (house.ContactId > 0)
                                agentBroker = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(house.ContactId));
                        }
                        // var financingInstitutionCustomer = new Customer();
                        Customer financingInstitutionCustomer = (Customer)session.GetObjectByKey(typeof(Customer), Convert.ToInt32(Convert.ToInt32(this.lookUpEditFinancingInstitution.EditValue)));
                        double adjustment = 0;
                        adjustment = Convert.ToDouble(this.calcEditLoanAmount.EditValue) - Convert.ToDouble(this.calcEditAmountLoanApproved.EditValue);
                        if (adjustment != 0)
                        {
                            var frmCV = new xfrmVoucher();
                            frmCV.Tag = this.Tag;
                            frmCV.xctlVoucherHeader1.DocCode = "JV";
                            frmCV.xctlVoucherHeader1.Name = thisCustomer.CustomerName;
                            frmCV.xctlVoucherHeader1.CustomerId = CustomerId;
                            frmCV.xctlVoucherHeader1.TransactionDate = Convert.ToDateTime(this.dateEditDateLoanApproved.EditValue);


                            frmCV.xctlVoucherHeader1.TotalAmount = adjustment;
                            frmCV.xctlVoucherHeader1.Tag = this.Tag as Enterprise.Types.GeneratedTypes.XPO.Personnel;

                            frmCV.xctlVoucherHeader1.PutParticulars("To take adjustment for real estate unit situated  in " + subDivision.SubDivisionName + ", Block: " + house.BlockNo.ToString() + ", LotNo: " + house.LotNo + ", House Model: " + houseModel.HouseModelName + ", Title No: " + house.TitleNo);

                            if (adjustment > 0)
                            {

                                frmCV.xctlAccountDetails1.AddDebitItem(HouseModel.EquityReceivableAccountId, Convert.ToDecimal(adjustment), thisCustomer.CustomerName, customerId: Convert.ToInt32(CustomerId));

                                frmCV.xctlAccountDetails1.AddCreditItem(HouseModel.AccountsReceivableAccountId, Convert.ToDecimal(adjustment), "", customerId: Convert.ToInt32(financingInstitutionCustomer.CustomerId));

                            }
                            else if (adjustment < 0)
                            {
                                frmCV.xctlAccountDetails1.AddDebitItem(HouseModel.AccountsReceivableAccountId, Convert.ToDecimal(Math.Abs(adjustment)), financingInstitutionCustomer.CustomerName, customerId: Convert.ToInt32(financingInstitutionCustomer.CustomerId));

                                frmCV.xctlAccountDetails1.AddCreditItem(HouseModel.EquityReceivableAccountId, Convert.ToDecimal(Math.Abs(adjustment)), thisCustomer.CustomerName, customerId: Convert.ToInt32(CustomerId));
                            }

                            frmCV.SaveVoucher(true, true);
                            var VH = frmCV.xctlVoucherHeader1.VoucherHeader;
                            frmCV.xctlAccountDetails1.UpdateSubsidiaryLedgers(ref VH);
                            frmCV = null;
                        }

                        this.SaveAsCustomer(CustomerId);

                        RaiseOnAdjustmentAlreadySetupEvent();
                    }

        }

        public void SaveLayout(string name)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlPageBasicInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlPageEmploymentInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlPageHousingInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlPageSpouseInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlCharacterReference);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlParentInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlCustomerContact);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridViewPersonalBankInfo);
            this.xctlContactInfoApplicant.SaveLayout(this.Name);
            this.xctlContactInfoEmployer.SaveLayout(this.Name);
            this.xctlContactInfoSpouse.SaveLayout(this.Name);
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.SaveLayout(this.Name);
            this.xctlNameInfoApplicant.SaveLayout(this.Name);
            this.xctlContactInfoCustomerContact.SaveLayout(this.Name);
            this.xctlNameInfoFather.SaveLayout(this.Name);
            this.xctlNameInfoMother.SaveLayout(this.Name);
            this.xctlNameInfoSpouse.SaveLayout(this.Name);
            this.xctlNameInfoDependent1.SaveLayout(this.Name);
            this.xctlNameInfoDependent2.SaveLayout(this.Name);
            this.xctlNameInfoDependent3.SaveLayout(this.Name);
            this.xctlNameInfoDependent4.SaveLayout(this.Name);
            this.xctlNameInfoDependent5.SaveLayout(this.Name);

        }
        public void RestoreDefaultLayout(string name)
        {
            //this.xctlContactInfoApplicant.SaveLayout(name + this.xctlContactInfoApplicant.Name);
            //this.xctlContactInfoEmployer.SaveLayout(name + this.xctlContactInfoEmployer.Name);
            //this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.SaveLayout(name + this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.Name);
            //this.xctlNameInfoApplicant.SaveLayout(name + this.xctlNameInfoApplicant.Name);
            //this.xctlNameInfoSpouse.SaveLayout(name + this.xctlNameInfoSpouse.Name);
            //         this.layoutControlPage1.RestoreDefaultLayout();
            //this.layoutControlPage2.RestoreDefaultLayout();
            //this.layoutControlPageHousingInfo.RestoreDefaultLayout();
            //this.layoutControlPage4.RestoreDefaultLayout();

            this.layoutControlPageHousingInfo.RestoreDefaultLayout();
            //this.layoutControlGroupApplication.Re

        }
        private decimal oldEquityAmount = 0;
        public void Display(int customerId, int? HousingUnitId = null, Session session = null)
        {

            if (!this.IsInDesignMode())
            {
                IsInit = false;
                if (session == null)
                    session = DevExpress.Xpo.XpoDefault.Session;

                Customer customer = (Customer)session.GetObjectByKey(typeof(Customer), customerId);
                int resumeId = Convert.ToInt32(customer.ResumeId);

                persData = new Biodata(session);
                if (resumeId == 0)
                {
                    if (customer.ContactInfoId > 0)
                    {
                        persData.ContactInfoId = customer.ContactInfoId;
                        this.xctlContactInfoApplicant.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));
                    }

                    //if (customer.ContactInfoId > 0)
                    //{
                    //    persData.ContactInfoId = customer.ContactInfoId;
                    //    // persData.Save();
                    //}

                    //if (customer.ContactInfoId == 0 && persData.ContactInfoId > 0)
                    //{
                    //    customer.ContactInfoId = Convert.ToInt32(persData.ContactInfoId);
                    //    customer.Save();
                    //}

                    if (customer.ContactPerson != null)
                        this.textEditCustomerContactName.EditValue = Convert.ToString(customer.ContactPerson);
                    if (customer.ContactTitle != null)
                        this.textEditCustomerContactTitle.EditValue = Convert.ToString(customer.ContactTitle);
                    if (customer.CustomerContactInfoId > 0)
                    {
                        this.xctlContactInfoCustomerContact.DisplayContactInfo(Convert.ToInt32(customer.ContactPersonContactId));

                    }
                }
                else if (resumeId > 0)
                {
                    // customer = new Types.GeneratedTypes.XPO.Customer();

                    persData = session.GetObjectByKey(persData.ClassInfo, resumeId) as Biodata;
                    this.CustomerId = persData.CustomerId;

                    if (persData.Photograph != null)
                    {
                        this.pictureEditApplicant.Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(persData.Photograph);

                    }

                    //if (persData.CustomerId != null)
                    //    customer = (Customer)session.GetObjectByKey(typeof(Customer), Convert.ToInt32(persData.CustomerId));



                    this.ContactId = persData.ContactId;
                    this.PersonnelId = persData.PersonnelId;

                    if (persData.ContactInfoId > 0)
                        this.xctlContactInfoApplicant.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));

                    if (persData.EmployerBusinessContactInfoId > 0)
                        this.xctlContactInfoEmployer.DisplayContactInfo(Convert.ToInt32(persData.EmployerBusinessContactInfoId));

                    if (persData.SpouseEmployerBusinessContactInfoId > 0)
                        this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.DisplayContactInfo(Convert.ToInt32(persData.SpouseEmployerBusinessContactInfoId));

                    if (persData.SpouseContactInfoId > 0)
                        this.xctlContactInfoSpouse.DisplayContactInfo(Convert.ToInt32(persData.SpouseContactInfoId));

                    //persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
                    this.xctlNameInfoApplicant.LastName = persData.LastName;
                    this.xctlNameInfoApplicant.FirstName = persData.FirstName;
                    this.xctlNameInfoApplicant.MiddleName = persData.MiddleName;
                    this.xctlNameInfoApplicant.NameSuffix = persData.Suffix;
                    this.xctlNameInfoApplicant.LoadControls();
                    this.radioGroupSex.EditValue = persData.Sex;
                    this.radioGroupCivilStatus.EditValue = persData.CivilStatus;
                    this.textEditCitizenship.EditValue = persData.Citizenship;

                    this.dateEditBirthDate.EditValue = persData.Birthdate;
                    this.textEditBirthPlace.EditValue = persData.BirthPlace;
                    this.dateEditCTCIssueDate.EditValue = persData.CTCIssueDate;
                    this.textEditCTCIssuePlace.EditValue = persData.CTCIssuePlace;
                    this.textEditCommTaxCertNo.EditValue = persData.CTCNo;
                    this.textEditApplicantGSISNo.EditValue = persData.GSISNo;


                    this.dateEditSpouseDateOfBirth.EditValue = persData.SpouseDateOfBirth;
                    // this.xctlNameInfoSpouse.NameDetails.FullName = persData.SpouseName;
                    this.textEditEmployerOrBusinessName.EditValue = persData.SpouseEmployerOrBusinessName;

                    this.textEditSpouseOccupation.EditValue = persData.SpouseOccupation;
                    this.spinEditLengthOfStay.EditValue = persData.EmploymentDuration;

                    this.radioGroupSex.EditValue = persData.Sex;
                    this.textEditCitizenship.EditValue = persData.Citizenship;
                    this.spinEditYearsOfStay.EditValue = persData.ResidenceDuration;

                    this.dateEditBirthDate.EditValue = persData.Birthdate;
                    this.textEditBirthPlace.EditValue = persData.BirthPlace;

                    this.dateEditCTCIssueDate.EditValue = persData.CTCIssueDate;
                    this.textEditCTCIssuePlace.EditValue = persData.CTCIssuePlace;
                    this.textEditCommTaxCertNo.EditValue = persData.CTCNo;

                    this.textEditApplicantTIN.EditValue = persData.TIN;
                    this.textEditApplicantSSNo.EditValue = persData.SSS;

                    //persData.GSISNo = Convert.ToString(this.textEditApplicantGSISNo.EditValue);
                    this.textEditPassportNo.EditValue = persData.PassportNo;
                    this.textEditHDMFNo.EditValue = persData.HDMFNo;

                    //persData.SpouseName = this.xctlNameInfoSpouse.NameDetails.FullName;
                    this.xctlNameInfoSpouse.LastName = persData.SpouseLastName;
                    this.xctlNameInfoSpouse.FirstName = persData.SpouseFirstName;
                    this.xctlNameInfoSpouse.MiddleName = persData.SpouseMiddleName;
                    this.xctlNameInfoSpouse.NameSuffix = persData.SpouseNameSuffix;
                    //this.xctlNameInfoSpouse.DisplayAsPerson();
                    this.xctlNameInfoSpouse.NameDetails.LastName = persData.SpouseLastName;
                    this.xctlNameInfoSpouse.NameDetails.FirstName = persData.SpouseFirstName;
                    this.xctlNameInfoSpouse.NameDetails.MiddleName = persData.SpouseMiddleName;
                    this.xctlNameInfoSpouse.NameDetails.NameSuffix = persData.SpouseNameSuffix;

                    this.xctlNameInfoSpouse.LoadControls();

                    this.textEditSpouseTIN.EditValue = persData.SpouseTIN;
                    if (this.dateEditSpouseDateOfBirth.EditValue != null)
                        this.dateEditSpouseDateOfBirth.EditValue = persData.SpouseDateOfBirth;
                    this.textEditSpouseBirthPlace.EditValue = persData.SpouseBirthPlace;
                    this.textEditSpouseCitizenship.EditValue = persData.SpouseCitizenship;
                    //employment info
                    this.textEditApplicantOccupation.EditValue = persData.Occupation;
                    this.textEditDesignation.EditValue = persData.Designation;
                    this.textEditAssignedDepartment.EditValue = persData.AssignedDepartment;
                    this.textEditEmployerOrBusinessName.EditValue = persData.EmployerBusinessName;

                    this.spinEditLengthOfStay.EditValue = persData.EmploymentDuration;
                    this.textEditSpouseEmployerOrBusinessName.EditValue = persData.SpouseEmployerOrBusinessName;
                    this.textEditSpouseOccupation.EditValue = persData.SpouseOccupation;
                    this.textEditSpouseDesignation.EditValue = persData.SpouseDesignation;
                    this.calcEditSpouseSalary.EditValue = persData.SpouseSalary;
                    this.calcEditSpouseOtherIncome.EditValue = persData.SpouseOtherIncome;
                    this.calcEditIncomePerMonth.EditValue = persData.Salary;
                    this.calcEditOtherIncome.EditValue = persData.OtherIncome;

                    if (persData.EconomicActivity != null)
                    {
                        string[] ecoAct = persData.EconomicActivity.ToString().Split(',');
                        foreach (string itm in ecoAct)
                        {
                            foreach (DevExpress.XtraEditors.Controls.CheckedListBoxItem item in this.checkedListBoxControlEconomicActivity.Items)
                            {
                                if (item.Value.ToString() == itm)
                                    item.CheckState = CheckState.Checked;
                            }
                        }
                    }
                    //Dependent info


                    if (persData.Dependent1Id > 0)
                    {
                        dep1 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent1Id)) as Dependent;
                        if (dep1 != null)
                        {
                            this.xctlNameInfoDependent1.LastName = dep1.Lastname;
                            this.xctlNameInfoDependent1.FirstName = dep1.Firstname;
                            this.xctlNameInfoDependent1.MiddleName = dep1.Middlename;
                            this.xctlNameInfoDependent1.NameSuffix = dep1.NameSuffix;
                            this.xctlNameInfoDependent1.LoadControls();
                        }
                    }

                    if (persData.Dependent2Id > 0)
                    {
                        dep2 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent2Id)) as Dependent;
                        if (dep2 != null)
                        {
                            this.xctlNameInfoDependent2.LastName = dep2.Lastname;
                            this.xctlNameInfoDependent2.FirstName = dep2.Firstname;
                            this.xctlNameInfoDependent2.MiddleName = dep2.Middlename;
                            this.xctlNameInfoDependent2.NameSuffix = dep2.NameSuffix;
                            this.xctlNameInfoDependent2.LoadControls();
                        }
                    }

                    if (persData.Dependent3Id > 0)
                    {
                        dep3 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent3Id)) as Dependent;
                        if (dep3 != null)
                        {
                            this.xctlNameInfoDependent3.LastName = dep3.Lastname;
                            this.xctlNameInfoDependent3.FirstName = dep3.Firstname;
                            this.xctlNameInfoDependent3.MiddleName = dep3.Middlename;
                            this.xctlNameInfoDependent3.NameSuffix = dep3.NameSuffix;
                            this.xctlNameInfoDependent3.LoadControls();
                        }
                    }
                    if (persData.Dependent4Id > 0)
                    {
                        dep4 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent4Id)) as Dependent;
                        if (dep4 != null)
                        {
                            this.xctlNameInfoDependent4.LastName = dep4.Lastname;
                            this.xctlNameInfoDependent4.FirstName = dep4.Firstname;
                            this.xctlNameInfoDependent4.MiddleName = dep4.Middlename;
                            this.xctlNameInfoDependent4.NameSuffix = dep4.NameSuffix;
                            this.xctlNameInfoDependent4.LoadControls();
                        }
                    }
                    if (persData.Dependent5Id > 0)
                    {
                        dep5 = session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent5Id)) as Dependent;
                        if (dep5 != null)
                        {
                            this.xctlNameInfoDependent5.LastName = dep5.Lastname;
                            this.xctlNameInfoDependent5.FirstName = dep5.Firstname;
                            this.xctlNameInfoDependent5.MiddleName = dep5.Middlename;
                            this.xctlNameInfoDependent5.NameSuffix = dep5.NameSuffix;
                            this.xctlNameInfoDependent5.LoadControls();
                        }
                    }
                    //parentsinfo
                    this.xctlNameInfoFather.LastName = persData.FatherLastName;
                    this.xctlNameInfoFather.FirstName = persData.FatherFirstName;
                    this.xctlNameInfoFather.MiddleName = persData.FatherMiddleName;
                    this.xctlNameInfoFather.NameSuffix = persData.FatherNameSuffix;
                    this.xctlNameInfoFather.LoadControls();
                    this.xctlNameInfoMother.LastName = persData.MotherLastName;
                    this.xctlNameInfoMother.FirstName = persData.MotherFirstName;
                    this.xctlNameInfoMother.MiddleName = persData.MotherMiddleName;
                    this.xctlNameInfoMother.LoadControls();
                    //ReferenceInfo
                    this.textEditReference1Name.EditValue = persData.Refer1Name;
                    this.textEditReference2Name.EditValue = persData.Refer2Name;
                    this.textEditReference3Name.EditValue = persData.Refer3Name;

                    this.textEditReference1Address.EditValue = persData.Refer1Address;
                    this.textEditReference2Address.EditValue = persData.Refer2Address;
                    this.textEditReference3Address.EditValue = persData.Refer3Address;

                    this.textEditReference1Phone.EditValue = persData.Refer1Phone;
                    this.textEditReference2Phone.EditValue = persData.Refer2Phone;
                    this.textEditReference3Phone.EditValue = persData.Refer3Phone;

                    this.xpCollectionPersonalBankInfo = new XPCollection(session, typeof(PersonalBankInfo), CriteriaOperator.Parse("ResumeId=" + persData.ResumeID));
                    if (this.xpCollectionPersonalBankInfo.Count > 0)
                        this.gridControlPersonalBankInfo.DataSource = this.xpCollectionPersonalBankInfo;

                }

                if (HousingUnitId != null)
                {

                    //HousingUnit house = new HousingUnit();
                    housing.HousingUnit house = (housing.HousingUnit)session.GetObjectByKey(typeof(housing.HousingUnit), Convert.ToInt32(HousingUnitId));
                    this.housingUnitsViewTableAdapter.FillBySubdivisionId(this.enterpriseDataset.HousingUnitsView, Convert.ToInt32(house.SubdivisionId));
                    this.lookUpEditSubDivision.EditValue = house.SubdivisionId;
                    this.lookUpEditHouseUnit.EditValue = house.HousingUnitId;
                    if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType != 'M')
                        this.lookUpEditHouseUnit.Properties.ReadOnly = true;

                    this.textEditHouseModel.EditValue = house.HouseModelId;
                    HouseModel = housing.HouseModel.Load(house.HouseModelId);

                    this.spinEditBlockNo.EditValue = house.BlockNo;

                    //this.checkEditLotNos.EditValue = house.LotNo;
                    this.radioGroupIsCornerLot.EditValue = house.IsCornerLot;
                    this.calcEditReservedAmount.EditValue = house.ReservationAmount;
                    this.calcEditProcessingAmount.EditValue = house.ProcessingAmount;
                    this.calcEditEquityAmount.EditValue = house.EquityAmount;
                    this.calcEditPackagePrice.EditValue = house.UnitPrice;
                    this.calcEditLoanAmount.EditValue = house.LoanAmount;
                    this.dateEditTransactionDate.EditValue = house.DateOfReservation;
                    this.dateEditDateLoanApproved.EditValue = house.DateLoanApproved;
                    this.calcEditAmountLoanApproved.EditValue = house.LoanAmountApproved;
                    this.lookUpEditFinancingInstitution.EditValue = house.FinancingInstitutionCustomerId;
                    this.dateEditDateOfTakeOut.EditValue = house.DateOfTakeOut;
                    this.lookUpEditContact.EditValue = house.ContactId;
                    oldEquityAmount = house.EquityAmount;

                    this.calcEditTotalContractPrice.EditValue = house.TotalContractPrice;
                    this.calcEditDiscount.EditValue = house.DiscountAmount;
                    this.calcEdittoBePaidAmount.EditValue = house.TotalEquityAmount;
                    this.calcEditInstallmentAmount.EditValue = house.EquityInstallment;
                    this.spinEditTermsOfPayment.EditValue = house.EquityPaymentTerm;
                    this.spinEditEquityInterest.EditValue = house.EquityInterest;
                    this.checkEditIsReservationFeeAddOn.EditValue = house.IsAddOnReservationFee;
                    this.checkEditProcessingFeeIsAddOn.EditValue = house.IsAddOnProcessingFee;

                    this.radioGroupPaymentMethod.EditValue = house.PaymentMethod;
                    this.radioGroupMonthsToPay.EditValue = house.EquityPaymentTerm;
                    this.textEditPlaceOfContract.EditValue = house.PlaceOfContract;
                    this.textEditPlaceOfLitigation.EditValue = house.PlaceOfLitigation;
                    this.textEditDesignName.EditValue = house.DesignName;
                    this.textEditSalesContractWitness1.EditValue = house.SalesContractWitness1;
                    this.textEditSalesContractWitness2.EditValue = house.SalesContractWitness2;
                    this.spinEditProjectDuration.EditValue = house.ProjectDuration;
                    this.spinEditGracePeriod.EditValue = house.GracePeriod;

                    this.dateEditProjectStart.EditValue = house.ProjectStartDate;
                    this.dateEditDateOfContract.EditValue = house.SalesContractDate;

                    this.calcEditExcessLotAmount.EditValue = house.ExcessLotAmount;
                    this.calcEditCornerLotFee.EditValue = house.CornerLotFee;

                    this.SetHousingApp(false);

                    //this.calcEditTotalContractPrice.EditValue=
                    if (house.LoanAmountApproved > 0)
                        RaiseOnAdjustmentAlreadySetupEvent();

                    if (house.LoanAmount > 0)
                        RaiseOnARAccountAlreadySetupEvent();

                }
            }
        }

        private void checkEditSetCommission_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            if (Convert.ToBoolean(chk.EditValue))
                ComputeCommission();
        }

        private void ComputeCommission()
        {
            if (this.calcEditPackagePrice.EditValue != null)
                this.calcEditCommissionAmount.EditValue = Convert.ToDecimal(this.calcEditPackagePrice.EditValue) * Convert.ToDecimal(spinEditCommssionPercentage.EditValue) / 100;


        }

        private void spinEditCommssionPercentage_EditValueChanged(object sender, EventArgs e)
        {
            ComputeCommission();
        }
        private void calcEditLoanAmount_EditValueChanged(object sender, EventArgs e)
        {
            ComputeAddOn();
            ComputeEquity();
            computeInstallment();

        }

        private void calcEditAmountLoanApproved_EditValueChanged(object sender, EventArgs e)
        {
            ComputeEquity();
        }

        private void calcEditPackagePrice_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToDouble(this.calcEditLoanAmount.EditValue) > Convert.ToDouble(this.calcEditPackagePrice.EditValue))
                this.calcEditLoanAmount.EditValue = this.calcEditPackagePrice.EditValue;
            ComputeAddOn();
            ComputeEquity();
        }

        private void ComputeEquity()
        {
            if (Convert.ToDecimal(this.calcEditPackagePrice.EditValue) > 0)
                if (Convert.ToDecimal(this.calcEditLoanAmount.EditValue) > 0)
                    this.calcEditEquityAmount.EditValue = Convert.ToDecimal(this.calcEditTotalContractPrice.EditValue) - Convert.ToDecimal(this.calcEditLoanAmount.EditValue); //- Convert.ToDecimal(this.calcEditExcessLotAmount.EditValue);
                else
                    if (Convert.ToDecimal(this.calcEditLoanAmount.EditValue) > 0)
                    this.calcEditEquityAmount.EditValue = Convert.ToDecimal(this.calcEditPackagePrice.EditValue) - Convert.ToDecimal(this.calcEditLoanAmount.EditValue);

            // computeInstallment();
            //this.calcEditTotalContractPrice.EditValue
        }
        private void calcEditCommissionAmount_EditValueChanged(object sender, EventArgs e)
        {

        }

        public static void FillPersonalInfoSheet(int customerId, int? HousingUnitId = null, string xlsxFile = null, Session session = null)
        {
            try
            {
                if (session == null)
                    session = new Session();

                Customer customer = (Customer)session.GetObjectByKey(typeof(Customer), customerId);

                bool IsExist = false;
                if (xlsxFile == null)
                    if (Enterprise.Controls.Properties.Settings.Default.InfoSheetFilePath != null)
                        IsExist = System.IO.File.Exists(Enterprise.Controls.Properties.Settings.Default.InfoSheetFilePath.ToString());
                if (IsExist)
                    xlsxFile = global::Enterprise.Controls.Properties.Settings.Default.InfoSheetFilePath.ToString();
                else
                {
                    xlsxFile = McREAD.Utilities.VBFunctions.OpenFile("Source Information Sheet", "Excel Files|*.xlsx").FileName;
                    Enterprise.Controls.Properties.Settings.Default.InfoSheetFilePath = xlsxFile;
                    Enterprise.Controls.Properties.Settings.Default.Save();
                }
                
                Biodata persData;
                uint lineNumber = 0;
                persData = new Biodata(session);
                int resumeId = Convert.ToInt32(customer.ResumeId);
                ArrayList cells = new ArrayList();
                if (resumeId > 0)
                {
                    // customer = new Types.GeneratedTypes.XPO.Customer();
                    McREAD.Utilities.CellInfo cell;

                    persData = persData.Session.GetObjectByKey(persData.ClassInfo, resumeId) as Biodata;

                    McREAD.Utilities.CellInfo c1 = null;
                    McREAD.Utilities.CellInfo c2 = null;
                    McREAD.Utilities.CellInfo c3 = null;

                    if (persData.LastName != null)
                    {
                        c1 = new McREAD.Utilities.CellInfo { Text = persData.LastName.ToUpper(), ColumnName = "A", RowIndex = 5 }; cells.Add(c1);
                    }
                    if (persData.FirstName != null)
                    {
                        string fname = persData.FirstName;
                        if (persData.Suffix != null)
                            fname += " " + persData.Suffix;
                        c2 = new McREAD.Utilities.CellInfo { Text = fname.ToUpper(), ColumnName = "D", RowIndex = 5 }; cells.Add(c2);
                    }
                    if (persData.MiddleName != null)
                    {
                        c3 = new McREAD.Utilities.CellInfo { Text = persData.MiddleName.ToUpper(), ColumnName = "G", RowIndex = 5 }; cells.Add(c3);
                    }




                    //this.CustomerId = persData.CustomerId;
                    ContactInfo contactInfo = new ContactInfo();
                    if (customer.ContactInfoId > 0)
                        contactInfo = contactInfo.Load(Convert.ToInt32(customer.ContactInfoId));
                    string sex = "";
                    if (persData.Sex == 'M')
                        sex = "MALE";
                    else
                        sex = "FEMALE";

                    cell = new McREAD.Utilities.CellInfo() { Text = sex, ColumnName = "B", RowIndex = 7 };
                    cells.Add(cell); cell = null;
                    if (persData.CivilStatus != null)
                    {
                        string status = "";
                        switch (persData.CivilStatus)
                        {
                            case 'S':
                                status = "SINGLE";
                                break;
                            case 'M':
                                status = "MARRIED";
                                break;
                            case 'W':
                                status = "WIDOWED";
                                break;
                            case 'D':
                                status = "SEPARATED";
                                break;

                        }
                        cell = new McREAD.Utilities.CellInfo() { Text = status.ToString(), ColumnName = "F", RowIndex = 7 };
                        cells.Add(cell); cell = null;
                    }
                    cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(persData.Birthdate).Date.ToShortDateString().ToString(), ColumnName = "B", RowIndex = 8 };
                    cells.Add(cell); cell = null;

                    if (persData.BirthPlace != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.BirthPlace.ToString(), ColumnName = "E", RowIndex = 8 };
                        cells.Add(cell); cell = null;
                    }
                    if (contactInfo != null)
                    {
                        if (contactInfo.Address1 != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Address1.ToString(), ColumnName = "B", RowIndex = 9 };
                            cells.Add(cell); cell = null;
                        }
                        if (persData.ResidenceDuration > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.ResidenceDuration.ToString(), ColumnName = "D", RowIndex = 10 };
                            cells.Add(cell); cell = null;
                        }
                        if (persData.Citizenship != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.Citizenship.ToString(), ColumnName = "G", RowIndex = 10 };
                            cells.Add(cell); cell = null;
                        }
                        if (contactInfo.Phone != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Phone.ToString(), ColumnName = "B", RowIndex = 11 };
                            cells.Add(cell); cell = null;
                        }
                        if (contactInfo.Email != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Email.ToString(), ColumnName = "E", RowIndex = 11 };
                            cells.Add(cell); cell = null;
                        }
                        if (contactInfo.FacebookId != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.FacebookId.ToString(), ColumnName = "B", RowIndex = 12 };
                            cells.Add(cell); cell = null;
                        }
                        //cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.facebookId.ToString(), ColumnName = "B", RowIndex = 12 };
                        //cells.Add(cell); cell = null;
                    }

                    if (persData.EconomicActivity != null)
                    {
                        string[] ecoAct = persData.EconomicActivity.ToString().Split(',');
                        string ecoActivity = "";
                        foreach (string item in ecoAct)
                        {
                            switch (item)
                            {
                                case "L":
                                    if (ecoActivity == "")
                                        ecoActivity = "Local Employment";
                                    else
                                        ecoActivity += ", " + "Local Employment";

                                    break;
                                case "O":
                                    if (ecoActivity == "")
                                        ecoActivity = "Overseas Employment";
                                    else
                                        ecoActivity += ", " + "Overseas Employment";
                                    break;
                                case "B":
                                    if (ecoActivity == "")

                                        ecoActivity = "Business";
                                    else
                                        ecoActivity += ", " + "Business";

                                    break;
                                case "S":
                                    if (ecoActivity == "")
                                        ecoActivity = "Self-Employed";
                                    else
                                        ecoActivity += ", " + "Self-Employed";

                                    break;
                            }
                        }
                        cell = new McREAD.Utilities.CellInfo() { Text = ecoActivity.ToString(), ColumnName = "B", RowIndex = 14 };
                        cells.Add(cell); cell = null;

                    }

                    if (persData.Occupation != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Occupation.ToString(), ColumnName = "F", RowIndex = 14 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.EmployerBusinessName != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.EmployerBusinessName.ToString(), ColumnName = "C", RowIndex = 15 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.Designation != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Designation.ToString(), ColumnName = "B", RowIndex = 16 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.AssignedDepartment != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.AssignedDepartment.ToString(), ColumnName = "F", RowIndex = 16 };
                        cells.Add(cell); cell = null;
                    }
                    ContactInfo employerContactInfo = new ContactInfo();
                    if (persData.EmployerBusinessContactInfoId > 0)
                    {
                        employerContactInfo = employerContactInfo.Load(Convert.ToInt32(persData.EmployerBusinessContactInfoId));
                        if (employerContactInfo.Address1 != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = employerContactInfo.Address1.ToString(), ColumnName = "C", RowIndex = 17 };
                            cells.Add(cell); cell = null;
                        }
                        if (employerContactInfo.Phone != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = employerContactInfo.Phone.ToString(), ColumnName = "C", RowIndex = 18 };
                            cells.Add(cell); cell = null;
                        }
                    }

                    if (persData.EmploymentDuration != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.EmploymentDuration.ToString(), ColumnName = "F", RowIndex = 19 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.Salary > 0)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Salary.ToString("#,##0"), ColumnName = "B", RowIndex = 20 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.OtherIncome > 0)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.OtherIncome.ToString("#,##0"), ColumnName = "G", RowIndex = 20 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.TIN != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.TIN.ToString(), ColumnName = "B", RowIndex = 21 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.CTCNo != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.CTCNo.ToString(), ColumnName = "B", RowIndex = 22 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.CTCIssueDate != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(persData.CTCIssueDate).Date.ToShortDateString(), ColumnName = "F", RowIndex = 22 };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.CTCIssuePlace != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.CTCIssuePlace.ToString(), ColumnName = "H", RowIndex = 22 };
                        cells.Add(cell); cell = null;
                    }
                    lineNumber = 23;
                    if (persData.PassportNo != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.PassportNo.ToString(), ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                    }

                    if (persData.HDMFNo != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.HDMFNo.ToString(), ColumnName = "F", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                    }
                    lineNumber++;
                    if (persData.SSS != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.SSS.ToString(), ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                    }
                    if (persData.GSISNo != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.GSISNo.ToString(), ColumnName = "F", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                    }
                    lineNumber = 26;

                    if (persData.CivilStatus == 'M')
                    {
                        if (persData.SpouseName != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        lineNumber++;
                        cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(persData.SpouseDateOfBirth).Date.ToShortDateString(), ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                        if (persData.SpouseBirthPlace != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseBirthPlace.ToString(), ColumnName = "F", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        lineNumber++;
                        if (persData.SpouseOccupation != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseOccupation.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        if (persData.SpouseDesignation != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseDesignation.ToString(), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        lineNumber++;
                        if (persData.SpouseTIN != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseTIN.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        if (persData.SpouseCitizenship != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseCitizenship.ToString(), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        lineNumber++;
                        if (persData.SpouseEmployerOrBusinessName != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseEmployerOrBusinessName.ToString(), ColumnName = "C", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        ContactInfo espouseContactInfo = new ContactInfo();

                        if (persData.SpouseContactInfoId > 0)
                            espouseContactInfo = espouseContactInfo.Load(Convert.ToInt32(persData.SpouseContactInfoId));

                        //    this.xctlContactInfoEmployer.DisplayContactInfo(Convert.ToInt32(persData.EmployerBusinessContactInfoId));

                        ContactInfo espouseEmployerContactInfo = new ContactInfo();
                        lineNumber++;
                        if (persData.SpouseEmployerBusinessContactInfoId > 0)
                        {
                            espouseEmployerContactInfo = espouseEmployerContactInfo.Load(Convert.ToInt32(persData.SpouseEmployerBusinessContactInfoId));
                            if (espouseEmployerContactInfo.Address1 != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = espouseEmployerContactInfo.Address1.ToString(), ColumnName = "C", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                            lineNumber++;
                            if (espouseEmployerContactInfo.Phone != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = espouseEmployerContactInfo.Phone.ToString(), ColumnName = "C", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                            if (espouseContactInfo.FacebookId != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.FacebookId.ToString(), ColumnName = "F", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                        }
                        else
                            lineNumber++;
                        lineNumber++;
                        if (espouseContactInfo != null)
                        {
                            if (espouseContactInfo.Phone != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.Phone.ToString(), ColumnName = "B", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }

                            if (espouseContactInfo.Email != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.Email.ToString(), ColumnName = "F", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                        }
                        lineNumber++;



                        if (persData.SpouseSalary > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseSalary.ToString("#,##0"), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }

                        if (persData.SpouseOtherIncome > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseOtherIncome.ToString("#,##0"), ColumnName = "H", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }

                        //Dependents Info
                    }
                    else
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                        lineNumber++;
                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "F", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                        lineNumber++;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "G", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                        lineNumber++;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "G", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                        lineNumber++;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "C", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                        ContactInfo espouseContactInfo = new ContactInfo();

                        if (persData.SpouseContactInfoId > 0)
                            espouseContactInfo = espouseContactInfo.Load(Convert.ToInt32(persData.SpouseContactInfoId));

                        //    this.xctlContactInfoEmployer.DisplayContactInfo(Convert.ToInt32(persData.EmployerBusinessContactInfoId));

                        //ContactInfo espouseEmployerContactInfo = new ContactInfo();
                        lineNumber++;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "C", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                        lineNumber++;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "C", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "F", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;


                        lineNumber++;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "F", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;


                        lineNumber++;



                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                        cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "H", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                        //Dependents Info
                    }


                    lineNumber = 37;
                    if (persData.Dependent1Id != null)
                    {
                        Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                        Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent1Id));
                        if (dep1 != null)
                        {
                            name1.LastName = dep1.Lastname;
                            name1.FirstName = dep1.Firstname;
                            name1.MiddleName = dep1.Middlename;
                            name1.NameSuffix = dep1.NameSuffix;

                            cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                    }
                    lineNumber++;
                    if (persData.Dependent2Id != null)
                    {
                        Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                        Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent2Id));
                        if (dep1 != null)
                        {
                            name1.LastName = dep1.Lastname;
                            name1.FirstName = dep1.Firstname;
                            name1.MiddleName = dep1.Middlename;
                            name1.NameSuffix = dep1.NameSuffix;

                            cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                    }
                    lineNumber++;
                    if (persData.Dependent3Id != null)
                    {
                        Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                        Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent3Id));
                        if (dep1 != null)
                        {
                            name1.LastName = dep1.Lastname;
                            name1.FirstName = dep1.Firstname;
                            name1.MiddleName = dep1.Middlename;
                            name1.NameSuffix = dep1.NameSuffix;

                            cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                    }
                    lineNumber++;
                    if (persData.Dependent4Id != null)
                    {
                        Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                        Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent4Id));
                        if (dep1 != null)
                        {
                            name1.LastName = dep1.Lastname;
                            name1.FirstName = dep1.Firstname;
                            name1.MiddleName = dep1.Middlename;
                            name1.NameSuffix = dep1.NameSuffix;

                            cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                    }

                    lineNumber++;
                    if (persData.Dependent5Id != null)
                    {
                        Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                        Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent5Id));
                        if (dep1 != null)
                        {
                            name1.LastName = dep1.Lastname;
                            name1.FirstName = dep1.Firstname;
                            name1.MiddleName = dep1.Middlename;
                            name1.NameSuffix = dep1.NameSuffix;

                            cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                    }


                    if (persData.FatherLastName != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.FatherLastName.ToString(), ColumnName = "A", RowIndex = 44 };
                        cells.Add(cell); cell = null;

                    }
                    if (persData.FatherFirstName != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.FatherFirstName.ToString(), ColumnName = "D", RowIndex = 44 };
                        cells.Add(cell); cell = null;

                    }
                    if (persData.FatherMiddleName != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.FatherMiddleName.ToString(), ColumnName = "G", RowIndex = 44 };
                        cells.Add(cell); cell = null;

                    }

                    if (persData.MotherLastName != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.MotherLastName.ToString(), ColumnName = "A", RowIndex = 47 };
                        cells.Add(cell); cell = null;

                    }
                    if (persData.MotherFirstName != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.MotherFirstName.ToString(), ColumnName = "D", RowIndex = 47 };
                        cells.Add(cell); cell = null;

                    }
                    if (persData.MotherMiddleName != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.MotherMiddleName.ToString(), ColumnName = "G", RowIndex = 47 };
                        cells.Add(cell); cell = null;

                    }
                    XPCollection personalBankInfo = new XPCollection(session, typeof(PersonalBankInfo), CriteriaOperator.Parse("ResumeId=" + persData.ResumeID));
                    lineNumber = 52;
                    if (personalBankInfo.Count > 0)
                        foreach (PersonalBankInfo item in personalBankInfo)
                        {
                            if (item.BankName != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = item.BankName.ToString(), ColumnName = "A", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                            if (item.BankBranch != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = item.BankBranch.ToString(), ColumnName = "B", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                            if (item.AccountType != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = item.AccountType.ToString(), ColumnName = "E", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                            if (item.AccountNo != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = item.AccountNo.ToString(), ColumnName = "F", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                            if (item.OpenDate != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = " ", ColumnName = "G", RowIndex = lineNumber };
                                //cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(item.OpenDate).Date.ToShortDateString(), ColumnName = "G", RowIndex = lineNumber };
                                cells.Add(cell); cell = null;
                            }
                            if (item.AverageDailyBalance != null)
                            {
                                cell = new McREAD.Utilities.CellInfo() { Text = item.AverageDailyBalance.ToString("#,##0"), ColumnName = "I", RowIndex = lineNumber };
                                cell = new McREAD.Utilities.CellInfo() { Text = " ", ColumnName = "I", RowIndex = lineNumber }; cells.Add(cell); cell = null;
                            }
                            lineNumber++;
                        }
                    lineNumber = 58;
                    if (persData.Refer1Name != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer1Name.ToString(), ColumnName = "A", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }

                    if (persData.Refer1Address != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer1Address.ToString(), ColumnName = "D", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }

                    if (persData.Refer1Phone != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer1Phone.ToString(), ColumnName = "H", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }
                    lineNumber++;
                    if (persData.Refer2Name != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer2Name.ToString(), ColumnName = "A", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }

                    if (persData.Refer2Address != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer2Address.ToString(), ColumnName = "D", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }

                    if (persData.Refer2Phone != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer2Phone.ToString(), ColumnName = "H", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }

                    lineNumber++;
                    if (persData.Refer3Name != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer3Name.ToString(), ColumnName = "A", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }

                    if (persData.Refer3Address != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer3Address.ToString(), ColumnName = "D", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;

                    }





                    lineNumber = 62;
                    if (HousingUnitId != null)
                    {
                        housing.HousingUnit house = housing.HousingUnit.Load(Convert.ToInt32(HousingUnitId));

                        if (house.SubdivisionId > 0)
                        {
                            housing.SubDivision subdivision = (housing.SubDivision)session.GetObjectByKey(typeof(housing.SubDivision), Convert.ToInt32(house.SubdivisionId));
                            cell = new McREAD.Utilities.CellInfo() { Text = subdivision.SubDivisionName.ToString().ToUpper(), ColumnName = "A", RowIndex = 3 };
                            cells.Add(cell); cell = null; subdivision = null;
                        }
                        if (house.BlockNo > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = house.BlockNo.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        if (house.LotNo > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = house.LotNo.ToString(), ColumnName = "E", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }

                        if (house.LotArea > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = house.LotArea.ToString(), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        lineNumber++;
                        if (house.HouseModelId > 0)
                        {
                            housing.HouseModel houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));
                            cell = new McREAD.Utilities.CellInfo() { Text = houseModel.HouseModelName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        if (house.UnitPrice > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.UnitPrice.ToString("#,##0"), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }

                        lineNumber++;
                        if (house.ReservationAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.ReservationAmount.ToString("#,##0"), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        else
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "- waived -", ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }

                        if (house.CornerLotFee > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.CornerLotFee.ToString("#,##0"), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        else
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        lineNumber++;
                        if (house.ProcessingAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.ProcessingAmount.ToString("#,##0"), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        else
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "- waived -", ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        if (house.ExcessLotAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.ExcessLotAmount.ToString("#,##0"), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        else
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }

                        lineNumber++;
                        if (house.DiscountAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.DiscountAmount.ToString("#,##0"), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        else
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        if (house.TotalContractPrice > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.TotalContractPrice.ToString("#,##0"), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        lineNumber++;
                        if (house.LoanAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.LoanAmount.ToString("#,##0"), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        if (house.EquityAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "PhP " + house.EquityAmount.ToString("#,##0"), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }

                        lineNumber++; lineNumber++;
                        if (customer.CustomerName != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = customer.FullNameWithMiddleInitial().ToString().ToUpper(), ColumnName = "A", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }

                        // if (house.DateOfReservation.HasValue)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(house.DateOfReservation).Date.ToShortDateString(), ColumnName = "D", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        if (house.ContactId > 0)
                        {
                            Contact contact = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(house.ContactId));
                            cell = new McREAD.Utilities.CellInfo() { Text = contact.ContactName.ToString().ToUpper(), ColumnName = "G", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        house = null;
                        lineNumber++;
                        lineNumber++;
                        lineNumber++;
                        lineNumber++;
                        if (customer.ContactPerson != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = customer.ContactPerson.ToString().ToUpper(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        else
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = "- n/a -", ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }

                    }
                }

                string destFile = Application.UserAppDataPath + "\\InfoSheet - " + customer.FullNameWithMiddleName() + ".xlsx";
                string outputPath = Application.UserAppDataPath + "\\InfoSheet - " + customer.FullNameWithMiddleName() + ".pdf";
                File.Copy(xlsxFile, destFile, true);
                File.SetAttributes(destFile, FileAttributes.Normal);

                McREAD.Utilities.CFunctions.FillWorksheet(destFile, cells);
                persData = null;
                Microsoft.Office.Interop.Excel.Application excelApplication;
                Microsoft.Office.Interop.Excel.Workbook excelWorkbook;
                // Create new instance of Excel
                excelApplication = new Microsoft.Office.Interop.Excel.Application();

                // Make the process invisible to the user
                excelApplication.ScreenUpdating = true;

                // Make the process silent
                excelApplication.DisplayAlerts = true;

                // Open the workbook that you wish to export to PDF
                excelWorkbook = excelApplication.Workbooks.Open(destFile);

                // If the workbook failed to open, stop, clean up, and bail out
                if (excelWorkbook == null)
                {
                    excelApplication.Quit();

                    excelApplication = null;
                    excelWorkbook = null;

                    //  return false;
                }

                var exportSuccessful = true;
                try
                {
                    // Call Excel's native export function (valid in Office 2007 and Office 2010, AFAIK)
                    excelWorkbook.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, outputPath);
                    // excelWorkbook.PrintPreview();
                }
                catch (System.Exception ex)
                {
                    // Mark the export as failed for the return value...
                    exportSuccessful = false;

                    // Do something with any exceptions here, if you wish...
                    // MessageBox.Show...        
                }
                finally
                {
                    // Close the workbook, quit the Excel, and clean up regardless of the results...
                    excelWorkbook.Close();
                    excelApplication.Quit();

                    excelApplication = null;
                    excelWorkbook = null;
                }

                // You can use the following method to automatically open the PDF after export if you wish
                // Make sure that the file actually exists first...
                if (System.IO.File.Exists(destFile))
                {
                    System.Diagnostics.Process.Start(destFile);
                    //  excelApplication.Quit();
                }
                // '~~> Printing the Excel Sheet
                // xlWorkSheet.PrintOut(From: 1, To: 1, Copies: 1, Collate: true);
            }
            catch (Exception err)
            {
                string userName = "";
                if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                {
                    userName = Enterprise.Controls.Globals.LoggedPersonnel.Username;
                    Enterprise.Controls.Globals.LogError(err, userName);
                }
                MessageBox.Show(err.Message);
            }
        }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Enterprise.Types.NameInfo nameInfo1 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo2 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo3 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo4 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo5 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo6 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo7 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo8 = new Enterprise.Types.NameInfo();
            Enterprise.Types.NameInfo nameInfo9 = new Enterprise.Types.NameInfo();
            DevExpress.Xpo.DataViewProperty dataViewProperty1 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty2 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty3 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty4 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty5 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty6 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty7 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty8 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Xpo.DataViewProperty dataViewProperty9 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty10 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty11 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty12 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty13 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty14 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty15 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty16 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty17 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty18 = new DevExpress.Xpo.DataViewProperty();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlPageBasicInfo = new DevExpress.XtraLayout.LayoutControl();
            this.pictureEditApplicant = new DevExpress.XtraEditors.PictureEdit();
            this.textEditBirthPlace = new DevExpress.XtraEditors.TextEdit();
            this.textEditCitizenship = new DevExpress.XtraEditors.TextEdit();
            this.spinEditYearsOfStay = new DevExpress.XtraEditors.SpinEdit();
            this.radioGroupSex = new DevExpress.XtraEditors.RadioGroup();
            this.radioGroupCivilStatus = new DevExpress.XtraEditors.RadioGroup();
            this.dateEditBirthDate = new DevExpress.XtraEditors.DateEdit();
            this.xctlContactInfoApplicant = new Enterprise.Controls.xctlContactInfo();
            this.xctlNameInfoApplicant = new Enterprise.Controls.xctlNameInfo();
            this.layoutControlGroup9 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem22 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem29 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem30 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem31 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem9 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem32 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem33 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCitizenship = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemBirthPlace = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem7 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem8 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItemPhoto = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlPageEmploymentInfo = new DevExpress.XtraLayout.LayoutControl();
            this.textEditAssignedDepartment = new DevExpress.XtraEditors.TextEdit();
            this.textEditDesignation = new DevExpress.XtraEditors.TextEdit();
            this.checkedListBoxControlEconomicActivity = new DevExpress.XtraEditors.CheckedListBoxControl();
            this.textEditPassportNo = new DevExpress.XtraEditors.TextEdit();
            this.textEditHDMFNo = new DevExpress.XtraEditors.TextEdit();
            this.textEditCTCIssuePlace = new DevExpress.XtraEditors.TextEdit();
            this.calcEditOtherIncome = new DevExpress.XtraEditors.CalcEdit();
            this.calcEditIncomePerMonth = new DevExpress.XtraEditors.CalcEdit();
            this.textEditApplicantGSISNo = new DevExpress.XtraEditors.TextEdit();
            this.textEditApplicantSSNo = new DevExpress.XtraEditors.TextEdit();
            this.textEditCommTaxCertNo = new DevExpress.XtraEditors.TextEdit();
            this.textEditApplicantTIN = new DevExpress.XtraEditors.TextEdit();
            this.textEditApplicantOccupation = new DevExpress.XtraEditors.TextEdit();
            this.spinEditLengthOfStay = new DevExpress.XtraEditors.SpinEdit();
            this.xctlContactInfoEmployer = new Enterprise.Controls.xctlContactInfo();
            this.textEditEmployerOrBusinessName = new DevExpress.XtraEditors.TextEdit();
            this.dateEditCTCIssueDate = new DevExpress.XtraEditors.DateEdit();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem5 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCTCIIssueDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem9 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCTCIssuePlace = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemHDMFNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPassportNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemEconomicActivity = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDesignation = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup5 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem13 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem14 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemAssignedDepartment = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage4 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlPageSpouseInfo = new DevExpress.XtraLayout.LayoutControl();
            this.textEditSpouseDesignation = new DevExpress.XtraEditors.TextEdit();
            this.calcEditSpouseOtherIncome = new DevExpress.XtraEditors.CalcEdit();
            this.textEditSpouseCitizenship = new DevExpress.XtraEditors.TextEdit();
            this.xctlContactInfoSpouse = new Enterprise.Controls.xctlContactInfo();
            this.calcEditSpouseSalary = new DevExpress.XtraEditors.CalcEdit();
            this.textEditSpouseTIN = new DevExpress.XtraEditors.TextEdit();
            this.textEditSpouseBirthPlace = new DevExpress.XtraEditors.TextEdit();
            this.textEditSpouseOccupation = new DevExpress.XtraEditors.TextEdit();
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo = new Enterprise.Controls.xctlContactInfo();
            this.textEditSpouseEmployerOrBusinessName = new DevExpress.XtraEditors.TextEdit();
            this.dateEditSpouseDateOfBirth = new DevExpress.XtraEditors.DateEdit();
            this.xctlNameInfoSpouse = new Enterprise.Controls.xctlNameInfo();
            this.layoutControlGroup11 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem35 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem12 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem36 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem37 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseEmployerBusinessContactInfo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseBirthPlace = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseSalary = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseOtherIncome = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseOccupation = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseCitizenship = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseDesignation = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSpouseTIN = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage8 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlDependents = new DevExpress.XtraLayout.LayoutControl();
            this.xctlNameInfoDependent5 = new Enterprise.Controls.xctlNameInfo();
            this.xctlNameInfoDependent4 = new Enterprise.Controls.xctlNameInfo();
            this.xctlNameInfoDependent1 = new Enterprise.Controls.xctlNameInfo();
            this.xctlNameInfoDependent2 = new Enterprise.Controls.xctlNameInfo();
            this.xctlNameInfoDependent3 = new Enterprise.Controls.xctlNameInfo();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroupDependent1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem18 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroupDependent2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem17 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroupDependent3 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem10 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlGroupDependent4 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem38 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroupDependent5 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem39 = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage5 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlParentInfo = new DevExpress.XtraLayout.LayoutControl();
            this.xctlNameInfoMother = new Enterprise.Controls.xctlNameInfo();
            this.xctlNameInfoFather = new Enterprise.Controls.xctlNameInfo();
            this.layoutControlGroup10 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemFather = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemMother = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem10 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem11 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.xtraTabPage6 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlCharacterReference = new DevExpress.XtraLayout.LayoutControl();
            this.textEditReference3Phone = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference2Phone = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference1Phone = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference3Address = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference2Name = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference2Address = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference1Name = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference1Address = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference3Name = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup13 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem13 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem14 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlGroup14 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemReference1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReference1Address = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReference1ContactNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup15 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemReference2Name = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReference2Address = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReference2ContactNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup16 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemReference3Name = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReference3Address = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReference3ContactNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage7 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlPersonalBankInfo = new DevExpress.XtraLayout.LayoutControl();
            this.simpleButtonBankEdit = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_BankDelete = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButtonBankAdd = new DevExpress.XtraEditors.SimpleButton();
            this.gridControlPersonalBankInfo = new DevExpress.XtraGrid.GridControl();
            this.xpDataViewBankInfo = new DevExpress.Xpo.XPDataView(this.components);
            this.gridViewPersonalBankInfo = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colBankName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBankBranch = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAccountType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemComboBoxAccountType = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.colAccountNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colResumeId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPersonalBankInfoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colOpenDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemDateEditOpenDate = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.colAverageDailyBalance = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCalcEditADB = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.layoutControlGroup12 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemBankAccounts = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem11 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem24 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem27 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem15 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem16 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem17 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.xtraTabPageHousingApp = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlPageHousingInfo = new DevExpress.XtraLayout.LayoutControl();
            this.calcEditCornerLotFee = new DevExpress.XtraEditors.CalcEdit();
            this.calcEditExcessLotAmount = new DevExpress.XtraEditors.CalcEdit();
            this.calcEditDiscount = new DevExpress.XtraEditors.CalcEdit();
            this.radioGroupMonthsToPay = new DevExpress.XtraEditors.RadioGroup();
            this.calcEditInstallmentAmount = new DevExpress.XtraEditors.CalcEdit();
            this.calcEdittoBePaidAmount = new DevExpress.XtraEditors.CalcEdit();
            this.spinEditEquityInterest = new DevExpress.XtraEditors.SpinEdit();
            this.calcEditTotalContractPrice = new DevExpress.XtraEditors.CalcEdit();
            this.checkEditProcessingFeeIsAddOn = new DevExpress.XtraEditors.CheckEdit();
            this.checkEditIsReservationFeeAddOn = new DevExpress.XtraEditors.CheckEdit();
            this.radioGroupPaymentMethod = new DevExpress.XtraEditors.RadioGroup();
            this.spinEditCommssionPercentage = new DevExpress.XtraEditors.SpinEdit();
            this.calcEditCommissionAmount = new DevExpress.XtraEditors.CalcEdit();
            this.checkEditSetCommission = new DevExpress.XtraEditors.CheckEdit();
            this.calcEditLotArea = new DevExpress.XtraEditors.CalcEdit();
            this.dateEditDateOfTakeOut = new DevExpress.XtraEditors.DateEdit();
            this.lookUpEditFinancingInstitution = new DevExpress.XtraEditors.LookUpEdit();
            this.xpDataViewCustomers = new DevExpress.Xpo.XPDataView(this.components);
            this.calcEditAmountLoanApproved = new DevExpress.XtraEditors.CalcEdit();
            this.dateEditDateLoanApproved = new DevExpress.XtraEditors.DateEdit();
            this.dateEditTransactionDate = new DevExpress.XtraEditors.DateEdit();
            this.calcEditLoanAmount = new DevExpress.XtraEditors.CalcEdit();
            this.lookUpEditContact = new DevExpress.XtraEditors.LookUpEdit();
            this.contactViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.calcEditProcessingAmount = new DevExpress.XtraEditors.CalcEdit();
            this.lookUpEditSubDivision = new DevExpress.XtraEditors.LookUpEdit();
            this.xpDataViewSubDivision = new DevExpress.Xpo.XPDataView(this.components);
            this.radioGroupIsCornerLot = new DevExpress.XtraEditors.RadioGroup();
            this.calcEditEquityAmount = new DevExpress.XtraEditors.CalcEdit();
            this.calcEditPackagePrice = new DevExpress.XtraEditors.CalcEdit();
            this.calcEditReservedAmount = new DevExpress.XtraEditors.CalcEdit();
            this.spinEditTermsOfPayment = new DevExpress.XtraEditors.SpinEdit();
            this.spinEditBlockNo = new DevExpress.XtraEditors.SpinEdit();
            this.textEditHouseModel = new DevExpress.XtraEditors.LookUpEdit();
            this.houseModelBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.checkEditLotNos = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.housingUnitsViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.layoutControlGroupApplication = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlGroup7 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem12 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDateLoanApproved = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDateOfTakeOut = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem15 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup6 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem16 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemContact = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCommissionAmount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCommissionPercentage = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroupHouseInfo = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemTransactionDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPaymentType = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem26 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem25 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemProcessingAmount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem40 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem41 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDiscount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemTotalContractPrice = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPaymentTerm = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemLoanAmount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemEquity = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItemAmountToBePaid = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem6 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItemInstallmentAmount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemEquityInterest = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemTermOfPayment = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemExcessLot = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCornerLotFee = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup17 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem21 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemHouseModel = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemHousingUnits = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem23 = new DevExpress.XtraLayout.LayoutControlItem();
            this.tr54 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemLotArea = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem28 = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage9 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControlCustomerContact = new DevExpress.XtraLayout.LayoutControl();
            this.textEditCustomerContactTitle = new DevExpress.XtraEditors.TextEdit();
            this.textEditCustomerContactName = new DevExpress.XtraEditors.TextEdit();
            this.xctlContactInfoCustomerContact = new Enterprise.Controls.xctlContactInfo();
            this.layoutControlGroup4 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem19 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem20 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem34 = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage10 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.textEditReservationContractWitness1 = new DevExpress.XtraEditors.TextEdit();
            this.textEditReservationContractWitness2 = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup3 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroupReservationContract = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemReservationContractWitness1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReservationContractWitness2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtraTabPage11 = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControl2 = new DevExpress.XtraLayout.LayoutControl();
            this.spinEditGracePeriod = new DevExpress.XtraEditors.SpinEdit();
            this.textEditSalesContractWitness1 = new DevExpress.XtraEditors.TextEdit();
            this.textEditPlaceOfContract = new DevExpress.XtraEditors.TextEdit();
            this.textEditPlaceOfLitigation = new DevExpress.XtraEditors.TextEdit();
            this.dateEditProjectStart = new DevExpress.XtraEditors.DateEdit();
            this.textEditDesignName = new DevExpress.XtraEditors.TextEdit();
            this.textEditSalesContractWitness2 = new DevExpress.XtraEditors.TextEdit();
            this.dateEditDateOfContract = new DevExpress.XtraEditors.DateEdit();
            this.spinEditProjectDuration = new DevExpress.XtraEditors.SpinEdit();
            this.layoutControlGroup8 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemSalesContractWitness2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDesignName = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemProjectStart = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemProjectDuration = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPlaceOfLitigation = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPlaceOfContract = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDateOfContract = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSalesContractWitness1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemGracePeriod = new DevExpress.XtraLayout.LayoutControlItem();
            this.xpCollectionPersonalBankInfo = new DevExpress.Xpo.XPCollection(this.components);
            this.dataSet1 = new System.Data.DataSet();
            this.PersonalBankInfo = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.dataColumn3 = new System.Data.DataColumn();
            this.dataColumn4 = new System.Data.DataColumn();
            this.dataColumn5 = new System.Data.DataColumn();
            this.dataColumn6 = new System.Data.DataColumn();
            this.dataColumn7 = new System.Data.DataColumn();
            this.dataColumn8 = new System.Data.DataColumn();
            this.customerViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.personalBankInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.housingUnitBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.housingUnitTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.HousingUnitTableAdapter();
            this.housingUnitsViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.HousingUnitsViewTableAdapter();
            this.houseModelTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.HouseModelTableAdapter();
            this.contactViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.ContactViewTableAdapter();
            this.customerTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.CustomerTableAdapter();
            this.colHouseLocationModel = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colHousingUnitId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colContactName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lookUpEditHouseUnit = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageBasicInfo)).BeginInit();
            this.layoutControlPageBasicInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditApplicant.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditBirthPlace.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCitizenship.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditYearsOfStay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupSex.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCivilStatus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBirthDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBirthDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem22)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem29)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem30)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem31)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem32)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem33)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCitizenship)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBirthPlace)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPhoto)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageEmploymentInfo)).BeginInit();
            this.layoutControlPageEmploymentInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditAssignedDepartment.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDesignation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkedListBoxControlEconomicActivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassportNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditHDMFNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCTCIssuePlace.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditOtherIncome.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditIncomePerMonth.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantGSISNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantSSNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCommTaxCertNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantTIN.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantOccupation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditLengthOfStay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditEmployerOrBusinessName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCTCIssueDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCTCIssueDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCTCIIssueDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCTCIssuePlace)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHDMFNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassportNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEconomicActivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAssignedDepartment)).BeginInit();
            this.xtraTabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageSpouseInfo)).BeginInit();
            this.layoutControlPageSpouseInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseDesignation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditSpouseOtherIncome.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseCitizenship.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditSpouseSalary.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseTIN.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseBirthPlace.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseOccupation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseEmployerOrBusinessName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditSpouseDateOfBirth.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditSpouseDateOfBirth.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem35)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem36)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem37)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseEmployerBusinessContactInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseBirthPlace)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseOtherIncome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseOccupation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseCitizenship)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseTIN)).BeginInit();
            this.xtraTabPage8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlDependents)).BeginInit();
            this.layoutControlDependents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem18)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem17)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem38)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem39)).BeginInit();
            this.xtraTabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlParentInfo)).BeginInit();
            this.layoutControlParentInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemFather)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemMother)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem11)).BeginInit();
            this.xtraTabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlCharacterReference)).BeginInit();
            this.layoutControlCharacterReference.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference3Phone.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference2Phone.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference1Phone.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference3Address.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference2Name.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference2Address.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference1Name.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference1Address.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference3Name.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference1Address)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference1ContactNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference2Name)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference2Address)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference2ContactNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference3Name)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference3Address)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference3ContactNo)).BeginInit();
            this.xtraTabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPersonalBankInfo)).BeginInit();
            this.layoutControlPersonalBankInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlPersonalBankInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBankInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPersonalBankInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBoxAccountType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditOpenDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditOpenDate.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditADB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBankAccounts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem24)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem27)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem17)).BeginInit();
            this.xtraTabPageHousingApp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageHousingInfo)).BeginInit();
            this.layoutControlPageHousingInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditCornerLotFee.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditExcessLotAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditDiscount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupMonthsToPay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditInstallmentAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEdittoBePaidAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditEquityInterest.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditTotalContractPrice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditProcessingFeeIsAddOn.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsReservationFeeAddOn.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupPaymentMethod.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditCommssionPercentage.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditCommissionAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditSetCommission.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditLotArea.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfTakeOut.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfTakeOut.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditFinancingInstitution.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditAmountLoanApproved.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateLoanApproved.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateLoanApproved.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditLoanAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditContact.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.contactViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditProcessingAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSubDivision.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSubDivision)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupIsCornerLot.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditEquityAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditPackagePrice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditReservedAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditTermsOfPayment.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditBlockNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditHouseModel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.houseModelBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditLotNos.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.housingUnitsViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupApplication)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateLoanApproved)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateOfTakeOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCommissionAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCommissionPercentage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupHouseInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem26)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem25)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProcessingAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem40)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem41)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTotalContractPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentTerm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLoanAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEquity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAmountToBePaid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemInstallmentAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEquityInterest)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTermOfPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemExcessLot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCornerLotFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup17)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem21)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHouseModel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHousingUnits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem23)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tr54)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLotArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem28)).BeginInit();
            this.xtraTabPage9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlCustomerContact)).BeginInit();
            this.layoutControlCustomerContact.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCustomerContactTitle.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCustomerContactName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem19)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem20)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem34)).BeginInit();
            this.xtraTabPage10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReservationContractWitness1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReservationContractWitness2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupReservationContract)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReservationContractWitness1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReservationContractWitness2)).BeginInit();
            this.xtraTabPage11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl2)).BeginInit();
            this.layoutControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditGracePeriod.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSalesContractWitness1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPlaceOfContract.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPlaceOfLitigation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditProjectStart.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditProjectStart.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDesignName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSalesContractWitness2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfContract.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfContract.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditProjectDuration.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesContractWitness2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDesignName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProjectStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProjectDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPlaceOfLitigation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPlaceOfContract)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateOfContract)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesContractWitness1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemGracePeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollectionPersonalBankInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PersonalBankInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personalBankInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.housingUnitBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditHouseUnit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(1061, 626);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2,
            this.xtraTabPage4,
            this.xtraTabPage8,
            this.xtraTabPage5,
            this.xtraTabPage6,
            this.xtraTabPage7,
            this.xtraTabPageHousingApp,
            this.xtraTabPage9,
            this.xtraTabPage10,
            this.xtraTabPage11});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.layoutControlPageBasicInfo);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage1.Text = "Customer  Basic Info";
            // 
            // layoutControlPageBasicInfo
            // 
            this.layoutControlPageBasicInfo.Controls.Add(this.pictureEditApplicant);
            this.layoutControlPageBasicInfo.Controls.Add(this.textEditBirthPlace);
            this.layoutControlPageBasicInfo.Controls.Add(this.textEditCitizenship);
            this.layoutControlPageBasicInfo.Controls.Add(this.spinEditYearsOfStay);
            this.layoutControlPageBasicInfo.Controls.Add(this.radioGroupSex);
            this.layoutControlPageBasicInfo.Controls.Add(this.radioGroupCivilStatus);
            this.layoutControlPageBasicInfo.Controls.Add(this.dateEditBirthDate);
            this.layoutControlPageBasicInfo.Controls.Add(this.xctlContactInfoApplicant);
            this.layoutControlPageBasicInfo.Controls.Add(this.xctlNameInfoApplicant);
            this.layoutControlPageBasicInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlPageBasicInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlPageBasicInfo.Name = "layoutControlPageBasicInfo";
            this.layoutControlPageBasicInfo.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(-1318, 168, 250, 350);
            this.layoutControlPageBasicInfo.Root = this.layoutControlGroup9;
            this.layoutControlPageBasicInfo.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlPageBasicInfo.TabIndex = 28;
            this.layoutControlPageBasicInfo.Text = "layoutControl1";
            // 
            // pictureEditApplicant
            // 
            this.pictureEditApplicant.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureEditApplicant.Location = new System.Drawing.Point(12, 28);
            this.pictureEditApplicant.Name = "pictureEditApplicant";
            this.pictureEditApplicant.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.pictureEditApplicant.Properties.ZoomAccelerationFactor = 1D;
            this.pictureEditApplicant.Size = new System.Drawing.Size(218, 162);
            this.pictureEditApplicant.StyleController = this.layoutControlPageBasicInfo;
            this.pictureEditApplicant.TabIndex = 14;
            this.pictureEditApplicant.EditValueChanged += new System.EventHandler(this.pictureEdit1_EditValueChanged);
            // 
            // textEditBirthPlace
            // 
            this.textEditBirthPlace.Location = new System.Drawing.Point(508, 458);
            this.textEditBirthPlace.Name = "textEditBirthPlace";
            this.textEditBirthPlace.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditBirthPlace.Properties.Appearance.Options.UseFont = true;
            this.textEditBirthPlace.Size = new System.Drawing.Size(535, 24);
            this.textEditBirthPlace.StyleController = this.layoutControlPageBasicInfo;
            this.textEditBirthPlace.TabIndex = 13;
            // 
            // textEditCitizenship
            // 
            this.textEditCitizenship.Location = new System.Drawing.Point(582, 486);
            this.textEditCitizenship.Name = "textEditCitizenship";
            this.textEditCitizenship.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditCitizenship.Properties.Appearance.Options.UseFont = true;
            this.textEditCitizenship.Size = new System.Drawing.Size(461, 24);
            this.textEditCitizenship.StyleController = this.layoutControlPageBasicInfo;
            this.textEditCitizenship.TabIndex = 10;
            // 
            // spinEditYearsOfStay
            // 
            this.spinEditYearsOfStay.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditYearsOfStay.Location = new System.Drawing.Point(233, 546);
            this.spinEditYearsOfStay.Name = "spinEditYearsOfStay";
            this.spinEditYearsOfStay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spinEditYearsOfStay.Size = new System.Drawing.Size(810, 20);
            this.spinEditYearsOfStay.StyleController = this.layoutControlPageBasicInfo;
            this.spinEditYearsOfStay.TabIndex = 9;
            // 
            // radioGroupSex
            // 
            this.radioGroupSex.Location = new System.Drawing.Point(233, 486);
            this.radioGroupSex.Name = "radioGroupSex";
            this.radioGroupSex.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupSex.Properties.Appearance.Options.UseFont = true;
            this.radioGroupSex.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem('M', "Male"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem('F', "Female")});
            this.radioGroupSex.Size = new System.Drawing.Size(124, 26);
            this.radioGroupSex.StyleController = this.layoutControlPageBasicInfo;
            this.radioGroupSex.TabIndex = 8;
            // 
            // radioGroupCivilStatus
            // 
            this.radioGroupCivilStatus.Location = new System.Drawing.Point(233, 516);
            this.radioGroupCivilStatus.Name = "radioGroupCivilStatus";
            this.radioGroupCivilStatus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupCivilStatus.Properties.Appearance.Options.UseFont = true;
            this.radioGroupCivilStatus.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem('S', "Single"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem('M', "Married"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem('W', "Widowed"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem('D', "Separated")});
            this.radioGroupCivilStatus.Size = new System.Drawing.Size(810, 26);
            this.radioGroupCivilStatus.StyleController = this.layoutControlPageBasicInfo;
            this.radioGroupCivilStatus.TabIndex = 7;
            // 
            // dateEditBirthDate
            // 
            this.dateEditBirthDate.EditValue = null;
            this.dateEditBirthDate.Location = new System.Drawing.Point(233, 458);
            this.dateEditBirthDate.Name = "dateEditBirthDate";
            this.dateEditBirthDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditBirthDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditBirthDate.Size = new System.Drawing.Size(50, 20);
            this.dateEditBirthDate.StyleController = this.layoutControlPageBasicInfo;
            this.dateEditBirthDate.TabIndex = 6;
            // 
            // xctlContactInfoApplicant
            // 
            this.xctlContactInfoApplicant.Barangays = null;
            this.xctlContactInfoApplicant.IsNotEmpty = false;
            this.xctlContactInfoApplicant.Location = new System.Drawing.Point(233, 194);
            this.xctlContactInfoApplicant.Name = "xctlContactInfoApplicant";
            this.xctlContactInfoApplicant.Provinces = null;
            this.xctlContactInfoApplicant.Session = null;
            this.xctlContactInfoApplicant.Size = new System.Drawing.Size(810, 260);
            this.xctlContactInfoApplicant.SubDivisions = null;
            this.xctlContactInfoApplicant.TabIndex = 5;
            this.xctlContactInfoApplicant.TownCities = null;
            this.xctlContactInfoApplicant.Load += new System.EventHandler(this.xctlContactInfoApplicant_Load);
            // 
            // xctlNameInfoApplicant
            // 
            this.xctlNameInfoApplicant.FirstName = null;
            this.xctlNameInfoApplicant.LastName = null;
            this.xctlNameInfoApplicant.Location = new System.Drawing.Point(234, 33);
            this.xctlNameInfoApplicant.MiddleName = null;
            this.xctlNameInfoApplicant.Name = "xctlNameInfoApplicant";
            nameInfo1.CommandText = null;
            nameInfo1.ConnectionString = null;
            nameInfo1.FirstName = null;
            nameInfo1.LastName = null;
            nameInfo1.MiddleName = null;
            nameInfo1.NamePrefix = null;
            nameInfo1.NameSuffix = null;
            this.xctlNameInfoApplicant.NameDetails = nameInfo1;
            this.xctlNameInfoApplicant.NameSuffix = null;
            this.xctlNameInfoApplicant.NickName = null;
            this.xctlNameInfoApplicant.Size = new System.Drawing.Size(799, 157);
            this.xctlNameInfoApplicant.TabIndex = 4;
            this.xctlNameInfoApplicant.TitleOfCourtesy = null;
            // 
            // layoutControlGroup9
            // 
            this.layoutControlGroup9.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup9.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup9.GroupBordersVisible = false;
            this.layoutControlGroup9.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem22,
            this.layoutControlItem29,
            this.layoutControlItem30,
            this.layoutControlItem31,
            this.emptySpaceItem9,
            this.layoutControlItem32,
            this.layoutControlItem33,
            this.layoutControlItemCitizenship,
            this.layoutControlItemBirthPlace,
            this.emptySpaceItem7,
            this.emptySpaceItem8,
            this.layoutControlItemPhoto});
            this.layoutControlGroup9.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup9.Name = "Root";
            this.layoutControlGroup9.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup9.TextVisible = false;
            // 
            // layoutControlItem22
            // 
            this.layoutControlItem22.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem22.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem22.Control = this.xctlNameInfoApplicant;
            this.layoutControlItem22.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem22.Location = new System.Drawing.Point(222, 0);
            this.layoutControlItem22.Name = "layoutControlItem1";
            this.layoutControlItem22.Size = new System.Drawing.Size(803, 182);
            this.layoutControlItem22.Text = "Name";
            this.layoutControlItem22.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem22.TextSize = new System.Drawing.Size(218, 18);
            // 
            // layoutControlItem29
            // 
            this.layoutControlItem29.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem29.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem29.Control = this.xctlContactInfoApplicant;
            this.layoutControlItem29.CustomizationFormText = "Contact Information";
            this.layoutControlItem29.Location = new System.Drawing.Point(0, 182);
            this.layoutControlItem29.Name = "layoutControlItemContactInfo";
            this.layoutControlItem29.Size = new System.Drawing.Size(1035, 264);
            this.layoutControlItem29.Text = "Contact Information";
            this.layoutControlItem29.TextSize = new System.Drawing.Size(218, 18);
            // 
            // layoutControlItem30
            // 
            this.layoutControlItem30.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem30.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem30.Control = this.dateEditBirthDate;
            this.layoutControlItem30.CustomizationFormText = "Date Of Birth";
            this.layoutControlItem30.Location = new System.Drawing.Point(0, 446);
            this.layoutControlItem30.Name = "layoutControlItem17";
            this.layoutControlItem30.Size = new System.Drawing.Size(275, 28);
            this.layoutControlItem30.Text = "Date Of Birth";
            this.layoutControlItem30.TextSize = new System.Drawing.Size(218, 18);
            // 
            // layoutControlItem31
            // 
            this.layoutControlItem31.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem31.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem31.Control = this.radioGroupCivilStatus;
            this.layoutControlItem31.CustomizationFormText = "Civil Status";
            this.layoutControlItem31.Location = new System.Drawing.Point(0, 504);
            this.layoutControlItem31.Name = "layoutControlItem18";
            this.layoutControlItem31.Size = new System.Drawing.Size(1035, 30);
            this.layoutControlItem31.Text = "Civil Status";
            this.layoutControlItem31.TextSize = new System.Drawing.Size(218, 18);
            // 
            // emptySpaceItem9
            // 
            this.emptySpaceItem9.AllowHotTrack = false;
            this.emptySpaceItem9.CustomizationFormText = "emptySpaceItem4";
            this.emptySpaceItem9.Location = new System.Drawing.Point(0, 558);
            this.emptySpaceItem9.Name = "emptySpaceItem4";
            this.emptySpaceItem9.Size = new System.Drawing.Size(1035, 10);
            this.emptySpaceItem9.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem32
            // 
            this.layoutControlItem32.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem32.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem32.Control = this.radioGroupSex;
            this.layoutControlItem32.CustomizationFormText = "Sex";
            this.layoutControlItem32.Location = new System.Drawing.Point(0, 474);
            this.layoutControlItem32.Name = "layoutControlItem19";
            this.layoutControlItem32.Size = new System.Drawing.Size(349, 30);
            this.layoutControlItem32.Text = "Sex";
            this.layoutControlItem32.TextSize = new System.Drawing.Size(218, 18);
            // 
            // layoutControlItem33
            // 
            this.layoutControlItem33.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem33.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem33.Control = this.spinEditYearsOfStay;
            this.layoutControlItem33.CustomizationFormText = "Years of Stay at Current Address";
            this.layoutControlItem33.Location = new System.Drawing.Point(0, 534);
            this.layoutControlItem33.Name = "layoutControlItem20";
            this.layoutControlItem33.Size = new System.Drawing.Size(1035, 24);
            this.layoutControlItem33.Text = "Years of Stay at Current Address";
            this.layoutControlItem33.TextSize = new System.Drawing.Size(218, 18);
            // 
            // layoutControlItemCitizenship
            // 
            this.layoutControlItemCitizenship.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCitizenship.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCitizenship.Control = this.textEditCitizenship;
            this.layoutControlItemCitizenship.Location = new System.Drawing.Point(349, 474);
            this.layoutControlItemCitizenship.Name = "layoutControlItemCitizenship";
            this.layoutControlItemCitizenship.Size = new System.Drawing.Size(686, 30);
            this.layoutControlItemCitizenship.Text = "Citizenship";
            this.layoutControlItemCitizenship.TextSize = new System.Drawing.Size(218, 18);
            // 
            // layoutControlItemBirthPlace
            // 
            this.layoutControlItemBirthPlace.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemBirthPlace.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemBirthPlace.Control = this.textEditBirthPlace;
            this.layoutControlItemBirthPlace.Location = new System.Drawing.Point(275, 446);
            this.layoutControlItemBirthPlace.Name = "layoutControlItemBirthPlace";
            this.layoutControlItemBirthPlace.Size = new System.Drawing.Size(760, 28);
            this.layoutControlItemBirthPlace.Text = "Birth Place";
            this.layoutControlItemBirthPlace.TextSize = new System.Drawing.Size(218, 18);
            // 
            // emptySpaceItem7
            // 
            this.emptySpaceItem7.AllowHotTrack = false;
            this.emptySpaceItem7.Location = new System.Drawing.Point(0, 568);
            this.emptySpaceItem7.Name = "emptySpaceItem7";
            this.emptySpaceItem7.Size = new System.Drawing.Size(1035, 10);
            this.emptySpaceItem7.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem8
            // 
            this.emptySpaceItem8.AllowHotTrack = false;
            this.emptySpaceItem8.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem8.Location = new System.Drawing.Point(1025, 0);
            this.emptySpaceItem8.Name = "emptySpaceItem1";
            this.emptySpaceItem8.Size = new System.Drawing.Size(10, 182);
            this.emptySpaceItem8.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItemPhoto
            // 
            this.layoutControlItemPhoto.Control = this.pictureEditApplicant;
            this.layoutControlItemPhoto.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemPhoto.Name = "layoutControlItemPhoto";
            this.layoutControlItemPhoto.Size = new System.Drawing.Size(222, 182);
            this.layoutControlItemPhoto.Text = "Photo";
            this.layoutControlItemPhoto.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemPhoto.TextSize = new System.Drawing.Size(218, 13);
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.layoutControlPageEmploymentInfo);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage2.Text = "Employment Info";
            // 
            // layoutControlPageEmploymentInfo
            // 
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditAssignedDepartment);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditDesignation);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.checkedListBoxControlEconomicActivity);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditPassportNo);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditHDMFNo);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditCTCIssuePlace);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.calcEditOtherIncome);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.calcEditIncomePerMonth);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditApplicantGSISNo);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditApplicantSSNo);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditCommTaxCertNo);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditApplicantTIN);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditApplicantOccupation);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.spinEditLengthOfStay);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.xctlContactInfoEmployer);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.textEditEmployerOrBusinessName);
            this.layoutControlPageEmploymentInfo.Controls.Add(this.dateEditCTCIssueDate);
            this.layoutControlPageEmploymentInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlPageEmploymentInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlPageEmploymentInfo.Name = "layoutControlPageEmploymentInfo";
            this.layoutControlPageEmploymentInfo.Root = this.layoutControlGroup2;
            this.layoutControlPageEmploymentInfo.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlPageEmploymentInfo.TabIndex = 3;
            this.layoutControlPageEmploymentInfo.Text = "layoutControl2";
            // 
            // textEditAssignedDepartment
            // 
            this.textEditAssignedDepartment.Location = new System.Drawing.Point(563, 351);
            this.textEditAssignedDepartment.Name = "textEditAssignedDepartment";
            this.textEditAssignedDepartment.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditAssignedDepartment.Properties.Appearance.Options.UseFont = true;
            this.textEditAssignedDepartment.Size = new System.Drawing.Size(480, 24);
            this.textEditAssignedDepartment.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditAssignedDepartment.TabIndex = 23;
            // 
            // textEditDesignation
            // 
            this.textEditDesignation.Location = new System.Drawing.Point(559, 323);
            this.textEditDesignation.Name = "textEditDesignation";
            this.textEditDesignation.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditDesignation.Properties.Appearance.Options.UseFont = true;
            this.textEditDesignation.Size = new System.Drawing.Size(484, 24);
            this.textEditDesignation.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditDesignation.TabIndex = 22;
            // 
            // checkedListBoxControlEconomicActivity
            // 
            this.checkedListBoxControlEconomicActivity.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBoxControlEconomicActivity.Appearance.Options.UseFont = true;
            this.checkedListBoxControlEconomicActivity.Items.AddRange(new DevExpress.XtraEditors.Controls.CheckedListBoxItem[] {
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem('L', "Local Employment"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem('O', "Overseas Employment"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem('B', "Business"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem('S', "Self-Employed")});
            this.checkedListBoxControlEconomicActivity.Location = new System.Drawing.Point(12, 33);
            this.checkedListBoxControlEconomicActivity.Name = "checkedListBoxControlEconomicActivity";
            this.checkedListBoxControlEconomicActivity.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.checkedListBoxControlEconomicActivity.Size = new System.Drawing.Size(513, 3);
            this.checkedListBoxControlEconomicActivity.StyleController = this.layoutControlPageEmploymentInfo;
            this.checkedListBoxControlEconomicActivity.TabIndex = 21;
            // 
            // textEditPassportNo
            // 
            this.textEditPassportNo.Location = new System.Drawing.Point(613, 505);
            this.textEditPassportNo.Name = "textEditPassportNo";
            this.textEditPassportNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditPassportNo.Properties.Appearance.Options.UseFont = true;
            this.textEditPassportNo.Size = new System.Drawing.Size(430, 24);
            this.textEditPassportNo.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditPassportNo.TabIndex = 20;
            // 
            // textEditHDMFNo
            // 
            this.textEditHDMFNo.Location = new System.Drawing.Point(353, 505);
            this.textEditHDMFNo.Name = "textEditHDMFNo";
            this.textEditHDMFNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditHDMFNo.Properties.Appearance.Options.UseFont = true;
            this.textEditHDMFNo.Size = new System.Drawing.Size(167, 24);
            this.textEditHDMFNo.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditHDMFNo.TabIndex = 19;
            // 
            // textEditCTCIssuePlace
            // 
            this.textEditCTCIssuePlace.Location = new System.Drawing.Point(815, 449);
            this.textEditCTCIssuePlace.Name = "textEditCTCIssuePlace";
            this.textEditCTCIssuePlace.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditCTCIssuePlace.Properties.Appearance.Options.UseFont = true;
            this.textEditCTCIssuePlace.Size = new System.Drawing.Size(228, 24);
            this.textEditCTCIssuePlace.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditCTCIssuePlace.TabIndex = 18;
            // 
            // calcEditOtherIncome
            // 
            this.calcEditOtherIncome.Location = new System.Drawing.Point(121, 409);
            this.calcEditOtherIncome.Name = "calcEditOtherIncome";
            this.calcEditOtherIncome.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditOtherIncome.Properties.Appearance.Options.UseFont = true;
            this.calcEditOtherIncome.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditOtherIncome.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditOtherIncome.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditOtherIncome.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditOtherIncome.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditOtherIncome.Size = new System.Drawing.Size(343, 24);
            this.calcEditOtherIncome.StyleController = this.layoutControlPageEmploymentInfo;
            this.calcEditOtherIncome.TabIndex = 16;
            // 
            // calcEditIncomePerMonth
            // 
            this.calcEditIncomePerMonth.Location = new System.Drawing.Point(151, 381);
            this.calcEditIncomePerMonth.Name = "calcEditIncomePerMonth";
            this.calcEditIncomePerMonth.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditIncomePerMonth.Properties.Appearance.Options.UseFont = true;
            this.calcEditIncomePerMonth.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditIncomePerMonth.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditIncomePerMonth.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditIncomePerMonth.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditIncomePerMonth.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditIncomePerMonth.Size = new System.Drawing.Size(313, 24);
            this.calcEditIncomePerMonth.StyleController = this.layoutControlPageEmploymentInfo;
            this.calcEditIncomePerMonth.TabIndex = 15;
            // 
            // textEditApplicantGSISNo
            // 
            this.textEditApplicantGSISNo.Location = new System.Drawing.Point(77, 505);
            this.textEditApplicantGSISNo.Name = "textEditApplicantGSISNo";
            this.textEditApplicantGSISNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditApplicantGSISNo.Properties.Appearance.Options.UseFont = true;
            this.textEditApplicantGSISNo.Size = new System.Drawing.Size(184, 24);
            this.textEditApplicantGSISNo.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditApplicantGSISNo.TabIndex = 11;
            // 
            // textEditApplicantSSNo
            // 
            this.textEditApplicantSSNo.Location = new System.Drawing.Point(322, 477);
            this.textEditApplicantSSNo.Name = "textEditApplicantSSNo";
            this.textEditApplicantSSNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditApplicantSSNo.Properties.Appearance.Options.UseFont = true;
            this.textEditApplicantSSNo.Size = new System.Drawing.Size(721, 24);
            this.textEditApplicantSSNo.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditApplicantSSNo.TabIndex = 10;
            // 
            // textEditCommTaxCertNo
            // 
            this.textEditCommTaxCertNo.Location = new System.Drawing.Point(219, 449);
            this.textEditCommTaxCertNo.Name = "textEditCommTaxCertNo";
            this.textEditCommTaxCertNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditCommTaxCertNo.Properties.Appearance.Options.UseFont = true;
            this.textEditCommTaxCertNo.Size = new System.Drawing.Size(138, 24);
            this.textEditCommTaxCertNo.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditCommTaxCertNo.TabIndex = 9;
            // 
            // textEditApplicantTIN
            // 
            this.textEditApplicantTIN.Location = new System.Drawing.Point(43, 477);
            this.textEditApplicantTIN.Name = "textEditApplicantTIN";
            this.textEditApplicantTIN.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditApplicantTIN.Properties.Appearance.Options.UseFont = true;
            this.textEditApplicantTIN.Size = new System.Drawing.Size(218, 24);
            this.textEditApplicantTIN.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditApplicantTIN.TabIndex = 8;
            // 
            // textEditApplicantOccupation
            // 
            this.textEditApplicantOccupation.Location = new System.Drawing.Point(89, 323);
            this.textEditApplicantOccupation.Name = "textEditApplicantOccupation";
            this.textEditApplicantOccupation.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditApplicantOccupation.Properties.Appearance.Options.UseFont = true;
            this.textEditApplicantOccupation.Size = new System.Drawing.Size(387, 24);
            this.textEditApplicantOccupation.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditApplicantOccupation.TabIndex = 7;
            // 
            // spinEditLengthOfStay
            // 
            this.spinEditLengthOfStay.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditLengthOfStay.Location = new System.Drawing.Point(769, 379);
            this.spinEditLengthOfStay.Name = "spinEditLengthOfStay";
            this.spinEditLengthOfStay.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditLengthOfStay.Properties.Appearance.Options.UseFont = true;
            this.spinEditLengthOfStay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spinEditLengthOfStay.Size = new System.Drawing.Size(274, 24);
            this.spinEditLengthOfStay.StyleController = this.layoutControlPageEmploymentInfo;
            this.spinEditLengthOfStay.TabIndex = 6;
            // 
            // xctlContactInfoEmployer
            // 
            this.xctlContactInfoEmployer.Barangays = null;
            this.xctlContactInfoEmployer.IsNotEmpty = false;
            this.xctlContactInfoEmployer.Location = new System.Drawing.Point(12, 56);
            this.xctlContactInfoEmployer.Name = "xctlContactInfoEmployer";
            this.xctlContactInfoEmployer.Provinces = null;
            this.xctlContactInfoEmployer.Session = null;
            this.xctlContactInfoEmployer.Size = new System.Drawing.Size(1031, 263);
            this.xctlContactInfoEmployer.SubDivisions = null;
            this.xctlContactInfoEmployer.TabIndex = 5;
            this.xctlContactInfoEmployer.TownCities = null;
            // 
            // textEditEmployerOrBusinessName
            // 
            this.textEditEmployerOrBusinessName.Location = new System.Drawing.Point(818, 12);
            this.textEditEmployerOrBusinessName.Name = "textEditEmployerOrBusinessName";
            this.textEditEmployerOrBusinessName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditEmployerOrBusinessName.Properties.Appearance.Options.UseFont = true;
            this.textEditEmployerOrBusinessName.Size = new System.Drawing.Size(225, 24);
            this.textEditEmployerOrBusinessName.StyleController = this.layoutControlPageEmploymentInfo;
            this.textEditEmployerOrBusinessName.TabIndex = 4;
            // 
            // dateEditCTCIssueDate
            // 
            this.dateEditCTCIssueDate.EditValue = null;
            this.dateEditCTCIssueDate.Location = new System.Drawing.Point(431, 449);
            this.dateEditCTCIssueDate.Name = "dateEditCTCIssueDate";
            this.dateEditCTCIssueDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditCTCIssueDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditCTCIssueDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditCTCIssueDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditCTCIssueDate.Properties.Mask.EditMask = "";
            this.dateEditCTCIssueDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dateEditCTCIssueDate.Size = new System.Drawing.Size(268, 24);
            this.dateEditCTCIssueDate.StyleController = this.layoutControlPageEmploymentInfo;
            this.dateEditCTCIssueDate.TabIndex = 17;
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.CustomizationFormText = "layoutControlGroup2";
            this.layoutControlGroup2.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup2.GroupBordersVisible = false;
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem2,
            this.emptySpaceItem5,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem7,
            this.layoutControlItemCTCIIssueDate,
            this.layoutControlItem9,
            this.layoutControlItem6,
            this.layoutControlItem5,
            this.layoutControlItemCTCIssuePlace,
            this.layoutControlItem8,
            this.layoutControlItemHDMFNo,
            this.layoutControlItemPassportNo,
            this.layoutControlItemEconomicActivity,
            this.layoutControlItemDesignation,
            this.layoutControlGroup5,
            this.layoutControlItem4,
            this.layoutControlItemAssignedDepartment});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup2.TextVisible = false;
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem2.Location = new System.Drawing.Point(0, 521);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(1035, 47);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem5
            // 
            this.emptySpaceItem5.AllowHotTrack = false;
            this.emptySpaceItem5.CustomizationFormText = "emptySpaceItem5";
            this.emptySpaceItem5.Location = new System.Drawing.Point(0, 568);
            this.emptySpaceItem5.Name = "emptySpaceItem5";
            this.emptySpaceItem5.Size = new System.Drawing.Size(1035, 10);
            this.emptySpaceItem5.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem2.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem2.Control = this.textEditEmployerOrBusinessName;
            this.layoutControlItem2.CustomizationFormText = "layoutControlItem2";
            this.layoutControlItem2.Location = new System.Drawing.Point(517, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(518, 28);
            this.layoutControlItem2.Tag = "";
            this.layoutControlItem2.Text = "Employer / Business Name";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(286, 19);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.xctlContactInfoEmployer;
            this.layoutControlItem3.CustomizationFormText = "layoutControlItem3";
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(1035, 283);
            this.layoutControlItem3.Text = "Employer Business Address / Contact Information";
            this.layoutControlItem3.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem3.TextSize = new System.Drawing.Size(286, 13);
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem7.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem7.Control = this.textEditCommTaxCertNo;
            this.layoutControlItem7.CustomizationFormText = "Community Tax Certificate No.";
            this.layoutControlItem7.Location = new System.Drawing.Point(0, 437);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.Size = new System.Drawing.Size(349, 28);
            this.layoutControlItem7.Text = "Community Tax Certificate No.";
            this.layoutControlItem7.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem7.TextSize = new System.Drawing.Size(202, 18);
            this.layoutControlItem7.TextToControlDistance = 5;
            // 
            // layoutControlItemCTCIIssueDate
            // 
            this.layoutControlItemCTCIIssueDate.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCTCIIssueDate.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCTCIIssueDate.Control = this.dateEditCTCIssueDate;
            this.layoutControlItemCTCIIssueDate.CustomizationFormText = "Issued on/at";
            this.layoutControlItemCTCIIssueDate.Location = new System.Drawing.Point(349, 437);
            this.layoutControlItemCTCIIssueDate.Name = "layoutControlItemCTCIIssueDate";
            this.layoutControlItemCTCIIssueDate.Size = new System.Drawing.Size(342, 28);
            this.layoutControlItemCTCIIssueDate.Text = "Issued on";
            this.layoutControlItemCTCIIssueDate.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemCTCIIssueDate.TextSize = new System.Drawing.Size(65, 18);
            this.layoutControlItemCTCIIssueDate.TextToControlDistance = 5;
            // 
            // layoutControlItem9
            // 
            this.layoutControlItem9.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem9.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem9.Control = this.textEditApplicantGSISNo;
            this.layoutControlItem9.CustomizationFormText = "GSIS No.";
            this.layoutControlItem9.Location = new System.Drawing.Point(0, 493);
            this.layoutControlItem9.Name = "layoutControlItem9";
            this.layoutControlItem9.Size = new System.Drawing.Size(253, 28);
            this.layoutControlItem9.Text = "GSIS No.";
            this.layoutControlItem9.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem9.TextSize = new System.Drawing.Size(60, 18);
            this.layoutControlItem9.TextToControlDistance = 5;
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem6.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem6.Control = this.textEditApplicantTIN;
            this.layoutControlItem6.CustomizationFormText = "TIN";
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 465);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(253, 28);
            this.layoutControlItem6.Text = "TIN";
            this.layoutControlItem6.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem6.TextSize = new System.Drawing.Size(26, 18);
            this.layoutControlItem6.TextToControlDistance = 5;
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem5.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem5.Control = this.textEditApplicantOccupation;
            this.layoutControlItem5.CustomizationFormText = "Occupation";
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 311);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(468, 28);
            this.layoutControlItem5.Text = "Occupation";
            this.layoutControlItem5.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem5.TextSize = new System.Drawing.Size(72, 18);
            this.layoutControlItem5.TextToControlDistance = 5;
            // 
            // layoutControlItemCTCIssuePlace
            // 
            this.layoutControlItemCTCIssuePlace.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItemCTCIssuePlace.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCTCIssuePlace.Control = this.textEditCTCIssuePlace;
            this.layoutControlItemCTCIssuePlace.CustomizationFormText = "CTC Issue Place";
            this.layoutControlItemCTCIssuePlace.Location = new System.Drawing.Point(691, 437);
            this.layoutControlItemCTCIssuePlace.Name = "layoutControlItemCTCIssuePlace";
            this.layoutControlItemCTCIssuePlace.Size = new System.Drawing.Size(344, 28);
            this.layoutControlItemCTCIssuePlace.Text = "CTC Issue Place";
            this.layoutControlItemCTCIssuePlace.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemCTCIssuePlace.TextSize = new System.Drawing.Size(107, 18);
            this.layoutControlItemCTCIssuePlace.TextToControlDistance = 5;
            // 
            // layoutControlItem8
            // 
            this.layoutControlItem8.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem8.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem8.Control = this.textEditApplicantSSNo;
            this.layoutControlItem8.CustomizationFormText = "SSS No.";
            this.layoutControlItem8.Location = new System.Drawing.Point(253, 465);
            this.layoutControlItem8.Name = "layoutControlItem8";
            this.layoutControlItem8.Size = new System.Drawing.Size(782, 28);
            this.layoutControlItem8.Text = "SSS No.";
            this.layoutControlItem8.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem8.TextSize = new System.Drawing.Size(52, 18);
            this.layoutControlItem8.TextToControlDistance = 5;
            // 
            // layoutControlItemHDMFNo
            // 
            this.layoutControlItemHDMFNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemHDMFNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemHDMFNo.Control = this.textEditHDMFNo;
            this.layoutControlItemHDMFNo.Location = new System.Drawing.Point(253, 493);
            this.layoutControlItemHDMFNo.Name = "layoutControlItemHDMFNo";
            this.layoutControlItemHDMFNo.Size = new System.Drawing.Size(259, 28);
            this.layoutControlItemHDMFNo.Text = "PagIBIG No.";
            this.layoutControlItemHDMFNo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemHDMFNo.TextSize = new System.Drawing.Size(83, 18);
            this.layoutControlItemHDMFNo.TextToControlDistance = 5;
            // 
            // layoutControlItemPassportNo
            // 
            this.layoutControlItemPassportNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPassportNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPassportNo.Control = this.textEditPassportNo;
            this.layoutControlItemPassportNo.Location = new System.Drawing.Point(512, 493);
            this.layoutControlItemPassportNo.Name = "layoutControlItemPassportNo";
            this.layoutControlItemPassportNo.Size = new System.Drawing.Size(523, 28);
            this.layoutControlItemPassportNo.Text = "Passport No.";
            this.layoutControlItemPassportNo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemPassportNo.TextSize = new System.Drawing.Size(84, 18);
            this.layoutControlItemPassportNo.TextToControlDistance = 5;
            // 
            // layoutControlItemEconomicActivity
            // 
            this.layoutControlItemEconomicActivity.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemEconomicActivity.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemEconomicActivity.Control = this.checkedListBoxControlEconomicActivity;
            this.layoutControlItemEconomicActivity.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemEconomicActivity.Name = "layoutControlItemEconomicActivity";
            this.layoutControlItemEconomicActivity.Size = new System.Drawing.Size(517, 28);
            this.layoutControlItemEconomicActivity.Text = "Economic Activity";
            this.layoutControlItemEconomicActivity.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemEconomicActivity.TextSize = new System.Drawing.Size(286, 18);
            // 
            // layoutControlItemDesignation
            // 
            this.layoutControlItemDesignation.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDesignation.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDesignation.Control = this.textEditDesignation;
            this.layoutControlItemDesignation.Location = new System.Drawing.Point(468, 311);
            this.layoutControlItemDesignation.Name = "layoutControlItemDesignation";
            this.layoutControlItemDesignation.Size = new System.Drawing.Size(567, 28);
            this.layoutControlItemDesignation.Text = "Designation";
            this.layoutControlItemDesignation.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemDesignation.TextSize = new System.Drawing.Size(74, 18);
            this.layoutControlItemDesignation.TextToControlDistance = 5;
            // 
            // layoutControlGroup5
            // 
            this.layoutControlGroup5.CustomizationFormText = "Income Info";
            this.layoutControlGroup5.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem13,
            this.layoutControlItem14});
            this.layoutControlGroup5.Location = new System.Drawing.Point(0, 339);
            this.layoutControlGroup5.Name = "layoutControlGroup5";
            this.layoutControlGroup5.Size = new System.Drawing.Size(468, 98);
            this.layoutControlGroup5.Text = "Income Info";
            // 
            // layoutControlItem13
            // 
            this.layoutControlItem13.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem13.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem13.Control = this.calcEditIncomePerMonth;
            this.layoutControlItem13.CustomizationFormText = "Income Per Month";
            this.layoutControlItem13.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem13.Name = "layoutControlItem13";
            this.layoutControlItem13.Size = new System.Drawing.Size(444, 28);
            this.layoutControlItem13.Text = "Income Per Month";
            this.layoutControlItem13.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem13.TextSize = new System.Drawing.Size(122, 18);
            this.layoutControlItem13.TextToControlDistance = 5;
            // 
            // layoutControlItem14
            // 
            this.layoutControlItem14.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem14.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem14.Control = this.calcEditOtherIncome;
            this.layoutControlItem14.CustomizationFormText = "Other Income";
            this.layoutControlItem14.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItem14.Name = "layoutControlItem14";
            this.layoutControlItem14.Size = new System.Drawing.Size(444, 28);
            this.layoutControlItem14.Text = "Other Income";
            this.layoutControlItem14.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem14.TextSize = new System.Drawing.Size(92, 18);
            this.layoutControlItem14.TextToControlDistance = 5;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem4.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem4.Control = this.spinEditLengthOfStay;
            this.layoutControlItem4.CustomizationFormText = "Length of Employment / Years of Existence";
            this.layoutControlItem4.Location = new System.Drawing.Point(468, 367);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(567, 70);
            this.layoutControlItem4.Text = "Length of Employment / Years of Existence";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(286, 18);
            // 
            // layoutControlItemAssignedDepartment
            // 
            this.layoutControlItemAssignedDepartment.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemAssignedDepartment.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemAssignedDepartment.Control = this.textEditAssignedDepartment;
            this.layoutControlItemAssignedDepartment.Location = new System.Drawing.Point(468, 339);
            this.layoutControlItemAssignedDepartment.Name = "layoutControlItemAssignedDepartment";
            this.layoutControlItemAssignedDepartment.Size = new System.Drawing.Size(567, 28);
            this.layoutControlItemAssignedDepartment.Text = "Department";
            this.layoutControlItemAssignedDepartment.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemAssignedDepartment.TextSize = new System.Drawing.Size(78, 18);
            this.layoutControlItemAssignedDepartment.TextToControlDistance = 5;
            // 
            // xtraTabPage4
            // 
            this.xtraTabPage4.Controls.Add(this.layoutControlPageSpouseInfo);
            this.xtraTabPage4.Name = "xtraTabPage4";
            this.xtraTabPage4.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage4.Text = "Spouse Info";
            // 
            // layoutControlPageSpouseInfo
            // 
            this.layoutControlPageSpouseInfo.Controls.Add(this.textEditSpouseDesignation);
            this.layoutControlPageSpouseInfo.Controls.Add(this.calcEditSpouseOtherIncome);
            this.layoutControlPageSpouseInfo.Controls.Add(this.textEditSpouseCitizenship);
            this.layoutControlPageSpouseInfo.Controls.Add(this.xctlContactInfoSpouse);
            this.layoutControlPageSpouseInfo.Controls.Add(this.calcEditSpouseSalary);
            this.layoutControlPageSpouseInfo.Controls.Add(this.textEditSpouseTIN);
            this.layoutControlPageSpouseInfo.Controls.Add(this.textEditSpouseBirthPlace);
            this.layoutControlPageSpouseInfo.Controls.Add(this.textEditSpouseOccupation);
            this.layoutControlPageSpouseInfo.Controls.Add(this.xctlContactInfoSpouseEmployerOrBusinessContactInfo);
            this.layoutControlPageSpouseInfo.Controls.Add(this.textEditSpouseEmployerOrBusinessName);
            this.layoutControlPageSpouseInfo.Controls.Add(this.dateEditSpouseDateOfBirth);
            this.layoutControlPageSpouseInfo.Controls.Add(this.xctlNameInfoSpouse);
            this.layoutControlPageSpouseInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlPageSpouseInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlPageSpouseInfo.Name = "layoutControlPageSpouseInfo";
            this.layoutControlPageSpouseInfo.Root = this.layoutControlGroup11;
            this.layoutControlPageSpouseInfo.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlPageSpouseInfo.TabIndex = 9;
            this.layoutControlPageSpouseInfo.Text = "layoutControl4";
            // 
            // textEditSpouseDesignation
            // 
            this.textEditSpouseDesignation.Location = new System.Drawing.Point(591, 405);
            this.textEditSpouseDesignation.Name = "textEditSpouseDesignation";
            this.textEditSpouseDesignation.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSpouseDesignation.Properties.Appearance.Options.UseFont = true;
            this.textEditSpouseDesignation.Size = new System.Drawing.Size(452, 24);
            this.textEditSpouseDesignation.StyleController = this.layoutControlPageSpouseInfo;
            this.textEditSpouseDesignation.TabIndex = 15;
            // 
            // calcEditSpouseOtherIncome
            // 
            this.calcEditSpouseOtherIncome.Location = new System.Drawing.Point(886, 451);
            this.calcEditSpouseOtherIncome.Name = "calcEditSpouseOtherIncome";
            this.calcEditSpouseOtherIncome.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditSpouseOtherIncome.Properties.Appearance.Options.UseFont = true;
            this.calcEditSpouseOtherIncome.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditSpouseOtherIncome.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditSpouseOtherIncome.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditSpouseOtherIncome.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditSpouseOtherIncome.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditSpouseOtherIncome.Size = new System.Drawing.Size(157, 24);
            this.calcEditSpouseOtherIncome.StyleController = this.layoutControlPageSpouseInfo;
            this.calcEditSpouseOtherIncome.TabIndex = 14;
            // 
            // textEditSpouseCitizenship
            // 
            this.textEditSpouseCitizenship.Location = new System.Drawing.Point(882, 90);
            this.textEditSpouseCitizenship.Name = "textEditSpouseCitizenship";
            this.textEditSpouseCitizenship.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSpouseCitizenship.Properties.Appearance.Options.UseFont = true;
            this.textEditSpouseCitizenship.Size = new System.Drawing.Size(161, 24);
            this.textEditSpouseCitizenship.StyleController = this.layoutControlPageSpouseInfo;
            this.textEditSpouseCitizenship.TabIndex = 13;
            // 
            // xctlContactInfoSpouse
            // 
            this.xctlContactInfoSpouse.Barangays = null;
            this.xctlContactInfoSpouse.IsNotEmpty = false;
            this.xctlContactInfoSpouse.Location = new System.Drawing.Point(12, 118);
            this.xctlContactInfoSpouse.Name = "xctlContactInfoSpouse";
            this.xctlContactInfoSpouse.Provinces = null;
            this.xctlContactInfoSpouse.Session = null;
            this.xctlContactInfoSpouse.Size = new System.Drawing.Size(1031, 260);
            this.xctlContactInfoSpouse.SubDivisions = null;
            this.xctlContactInfoSpouse.TabIndex = 12;
            this.xctlContactInfoSpouse.TownCities = null;
            // 
            // calcEditSpouseSalary
            // 
            this.calcEditSpouseSalary.Location = new System.Drawing.Point(591, 456);
            this.calcEditSpouseSalary.Name = "calcEditSpouseSalary";
            this.calcEditSpouseSalary.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditSpouseSalary.Properties.Appearance.Options.UseFont = true;
            this.calcEditSpouseSalary.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditSpouseSalary.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditSpouseSalary.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditSpouseSalary.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditSpouseSalary.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditSpouseSalary.Size = new System.Drawing.Size(291, 24);
            this.calcEditSpouseSalary.StyleController = this.layoutControlPageSpouseInfo;
            this.calcEditSpouseSalary.TabIndex = 11;
            // 
            // textEditSpouseTIN
            // 
            this.textEditSpouseTIN.Location = new System.Drawing.Point(674, 484);
            this.textEditSpouseTIN.Name = "textEditSpouseTIN";
            this.textEditSpouseTIN.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSpouseTIN.Properties.Appearance.Options.UseFont = true;
            this.textEditSpouseTIN.Size = new System.Drawing.Size(369, 24);
            this.textEditSpouseTIN.StyleController = this.layoutControlPageSpouseInfo;
            this.textEditSpouseTIN.TabIndex = 10;
            // 
            // textEditSpouseBirthPlace
            // 
            this.textEditSpouseBirthPlace.Location = new System.Drawing.Point(422, 90);
            this.textEditSpouseBirthPlace.Name = "textEditSpouseBirthPlace";
            this.textEditSpouseBirthPlace.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSpouseBirthPlace.Properties.Appearance.Options.UseFont = true;
            this.textEditSpouseBirthPlace.Size = new System.Drawing.Size(333, 24);
            this.textEditSpouseBirthPlace.StyleController = this.layoutControlPageSpouseInfo;
            this.textEditSpouseBirthPlace.TabIndex = 9;
            // 
            // textEditSpouseOccupation
            // 
            this.textEditSpouseOccupation.Location = new System.Drawing.Point(12, 405);
            this.textEditSpouseOccupation.Name = "textEditSpouseOccupation";
            this.textEditSpouseOccupation.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSpouseOccupation.Properties.Appearance.Options.UseFont = true;
            this.textEditSpouseOccupation.Size = new System.Drawing.Size(575, 24);
            this.textEditSpouseOccupation.StyleController = this.layoutControlPageSpouseInfo;
            this.textEditSpouseOccupation.TabIndex = 8;
            // 
            // xctlContactInfoSpouseEmployerOrBusinessContactInfo
            // 
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.Barangays = null;
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.IsNotEmpty = false;
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.Location = new System.Drawing.Point(12, 535);
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.Name = "xctlContactInfoSpouseEmployerOrBusinessContactInfo";
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.Provinces = null;
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.Session = null;
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.Size = new System.Drawing.Size(1031, 260);
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.SubDivisions = null;
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.TabIndex = 7;
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.TownCities = null;
            // 
            // textEditSpouseEmployerOrBusinessName
            // 
            this.textEditSpouseEmployerOrBusinessName.Location = new System.Drawing.Point(12, 456);
            this.textEditSpouseEmployerOrBusinessName.Name = "textEditSpouseEmployerOrBusinessName";
            this.textEditSpouseEmployerOrBusinessName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSpouseEmployerOrBusinessName.Properties.Appearance.Options.UseFont = true;
            this.textEditSpouseEmployerOrBusinessName.Size = new System.Drawing.Size(575, 24);
            this.textEditSpouseEmployerOrBusinessName.StyleController = this.layoutControlPageSpouseInfo;
            this.textEditSpouseEmployerOrBusinessName.TabIndex = 6;
            // 
            // dateEditSpouseDateOfBirth
            // 
            this.dateEditSpouseDateOfBirth.EditValue = null;
            this.dateEditSpouseDateOfBirth.Location = new System.Drawing.Point(150, 90);
            this.dateEditSpouseDateOfBirth.Name = "dateEditSpouseDateOfBirth";
            this.dateEditSpouseDateOfBirth.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditSpouseDateOfBirth.Properties.Appearance.Options.UseFont = true;
            this.dateEditSpouseDateOfBirth.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditSpouseDateOfBirth.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditSpouseDateOfBirth.Size = new System.Drawing.Size(144, 24);
            this.dateEditSpouseDateOfBirth.StyleController = this.layoutControlPageSpouseInfo;
            this.dateEditSpouseDateOfBirth.TabIndex = 5;
            // 
            // xctlNameInfoSpouse
            // 
            this.xctlNameInfoSpouse.FirstName = null;
            this.xctlNameInfoSpouse.LastName = null;
            this.xctlNameInfoSpouse.Location = new System.Drawing.Point(56, 12);
            this.xctlNameInfoSpouse.MiddleName = null;
            this.xctlNameInfoSpouse.Name = "xctlNameInfoSpouse";
            nameInfo2.CommandText = null;
            nameInfo2.ConnectionString = null;
            nameInfo2.FirstName = null;
            nameInfo2.LastName = null;
            nameInfo2.MiddleName = null;
            nameInfo2.NamePrefix = null;
            nameInfo2.NameSuffix = null;
            this.xctlNameInfoSpouse.NameDetails = nameInfo2;
            this.xctlNameInfoSpouse.NameSuffix = null;
            this.xctlNameInfoSpouse.NickName = null;
            this.xctlNameInfoSpouse.Size = new System.Drawing.Size(987, 74);
            this.xctlNameInfoSpouse.TabIndex = 4;
            this.xctlNameInfoSpouse.TitleOfCourtesy = null;
            // 
            // layoutControlGroup11
            // 
            this.layoutControlGroup11.CustomizationFormText = "layoutControlGroup4";
            this.layoutControlGroup11.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup11.GroupBordersVisible = false;
            this.layoutControlGroup11.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem35,
            this.emptySpaceItem12,
            this.layoutControlItem36,
            this.layoutControlItem37,
            this.layoutControlItemSpouseEmployerBusinessContactInfo,
            this.layoutControlItemSpouseBirthPlace,
            this.layoutControlItemSpouseSalary,
            this.layoutControlItem1,
            this.layoutControlItemSpouseOtherIncome,
            this.layoutControlItemSpouseOccupation,
            this.layoutControlItemSpouseCitizenship,
            this.layoutControlItemSpouseDesignation,
            this.layoutControlItemSpouseTIN});
            this.layoutControlGroup11.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup11.Name = "layoutControlGroup4";
            this.layoutControlGroup11.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroup11.Size = new System.Drawing.Size(1055, 817);
            this.layoutControlGroup11.TextVisible = false;
            // 
            // layoutControlItem35
            // 
            this.layoutControlItem35.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItem35.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem35.Control = this.xctlNameInfoSpouse;
            this.layoutControlItem35.CustomizationFormText = "Spouse Name";
            this.layoutControlItem35.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem35.Name = "layoutControlItem10";
            this.layoutControlItem35.Size = new System.Drawing.Size(1035, 78);
            this.layoutControlItem35.Text = "Name";
            this.layoutControlItem35.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem35.TextSize = new System.Drawing.Size(39, 18);
            this.layoutControlItem35.TextToControlDistance = 5;
            // 
            // emptySpaceItem12
            // 
            this.emptySpaceItem12.AllowHotTrack = false;
            this.emptySpaceItem12.CustomizationFormText = "emptySpaceItem6";
            this.emptySpaceItem12.Location = new System.Drawing.Point(0, 787);
            this.emptySpaceItem12.Name = "emptySpaceItem6";
            this.emptySpaceItem12.Size = new System.Drawing.Size(1035, 10);
            this.emptySpaceItem12.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem36
            // 
            this.layoutControlItem36.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItem36.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem36.Control = this.dateEditSpouseDateOfBirth;
            this.layoutControlItem36.CustomizationFormText = "Spouse DateOf Birth";
            this.layoutControlItem36.Location = new System.Drawing.Point(0, 78);
            this.layoutControlItem36.Name = "layoutControlItemSpouseDateOfBirth";
            this.layoutControlItem36.Size = new System.Drawing.Size(286, 28);
            this.layoutControlItem36.Text = "Spouse DateOf Birth";
            this.layoutControlItem36.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem36.TextSize = new System.Drawing.Size(133, 18);
            this.layoutControlItem36.TextToControlDistance = 5;
            // 
            // layoutControlItem37
            // 
            this.layoutControlItem37.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItem37.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem37.Control = this.textEditSpouseEmployerOrBusinessName;
            this.layoutControlItem37.CustomizationFormText = "Spouse Employer Or BusinessName";
            this.layoutControlItem37.Location = new System.Drawing.Point(0, 421);
            this.layoutControlItem37.Name = "layoutControlItemSpouseEmployerOrBusinessName";
            this.layoutControlItem37.Size = new System.Drawing.Size(579, 79);
            this.layoutControlItem37.Text = "Spouse Employer Or BusinessName";
            this.layoutControlItem37.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem37.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem37.TextSize = new System.Drawing.Size(233, 18);
            this.layoutControlItem37.TextToControlDistance = 5;
            // 
            // layoutControlItemSpouseEmployerBusinessContactInfo
            // 
            this.layoutControlItemSpouseEmployerBusinessContactInfo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItemSpouseEmployerBusinessContactInfo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseEmployerBusinessContactInfo.Control = this.xctlContactInfoSpouseEmployerOrBusinessContactInfo;
            this.layoutControlItemSpouseEmployerBusinessContactInfo.CustomizationFormText = "Spouse Employer / Business Contact Info";
            this.layoutControlItemSpouseEmployerBusinessContactInfo.Location = new System.Drawing.Point(0, 500);
            this.layoutControlItemSpouseEmployerBusinessContactInfo.Name = "layoutControlItemSpouseEmployerBusinessContactInfo";
            this.layoutControlItemSpouseEmployerBusinessContactInfo.Size = new System.Drawing.Size(1035, 287);
            this.layoutControlItemSpouseEmployerBusinessContactInfo.Text = "Spouse Employer / Business Contact Info";
            this.layoutControlItemSpouseEmployerBusinessContactInfo.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemSpouseEmployerBusinessContactInfo.TextSize = new System.Drawing.Size(271, 18);
            // 
            // layoutControlItemSpouseBirthPlace
            // 
            this.layoutControlItemSpouseBirthPlace.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSpouseBirthPlace.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseBirthPlace.Control = this.textEditSpouseBirthPlace;
            this.layoutControlItemSpouseBirthPlace.Location = new System.Drawing.Point(286, 78);
            this.layoutControlItemSpouseBirthPlace.Name = "layoutControlItemSpouseBirthPlace";
            this.layoutControlItemSpouseBirthPlace.Size = new System.Drawing.Size(461, 28);
            this.layoutControlItemSpouseBirthPlace.Text = "Spouse Birth Place";
            this.layoutControlItemSpouseBirthPlace.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSpouseBirthPlace.TextSize = new System.Drawing.Size(119, 18);
            this.layoutControlItemSpouseBirthPlace.TextToControlDistance = 5;
            // 
            // layoutControlItemSpouseSalary
            // 
            this.layoutControlItemSpouseSalary.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSpouseSalary.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseSalary.Control = this.calcEditSpouseSalary;
            this.layoutControlItemSpouseSalary.Location = new System.Drawing.Point(579, 421);
            this.layoutControlItemSpouseSalary.Name = "layoutControlItemSpouseSalary";
            this.layoutControlItemSpouseSalary.Size = new System.Drawing.Size(295, 51);
            this.layoutControlItemSpouseSalary.Text = "Spouse Salary";
            this.layoutControlItemSpouseSalary.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSpouseSalary.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemSpouseSalary.TextSize = new System.Drawing.Size(91, 18);
            this.layoutControlItemSpouseSalary.TextToControlDistance = 5;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.xctlContactInfoSpouse;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 106);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1035, 264);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItemSpouseOtherIncome
            // 
            this.layoutControlItemSpouseOtherIncome.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSpouseOtherIncome.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseOtherIncome.Control = this.calcEditSpouseOtherIncome;
            this.layoutControlItemSpouseOtherIncome.ImageToTextDistance = 0;
            this.layoutControlItemSpouseOtherIncome.Location = new System.Drawing.Point(874, 421);
            this.layoutControlItemSpouseOtherIncome.Name = "layoutControlItemSpouseOtherIncome";
            this.layoutControlItemSpouseOtherIncome.Size = new System.Drawing.Size(161, 51);
            this.layoutControlItemSpouseOtherIncome.Text = "Spouse Other Income";
            this.layoutControlItemSpouseOtherIncome.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSpouseOtherIncome.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemSpouseOtherIncome.TextSize = new System.Drawing.Size(144, 18);
            this.layoutControlItemSpouseOtherIncome.TextToControlDistance = 0;
            // 
            // layoutControlItemSpouseOccupation
            // 
            this.layoutControlItemSpouseOccupation.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItemSpouseOccupation.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseOccupation.Control = this.textEditSpouseOccupation;
            this.layoutControlItemSpouseOccupation.CustomizationFormText = "Spouse Occupation";
            this.layoutControlItemSpouseOccupation.Location = new System.Drawing.Point(0, 370);
            this.layoutControlItemSpouseOccupation.Name = "layoutControlItemSpouseOccupation";
            this.layoutControlItemSpouseOccupation.Size = new System.Drawing.Size(579, 51);
            this.layoutControlItemSpouseOccupation.Text = "Spouse Occupation";
            this.layoutControlItemSpouseOccupation.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSpouseOccupation.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemSpouseOccupation.TextSize = new System.Drawing.Size(124, 18);
            this.layoutControlItemSpouseOccupation.TextToControlDistance = 5;
            // 
            // layoutControlItemSpouseCitizenship
            // 
            this.layoutControlItemSpouseCitizenship.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSpouseCitizenship.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseCitizenship.Control = this.textEditSpouseCitizenship;
            this.layoutControlItemSpouseCitizenship.Location = new System.Drawing.Point(747, 78);
            this.layoutControlItemSpouseCitizenship.Name = "layoutControlItemSpouseCitizenship";
            this.layoutControlItemSpouseCitizenship.Size = new System.Drawing.Size(288, 28);
            this.layoutControlItemSpouseCitizenship.Text = "Spouse Citizenship";
            this.layoutControlItemSpouseCitizenship.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSpouseCitizenship.TextSize = new System.Drawing.Size(118, 18);
            this.layoutControlItemSpouseCitizenship.TextToControlDistance = 5;
            // 
            // layoutControlItemSpouseDesignation
            // 
            this.layoutControlItemSpouseDesignation.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSpouseDesignation.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseDesignation.Control = this.textEditSpouseDesignation;
            this.layoutControlItemSpouseDesignation.Location = new System.Drawing.Point(579, 370);
            this.layoutControlItemSpouseDesignation.Name = "layoutControlItemSpouseDesignation";
            this.layoutControlItemSpouseDesignation.Size = new System.Drawing.Size(456, 51);
            this.layoutControlItemSpouseDesignation.Text = "Spouse Designation";
            this.layoutControlItemSpouseDesignation.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSpouseDesignation.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemSpouseDesignation.TextSize = new System.Drawing.Size(126, 18);
            this.layoutControlItemSpouseDesignation.TextToControlDistance = 5;
            // 
            // layoutControlItemSpouseTIN
            // 
            this.layoutControlItemSpouseTIN.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSpouseTIN.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSpouseTIN.Control = this.textEditSpouseTIN;
            this.layoutControlItemSpouseTIN.Location = new System.Drawing.Point(579, 472);
            this.layoutControlItemSpouseTIN.Name = "layoutControlItemSpouseTIN";
            this.layoutControlItemSpouseTIN.Size = new System.Drawing.Size(456, 28);
            this.layoutControlItemSpouseTIN.Text = "Spouse TIN";
            this.layoutControlItemSpouseTIN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSpouseTIN.TextSize = new System.Drawing.Size(78, 18);
            this.layoutControlItemSpouseTIN.TextToControlDistance = 5;
            // 
            // xtraTabPage8
            // 
            this.xtraTabPage8.Controls.Add(this.layoutControlDependents);
            this.xtraTabPage8.Name = "xtraTabPage8";
            this.xtraTabPage8.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage8.Text = "Dependents";
            // 
            // layoutControlDependents
            // 
            this.layoutControlDependents.Controls.Add(this.xctlNameInfoDependent5);
            this.layoutControlDependents.Controls.Add(this.xctlNameInfoDependent4);
            this.layoutControlDependents.Controls.Add(this.xctlNameInfoDependent1);
            this.layoutControlDependents.Controls.Add(this.xctlNameInfoDependent2);
            this.layoutControlDependents.Controls.Add(this.xctlNameInfoDependent3);
            this.layoutControlDependents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlDependents.Location = new System.Drawing.Point(0, 0);
            this.layoutControlDependents.Name = "layoutControlDependents";
            this.layoutControlDependents.Root = this.layoutControlGroup1;
            this.layoutControlDependents.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlDependents.TabIndex = 0;
            this.layoutControlDependents.Text = "layoutControl1";
            // 
            // xctlNameInfoDependent5
            // 
            this.xctlNameInfoDependent5.FirstName = null;
            this.xctlNameInfoDependent5.LastName = null;
            this.xctlNameInfoDependent5.Location = new System.Drawing.Point(24, 522);
            this.xctlNameInfoDependent5.MiddleName = null;
            this.xctlNameInfoDependent5.Name = "xctlNameInfoDependent5";
            nameInfo3.CommandText = null;
            nameInfo3.ConnectionString = null;
            nameInfo3.FirstName = null;
            nameInfo3.LastName = null;
            nameInfo3.MiddleName = null;
            nameInfo3.NamePrefix = null;
            nameInfo3.NameSuffix = null;
            this.xctlNameInfoDependent5.NameDetails = nameInfo3;
            this.xctlNameInfoDependent5.NameSuffix = null;
            this.xctlNameInfoDependent5.NickName = null;
            this.xctlNameInfoDependent5.Size = new System.Drawing.Size(1007, 74);
            this.xctlNameInfoDependent5.TabIndex = 8;
            this.xctlNameInfoDependent5.TitleOfCourtesy = null;
            // 
            // xctlNameInfoDependent4
            // 
            this.xctlNameInfoDependent4.FirstName = null;
            this.xctlNameInfoDependent4.LastName = null;
            this.xctlNameInfoDependent4.Location = new System.Drawing.Point(24, 402);
            this.xctlNameInfoDependent4.MiddleName = null;
            this.xctlNameInfoDependent4.Name = "xctlNameInfoDependent4";
            nameInfo4.CommandText = null;
            nameInfo4.ConnectionString = null;
            nameInfo4.FirstName = null;
            nameInfo4.LastName = null;
            nameInfo4.MiddleName = null;
            nameInfo4.NamePrefix = null;
            nameInfo4.NameSuffix = null;
            this.xctlNameInfoDependent4.NameDetails = nameInfo4;
            this.xctlNameInfoDependent4.NameSuffix = null;
            this.xctlNameInfoDependent4.NickName = null;
            this.xctlNameInfoDependent4.Size = new System.Drawing.Size(1007, 74);
            this.xctlNameInfoDependent4.TabIndex = 7;
            this.xctlNameInfoDependent4.TitleOfCourtesy = null;
            // 
            // xctlNameInfoDependent1
            // 
            this.xctlNameInfoDependent1.FirstName = null;
            this.xctlNameInfoDependent1.LastName = null;
            this.xctlNameInfoDependent1.Location = new System.Drawing.Point(24, 42);
            this.xctlNameInfoDependent1.MiddleName = null;
            this.xctlNameInfoDependent1.Name = "xctlNameInfoDependent1";
            nameInfo5.CommandText = null;
            nameInfo5.ConnectionString = null;
            nameInfo5.FirstName = null;
            nameInfo5.LastName = null;
            nameInfo5.MiddleName = null;
            nameInfo5.NamePrefix = null;
            nameInfo5.NameSuffix = null;
            this.xctlNameInfoDependent1.NameDetails = nameInfo5;
            this.xctlNameInfoDependent1.NameSuffix = null;
            this.xctlNameInfoDependent1.NickName = null;
            this.xctlNameInfoDependent1.Size = new System.Drawing.Size(1007, 74);
            this.xctlNameInfoDependent1.TabIndex = 6;
            this.xctlNameInfoDependent1.TitleOfCourtesy = null;
            // 
            // xctlNameInfoDependent2
            // 
            this.xctlNameInfoDependent2.FirstName = null;
            this.xctlNameInfoDependent2.LastName = null;
            this.xctlNameInfoDependent2.Location = new System.Drawing.Point(24, 162);
            this.xctlNameInfoDependent2.MiddleName = null;
            this.xctlNameInfoDependent2.Name = "xctlNameInfoDependent2";
            nameInfo6.CommandText = null;
            nameInfo6.ConnectionString = null;
            nameInfo6.FirstName = null;
            nameInfo6.LastName = null;
            nameInfo6.MiddleName = null;
            nameInfo6.NamePrefix = null;
            nameInfo6.NameSuffix = null;
            this.xctlNameInfoDependent2.NameDetails = nameInfo6;
            this.xctlNameInfoDependent2.NameSuffix = null;
            this.xctlNameInfoDependent2.NickName = null;
            this.xctlNameInfoDependent2.Size = new System.Drawing.Size(1007, 74);
            this.xctlNameInfoDependent2.TabIndex = 5;
            this.xctlNameInfoDependent2.TitleOfCourtesy = null;
            // 
            // xctlNameInfoDependent3
            // 
            this.xctlNameInfoDependent3.FirstName = null;
            this.xctlNameInfoDependent3.LastName = null;
            this.xctlNameInfoDependent3.Location = new System.Drawing.Point(24, 282);
            this.xctlNameInfoDependent3.MiddleName = null;
            this.xctlNameInfoDependent3.Name = "xctlNameInfoDependent3";
            nameInfo7.CommandText = null;
            nameInfo7.ConnectionString = null;
            nameInfo7.FirstName = null;
            nameInfo7.LastName = null;
            nameInfo7.MiddleName = null;
            nameInfo7.NamePrefix = null;
            nameInfo7.NameSuffix = null;
            this.xctlNameInfoDependent3.NameDetails = nameInfo7;
            this.xctlNameInfoDependent3.NameSuffix = null;
            this.xctlNameInfoDependent3.NickName = null;
            this.xctlNameInfoDependent3.Size = new System.Drawing.Size(1007, 74);
            this.xctlNameInfoDependent3.TabIndex = 4;
            this.xctlNameInfoDependent3.TitleOfCourtesy = null;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroupDependent1,
            this.layoutControlGroupDependent2,
            this.layoutControlGroupDependent3,
            this.emptySpaceItem1,
            this.layoutControlGroupDependent4,
            this.layoutControlGroupDependent5});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1055, 630);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlGroupDependent1
            // 
            this.layoutControlGroupDependent1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem18});
            this.layoutControlGroupDependent1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroupDependent1.Name = "layoutControlGroupDependent1";
            this.layoutControlGroupDependent1.Size = new System.Drawing.Size(1035, 120);
            this.layoutControlGroupDependent1.Text = "Dependent #1";
            // 
            // layoutControlItem18
            // 
            this.layoutControlItem18.Control = this.xctlNameInfoDependent1;
            this.layoutControlItem18.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem18.Name = "layoutControlItem18";
            this.layoutControlItem18.Size = new System.Drawing.Size(1011, 78);
            this.layoutControlItem18.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem18.TextVisible = false;
            // 
            // layoutControlGroupDependent2
            // 
            this.layoutControlGroupDependent2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem17});
            this.layoutControlGroupDependent2.Location = new System.Drawing.Point(0, 120);
            this.layoutControlGroupDependent2.Name = "layoutControlGroupDependent2";
            this.layoutControlGroupDependent2.Size = new System.Drawing.Size(1035, 120);
            this.layoutControlGroupDependent2.Text = "Dependent #2";
            // 
            // layoutControlItem17
            // 
            this.layoutControlItem17.Control = this.xctlNameInfoDependent2;
            this.layoutControlItem17.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem17.Name = "layoutControlItem17";
            this.layoutControlItem17.Size = new System.Drawing.Size(1011, 78);
            this.layoutControlItem17.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem17.TextVisible = false;
            // 
            // layoutControlGroupDependent3
            // 
            this.layoutControlGroupDependent3.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem10});
            this.layoutControlGroupDependent3.Location = new System.Drawing.Point(0, 240);
            this.layoutControlGroupDependent3.Name = "layoutControlGroupDependent3";
            this.layoutControlGroupDependent3.Size = new System.Drawing.Size(1035, 120);
            this.layoutControlGroupDependent3.Text = "Dependent #3";
            // 
            // layoutControlItem10
            // 
            this.layoutControlItem10.Control = this.xctlNameInfoDependent3;
            this.layoutControlItem10.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem10.Name = "layoutControlItem10";
            this.layoutControlItem10.Size = new System.Drawing.Size(1011, 78);
            this.layoutControlItem10.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem10.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 600);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(1035, 10);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlGroupDependent4
            // 
            this.layoutControlGroupDependent4.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem38});
            this.layoutControlGroupDependent4.Location = new System.Drawing.Point(0, 360);
            this.layoutControlGroupDependent4.Name = "layoutControlGroupDependent4";
            this.layoutControlGroupDependent4.Size = new System.Drawing.Size(1035, 120);
            this.layoutControlGroupDependent4.Text = "Dependent #4";
            // 
            // layoutControlItem38
            // 
            this.layoutControlItem38.Control = this.xctlNameInfoDependent4;
            this.layoutControlItem38.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem38.Name = "layoutControlItem38";
            this.layoutControlItem38.Size = new System.Drawing.Size(1011, 78);
            this.layoutControlItem38.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem38.TextVisible = false;
            // 
            // layoutControlGroupDependent5
            // 
            this.layoutControlGroupDependent5.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem39});
            this.layoutControlGroupDependent5.Location = new System.Drawing.Point(0, 480);
            this.layoutControlGroupDependent5.Name = "layoutControlGroupDependent5";
            this.layoutControlGroupDependent5.Size = new System.Drawing.Size(1035, 120);
            this.layoutControlGroupDependent5.Text = "Dependent #5";
            // 
            // layoutControlItem39
            // 
            this.layoutControlItem39.Control = this.xctlNameInfoDependent5;
            this.layoutControlItem39.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem39.Name = "layoutControlItem39";
            this.layoutControlItem39.Size = new System.Drawing.Size(1011, 78);
            this.layoutControlItem39.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem39.TextVisible = false;
            // 
            // xtraTabPage5
            // 
            this.xtraTabPage5.Controls.Add(this.layoutControlParentInfo);
            this.xtraTabPage5.Name = "xtraTabPage5";
            this.xtraTabPage5.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage5.Text = "Parents Info";
            // 
            // layoutControlParentInfo
            // 
            this.layoutControlParentInfo.Controls.Add(this.xctlNameInfoMother);
            this.layoutControlParentInfo.Controls.Add(this.xctlNameInfoFather);
            this.layoutControlParentInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlParentInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlParentInfo.Name = "layoutControlParentInfo";
            this.layoutControlParentInfo.Root = this.layoutControlGroup10;
            this.layoutControlParentInfo.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlParentInfo.TabIndex = 1;
            this.layoutControlParentInfo.Text = "layoutControl1";
            // 
            // xctlNameInfoMother
            // 
            this.xctlNameInfoMother.FirstName = null;
            this.xctlNameInfoMother.LastName = null;
            this.xctlNameInfoMother.Location = new System.Drawing.Point(61, 90);
            this.xctlNameInfoMother.MiddleName = null;
            this.xctlNameInfoMother.Name = "xctlNameInfoMother";
            nameInfo8.CommandText = null;
            nameInfo8.ConnectionString = null;
            nameInfo8.FirstName = null;
            nameInfo8.LastName = null;
            nameInfo8.MiddleName = null;
            nameInfo8.NamePrefix = null;
            nameInfo8.NameSuffix = null;
            this.xctlNameInfoMother.NameDetails = nameInfo8;
            this.xctlNameInfoMother.NameSuffix = null;
            this.xctlNameInfoMother.NickName = null;
            this.xctlNameInfoMother.Size = new System.Drawing.Size(982, 74);
            this.xctlNameInfoMother.TabIndex = 5;
            this.xctlNameInfoMother.TitleOfCourtesy = null;
            // 
            // xctlNameInfoFather
            // 
            this.xctlNameInfoFather.FirstName = null;
            this.xctlNameInfoFather.LastName = null;
            this.xctlNameInfoFather.Location = new System.Drawing.Point(61, 12);
            this.xctlNameInfoFather.MiddleName = null;
            this.xctlNameInfoFather.Name = "xctlNameInfoFather";
            nameInfo9.CommandText = null;
            nameInfo9.ConnectionString = null;
            nameInfo9.FirstName = null;
            nameInfo9.LastName = null;
            nameInfo9.MiddleName = null;
            nameInfo9.NamePrefix = null;
            nameInfo9.NameSuffix = null;
            this.xctlNameInfoFather.NameDetails = nameInfo9;
            this.xctlNameInfoFather.NameSuffix = null;
            this.xctlNameInfoFather.NickName = null;
            this.xctlNameInfoFather.Size = new System.Drawing.Size(982, 74);
            this.xctlNameInfoFather.TabIndex = 4;
            this.xctlNameInfoFather.TitleOfCourtesy = null;
            // 
            // layoutControlGroup10
            // 
            this.layoutControlGroup10.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup10.GroupBordersVisible = false;
            this.layoutControlGroup10.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemFather,
            this.layoutControlItemMother,
            this.emptySpaceItem10,
            this.emptySpaceItem11});
            this.layoutControlGroup10.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup10.Name = "layoutControlGroup6";
            this.layoutControlGroup10.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup10.TextVisible = false;
            // 
            // layoutControlItemFather
            // 
            this.layoutControlItemFather.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemFather.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemFather.Control = this.xctlNameInfoFather;
            this.layoutControlItemFather.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemFather.Name = "layoutControlItemFather";
            this.layoutControlItemFather.Size = new System.Drawing.Size(1035, 78);
            this.layoutControlItemFather.Text = "Father";
            this.layoutControlItemFather.TextSize = new System.Drawing.Size(46, 18);
            // 
            // layoutControlItemMother
            // 
            this.layoutControlItemMother.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemMother.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemMother.Control = this.xctlNameInfoMother;
            this.layoutControlItemMother.Location = new System.Drawing.Point(0, 78);
            this.layoutControlItemMother.Name = "layoutControlItemMother";
            this.layoutControlItemMother.Size = new System.Drawing.Size(1035, 78);
            this.layoutControlItemMother.Text = "Mother";
            this.layoutControlItemMother.TextSize = new System.Drawing.Size(46, 18);
            // 
            // emptySpaceItem10
            // 
            this.emptySpaceItem10.AllowHotTrack = false;
            this.emptySpaceItem10.Location = new System.Drawing.Point(0, 156);
            this.emptySpaceItem10.Name = "emptySpaceItem7";
            this.emptySpaceItem10.Size = new System.Drawing.Size(1035, 398);
            this.emptySpaceItem10.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem11
            // 
            this.emptySpaceItem11.AllowHotTrack = false;
            this.emptySpaceItem11.Location = new System.Drawing.Point(0, 554);
            this.emptySpaceItem11.Name = "emptySpaceItem8";
            this.emptySpaceItem11.Size = new System.Drawing.Size(1035, 24);
            this.emptySpaceItem11.TextSize = new System.Drawing.Size(0, 0);
            // 
            // xtraTabPage6
            // 
            this.xtraTabPage6.Controls.Add(this.layoutControlCharacterReference);
            this.xtraTabPage6.Name = "xtraTabPage6";
            this.xtraTabPage6.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage6.Text = "Character Reference";
            // 
            // layoutControlCharacterReference
            // 
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference3Phone);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference2Phone);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference1Phone);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference3Address);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference2Name);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference2Address);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference1Name);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference1Address);
            this.layoutControlCharacterReference.Controls.Add(this.textEditReference3Name);
            this.layoutControlCharacterReference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlCharacterReference.Location = new System.Drawing.Point(0, 0);
            this.layoutControlCharacterReference.Name = "layoutControlCharacterReference";
            this.layoutControlCharacterReference.Root = this.layoutControlGroup13;
            this.layoutControlCharacterReference.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlCharacterReference.TabIndex = 1;
            this.layoutControlCharacterReference.Text = "layoutControl2";
            // 
            // textEditReference3Phone
            // 
            this.textEditReference3Phone.Location = new System.Drawing.Point(605, 238);
            this.textEditReference3Phone.Name = "textEditReference3Phone";
            this.textEditReference3Phone.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference3Phone.Properties.Appearance.Options.UseFont = true;
            this.textEditReference3Phone.Size = new System.Drawing.Size(426, 24);
            this.textEditReference3Phone.StyleController = this.layoutControlCharacterReference;
            this.textEditReference3Phone.TabIndex = 12;
            // 
            // textEditReference2Phone
            // 
            this.textEditReference2Phone.Location = new System.Drawing.Point(605, 140);
            this.textEditReference2Phone.Name = "textEditReference2Phone";
            this.textEditReference2Phone.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference2Phone.Properties.Appearance.Options.UseFont = true;
            this.textEditReference2Phone.Size = new System.Drawing.Size(426, 24);
            this.textEditReference2Phone.StyleController = this.layoutControlCharacterReference;
            this.textEditReference2Phone.TabIndex = 11;
            // 
            // textEditReference1Phone
            // 
            this.textEditReference1Phone.Location = new System.Drawing.Point(605, 42);
            this.textEditReference1Phone.Name = "textEditReference1Phone";
            this.textEditReference1Phone.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference1Phone.Properties.Appearance.Options.UseFont = true;
            this.textEditReference1Phone.Size = new System.Drawing.Size(426, 24);
            this.textEditReference1Phone.StyleController = this.layoutControlCharacterReference;
            this.textEditReference1Phone.TabIndex = 10;
            // 
            // textEditReference3Address
            // 
            this.textEditReference3Address.AllowDrop = true;
            this.textEditReference3Address.Location = new System.Drawing.Point(100, 266);
            this.textEditReference3Address.Name = "textEditReference3Address";
            this.textEditReference3Address.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference3Address.Properties.Appearance.Options.UseFont = true;
            this.textEditReference3Address.Size = new System.Drawing.Size(931, 24);
            this.textEditReference3Address.StyleController = this.layoutControlCharacterReference;
            this.textEditReference3Address.TabIndex = 9;
            // 
            // textEditReference2Name
            // 
            this.textEditReference2Name.Location = new System.Drawing.Point(100, 140);
            this.textEditReference2Name.Name = "textEditReference2Name";
            this.textEditReference2Name.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference2Name.Properties.Appearance.Options.UseFont = true;
            this.textEditReference2Name.Size = new System.Drawing.Size(425, 24);
            this.textEditReference2Name.StyleController = this.layoutControlCharacterReference;
            this.textEditReference2Name.TabIndex = 8;
            // 
            // textEditReference2Address
            // 
            this.textEditReference2Address.Location = new System.Drawing.Point(100, 168);
            this.textEditReference2Address.Name = "textEditReference2Address";
            this.textEditReference2Address.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference2Address.Properties.Appearance.Options.UseFont = true;
            this.textEditReference2Address.Size = new System.Drawing.Size(931, 24);
            this.textEditReference2Address.StyleController = this.layoutControlCharacterReference;
            this.textEditReference2Address.TabIndex = 7;
            // 
            // textEditReference1Name
            // 
            this.textEditReference1Name.Location = new System.Drawing.Point(100, 42);
            this.textEditReference1Name.Name = "textEditReference1Name";
            this.textEditReference1Name.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference1Name.Properties.Appearance.Options.UseFont = true;
            this.textEditReference1Name.Size = new System.Drawing.Size(425, 24);
            this.textEditReference1Name.StyleController = this.layoutControlCharacterReference;
            this.textEditReference1Name.TabIndex = 6;
            // 
            // textEditReference1Address
            // 
            this.textEditReference1Address.Location = new System.Drawing.Point(100, 70);
            this.textEditReference1Address.Name = "textEditReference1Address";
            this.textEditReference1Address.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference1Address.Properties.Appearance.Options.UseFont = true;
            this.textEditReference1Address.Size = new System.Drawing.Size(931, 24);
            this.textEditReference1Address.StyleController = this.layoutControlCharacterReference;
            this.textEditReference1Address.TabIndex = 5;
            // 
            // textEditReference3Name
            // 
            this.textEditReference3Name.Location = new System.Drawing.Point(100, 238);
            this.textEditReference3Name.Name = "textEditReference3Name";
            this.textEditReference3Name.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference3Name.Properties.Appearance.Options.UseFont = true;
            this.textEditReference3Name.Size = new System.Drawing.Size(425, 24);
            this.textEditReference3Name.StyleController = this.layoutControlCharacterReference;
            this.textEditReference3Name.TabIndex = 4;
            // 
            // layoutControlGroup13
            // 
            this.layoutControlGroup13.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup13.GroupBordersVisible = false;
            this.layoutControlGroup13.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem13,
            this.emptySpaceItem14,
            this.layoutControlGroup14,
            this.layoutControlGroup15,
            this.layoutControlGroup16});
            this.layoutControlGroup13.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup13.Name = "layoutControlGroup7";
            this.layoutControlGroup13.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup13.TextVisible = false;
            // 
            // emptySpaceItem13
            // 
            this.emptySpaceItem13.AllowHotTrack = false;
            this.emptySpaceItem13.Location = new System.Drawing.Point(0, 294);
            this.emptySpaceItem13.Name = "emptySpaceItem9";
            this.emptySpaceItem13.Size = new System.Drawing.Size(1035, 10);
            this.emptySpaceItem13.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem14
            // 
            this.emptySpaceItem14.AllowHotTrack = false;
            this.emptySpaceItem14.Location = new System.Drawing.Point(0, 304);
            this.emptySpaceItem14.Name = "emptySpaceItem10";
            this.emptySpaceItem14.Size = new System.Drawing.Size(1035, 274);
            this.emptySpaceItem14.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlGroup14
            // 
            this.layoutControlGroup14.CustomizationFormText = "layoutControlGroupReference1";
            this.layoutControlGroup14.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemReference1,
            this.layoutControlItemReference1Address,
            this.layoutControlItemReference1ContactNo});
            this.layoutControlGroup14.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup14.Name = "layoutControlGroup8";
            this.layoutControlGroup14.Size = new System.Drawing.Size(1035, 98);
            this.layoutControlGroup14.Text = "Reference #1";
            // 
            // layoutControlItemReference1
            // 
            this.layoutControlItemReference1.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference1.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference1.Control = this.textEditReference1Name;
            this.layoutControlItemReference1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemReference1.Name = "layoutControlItemReference1";
            this.layoutControlItemReference1.Size = new System.Drawing.Size(505, 28);
            this.layoutControlItemReference1.Text = "Name";
            this.layoutControlItemReference1.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlItemReference1Address
            // 
            this.layoutControlItemReference1Address.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference1Address.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference1Address.Control = this.textEditReference1Address;
            this.layoutControlItemReference1Address.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItemReference1Address.Name = "layoutControlItemReference1Address";
            this.layoutControlItemReference1Address.Size = new System.Drawing.Size(1011, 28);
            this.layoutControlItemReference1Address.Text = "Address";
            this.layoutControlItemReference1Address.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlItemReference1ContactNo
            // 
            this.layoutControlItemReference1ContactNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference1ContactNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference1ContactNo.Control = this.textEditReference1Phone;
            this.layoutControlItemReference1ContactNo.Location = new System.Drawing.Point(505, 0);
            this.layoutControlItemReference1ContactNo.Name = "layoutControlItemReference1ContactNo";
            this.layoutControlItemReference1ContactNo.Size = new System.Drawing.Size(506, 28);
            this.layoutControlItemReference1ContactNo.Text = "Contact No";
            this.layoutControlItemReference1ContactNo.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlGroup15
            // 
            this.layoutControlGroup15.CustomizationFormText = "layoutControlGroupReference2";
            this.layoutControlGroup15.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemReference2Name,
            this.layoutControlItemReference2Address,
            this.layoutControlItemReference2ContactNo});
            this.layoutControlGroup15.Location = new System.Drawing.Point(0, 98);
            this.layoutControlGroup15.Name = "layoutControlGroup9";
            this.layoutControlGroup15.Size = new System.Drawing.Size(1035, 98);
            this.layoutControlGroup15.Text = "Reference #2";
            // 
            // layoutControlItemReference2Name
            // 
            this.layoutControlItemReference2Name.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference2Name.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference2Name.Control = this.textEditReference2Name;
            this.layoutControlItemReference2Name.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemReference2Name.Name = "layoutControlItemReference2Name";
            this.layoutControlItemReference2Name.Size = new System.Drawing.Size(505, 28);
            this.layoutControlItemReference2Name.Text = "Name";
            this.layoutControlItemReference2Name.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlItemReference2Address
            // 
            this.layoutControlItemReference2Address.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference2Address.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference2Address.Control = this.textEditReference2Address;
            this.layoutControlItemReference2Address.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItemReference2Address.Name = "layoutControlItemReference2Address";
            this.layoutControlItemReference2Address.Size = new System.Drawing.Size(1011, 28);
            this.layoutControlItemReference2Address.Text = "Address";
            this.layoutControlItemReference2Address.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlItemReference2ContactNo
            // 
            this.layoutControlItemReference2ContactNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference2ContactNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference2ContactNo.Control = this.textEditReference2Phone;
            this.layoutControlItemReference2ContactNo.Location = new System.Drawing.Point(505, 0);
            this.layoutControlItemReference2ContactNo.Name = "layoutControlItemReference2ContactNo";
            this.layoutControlItemReference2ContactNo.Size = new System.Drawing.Size(506, 28);
            this.layoutControlItemReference2ContactNo.Text = "Contact No";
            this.layoutControlItemReference2ContactNo.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlGroup16
            // 
            this.layoutControlGroup16.CustomizationFormText = "layoutControlGroupReference3";
            this.layoutControlGroup16.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemReference3Name,
            this.layoutControlItemReference3Address,
            this.layoutControlItemReference3ContactNo});
            this.layoutControlGroup16.Location = new System.Drawing.Point(0, 196);
            this.layoutControlGroup16.Name = "layoutControlGroup10";
            this.layoutControlGroup16.Size = new System.Drawing.Size(1035, 98);
            this.layoutControlGroup16.Text = "Reference #3";
            // 
            // layoutControlItemReference3Name
            // 
            this.layoutControlItemReference3Name.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference3Name.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference3Name.Control = this.textEditReference3Name;
            this.layoutControlItemReference3Name.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemReference3Name.Name = "layoutControlItemReference3Name";
            this.layoutControlItemReference3Name.Size = new System.Drawing.Size(505, 28);
            this.layoutControlItemReference3Name.Text = "Name";
            this.layoutControlItemReference3Name.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlItemReference3Address
            // 
            this.layoutControlItemReference3Address.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference3Address.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference3Address.Control = this.textEditReference3Address;
            this.layoutControlItemReference3Address.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItemReference3Address.Name = "layoutControlItemReference3Address";
            this.layoutControlItemReference3Address.Size = new System.Drawing.Size(1011, 28);
            this.layoutControlItemReference3Address.Text = "Address";
            this.layoutControlItemReference3Address.TextSize = new System.Drawing.Size(73, 18);
            // 
            // layoutControlItemReference3ContactNo
            // 
            this.layoutControlItemReference3ContactNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference3ContactNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference3ContactNo.Control = this.textEditReference3Phone;
            this.layoutControlItemReference3ContactNo.Location = new System.Drawing.Point(505, 0);
            this.layoutControlItemReference3ContactNo.Name = "layoutControlItemReference3ContactNo";
            this.layoutControlItemReference3ContactNo.Size = new System.Drawing.Size(506, 28);
            this.layoutControlItemReference3ContactNo.Text = "Contact No";
            this.layoutControlItemReference3ContactNo.TextSize = new System.Drawing.Size(73, 18);
            // 
            // xtraTabPage7
            // 
            this.xtraTabPage7.Controls.Add(this.layoutControlPersonalBankInfo);
            this.xtraTabPage7.Name = "xtraTabPage7";
            this.xtraTabPage7.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage7.Text = "Bank Accounts";
            // 
            // layoutControlPersonalBankInfo
            // 
            this.layoutControlPersonalBankInfo.Controls.Add(this.simpleButtonBankEdit);
            this.layoutControlPersonalBankInfo.Controls.Add(this.simpleButton_BankDelete);
            this.layoutControlPersonalBankInfo.Controls.Add(this.simpleButtonBankAdd);
            this.layoutControlPersonalBankInfo.Controls.Add(this.gridControlPersonalBankInfo);
            this.layoutControlPersonalBankInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlPersonalBankInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlPersonalBankInfo.Name = "layoutControlPersonalBankInfo";
            this.layoutControlPersonalBankInfo.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(340, 318, 250, 350);
            this.layoutControlPersonalBankInfo.Root = this.layoutControlGroup12;
            this.layoutControlPersonalBankInfo.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlPersonalBankInfo.TabIndex = 1;
            this.layoutControlPersonalBankInfo.Text = "layoutControl3";
            // 
            // simpleButtonBankEdit
            // 
            this.simpleButtonBankEdit.Location = new System.Drawing.Point(824, 12);
            this.simpleButtonBankEdit.Name = "simpleButtonBankEdit";
            this.simpleButtonBankEdit.Size = new System.Drawing.Size(55, 22);
            this.simpleButtonBankEdit.StyleController = this.layoutControlPersonalBankInfo;
            this.simpleButtonBankEdit.TabIndex = 7;
            this.simpleButtonBankEdit.Text = "Edit";
            this.simpleButtonBankEdit.Click += new System.EventHandler(this.simpleButtonBankEdit_Click);
            // 
            // simpleButton_BankDelete
            // 
            this.simpleButton_BankDelete.Location = new System.Drawing.Point(883, 12);
            this.simpleButton_BankDelete.Name = "simpleButton_BankDelete";
            this.simpleButton_BankDelete.Size = new System.Drawing.Size(160, 22);
            this.simpleButton_BankDelete.StyleController = this.layoutControlPersonalBankInfo;
            this.simpleButton_BankDelete.TabIndex = 6;
            this.simpleButton_BankDelete.Text = "Delete";
            this.simpleButton_BankDelete.Click += new System.EventHandler(this.simpleButton_BankDelete_Click);
            // 
            // simpleButtonBankAdd
            // 
            this.simpleButtonBankAdd.Location = new System.Drawing.Point(677, 12);
            this.simpleButtonBankAdd.Name = "simpleButtonBankAdd";
            this.simpleButtonBankAdd.Size = new System.Drawing.Size(143, 22);
            this.simpleButtonBankAdd.StyleController = this.layoutControlPersonalBankInfo;
            this.simpleButtonBankAdd.TabIndex = 5;
            this.simpleButtonBankAdd.Text = "Add ";
            this.simpleButtonBankAdd.Click += new System.EventHandler(this.simpleButtonBankAdd_Click);
            // 
            // gridControlPersonalBankInfo
            // 
            this.gridControlPersonalBankInfo.DataSource = this.xpDataViewBankInfo;
            this.gridControlPersonalBankInfo.EmbeddedNavigator.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.gridControlPersonalBankInfo.Location = new System.Drawing.Point(85, 38);
            this.gridControlPersonalBankInfo.MainView = this.gridViewPersonalBankInfo;
            this.gridControlPersonalBankInfo.Name = "gridControlPersonalBankInfo";
            this.gridControlPersonalBankInfo.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCalcEditADB,
            this.repositoryItemComboBoxAccountType,
            this.repositoryItemDateEditOpenDate});
            this.gridControlPersonalBankInfo.Size = new System.Drawing.Size(958, 479);
            this.gridControlPersonalBankInfo.TabIndex = 4;
            this.gridControlPersonalBankInfo.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewPersonalBankInfo});
            this.gridControlPersonalBankInfo.Click += new System.EventHandler(this.gridControlPersonalBankInfo_Click);
            // 
            // xpDataViewBankInfo
            // 
            dataViewProperty1.Name = "BankName";
            dataViewProperty1.ValueType = typeof(string);
            dataViewProperty2.Name = "BankBranch";
            dataViewProperty2.ValueType = typeof(string);
            dataViewProperty3.Name = "AccountType";
            dataViewProperty3.ValueType = typeof(string);
            dataViewProperty4.Name = "AccountNo";
            dataViewProperty4.ValueType = typeof(string);
            dataViewProperty5.Name = "OpenDate";
            dataViewProperty5.ValueType = typeof(System.DateTime);
            dataViewProperty6.Name = "AverageDailyBalance";
            dataViewProperty6.ValueType = typeof(double);
            dataViewProperty7.Name = "ResumeId";
            dataViewProperty7.ValueType = typeof(int);
            dataViewProperty8.Name = "PersonalBankInfoId";
            dataViewProperty8.ValueType = typeof(int);
            this.xpDataViewBankInfo.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty1,
            dataViewProperty2,
            dataViewProperty3,
            dataViewProperty4,
            dataViewProperty5,
            dataViewProperty6,
            dataViewProperty7,
            dataViewProperty8});
            // 
            // gridViewPersonalBankInfo
            // 
            this.gridViewPersonalBankInfo.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.DetailTip.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.Empty.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.EvenRow.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.FilterPanel.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.FixedLine.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.FocusedCell.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.FocusedRow.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.FooterPanel.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.GroupButton.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.GroupFooter.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.GroupPanel.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.GroupRow.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.HorzLine.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.OddRow.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.Preview.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.Row.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.RowSeparator.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.SelectedRow.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.TopNewRow.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.VertLine.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonalBankInfo.Appearance.ViewCaption.Options.UseFont = true;
            this.gridViewPersonalBankInfo.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colBankName,
            this.colBankBranch,
            this.colAccountType,
            this.colAccountNo,
            this.colResumeId,
            this.colPersonalBankInfoId,
            this.colOpenDate,
            this.colAverageDailyBalance});
            this.gridViewPersonalBankInfo.GridControl = this.gridControlPersonalBankInfo;
            this.gridViewPersonalBankInfo.Name = "gridViewPersonalBankInfo";
            this.gridViewPersonalBankInfo.OptionsNavigation.AutoFocusNewRow = true;
            this.gridViewPersonalBankInfo.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            // 
            // colBankName
            // 
            this.colBankName.FieldName = "BankName";
            this.colBankName.Name = "colBankName";
            this.colBankName.Visible = true;
            this.colBankName.VisibleIndex = 0;
            this.colBankName.Width = 402;
            // 
            // colBankBranch
            // 
            this.colBankBranch.Caption = "Branch";
            this.colBankBranch.FieldName = "BankBranch";
            this.colBankBranch.Name = "colBankBranch";
            this.colBankBranch.Visible = true;
            this.colBankBranch.VisibleIndex = 1;
            this.colBankBranch.Width = 234;
            // 
            // colAccountType
            // 
            this.colAccountType.Caption = "Account Type";
            this.colAccountType.ColumnEdit = this.repositoryItemComboBoxAccountType;
            this.colAccountType.FieldName = "AccountType";
            this.colAccountType.Name = "colAccountType";
            this.colAccountType.Visible = true;
            this.colAccountType.VisibleIndex = 2;
            this.colAccountType.Width = 199;
            // 
            // repositoryItemComboBoxAccountType
            // 
            this.repositoryItemComboBoxAccountType.AutoHeight = false;
            this.repositoryItemComboBoxAccountType.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemComboBoxAccountType.Items.AddRange(new object[] {
            "SAVINGS",
            "CHECKING"});
            this.repositoryItemComboBoxAccountType.Name = "repositoryItemComboBoxAccountType";
            // 
            // colAccountNo
            // 
            this.colAccountNo.FieldName = "AccountNo";
            this.colAccountNo.Name = "colAccountNo";
            this.colAccountNo.Visible = true;
            this.colAccountNo.VisibleIndex = 3;
            this.colAccountNo.Width = 243;
            // 
            // colResumeId
            // 
            this.colResumeId.FieldName = "ResumeId";
            this.colResumeId.Name = "colResumeId";
            this.colResumeId.Width = 106;
            // 
            // colPersonalBankInfoId
            // 
            this.colPersonalBankInfoId.FieldName = "PersonalBankInfoId";
            this.colPersonalBankInfoId.Name = "colPersonalBankInfoId";
            this.colPersonalBankInfoId.Width = 106;
            // 
            // colOpenDate
            // 
            this.colOpenDate.ColumnEdit = this.repositoryItemDateEditOpenDate;
            this.colOpenDate.FieldName = "OpenDate";
            this.colOpenDate.Name = "colOpenDate";
            this.colOpenDate.Width = 131;
            // 
            // repositoryItemDateEditOpenDate
            // 
            this.repositoryItemDateEditOpenDate.AutoHeight = false;
            this.repositoryItemDateEditOpenDate.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEditOpenDate.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEditOpenDate.Name = "repositoryItemDateEditOpenDate";
            // 
            // colAverageDailyBalance
            // 
            this.colAverageDailyBalance.Caption = "ADB";
            this.colAverageDailyBalance.ColumnEdit = this.repositoryItemCalcEditADB;
            this.colAverageDailyBalance.FieldName = "AverageDailyBalance";
            this.colAverageDailyBalance.Name = "colAverageDailyBalance";
            // 
            // repositoryItemCalcEditADB
            // 
            this.repositoryItemCalcEditADB.AutoHeight = false;
            this.repositoryItemCalcEditADB.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditADB.Name = "repositoryItemCalcEditADB";
            // 
            // layoutControlGroup12
            // 
            this.layoutControlGroup12.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup12.GroupBordersVisible = false;
            this.layoutControlGroup12.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemBankAccounts,
            this.layoutControlItem11,
            this.layoutControlItem24,
            this.layoutControlItem27,
            this.emptySpaceItem15,
            this.emptySpaceItem16,
            this.emptySpaceItem17});
            this.layoutControlGroup12.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup12.Name = "Root";
            this.layoutControlGroup12.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup12.TextVisible = false;
            // 
            // layoutControlItemBankAccounts
            // 
            this.layoutControlItemBankAccounts.Control = this.gridControlPersonalBankInfo;
            this.layoutControlItemBankAccounts.Location = new System.Drawing.Point(0, 26);
            this.layoutControlItemBankAccounts.Name = "layoutControlItemBankAccounts";
            this.layoutControlItemBankAccounts.Size = new System.Drawing.Size(1035, 483);
            this.layoutControlItemBankAccounts.Text = "Bank Accounts";
            this.layoutControlItemBankAccounts.TextSize = new System.Drawing.Size(70, 13);
            // 
            // layoutControlItem11
            // 
            this.layoutControlItem11.Control = this.simpleButtonBankAdd;
            this.layoutControlItem11.Location = new System.Drawing.Point(665, 0);
            this.layoutControlItem11.Name = "layoutControlItem11";
            this.layoutControlItem11.Size = new System.Drawing.Size(147, 26);
            this.layoutControlItem11.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem11.TextVisible = false;
            // 
            // layoutControlItem24
            // 
            this.layoutControlItem24.Control = this.simpleButton_BankDelete;
            this.layoutControlItem24.Location = new System.Drawing.Point(871, 0);
            this.layoutControlItem24.Name = "layoutControlItem24";
            this.layoutControlItem24.Size = new System.Drawing.Size(164, 26);
            this.layoutControlItem24.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem24.TextVisible = false;
            // 
            // layoutControlItem27
            // 
            this.layoutControlItem27.Control = this.simpleButtonBankEdit;
            this.layoutControlItem27.Location = new System.Drawing.Point(812, 0);
            this.layoutControlItem27.Name = "layoutControlItem27";
            this.layoutControlItem27.Size = new System.Drawing.Size(59, 26);
            this.layoutControlItem27.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem27.TextVisible = false;
            // 
            // emptySpaceItem15
            // 
            this.emptySpaceItem15.AllowHotTrack = false;
            this.emptySpaceItem15.Location = new System.Drawing.Point(0, 509);
            this.emptySpaceItem15.Name = "emptySpaceItem15";
            this.emptySpaceItem15.Size = new System.Drawing.Size(1035, 22);
            this.emptySpaceItem15.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem16
            // 
            this.emptySpaceItem16.AllowHotTrack = false;
            this.emptySpaceItem16.Location = new System.Drawing.Point(0, 531);
            this.emptySpaceItem16.Name = "emptySpaceItem16";
            this.emptySpaceItem16.Size = new System.Drawing.Size(1035, 47);
            this.emptySpaceItem16.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem17
            // 
            this.emptySpaceItem17.AllowHotTrack = false;
            this.emptySpaceItem17.Location = new System.Drawing.Point(0, 0);
            this.emptySpaceItem17.Name = "emptySpaceItem17";
            this.emptySpaceItem17.Size = new System.Drawing.Size(665, 26);
            this.emptySpaceItem17.TextSize = new System.Drawing.Size(0, 0);
            // 
            // xtraTabPageHousingApp
            // 
            this.xtraTabPageHousingApp.Controls.Add(this.layoutControlPageHousingInfo);
            this.xtraTabPageHousingApp.Name = "xtraTabPageHousingApp";
            this.xtraTabPageHousingApp.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPageHousingApp.Text = "Housing Unit Application";
            // 
            // layoutControlPageHousingInfo
            // 
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditCornerLotFee);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditExcessLotAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditDiscount);
            this.layoutControlPageHousingInfo.Controls.Add(this.radioGroupMonthsToPay);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditInstallmentAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEdittoBePaidAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.spinEditEquityInterest);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditTotalContractPrice);
            this.layoutControlPageHousingInfo.Controls.Add(this.checkEditProcessingFeeIsAddOn);
            this.layoutControlPageHousingInfo.Controls.Add(this.checkEditIsReservationFeeAddOn);
            this.layoutControlPageHousingInfo.Controls.Add(this.radioGroupPaymentMethod);
            this.layoutControlPageHousingInfo.Controls.Add(this.spinEditCommssionPercentage);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditCommissionAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.checkEditSetCommission);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditLotArea);
            this.layoutControlPageHousingInfo.Controls.Add(this.dateEditDateOfTakeOut);
            this.layoutControlPageHousingInfo.Controls.Add(this.lookUpEditFinancingInstitution);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditAmountLoanApproved);
            this.layoutControlPageHousingInfo.Controls.Add(this.dateEditDateLoanApproved);
            this.layoutControlPageHousingInfo.Controls.Add(this.dateEditTransactionDate);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditLoanAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.lookUpEditContact);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditProcessingAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.lookUpEditSubDivision);
            this.layoutControlPageHousingInfo.Controls.Add(this.radioGroupIsCornerLot);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditEquityAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditPackagePrice);
            this.layoutControlPageHousingInfo.Controls.Add(this.calcEditReservedAmount);
            this.layoutControlPageHousingInfo.Controls.Add(this.spinEditTermsOfPayment);
            this.layoutControlPageHousingInfo.Controls.Add(this.spinEditBlockNo);
            this.layoutControlPageHousingInfo.Controls.Add(this.textEditHouseModel);
            this.layoutControlPageHousingInfo.Controls.Add(this.checkEditLotNos);
            this.layoutControlPageHousingInfo.Controls.Add(this.lookUpEditHouseUnit);
            this.layoutControlPageHousingInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlPageHousingInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlPageHousingInfo.Name = "layoutControlPageHousingInfo";
            this.layoutControlPageHousingInfo.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(311, 260, 250, 359);
            this.layoutControlPageHousingInfo.Root = this.layoutControlGroupApplication;
            this.layoutControlPageHousingInfo.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlPageHousingInfo.TabIndex = 0;
            this.layoutControlPageHousingInfo.Text = "layoutControl3";
            // 
            // calcEditCornerLotFee
            // 
            this.calcEditCornerLotFee.Location = new System.Drawing.Point(182, 150);
            this.calcEditCornerLotFee.Name = "calcEditCornerLotFee";
            this.calcEditCornerLotFee.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditCornerLotFee.Properties.Appearance.Options.UseFont = true;
            this.calcEditCornerLotFee.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditCornerLotFee.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditCornerLotFee.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditCornerLotFee.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditCornerLotFee.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditCornerLotFee.Size = new System.Drawing.Size(101, 24);
            this.calcEditCornerLotFee.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditCornerLotFee.TabIndex = 38;
            this.calcEditCornerLotFee.EditValueChanged += new System.EventHandler(this.calcEditCornerLotFee_EditValueChanged);
            // 
            // calcEditExcessLotAmount
            // 
            this.calcEditExcessLotAmount.Location = new System.Drawing.Point(182, 178);
            this.calcEditExcessLotAmount.Name = "calcEditExcessLotAmount";
            this.calcEditExcessLotAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditExcessLotAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditExcessLotAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditExcessLotAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditExcessLotAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditExcessLotAmount.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditExcessLotAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditExcessLotAmount.Size = new System.Drawing.Size(101, 24);
            this.calcEditExcessLotAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditExcessLotAmount.TabIndex = 37;
            this.calcEditExcessLotAmount.EditValueChanged += new System.EventHandler(this.calcEditExcessLotAmount_EditValueChanged);
            // 
            // calcEditDiscount
            // 
            this.calcEditDiscount.Location = new System.Drawing.Point(182, 346);
            this.calcEditDiscount.Name = "calcEditDiscount";
            this.calcEditDiscount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditDiscount.Properties.Appearance.Options.UseFont = true;
            this.calcEditDiscount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditDiscount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditDiscount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditDiscount.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditDiscount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditDiscount.Size = new System.Drawing.Size(176, 24);
            this.calcEditDiscount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditDiscount.TabIndex = 36;
            this.calcEditDiscount.EditValueChanged += new System.EventHandler(this.calcEditDiscount_EditValueChanged);
            // 
            // radioGroupMonthsToPay
            // 
            this.radioGroupMonthsToPay.Location = new System.Drawing.Point(843, 150);
            this.radioGroupMonthsToPay.Name = "radioGroupMonthsToPay";
            this.radioGroupMonthsToPay.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupMonthsToPay.Properties.Appearance.Options.UseFont = true;
            this.radioGroupMonthsToPay.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "6 Months@0%"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(12, "12 Months@12%"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(16, "18 Months@16%"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(18, "24 Months@18%")});
            this.radioGroupMonthsToPay.Size = new System.Drawing.Size(171, 136);
            this.radioGroupMonthsToPay.StyleController = this.layoutControlPageHousingInfo;
            this.radioGroupMonthsToPay.TabIndex = 35;
            this.radioGroupMonthsToPay.SelectedIndexChanged += new System.EventHandler(this.checkEditProcessingFeeIsAddOn_CheckedChanged);
            this.radioGroupMonthsToPay.EditValueChanged += new System.EventHandler(this.radioGroupMonthsToPay_EditValueChanged);
            // 
            // calcEditInstallmentAmount
            // 
            this.calcEditInstallmentAmount.Location = new System.Drawing.Point(891, 346);
            this.calcEditInstallmentAmount.Name = "calcEditInstallmentAmount";
            this.calcEditInstallmentAmount.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.calcEditInstallmentAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditInstallmentAmount.Properties.Appearance.Options.UseBackColor = true;
            this.calcEditInstallmentAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditInstallmentAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditInstallmentAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditInstallmentAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditInstallmentAmount.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditInstallmentAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditInstallmentAmount.Properties.Mask.EditMask = "#,###.##";
            this.calcEditInstallmentAmount.Properties.ReadOnly = true;
            this.calcEditInstallmentAmount.Size = new System.Drawing.Size(123, 24);
            this.calcEditInstallmentAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditInstallmentAmount.TabIndex = 34;
            // 
            // calcEdittoBePaidAmount
            // 
            this.calcEdittoBePaidAmount.Location = new System.Drawing.Point(182, 374);
            this.calcEdittoBePaidAmount.Name = "calcEdittoBePaidAmount";
            this.calcEdittoBePaidAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEdittoBePaidAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEdittoBePaidAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEdittoBePaidAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEdittoBePaidAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEdittoBePaidAmount.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEdittoBePaidAmount.Size = new System.Drawing.Size(176, 24);
            this.calcEdittoBePaidAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEdittoBePaidAmount.TabIndex = 33;
            // 
            // spinEditEquityInterest
            // 
            this.spinEditEquityInterest.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditEquityInterest.Location = new System.Drawing.Point(891, 318);
            this.spinEditEquityInterest.Name = "spinEditEquityInterest";
            this.spinEditEquityInterest.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditEquityInterest.Properties.Appearance.Options.UseFont = true;
            this.spinEditEquityInterest.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEditEquityInterest.Properties.DisplayFormat.FormatString = "#.##";
            this.spinEditEquityInterest.Properties.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.spinEditEquityInterest.Size = new System.Drawing.Size(123, 24);
            this.spinEditEquityInterest.StyleController = this.layoutControlPageHousingInfo;
            this.spinEditEquityInterest.TabIndex = 32;
            this.spinEditEquityInterest.EditValueChanged += new System.EventHandler(this.spinEditEquityInterest_EditValueChanged);
            // 
            // calcEditTotalContractPrice
            // 
            this.calcEditTotalContractPrice.Location = new System.Drawing.Point(182, 262);
            this.calcEditTotalContractPrice.Name = "calcEditTotalContractPrice";
            this.calcEditTotalContractPrice.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.calcEditTotalContractPrice.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditTotalContractPrice.Properties.Appearance.Options.UseBackColor = true;
            this.calcEditTotalContractPrice.Properties.Appearance.Options.UseFont = true;
            this.calcEditTotalContractPrice.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditTotalContractPrice.Properties.AppearanceDisabled.Options.UseFont = true;
            this.calcEditTotalContractPrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditTotalContractPrice.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditTotalContractPrice.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditTotalContractPrice.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditTotalContractPrice.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditTotalContractPrice.Size = new System.Drawing.Size(176, 24);
            this.calcEditTotalContractPrice.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditTotalContractPrice.TabIndex = 31;
            // 
            // checkEditProcessingFeeIsAddOn
            // 
            this.checkEditProcessingFeeIsAddOn.Location = new System.Drawing.Point(287, 234);
            this.checkEditProcessingFeeIsAddOn.Name = "checkEditProcessingFeeIsAddOn";
            this.checkEditProcessingFeeIsAddOn.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditProcessingFeeIsAddOn.Properties.Appearance.Options.UseFont = true;
            this.checkEditProcessingFeeIsAddOn.Properties.Caption = "Add On";
            this.checkEditProcessingFeeIsAddOn.Size = new System.Drawing.Size(71, 22);
            this.checkEditProcessingFeeIsAddOn.StyleController = this.layoutControlPageHousingInfo;
            this.checkEditProcessingFeeIsAddOn.TabIndex = 30;
            this.checkEditProcessingFeeIsAddOn.ToolTipTitle = "Is Processing Fee Add On?";
            this.checkEditProcessingFeeIsAddOn.CheckedChanged += new System.EventHandler(this.checkEditProcessingFeeIsAddOn_CheckedChanged);
            // 
            // checkEditIsReservationFeeAddOn
            // 
            this.checkEditIsReservationFeeAddOn.Location = new System.Drawing.Point(287, 208);
            this.checkEditIsReservationFeeAddOn.Name = "checkEditIsReservationFeeAddOn";
            this.checkEditIsReservationFeeAddOn.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditIsReservationFeeAddOn.Properties.Appearance.Options.UseFont = true;
            this.checkEditIsReservationFeeAddOn.Properties.Caption = "Add On";
            this.checkEditIsReservationFeeAddOn.Size = new System.Drawing.Size(71, 22);
            this.checkEditIsReservationFeeAddOn.StyleController = this.layoutControlPageHousingInfo;
            toolTipTitleItem1.Text = "Reservation Fee Is AddOn";
            superToolTip1.Items.Add(toolTipTitleItem1);
            this.checkEditIsReservationFeeAddOn.SuperTip = superToolTip1;
            this.checkEditIsReservationFeeAddOn.TabIndex = 29;
            this.checkEditIsReservationFeeAddOn.ToolTipTitle = "Is Reservation fee Add On?";
            this.checkEditIsReservationFeeAddOn.CheckedChanged += new System.EventHandler(this.checkEditIsReservationFeeAddOn_CheckedChanged);
            // 
            // radioGroupPaymentMethod
            // 
            this.radioGroupPaymentMethod.Location = new System.Drawing.Point(479, 122);
            this.radioGroupPaymentMethod.Name = "radioGroupPaymentMethod";
            this.radioGroupPaymentMethod.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupPaymentMethod.Properties.Appearance.Options.UseFont = true;
            this.radioGroupPaymentMethod.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Installment"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Spot Cash Equity"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Spot Cash Ultimate")});
            this.radioGroupPaymentMethod.Size = new System.Drawing.Size(250, 248);
            this.radioGroupPaymentMethod.StyleController = this.layoutControlPageHousingInfo;
            this.radioGroupPaymentMethod.TabIndex = 27;
            this.radioGroupPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.radioGroupPaymentMethod_SelectedIndexChanged);
            this.radioGroupPaymentMethod.EditValueChanged += new System.EventHandler(this.radioGroupPaymentMethod_EditValueChanged);
            // 
            // spinEditCommssionPercentage
            // 
            this.spinEditCommssionPercentage.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditCommssionPercentage.Location = new System.Drawing.Point(430, 612);
            this.spinEditCommssionPercentage.Name = "spinEditCommssionPercentage";
            this.spinEditCommssionPercentage.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditCommssionPercentage.Properties.Appearance.Options.UseFont = true;
            this.spinEditCommssionPercentage.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spinEditCommssionPercentage.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.spinEditCommssionPercentage.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.spinEditCommssionPercentage.Properties.EditFormat.FormatString = "{0:n2}";
            this.spinEditCommssionPercentage.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.spinEditCommssionPercentage.Properties.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.spinEditCommssionPercentage.Size = new System.Drawing.Size(50, 24);
            this.spinEditCommssionPercentage.StyleController = this.layoutControlPageHousingInfo;
            this.spinEditCommssionPercentage.TabIndex = 26;
            this.spinEditCommssionPercentage.EditValueChanged += new System.EventHandler(this.spinEditCommssionPercentage_EditValueChanged);
            // 
            // calcEditCommissionAmount
            // 
            this.calcEditCommissionAmount.Location = new System.Drawing.Point(642, 612);
            this.calcEditCommissionAmount.Name = "calcEditCommissionAmount";
            this.calcEditCommissionAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditCommissionAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditCommissionAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditCommissionAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditCommissionAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditCommissionAmount.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditCommissionAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditCommissionAmount.Size = new System.Drawing.Size(372, 24);
            this.calcEditCommissionAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditCommissionAmount.TabIndex = 25;
            this.calcEditCommissionAmount.EditValueChanged += new System.EventHandler(this.calcEditCommissionAmount_EditValueChanged);
            // 
            // checkEditSetCommission
            // 
            this.checkEditSetCommission.Location = new System.Drawing.Point(24, 612);
            this.checkEditSetCommission.Name = "checkEditSetCommission";
            this.checkEditSetCommission.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditSetCommission.Properties.Appearance.Options.UseFont = true;
            this.checkEditSetCommission.Properties.Caption = "SetUp Commission";
            this.checkEditSetCommission.Size = new System.Drawing.Size(244, 22);
            this.checkEditSetCommission.StyleController = this.layoutControlPageHousingInfo;
            this.checkEditSetCommission.TabIndex = 24;
            this.checkEditSetCommission.CheckedChanged += new System.EventHandler(this.checkEditSetCommission_CheckedChanged);
            // 
            // calcEditLotArea
            // 
            this.calcEditLotArea.Location = new System.Drawing.Point(654, 82);
            this.calcEditLotArea.Name = "calcEditLotArea";
            this.calcEditLotArea.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditLotArea.Properties.Appearance.Options.UseFont = true;
            this.calcEditLotArea.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditLotArea.Size = new System.Drawing.Size(75, 24);
            this.calcEditLotArea.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditLotArea.TabIndex = 23;
            // 
            // dateEditDateOfTakeOut
            // 
            this.dateEditDateOfTakeOut.EditValue = null;
            this.dateEditDateOfTakeOut.Location = new System.Drawing.Point(459, 465);
            this.dateEditDateOfTakeOut.Name = "dateEditDateOfTakeOut";
            this.dateEditDateOfTakeOut.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditDateOfTakeOut.Properties.Appearance.Options.UseFont = true;
            this.dateEditDateOfTakeOut.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditDateOfTakeOut.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditDateOfTakeOut.Size = new System.Drawing.Size(555, 24);
            this.dateEditDateOfTakeOut.StyleController = this.layoutControlPageHousingInfo;
            this.dateEditDateOfTakeOut.TabIndex = 22;
            // 
            // lookUpEditFinancingInstitution
            // 
            this.lookUpEditFinancingInstitution.Location = new System.Drawing.Point(24, 465);
            this.lookUpEditFinancingInstitution.Name = "lookUpEditFinancingInstitution";
            this.lookUpEditFinancingInstitution.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditFinancingInstitution.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditFinancingInstitution.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditFinancingInstitution.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditFinancingInstitution.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditFinancingInstitution.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CustomerName", "Customer Name", 117, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Address1", "Address1", 70, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near)});
            this.lookUpEditFinancingInstitution.Properties.DataSource = this.xpDataViewCustomers;
            this.lookUpEditFinancingInstitution.Properties.DisplayMember = "CustomerName";
            this.lookUpEditFinancingInstitution.Properties.NullText = "select Financing Institution";
            this.lookUpEditFinancingInstitution.Properties.ValueMember = "CustomerId";
            this.lookUpEditFinancingInstitution.Size = new System.Drawing.Size(431, 24);
            this.lookUpEditFinancingInstitution.StyleController = this.layoutControlPageHousingInfo;
            this.lookUpEditFinancingInstitution.TabIndex = 21;
            // 
            // xpDataViewCustomers
            // 
            dataViewProperty9.Name = "CustomerId";
            dataViewProperty9.ValueType = typeof(int);
            dataViewProperty10.Name = "CustomerName";
            dataViewProperty10.ValueType = typeof(string);
            dataViewProperty11.Name = "IsActive";
            dataViewProperty11.ValueType = typeof(bool);
            dataViewProperty12.Name = "HousingUnitId";
            dataViewProperty12.ValueType = typeof(int);
            dataViewProperty13.Name = "BranchId";
            dataViewProperty13.ValueType = typeof(int);
            dataViewProperty14.Name = "ResumeId";
            dataViewProperty14.ValueType = typeof(int);
            this.xpDataViewCustomers.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty9,
            dataViewProperty10,
            dataViewProperty11,
            dataViewProperty12,
            dataViewProperty13,
            dataViewProperty14});
            // 
            // calcEditAmountLoanApproved
            // 
            this.calcEditAmountLoanApproved.Location = new System.Drawing.Point(24, 514);
            this.calcEditAmountLoanApproved.Name = "calcEditAmountLoanApproved";
            this.calcEditAmountLoanApproved.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditAmountLoanApproved.Properties.Appearance.Options.UseFont = true;
            this.calcEditAmountLoanApproved.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditAmountLoanApproved.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditAmountLoanApproved.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditAmountLoanApproved.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditAmountLoanApproved.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditAmountLoanApproved.Size = new System.Drawing.Size(431, 24);
            this.calcEditAmountLoanApproved.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditAmountLoanApproved.TabIndex = 20;
            this.calcEditAmountLoanApproved.EditValueChanged += new System.EventHandler(this.calcEditAmountLoanApproved_EditValueChanged);
            // 
            // dateEditDateLoanApproved
            // 
            this.dateEditDateLoanApproved.EditValue = null;
            this.dateEditDateLoanApproved.Location = new System.Drawing.Point(459, 514);
            this.dateEditDateLoanApproved.Name = "dateEditDateLoanApproved";
            this.dateEditDateLoanApproved.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditDateLoanApproved.Properties.Appearance.Options.UseFont = true;
            this.dateEditDateLoanApproved.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditDateLoanApproved.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditDateLoanApproved.Size = new System.Drawing.Size(555, 24);
            this.dateEditDateLoanApproved.StyleController = this.layoutControlPageHousingInfo;
            this.dateEditDateLoanApproved.TabIndex = 19;
            // 
            // dateEditTransactionDate
            // 
            this.dateEditTransactionDate.EditValue = null;
            this.dateEditTransactionDate.Location = new System.Drawing.Point(891, 122);
            this.dateEditTransactionDate.Name = "dateEditTransactionDate";
            this.dateEditTransactionDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditTransactionDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditTransactionDate.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditTransactionDate.Properties.AppearanceDropDown.Options.UseFont = true;
            this.dateEditTransactionDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditTransactionDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditTransactionDate.Size = new System.Drawing.Size(123, 24);
            this.dateEditTransactionDate.StyleController = this.layoutControlPageHousingInfo;
            this.dateEditTransactionDate.TabIndex = 18;
            // 
            // calcEditLoanAmount
            // 
            this.calcEditLoanAmount.Enabled = false;
            this.calcEditLoanAmount.Location = new System.Drawing.Point(182, 290);
            this.calcEditLoanAmount.Name = "calcEditLoanAmount";
            this.calcEditLoanAmount.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditLoanAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditLoanAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditLoanAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditLoanAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditLoanAmount.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditLoanAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditLoanAmount.Size = new System.Drawing.Size(176, 24);
            this.calcEditLoanAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditLoanAmount.TabIndex = 17;
            this.calcEditLoanAmount.EditValueChanged += new System.EventHandler(this.calcEditLoanAmount_EditValueChanged);
            // 
            // lookUpEditContact
            // 
            this.lookUpEditContact.Location = new System.Drawing.Point(182, 584);
            this.lookUpEditContact.Name = "lookUpEditContact";
            this.lookUpEditContact.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditContact.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditContact.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditContact.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ContactName", "Contact Name", 91, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ContactId", "Contact Id", 61, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far)});
            this.lookUpEditContact.Properties.DataSource = this.contactViewBindingSource;
            this.lookUpEditContact.Properties.DisplayMember = "ContactName";
            this.lookUpEditContact.Properties.NullText = "please select agent broker";
            this.lookUpEditContact.Properties.ValueMember = "ContactId";
            this.lookUpEditContact.Size = new System.Drawing.Size(832, 24);
            this.lookUpEditContact.StyleController = this.layoutControlPageHousingInfo;
            this.lookUpEditContact.TabIndex = 16;
            // 
            // contactViewBindingSource
            // 
            this.contactViewBindingSource.DataMember = "ContactView";
            this.contactViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // calcEditProcessingAmount
            // 
            this.calcEditProcessingAmount.Location = new System.Drawing.Point(182, 234);
            this.calcEditProcessingAmount.Name = "calcEditProcessingAmount";
            this.calcEditProcessingAmount.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditProcessingAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditProcessingAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditProcessingAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditProcessingAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditProcessingAmount.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditProcessingAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditProcessingAmount.Size = new System.Drawing.Size(101, 24);
            this.calcEditProcessingAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditProcessingAmount.TabIndex = 15;
            // 
            // lookUpEditSubDivision
            // 
            this.lookUpEditSubDivision.Location = new System.Drawing.Point(154, 54);
            this.lookUpEditSubDivision.Name = "lookUpEditSubDivision";
            this.lookUpEditSubDivision.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditSubDivision.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditSubDivision.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditSubDivision.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("SubDivisionName", "Sub Division Name", 130, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near)});
            this.lookUpEditSubDivision.Properties.DataSource = this.xpDataViewSubDivision;
            this.lookUpEditSubDivision.Properties.DisplayMember = "SubDivisionName";
            this.lookUpEditSubDivision.Properties.NullText = "please select Subdivision";
            this.lookUpEditSubDivision.Properties.ValueMember = "SubDivisionId";
            this.lookUpEditSubDivision.Size = new System.Drawing.Size(208, 24);
            this.lookUpEditSubDivision.StyleController = this.layoutControlPageHousingInfo;
            this.lookUpEditSubDivision.TabIndex = 12;
            this.lookUpEditSubDivision.EditValueChanged += new System.EventHandler(this.lookUpEditSubDivision_EditValueChanged);
            // 
            // xpDataViewSubDivision
            // 
            dataViewProperty15.Name = "SubDivisionId";
            dataViewProperty15.ValueType = typeof(int);
            dataViewProperty16.Name = "SubDivisionName";
            dataViewProperty16.ValueType = typeof(string);
            dataViewProperty17.Name = "StatusId";
            dataViewProperty17.ValueType = typeof(int);
            dataViewProperty18.Name = "Code";
            dataViewProperty18.ValueType = typeof(string);
            this.xpDataViewSubDivision.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty15,
            dataViewProperty16,
            dataViewProperty17,
            dataViewProperty18});
            // 
            // radioGroupIsCornerLot
            // 
            this.radioGroupIsCornerLot.Location = new System.Drawing.Point(891, 54);
            this.radioGroupIsCornerLot.Name = "radioGroupIsCornerLot";
            this.radioGroupIsCornerLot.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupIsCornerLot.Properties.Appearance.Options.UseFont = true;
            this.radioGroupIsCornerLot.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "No"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "Yes")});
            this.radioGroupIsCornerLot.Size = new System.Drawing.Size(111, 52);
            this.radioGroupIsCornerLot.StyleController = this.layoutControlPageHousingInfo;
            this.radioGroupIsCornerLot.TabIndex = 11;
            // 
            // calcEditEquityAmount
            // 
            this.calcEditEquityAmount.Location = new System.Drawing.Point(182, 318);
            this.calcEditEquityAmount.Name = "calcEditEquityAmount";
            this.calcEditEquityAmount.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditEquityAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditEquityAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditEquityAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditEquityAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditEquityAmount.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditEquityAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditEquityAmount.Size = new System.Drawing.Size(176, 24);
            this.calcEditEquityAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditEquityAmount.TabIndex = 10;
            // 
            // calcEditPackagePrice
            // 
            this.calcEditPackagePrice.Location = new System.Drawing.Point(182, 122);
            this.calcEditPackagePrice.Name = "calcEditPackagePrice";
            this.calcEditPackagePrice.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditPackagePrice.Properties.Appearance.Options.UseFont = true;
            this.calcEditPackagePrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditPackagePrice.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditPackagePrice.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditPackagePrice.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditPackagePrice.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditPackagePrice.Size = new System.Drawing.Size(176, 24);
            this.calcEditPackagePrice.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditPackagePrice.TabIndex = 9;
            this.calcEditPackagePrice.EditValueChanged += new System.EventHandler(this.calcEditPackagePrice_EditValueChanged);
            // 
            // calcEditReservedAmount
            // 
            this.calcEditReservedAmount.Location = new System.Drawing.Point(182, 206);
            this.calcEditReservedAmount.Name = "calcEditReservedAmount";
            this.calcEditReservedAmount.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.calcEditReservedAmount.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditReservedAmount.Properties.Appearance.Options.UseBackColor = true;
            this.calcEditReservedAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditReservedAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditReservedAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditReservedAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditReservedAmount.Properties.EditFormat.FormatString = "{0:n2)";
            this.calcEditReservedAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditReservedAmount.Size = new System.Drawing.Size(101, 24);
            this.calcEditReservedAmount.StyleController = this.layoutControlPageHousingInfo;
            this.calcEditReservedAmount.TabIndex = 8;
            // 
            // spinEditTermsOfPayment
            // 
            this.spinEditTermsOfPayment.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditTermsOfPayment.Location = new System.Drawing.Point(891, 290);
            this.spinEditTermsOfPayment.Name = "spinEditTermsOfPayment";
            this.spinEditTermsOfPayment.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditTermsOfPayment.Properties.Appearance.Options.UseFont = true;
            this.spinEditTermsOfPayment.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spinEditTermsOfPayment.Size = new System.Drawing.Size(123, 24);
            this.spinEditTermsOfPayment.StyleController = this.layoutControlPageHousingInfo;
            this.spinEditTermsOfPayment.TabIndex = 7;
            this.spinEditTermsOfPayment.EditValueChanging += new DevExpress.XtraEditors.Controls.ChangingEventHandler(this.spinEditTermsOfPayment_EditValueChanging);
            // 
            // spinEditBlockNo
            // 
            this.spinEditBlockNo.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditBlockNo.Location = new System.Drawing.Point(432, 82);
            this.spinEditBlockNo.Name = "spinEditBlockNo";
            this.spinEditBlockNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditBlockNo.Properties.Appearance.Options.UseFont = true;
            this.spinEditBlockNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spinEditBlockNo.Properties.ReadOnly = true;
            this.spinEditBlockNo.Size = new System.Drawing.Size(51, 24);
            this.spinEditBlockNo.StyleController = this.layoutControlPageHousingInfo;
            this.spinEditBlockNo.TabIndex = 6;
            // 
            // textEditHouseModel
            // 
            this.textEditHouseModel.Location = new System.Drawing.Point(125, 82);
            this.textEditHouseModel.Name = "textEditHouseModel";
            this.textEditHouseModel.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditHouseModel.Properties.Appearance.Options.UseFont = true;
            this.textEditHouseModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.textEditHouseModel.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("HouseModelName", "House Model Name", 101, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("HouseModelId", "House Model Id", 97, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far)});
            this.textEditHouseModel.Properties.DataSource = this.houseModelBindingSource;
            this.textEditHouseModel.Properties.DisplayMember = "HouseModelName";
            this.textEditHouseModel.Properties.NullText = "";
            this.textEditHouseModel.Properties.ReadOnly = true;
            this.textEditHouseModel.Properties.ValueMember = "HouseModelId";
            this.textEditHouseModel.Size = new System.Drawing.Size(237, 24);
            this.textEditHouseModel.StyleController = this.layoutControlPageHousingInfo;
            this.textEditHouseModel.TabIndex = 14;
            // 
            // houseModelBindingSource
            // 
            this.houseModelBindingSource.DataMember = "HouseModel";
            this.houseModelBindingSource.DataSource = this.enterpriseDataset;
            // 
            // checkEditLotNos
            // 
            this.checkEditLotNos.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.checkEditLotNos.Location = new System.Drawing.Point(540, 82);
            this.checkEditLotNos.Name = "checkEditLotNos";
            this.checkEditLotNos.Properties.AllowMultiSelect = true;
            this.checkEditLotNos.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditLotNos.Properties.Appearance.Options.UseFont = true;
            this.checkEditLotNos.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditLotNos.Properties.AppearanceDropDown.Options.UseFont = true;
            this.checkEditLotNos.Properties.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditLotNos.Properties.AppearanceFocused.Options.UseFont = true;
            this.checkEditLotNos.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.checkEditLotNos.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
            this.checkEditLotNos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.checkEditLotNos.Properties.ReadOnly = true;
            this.checkEditLotNos.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.checkEditLotNos.Size = new System.Drawing.Size(50, 24);
            this.checkEditLotNos.StyleController = this.layoutControlPageHousingInfo;
            this.checkEditLotNos.TabIndex = 5;
            // 
            // housingUnitsViewBindingSource
            // 
            this.housingUnitsViewBindingSource.DataMember = "HousingUnitsView";
            this.housingUnitsViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // layoutControlGroupApplication
            // 
            this.layoutControlGroupApplication.CustomizationFormText = "layoutControlGroup3";
            this.layoutControlGroupApplication.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroupApplication.GroupBordersVisible = false;
            this.layoutControlGroupApplication.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem3,
            this.layoutControlGroup7,
            this.layoutControlGroup6,
            this.layoutControlGroupHouseInfo});
            this.layoutControlGroupApplication.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroupApplication.Name = "Root";
            this.layoutControlGroupApplication.Size = new System.Drawing.Size(1038, 670);
            this.layoutControlGroupApplication.TextVisible = false;
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.CustomizationFormText = "emptySpaceItem3";
            this.emptySpaceItem3.Location = new System.Drawing.Point(0, 640);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(1018, 10);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlGroup7
            // 
            this.layoutControlGroup7.CustomizationFormText = "layoutControlGroupFinancing";
            this.layoutControlGroup7.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem12,
            this.layoutControlItemDateLoanApproved,
            this.layoutControlItemDateOfTakeOut,
            this.layoutControlItem15});
            this.layoutControlGroup7.Location = new System.Drawing.Point(0, 402);
            this.layoutControlGroup7.Name = "layoutControlGroup7";
            this.layoutControlGroup7.Size = new System.Drawing.Size(1018, 140);
            this.layoutControlGroup7.Text = "Financing";
            // 
            // layoutControlItem12
            // 
            this.layoutControlItem12.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem12.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem12.Control = this.calcEditAmountLoanApproved;
            this.layoutControlItem12.CustomizationFormText = "Amount Approved";
            this.layoutControlItem12.Location = new System.Drawing.Point(0, 49);
            this.layoutControlItem12.Name = "layoutControlItem12";
            this.layoutControlItem12.Size = new System.Drawing.Size(435, 49);
            this.layoutControlItem12.Text = "Amount Approved";
            this.layoutControlItem12.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem12.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemDateLoanApproved
            // 
            this.layoutControlItemDateLoanApproved.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDateLoanApproved.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDateLoanApproved.Control = this.dateEditDateLoanApproved;
            this.layoutControlItemDateLoanApproved.CustomizationFormText = "Date Loan Approved";
            this.layoutControlItemDateLoanApproved.Location = new System.Drawing.Point(435, 49);
            this.layoutControlItemDateLoanApproved.Name = "layoutControlItemDateLoanApproved";
            this.layoutControlItemDateLoanApproved.Size = new System.Drawing.Size(559, 49);
            this.layoutControlItemDateLoanApproved.Text = "Date Loan Approved";
            this.layoutControlItemDateLoanApproved.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemDateLoanApproved.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemDateOfTakeOut
            // 
            this.layoutControlItemDateOfTakeOut.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDateOfTakeOut.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDateOfTakeOut.Control = this.dateEditDateOfTakeOut;
            this.layoutControlItemDateOfTakeOut.CustomizationFormText = " Date Of TakeOut";
            this.layoutControlItemDateOfTakeOut.Location = new System.Drawing.Point(435, 0);
            this.layoutControlItemDateOfTakeOut.Name = "layoutControlItemDateOfTakeOut";
            this.layoutControlItemDateOfTakeOut.Size = new System.Drawing.Size(559, 49);
            this.layoutControlItemDateOfTakeOut.Text = " Date Of TakeOut";
            this.layoutControlItemDateOfTakeOut.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemDateOfTakeOut.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItem15
            // 
            this.layoutControlItem15.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem15.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem15.Control = this.lookUpEditFinancingInstitution;
            this.layoutControlItem15.CustomizationFormText = "Financing Institution";
            this.layoutControlItem15.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem15.Name = "layoutControlItem15";
            this.layoutControlItem15.Size = new System.Drawing.Size(435, 49);
            this.layoutControlItem15.Text = "Financing Institution";
            this.layoutControlItem15.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem15.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlGroup6
            // 
            this.layoutControlGroup6.CustomizationFormText = "layoutControlGroupAgentBroker";
            this.layoutControlGroup6.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem16,
            this.layoutControlItemContact,
            this.layoutControlItemCommissionAmount,
            this.layoutControlItemCommissionPercentage});
            this.layoutControlGroup6.Location = new System.Drawing.Point(0, 542);
            this.layoutControlGroup6.Name = "layoutControlGroup6";
            this.layoutControlGroup6.Size = new System.Drawing.Size(1018, 98);
            this.layoutControlGroup6.Text = "Agent / Broker";
            // 
            // layoutControlItem16
            // 
            this.layoutControlItem16.Control = this.checkEditSetCommission;
            this.layoutControlItem16.CustomizationFormText = "layoutControlItem16";
            this.layoutControlItem16.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItem16.Name = "layoutControlItem16";
            this.layoutControlItem16.Size = new System.Drawing.Size(248, 28);
            this.layoutControlItem16.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem16.TextVisible = false;
            // 
            // layoutControlItemContact
            // 
            this.layoutControlItemContact.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItemContact.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemContact.Control = this.lookUpEditContact;
            this.layoutControlItemContact.CustomizationFormText = "Assigned Agent";
            this.layoutControlItemContact.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemContact.Name = "layoutControlItemContact";
            this.layoutControlItemContact.Size = new System.Drawing.Size(994, 28);
            this.layoutControlItemContact.Text = "Assigned Agent";
            this.layoutControlItemContact.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemCommissionAmount
            // 
            this.layoutControlItemCommissionAmount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCommissionAmount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCommissionAmount.Control = this.calcEditCommissionAmount;
            this.layoutControlItemCommissionAmount.CustomizationFormText = "Commission Amount";
            this.layoutControlItemCommissionAmount.Location = new System.Drawing.Point(460, 28);
            this.layoutControlItemCommissionAmount.Name = "layoutControlItemCommissionAmount";
            this.layoutControlItemCommissionAmount.Size = new System.Drawing.Size(534, 28);
            this.layoutControlItemCommissionAmount.Text = "Commission Amount";
            this.layoutControlItemCommissionAmount.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemCommissionPercentage
            // 
            this.layoutControlItemCommissionPercentage.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCommissionPercentage.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCommissionPercentage.Control = this.spinEditCommssionPercentage;
            this.layoutControlItemCommissionPercentage.CustomizationFormText = "Percentage";
            this.layoutControlItemCommissionPercentage.Location = new System.Drawing.Point(248, 28);
            this.layoutControlItemCommissionPercentage.Name = "layoutControlItemCommissionPercentage";
            this.layoutControlItemCommissionPercentage.Size = new System.Drawing.Size(212, 28);
            this.layoutControlItemCommissionPercentage.Text = "Percentage";
            this.layoutControlItemCommissionPercentage.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlGroupHouseInfo
            // 
            this.layoutControlGroupHouseInfo.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemTransactionDate,
            this.layoutControlItemPaymentType,
            this.layoutControlItem26,
            this.layoutControlItem25,
            this.layoutControlItemProcessingAmount,
            this.layoutControlItem40,
            this.layoutControlItem41,
            this.layoutControlItemDiscount,
            this.layoutControlItemTotalContractPrice,
            this.layoutControlItemPaymentTerm,
            this.layoutControlItemLoanAmount,
            this.layoutControlItemEquity,
            this.emptySpaceItem4,
            this.layoutControlItemAmountToBePaid,
            this.emptySpaceItem6,
            this.layoutControlItemInstallmentAmount,
            this.layoutControlItemEquityInterest,
            this.layoutControlItemTermOfPayment,
            this.layoutControlItemExcessLot,
            this.layoutControlItemCornerLotFee,
            this.layoutControlGroup17});
            this.layoutControlGroupHouseInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroupHouseInfo.Name = "layoutControlGroupHouseInfo";
            this.layoutControlGroupHouseInfo.Size = new System.Drawing.Size(1018, 402);
            this.layoutControlGroupHouseInfo.Text = "House / Lot Info";
            // 
            // layoutControlItemTransactionDate
            // 
            this.layoutControlItemTransactionDate.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemTransactionDate.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemTransactionDate.Control = this.dateEditTransactionDate;
            this.layoutControlItemTransactionDate.CustomizationFormText = "Transaction Date";
            this.layoutControlItemTransactionDate.Location = new System.Drawing.Point(709, 80);
            this.layoutControlItemTransactionDate.Name = "layoutControlItemTransactionDate";
            this.layoutControlItemTransactionDate.Size = new System.Drawing.Size(285, 28);
            this.layoutControlItemTransactionDate.Text = "Application Date";
            this.layoutControlItemTransactionDate.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemPaymentType
            // 
            this.layoutControlItemPaymentType.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPaymentType.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPaymentType.Control = this.radioGroupPaymentMethod;
            this.layoutControlItemPaymentType.Location = new System.Drawing.Point(338, 80);
            this.layoutControlItemPaymentType.Name = "layoutControlItemPaymentType";
            this.layoutControlItemPaymentType.Size = new System.Drawing.Size(371, 252);
            this.layoutControlItemPaymentType.Text = "Payment Method";
            this.layoutControlItemPaymentType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemPaymentType.TextSize = new System.Drawing.Size(112, 18);
            this.layoutControlItemPaymentType.TextToControlDistance = 5;
            // 
            // layoutControlItem26
            // 
            this.layoutControlItem26.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem26.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem26.Control = this.calcEditPackagePrice;
            this.layoutControlItem26.CustomizationFormText = "Total Package Price";
            this.layoutControlItem26.Location = new System.Drawing.Point(0, 80);
            this.layoutControlItem26.Name = "layoutControlItem26";
            this.layoutControlItem26.Size = new System.Drawing.Size(338, 28);
            this.layoutControlItem26.Text = "Package Price";
            this.layoutControlItem26.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItem25
            // 
            this.layoutControlItem25.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem25.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem25.Control = this.calcEditReservedAmount;
            this.layoutControlItem25.CustomizationFormText = "Reserved Amount";
            this.layoutControlItem25.Location = new System.Drawing.Point(0, 164);
            this.layoutControlItem25.Name = "layoutControlItem25";
            this.layoutControlItem25.Size = new System.Drawing.Size(263, 28);
            this.layoutControlItem25.Text = "Reserved Amount";
            this.layoutControlItem25.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemProcessingAmount
            // 
            this.layoutControlItemProcessingAmount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItemProcessingAmount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemProcessingAmount.Control = this.calcEditProcessingAmount;
            this.layoutControlItemProcessingAmount.CustomizationFormText = "Processing Amount";
            this.layoutControlItemProcessingAmount.Location = new System.Drawing.Point(0, 192);
            this.layoutControlItemProcessingAmount.Name = "layoutControlItemProcessingAmount";
            this.layoutControlItemProcessingAmount.Size = new System.Drawing.Size(263, 28);
            this.layoutControlItemProcessingAmount.Text = "Processing Amount";
            this.layoutControlItemProcessingAmount.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItem40
            // 
            this.layoutControlItem40.Control = this.checkEditIsReservationFeeAddOn;
            this.layoutControlItem40.Location = new System.Drawing.Point(263, 166);
            this.layoutControlItem40.Name = "layoutControlItem40";
            this.layoutControlItem40.Size = new System.Drawing.Size(75, 26);
            this.layoutControlItem40.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem40.TextVisible = false;
            // 
            // layoutControlItem41
            // 
            this.layoutControlItem41.Control = this.checkEditProcessingFeeIsAddOn;
            this.layoutControlItem41.Location = new System.Drawing.Point(263, 192);
            this.layoutControlItem41.Name = "layoutControlItem41";
            this.layoutControlItem41.Size = new System.Drawing.Size(75, 28);
            this.layoutControlItem41.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem41.TextVisible = false;
            // 
            // layoutControlItemDiscount
            // 
            this.layoutControlItemDiscount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDiscount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDiscount.Control = this.calcEditDiscount;
            this.layoutControlItemDiscount.Location = new System.Drawing.Point(0, 304);
            this.layoutControlItemDiscount.Name = "layoutControlItemDiscount";
            this.layoutControlItemDiscount.Size = new System.Drawing.Size(338, 28);
            this.layoutControlItemDiscount.Text = "Discount";
            this.layoutControlItemDiscount.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemTotalContractPrice
            // 
            this.layoutControlItemTotalContractPrice.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemTotalContractPrice.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemTotalContractPrice.Control = this.calcEditTotalContractPrice;
            this.layoutControlItemTotalContractPrice.Location = new System.Drawing.Point(0, 220);
            this.layoutControlItemTotalContractPrice.Name = "layoutControlItemTotalContractPrice";
            this.layoutControlItemTotalContractPrice.Size = new System.Drawing.Size(338, 28);
            this.layoutControlItemTotalContractPrice.Text = "Total Contract Price";
            this.layoutControlItemTotalContractPrice.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemPaymentTerm
            // 
            this.layoutControlItemPaymentTerm.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPaymentTerm.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPaymentTerm.Control = this.radioGroupMonthsToPay;
            this.layoutControlItemPaymentTerm.Location = new System.Drawing.Point(709, 108);
            this.layoutControlItemPaymentTerm.MinSize = new System.Drawing.Size(222, 32);
            this.layoutControlItemPaymentTerm.Name = "layoutControlItemPaymentTerm";
            this.layoutControlItemPaymentTerm.Size = new System.Drawing.Size(285, 140);
            this.layoutControlItemPaymentTerm.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItemPaymentTerm.Text = "Months to Pay";
            this.layoutControlItemPaymentTerm.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.layoutControlItemPaymentTerm.TextSize = new System.Drawing.Size(95, 18);
            this.layoutControlItemPaymentTerm.TextToControlDistance = 15;
            // 
            // layoutControlItemLoanAmount
            // 
            this.layoutControlItemLoanAmount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemLoanAmount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemLoanAmount.Control = this.calcEditLoanAmount;
            this.layoutControlItemLoanAmount.CustomizationFormText = "Loan Amount";
            this.layoutControlItemLoanAmount.Location = new System.Drawing.Point(0, 248);
            this.layoutControlItemLoanAmount.Name = "layoutControlItemLoanAmount";
            this.layoutControlItemLoanAmount.Size = new System.Drawing.Size(338, 28);
            this.layoutControlItemLoanAmount.Text = "Loanable Amount";
            this.layoutControlItemLoanAmount.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemEquity
            // 
            this.layoutControlItemEquity.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemEquity.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemEquity.Control = this.calcEditEquityAmount;
            this.layoutControlItemEquity.CustomizationFormText = "Equity";
            this.layoutControlItemEquity.Location = new System.Drawing.Point(0, 276);
            this.layoutControlItemEquity.Name = "layoutControlItemEquity";
            this.layoutControlItemEquity.Size = new System.Drawing.Size(338, 28);
            this.layoutControlItemEquity.Text = "Total Equity";
            this.layoutControlItemEquity.TextSize = new System.Drawing.Size(155, 18);
            // 
            // emptySpaceItem4
            // 
            this.emptySpaceItem4.AllowHotTrack = false;
            this.emptySpaceItem4.Location = new System.Drawing.Point(263, 108);
            this.emptySpaceItem4.Name = "emptySpaceItem4";
            this.emptySpaceItem4.Size = new System.Drawing.Size(75, 58);
            this.emptySpaceItem4.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItemAmountToBePaid
            // 
            this.layoutControlItemAmountToBePaid.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemAmountToBePaid.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemAmountToBePaid.Control = this.calcEdittoBePaidAmount;
            this.layoutControlItemAmountToBePaid.Location = new System.Drawing.Point(0, 332);
            this.layoutControlItemAmountToBePaid.Name = "layoutControlItemAmountToBePaid";
            this.layoutControlItemAmountToBePaid.Size = new System.Drawing.Size(338, 28);
            this.layoutControlItemAmountToBePaid.Text = "Net Amount To Be Paid";
            this.layoutControlItemAmountToBePaid.TextSize = new System.Drawing.Size(155, 18);
            // 
            // emptySpaceItem6
            // 
            this.emptySpaceItem6.AllowHotTrack = false;
            this.emptySpaceItem6.Location = new System.Drawing.Point(338, 332);
            this.emptySpaceItem6.Name = "emptySpaceItem6";
            this.emptySpaceItem6.Size = new System.Drawing.Size(656, 28);
            this.emptySpaceItem6.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItemInstallmentAmount
            // 
            this.layoutControlItemInstallmentAmount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemInstallmentAmount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemInstallmentAmount.Control = this.calcEditInstallmentAmount;
            this.layoutControlItemInstallmentAmount.Location = new System.Drawing.Point(709, 304);
            this.layoutControlItemInstallmentAmount.Name = "layoutControlItemInstallmentAmount";
            this.layoutControlItemInstallmentAmount.Size = new System.Drawing.Size(285, 28);
            this.layoutControlItemInstallmentAmount.Text = "Installment Amount";
            this.layoutControlItemInstallmentAmount.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemEquityInterest
            // 
            this.layoutControlItemEquityInterest.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemEquityInterest.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemEquityInterest.Control = this.spinEditEquityInterest;
            this.layoutControlItemEquityInterest.Location = new System.Drawing.Point(709, 276);
            this.layoutControlItemEquityInterest.Name = "layoutControlItemEquityInterest";
            this.layoutControlItemEquityInterest.Size = new System.Drawing.Size(285, 28);
            this.layoutControlItemEquityInterest.Text = "Equity Interest";
            this.layoutControlItemEquityInterest.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemTermOfPayment
            // 
            this.layoutControlItemTermOfPayment.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemTermOfPayment.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemTermOfPayment.Control = this.spinEditTermsOfPayment;
            this.layoutControlItemTermOfPayment.CustomizationFormText = "Terms of Payment";
            this.layoutControlItemTermOfPayment.Location = new System.Drawing.Point(709, 248);
            this.layoutControlItemTermOfPayment.Name = "layoutControlItemTermOfPayment";
            this.layoutControlItemTermOfPayment.Size = new System.Drawing.Size(285, 28);
            this.layoutControlItemTermOfPayment.Text = "Terms of Payment";
            this.layoutControlItemTermOfPayment.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemExcessLot
            // 
            this.layoutControlItemExcessLot.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemExcessLot.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemExcessLot.Control = this.calcEditExcessLotAmount;
            this.layoutControlItemExcessLot.Location = new System.Drawing.Point(0, 136);
            this.layoutControlItemExcessLot.Name = "layoutControlItemExcessLot";
            this.layoutControlItemExcessLot.Size = new System.Drawing.Size(263, 28);
            this.layoutControlItemExcessLot.Text = "Excess Lot";
            this.layoutControlItemExcessLot.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlItemCornerLotFee
            // 
            this.layoutControlItemCornerLotFee.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCornerLotFee.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCornerLotFee.Control = this.calcEditCornerLotFee;
            this.layoutControlItemCornerLotFee.Location = new System.Drawing.Point(0, 108);
            this.layoutControlItemCornerLotFee.Name = "layoutControlItemCornerLotFee";
            this.layoutControlItemCornerLotFee.Size = new System.Drawing.Size(263, 28);
            this.layoutControlItemCornerLotFee.Text = "Corner Lot Fee";
            this.layoutControlItemCornerLotFee.TextSize = new System.Drawing.Size(155, 18);
            // 
            // layoutControlGroup17
            // 
            this.layoutControlGroup17.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem21,
            this.layoutControlItemHouseModel,
            this.layoutControlItemHousingUnits,
            this.layoutControlItem23,
            this.tr54,
            this.layoutControlItemLotArea,
            this.layoutControlItem28});
            this.layoutControlGroup17.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup17.Name = "layoutControlGroup17";
            this.layoutControlGroup17.Size = new System.Drawing.Size(994, 80);
            this.layoutControlGroup17.TextVisible = false;
            // 
            // layoutControlItem21
            // 
            this.layoutControlItem21.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem21.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem21.Control = this.lookUpEditSubDivision;
            this.layoutControlItem21.CustomizationFormText = "Subdivision Name";
            this.layoutControlItem21.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem21.Name = "layoutControlItem21";
            this.layoutControlItem21.Size = new System.Drawing.Size(330, 28);
            this.layoutControlItem21.Text = "Subdivision Name";
            this.layoutControlItem21.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem21.TextSize = new System.Drawing.Size(113, 18);
            this.layoutControlItem21.TextToControlDistance = 5;
            // 
            // layoutControlItemHouseModel
            // 
            this.layoutControlItemHouseModel.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.layoutControlItemHouseModel.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemHouseModel.Control = this.textEditHouseModel;
            this.layoutControlItemHouseModel.CustomizationFormText = "House Model";
            this.layoutControlItemHouseModel.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItemHouseModel.Name = "layoutControlItemHouseModel";
            this.layoutControlItemHouseModel.Size = new System.Drawing.Size(330, 28);
            this.layoutControlItemHouseModel.Text = "House Model";
            this.layoutControlItemHouseModel.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemHouseModel.TextSize = new System.Drawing.Size(84, 18);
            this.layoutControlItemHouseModel.TextToControlDistance = 5;
            // 
            // layoutControlItemHousingUnits
            // 
            this.layoutControlItemHousingUnits.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemHousingUnits.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemHousingUnits.Control = this.lookUpEditHouseUnit;
            this.layoutControlItemHousingUnits.Location = new System.Drawing.Point(330, 0);
            this.layoutControlItemHousingUnits.Name = "layoutControlItemHousingUnits";
            this.layoutControlItemHousingUnits.Size = new System.Drawing.Size(367, 28);
            this.layoutControlItemHousingUnits.Text = "Unit/s Applied";
            this.layoutControlItemHousingUnits.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemHousingUnits.TextSize = new System.Drawing.Size(88, 18);
            this.layoutControlItemHousingUnits.TextToControlDistance = 5;
            // 
            // layoutControlItem23
            // 
            this.layoutControlItem23.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem23.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem23.Control = this.spinEditBlockNo;
            this.layoutControlItem23.CustomizationFormText = "Reserved Block";
            this.layoutControlItem23.Location = new System.Drawing.Point(330, 28);
            this.layoutControlItem23.Name = "layoutControlItem23";
            this.layoutControlItem23.Size = new System.Drawing.Size(121, 28);
            this.layoutControlItem23.Text = "Block No.";
            this.layoutControlItem23.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem23.TextSize = new System.Drawing.Size(61, 18);
            this.layoutControlItem23.TextToControlDistance = 5;
            // 
            // tr54
            // 
            this.tr54.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tr54.AppearanceItemCaption.Options.UseFont = true;
            this.tr54.Control = this.checkEditLotNos;
            this.tr54.CustomizationFormText = "Lot/s";
            this.tr54.Location = new System.Drawing.Point(451, 28);
            this.tr54.Name = "tr54";
            this.tr54.Size = new System.Drawing.Size(107, 28);
            this.tr54.Text = "Lot No.";
            this.tr54.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.tr54.TextSize = new System.Drawing.Size(48, 18);
            this.tr54.TextToControlDistance = 5;
            // 
            // layoutControlItemLotArea
            // 
            this.layoutControlItemLotArea.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemLotArea.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemLotArea.Control = this.calcEditLotArea;
            this.layoutControlItemLotArea.CustomizationFormText = "Lot Area";
            this.layoutControlItemLotArea.Location = new System.Drawing.Point(558, 28);
            this.layoutControlItemLotArea.Name = "layoutControlItemLotArea";
            this.layoutControlItemLotArea.Size = new System.Drawing.Size(139, 28);
            this.layoutControlItemLotArea.Text = "Lot Area";
            this.layoutControlItemLotArea.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemLotArea.TextSize = new System.Drawing.Size(55, 18);
            this.layoutControlItemLotArea.TextToControlDistance = 5;
            // 
            // layoutControlItem28
            // 
            this.layoutControlItem28.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem28.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem28.Control = this.radioGroupIsCornerLot;
            this.layoutControlItem28.CustomizationFormText = "Cornet Lot";
            this.layoutControlItem28.Location = new System.Drawing.Point(697, 0);
            this.layoutControlItem28.Name = "layoutControlItem28";
            this.layoutControlItem28.Size = new System.Drawing.Size(273, 56);
            this.layoutControlItem28.Text = "Is Corner Lot?";
            this.layoutControlItem28.TextSize = new System.Drawing.Size(155, 18);
            // 
            // xtraTabPage9
            // 
            this.xtraTabPage9.Controls.Add(this.layoutControlCustomerContact);
            this.xtraTabPage9.Name = "xtraTabPage9";
            this.xtraTabPage9.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage9.Text = "Attorney-In-Fact Info";
            // 
            // layoutControlCustomerContact
            // 
            this.layoutControlCustomerContact.Controls.Add(this.textEditCustomerContactTitle);
            this.layoutControlCustomerContact.Controls.Add(this.textEditCustomerContactName);
            this.layoutControlCustomerContact.Controls.Add(this.xctlContactInfoCustomerContact);
            this.layoutControlCustomerContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlCustomerContact.Location = new System.Drawing.Point(0, 0);
            this.layoutControlCustomerContact.Name = "layoutControlCustomerContact";
            this.layoutControlCustomerContact.Root = this.layoutControlGroup4;
            this.layoutControlCustomerContact.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlCustomerContact.TabIndex = 0;
            this.layoutControlCustomerContact.Text = "layoutControl1";
            // 
            // textEditCustomerContactTitle
            // 
            this.textEditCustomerContactTitle.Location = new System.Drawing.Point(167, 40);
            this.textEditCustomerContactTitle.Name = "textEditCustomerContactTitle";
            this.textEditCustomerContactTitle.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditCustomerContactTitle.Properties.Appearance.Options.UseFont = true;
            this.textEditCustomerContactTitle.Size = new System.Drawing.Size(876, 24);
            this.textEditCustomerContactTitle.StyleController = this.layoutControlCustomerContact;
            this.textEditCustomerContactTitle.TabIndex = 6;
            // 
            // textEditCustomerContactName
            // 
            this.textEditCustomerContactName.Location = new System.Drawing.Point(167, 12);
            this.textEditCustomerContactName.Name = "textEditCustomerContactName";
            this.textEditCustomerContactName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditCustomerContactName.Properties.Appearance.Options.UseFont = true;
            this.textEditCustomerContactName.Size = new System.Drawing.Size(876, 24);
            this.textEditCustomerContactName.StyleController = this.layoutControlCustomerContact;
            this.textEditCustomerContactName.TabIndex = 5;
            // 
            // xctlContactInfoCustomerContact
            // 
            this.xctlContactInfoCustomerContact.Barangays = null;
            this.xctlContactInfoCustomerContact.IsNotEmpty = false;
            this.xctlContactInfoCustomerContact.Location = new System.Drawing.Point(12, 68);
            this.xctlContactInfoCustomerContact.Name = "xctlContactInfoCustomerContact";
            this.xctlContactInfoCustomerContact.Provinces = null;
            this.xctlContactInfoCustomerContact.Session = null;
            this.xctlContactInfoCustomerContact.Size = new System.Drawing.Size(1031, 518);
            this.xctlContactInfoCustomerContact.SubDivisions = null;
            this.xctlContactInfoCustomerContact.TabIndex = 4;
            this.xctlContactInfoCustomerContact.TownCities = null;
            // 
            // layoutControlGroup4
            // 
            this.layoutControlGroup4.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup4.GroupBordersVisible = false;
            this.layoutControlGroup4.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem19,
            this.layoutControlItem20,
            this.layoutControlItem34});
            this.layoutControlGroup4.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup4.Name = "layoutControlGroup4";
            this.layoutControlGroup4.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup4.TextVisible = false;
            // 
            // layoutControlItem19
            // 
            this.layoutControlItem19.Control = this.xctlContactInfoCustomerContact;
            this.layoutControlItem19.Location = new System.Drawing.Point(0, 56);
            this.layoutControlItem19.Name = "layoutControlItem19";
            this.layoutControlItem19.Size = new System.Drawing.Size(1035, 522);
            this.layoutControlItem19.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem19.TextVisible = false;
            // 
            // layoutControlItem20
            // 
            this.layoutControlItem20.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem20.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem20.Control = this.textEditCustomerContactName;
            this.layoutControlItem20.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem20.Name = "layoutControlItem20";
            this.layoutControlItem20.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItem20.Text = "Attorney-In-Fact Name";
            this.layoutControlItem20.TextSize = new System.Drawing.Size(152, 18);
            // 
            // layoutControlItem34
            // 
            this.layoutControlItem34.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItem34.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItem34.Control = this.textEditCustomerContactTitle;
            this.layoutControlItem34.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItem34.Name = "layoutControlItem34";
            this.layoutControlItem34.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItem34.Text = "Relation To Client";
            this.layoutControlItem34.TextSize = new System.Drawing.Size(152, 18);
            // 
            // xtraTabPage10
            // 
            this.xtraTabPage10.Controls.Add(this.layoutControl1);
            this.xtraTabPage10.Name = "xtraTabPage10";
            this.xtraTabPage10.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage10.Text = "Witnesses";
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.textEditReservationContractWitness1);
            this.layoutControl1.Controls.Add(this.textEditReservationContractWitness2);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup3;
            this.layoutControl1.Size = new System.Drawing.Size(1055, 598);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // textEditReservationContractWitness1
            // 
            this.textEditReservationContractWitness1.Location = new System.Drawing.Point(91, 42);
            this.textEditReservationContractWitness1.Name = "textEditReservationContractWitness1";
            this.textEditReservationContractWitness1.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReservationContractWitness1.Properties.Appearance.Options.UseFont = true;
            this.textEditReservationContractWitness1.Size = new System.Drawing.Size(940, 24);
            this.textEditReservationContractWitness1.StyleController = this.layoutControl1;
            this.textEditReservationContractWitness1.TabIndex = 5;
            // 
            // textEditReservationContractWitness2
            // 
            this.textEditReservationContractWitness2.Location = new System.Drawing.Point(91, 70);
            this.textEditReservationContractWitness2.Name = "textEditReservationContractWitness2";
            this.textEditReservationContractWitness2.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReservationContractWitness2.Properties.Appearance.Options.UseFont = true;
            this.textEditReservationContractWitness2.Size = new System.Drawing.Size(940, 24);
            this.textEditReservationContractWitness2.StyleController = this.layoutControl1;
            this.textEditReservationContractWitness2.TabIndex = 4;
            // 
            // layoutControlGroup3
            // 
            this.layoutControlGroup3.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup3.GroupBordersVisible = false;
            this.layoutControlGroup3.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroupReservationContract});
            this.layoutControlGroup3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup3.Name = "Root";
            this.layoutControlGroup3.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup3.TextVisible = false;
            // 
            // layoutControlGroupReservationContract
            // 
            this.layoutControlGroupReservationContract.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemReservationContractWitness1,
            this.layoutControlItemReservationContractWitness2});
            this.layoutControlGroupReservationContract.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroupReservationContract.Name = "layoutControlGroupReservationContract";
            this.layoutControlGroupReservationContract.Size = new System.Drawing.Size(1035, 578);
            this.layoutControlGroupReservationContract.Text = "Reservation Equity / Processing Contract";
            // 
            // layoutControlItemReservationContractWitness1
            // 
            this.layoutControlItemReservationContractWitness1.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReservationContractWitness1.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReservationContractWitness1.Control = this.textEditReservationContractWitness1;
            this.layoutControlItemReservationContractWitness1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemReservationContractWitness1.Name = "layoutControlItemReservationContractWitness1";
            this.layoutControlItemReservationContractWitness1.Size = new System.Drawing.Size(1011, 28);
            this.layoutControlItemReservationContractWitness1.Text = "Witness 1";
            this.layoutControlItemReservationContractWitness1.TextSize = new System.Drawing.Size(64, 18);
            // 
            // layoutControlItemReservationContractWitness2
            // 
            this.layoutControlItemReservationContractWitness2.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReservationContractWitness2.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReservationContractWitness2.Control = this.textEditReservationContractWitness2;
            this.layoutControlItemReservationContractWitness2.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItemReservationContractWitness2.Name = "layoutControlItemReservationContractWitness2";
            this.layoutControlItemReservationContractWitness2.Size = new System.Drawing.Size(1011, 508);
            this.layoutControlItemReservationContractWitness2.Text = "Witness 2";
            this.layoutControlItemReservationContractWitness2.TextSize = new System.Drawing.Size(64, 18);
            // 
            // xtraTabPage11
            // 
            this.xtraTabPage11.Controls.Add(this.layoutControl2);
            this.xtraTabPage11.Name = "xtraTabPage11";
            this.xtraTabPage11.Size = new System.Drawing.Size(1055, 598);
            this.xtraTabPage11.Text = "House & Lot Purchase Agreement";
            // 
            // layoutControl2
            // 
            this.layoutControl2.Controls.Add(this.spinEditGracePeriod);
            this.layoutControl2.Controls.Add(this.textEditSalesContractWitness1);
            this.layoutControl2.Controls.Add(this.textEditPlaceOfContract);
            this.layoutControl2.Controls.Add(this.textEditPlaceOfLitigation);
            this.layoutControl2.Controls.Add(this.dateEditProjectStart);
            this.layoutControl2.Controls.Add(this.textEditDesignName);
            this.layoutControl2.Controls.Add(this.textEditSalesContractWitness2);
            this.layoutControl2.Controls.Add(this.dateEditDateOfContract);
            this.layoutControl2.Controls.Add(this.spinEditProjectDuration);
            this.layoutControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl2.Location = new System.Drawing.Point(0, 0);
            this.layoutControl2.Name = "layoutControl2";
            this.layoutControl2.Root = this.layoutControlGroup8;
            this.layoutControl2.Size = new System.Drawing.Size(1055, 598);
            this.layoutControl2.TabIndex = 0;
            this.layoutControl2.Text = "layoutControl2";
            // 
            // spinEditGracePeriod
            // 
            this.spinEditGracePeriod.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditGracePeriod.Location = new System.Drawing.Point(846, 124);
            this.spinEditGracePeriod.Name = "spinEditGracePeriod";
            this.spinEditGracePeriod.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditGracePeriod.Properties.Appearance.Options.UseFont = true;
            this.spinEditGracePeriod.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEditGracePeriod.Size = new System.Drawing.Size(197, 24);
            this.spinEditGracePeriod.StyleController = this.layoutControl2;
            this.spinEditGracePeriod.TabIndex = 12;
            // 
            // textEditSalesContractWitness1
            // 
            this.textEditSalesContractWitness1.Location = new System.Drawing.Point(209, 180);
            this.textEditSalesContractWitness1.Name = "textEditSalesContractWitness1";
            this.textEditSalesContractWitness1.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSalesContractWitness1.Properties.Appearance.Options.UseFont = true;
            this.textEditSalesContractWitness1.Size = new System.Drawing.Size(834, 24);
            this.textEditSalesContractWitness1.StyleController = this.layoutControl2;
            this.textEditSalesContractWitness1.TabIndex = 11;
            // 
            // textEditPlaceOfContract
            // 
            this.textEditPlaceOfContract.Location = new System.Drawing.Point(209, 124);
            this.textEditPlaceOfContract.Name = "textEditPlaceOfContract";
            this.textEditPlaceOfContract.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditPlaceOfContract.Properties.Appearance.Options.UseFont = true;
            this.textEditPlaceOfContract.Size = new System.Drawing.Size(436, 24);
            this.textEditPlaceOfContract.StyleController = this.layoutControl2;
            this.textEditPlaceOfContract.TabIndex = 9;
            // 
            // textEditPlaceOfLitigation
            // 
            this.textEditPlaceOfLitigation.Location = new System.Drawing.Point(209, 96);
            this.textEditPlaceOfLitigation.Name = "textEditPlaceOfLitigation";
            this.textEditPlaceOfLitigation.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditPlaceOfLitigation.Properties.Appearance.Options.UseFont = true;
            this.textEditPlaceOfLitigation.Size = new System.Drawing.Size(834, 24);
            this.textEditPlaceOfLitigation.StyleController = this.layoutControl2;
            this.textEditPlaceOfLitigation.TabIndex = 8;
            // 
            // dateEditProjectStart
            // 
            this.dateEditProjectStart.EditValue = null;
            this.dateEditProjectStart.Location = new System.Drawing.Point(209, 40);
            this.dateEditProjectStart.Name = "dateEditProjectStart";
            this.dateEditProjectStart.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditProjectStart.Properties.Appearance.Options.UseFont = true;
            this.dateEditProjectStart.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditProjectStart.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditProjectStart.Size = new System.Drawing.Size(834, 24);
            this.dateEditProjectStart.StyleController = this.layoutControl2;
            this.dateEditProjectStart.TabIndex = 6;
            // 
            // textEditDesignName
            // 
            this.textEditDesignName.Location = new System.Drawing.Point(209, 12);
            this.textEditDesignName.Name = "textEditDesignName";
            this.textEditDesignName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditDesignName.Properties.Appearance.Options.UseFont = true;
            this.textEditDesignName.Size = new System.Drawing.Size(834, 24);
            this.textEditDesignName.StyleController = this.layoutControl2;
            this.textEditDesignName.TabIndex = 5;
            // 
            // textEditSalesContractWitness2
            // 
            this.textEditSalesContractWitness2.Location = new System.Drawing.Point(209, 208);
            this.textEditSalesContractWitness2.Name = "textEditSalesContractWitness2";
            this.textEditSalesContractWitness2.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSalesContractWitness2.Properties.Appearance.Options.UseFont = true;
            this.textEditSalesContractWitness2.Size = new System.Drawing.Size(834, 24);
            this.textEditSalesContractWitness2.StyleController = this.layoutControl2;
            this.textEditSalesContractWitness2.TabIndex = 4;
            // 
            // dateEditDateOfContract
            // 
            this.dateEditDateOfContract.EditValue = null;
            this.dateEditDateOfContract.Location = new System.Drawing.Point(209, 152);
            this.dateEditDateOfContract.Name = "dateEditDateOfContract";
            this.dateEditDateOfContract.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditDateOfContract.Properties.Appearance.Options.UseFont = true;
            this.dateEditDateOfContract.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditDateOfContract.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditDateOfContract.Properties.Mask.EditMask = "";
            this.dateEditDateOfContract.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dateEditDateOfContract.Size = new System.Drawing.Size(834, 24);
            this.dateEditDateOfContract.StyleController = this.layoutControl2;
            this.dateEditDateOfContract.TabIndex = 10;
            // 
            // spinEditProjectDuration
            // 
            this.spinEditProjectDuration.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditProjectDuration.Location = new System.Drawing.Point(209, 68);
            this.spinEditProjectDuration.Name = "spinEditProjectDuration";
            this.spinEditProjectDuration.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditProjectDuration.Properties.Appearance.Options.UseFont = true;
            this.spinEditProjectDuration.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEditProjectDuration.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Default;
            this.spinEditProjectDuration.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.spinEditProjectDuration.Size = new System.Drawing.Size(834, 24);
            this.spinEditProjectDuration.StyleController = this.layoutControl2;
            this.spinEditProjectDuration.TabIndex = 7;
            // 
            // layoutControlGroup8
            // 
            this.layoutControlGroup8.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup8.GroupBordersVisible = false;
            this.layoutControlGroup8.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemSalesContractWitness2,
            this.layoutControlItemDesignName,
            this.layoutControlItemProjectStart,
            this.layoutControlItemProjectDuration,
            this.layoutControlItemPlaceOfLitigation,
            this.layoutControlItemPlaceOfContract,
            this.layoutControlItemDateOfContract,
            this.layoutControlItemSalesContractWitness1,
            this.layoutControlItemGracePeriod});
            this.layoutControlGroup8.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup8.Name = "layoutControlGroup8";
            this.layoutControlGroup8.Size = new System.Drawing.Size(1055, 598);
            this.layoutControlGroup8.TextVisible = false;
            // 
            // layoutControlItemSalesContractWitness2
            // 
            this.layoutControlItemSalesContractWitness2.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSalesContractWitness2.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSalesContractWitness2.Control = this.textEditSalesContractWitness2;
            this.layoutControlItemSalesContractWitness2.Location = new System.Drawing.Point(0, 196);
            this.layoutControlItemSalesContractWitness2.Name = "layoutControlItemSalesContractWitness2";
            this.layoutControlItemSalesContractWitness2.Size = new System.Drawing.Size(1035, 382);
            this.layoutControlItemSalesContractWitness2.Text = "Witness 2";
            this.layoutControlItemSalesContractWitness2.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemDesignName
            // 
            this.layoutControlItemDesignName.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDesignName.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDesignName.Control = this.textEditDesignName;
            this.layoutControlItemDesignName.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemDesignName.Name = "layoutControlItemDesignName";
            this.layoutControlItemDesignName.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItemDesignName.Text = "Design Name";
            this.layoutControlItemDesignName.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemProjectStart
            // 
            this.layoutControlItemProjectStart.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemProjectStart.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemProjectStart.Control = this.dateEditProjectStart;
            this.layoutControlItemProjectStart.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItemProjectStart.Name = "layoutControlItemProjectStart";
            this.layoutControlItemProjectStart.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItemProjectStart.Text = "Project Commencement Date";
            this.layoutControlItemProjectStart.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemProjectDuration
            // 
            this.layoutControlItemProjectDuration.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemProjectDuration.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemProjectDuration.Control = this.spinEditProjectDuration;
            this.layoutControlItemProjectDuration.Location = new System.Drawing.Point(0, 56);
            this.layoutControlItemProjectDuration.Name = "layoutControlItemProjectDuration";
            this.layoutControlItemProjectDuration.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItemProjectDuration.Text = "Project Duration";
            this.layoutControlItemProjectDuration.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemPlaceOfLitigation
            // 
            this.layoutControlItemPlaceOfLitigation.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPlaceOfLitigation.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPlaceOfLitigation.Control = this.textEditPlaceOfLitigation;
            this.layoutControlItemPlaceOfLitigation.Location = new System.Drawing.Point(0, 84);
            this.layoutControlItemPlaceOfLitigation.Name = "layoutControlItemPlaceOfLitigation";
            this.layoutControlItemPlaceOfLitigation.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItemPlaceOfLitigation.Text = "Place Of Litigation";
            this.layoutControlItemPlaceOfLitigation.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemPlaceOfContract
            // 
            this.layoutControlItemPlaceOfContract.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPlaceOfContract.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPlaceOfContract.Control = this.textEditPlaceOfContract;
            this.layoutControlItemPlaceOfContract.Location = new System.Drawing.Point(0, 112);
            this.layoutControlItemPlaceOfContract.Name = "layoutControlItemPlaceOfContract";
            this.layoutControlItemPlaceOfContract.Size = new System.Drawing.Size(637, 28);
            this.layoutControlItemPlaceOfContract.Text = "Place Of Contract";
            this.layoutControlItemPlaceOfContract.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemDateOfContract
            // 
            this.layoutControlItemDateOfContract.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDateOfContract.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDateOfContract.Control = this.dateEditDateOfContract;
            this.layoutControlItemDateOfContract.Location = new System.Drawing.Point(0, 140);
            this.layoutControlItemDateOfContract.Name = "layoutControlItemDateOfContract";
            this.layoutControlItemDateOfContract.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItemDateOfContract.Text = "Date Of Contract";
            this.layoutControlItemDateOfContract.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemSalesContractWitness1
            // 
            this.layoutControlItemSalesContractWitness1.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSalesContractWitness1.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSalesContractWitness1.Control = this.textEditSalesContractWitness1;
            this.layoutControlItemSalesContractWitness1.Location = new System.Drawing.Point(0, 168);
            this.layoutControlItemSalesContractWitness1.Name = "layoutControlItemSalesContractWitness1";
            this.layoutControlItemSalesContractWitness1.Size = new System.Drawing.Size(1035, 28);
            this.layoutControlItemSalesContractWitness1.Text = "Witness 1";
            this.layoutControlItemSalesContractWitness1.TextSize = new System.Drawing.Size(194, 18);
            // 
            // layoutControlItemGracePeriod
            // 
            this.layoutControlItemGracePeriod.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemGracePeriod.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemGracePeriod.Control = this.spinEditGracePeriod;
            this.layoutControlItemGracePeriod.Location = new System.Drawing.Point(637, 112);
            this.layoutControlItemGracePeriod.Name = "layoutControlItemGracePeriod";
            this.layoutControlItemGracePeriod.Size = new System.Drawing.Size(398, 28);
            this.layoutControlItemGracePeriod.Text = "Grace Period";
            this.layoutControlItemGracePeriod.TextSize = new System.Drawing.Size(194, 18);
            // 
            // xpCollectionPersonalBankInfo
            // 
            this.xpCollectionPersonalBankInfo.ObjectType = typeof(Enterprise.Types.Generated.XPO.PersonalData.PersonalBankInfo);
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "NewDataSet";
            this.dataSet1.Tables.AddRange(new System.Data.DataTable[] {
            this.PersonalBankInfo});
            // 
            // PersonalBankInfo
            // 
            this.PersonalBankInfo.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3,
            this.dataColumn4,
            this.dataColumn5,
            this.dataColumn6,
            this.dataColumn7,
            this.dataColumn8});
            this.PersonalBankInfo.Constraints.AddRange(new System.Data.Constraint[] {
            new System.Data.UniqueConstraint("Constraint1", new string[] {
                        "PersonalBankInfoId"}, false)});
            this.PersonalBankInfo.TableName = "PersonalBankInfo";
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "BankName";
            // 
            // dataColumn2
            // 
            this.dataColumn2.ColumnName = "BankBranch";
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "AccountType";
            // 
            // dataColumn4
            // 
            this.dataColumn4.ColumnName = "AccountNo";
            // 
            // dataColumn5
            // 
            this.dataColumn5.ColumnName = "AverageDailyBalance";
            this.dataColumn5.DataType = typeof(double);
            // 
            // dataColumn6
            // 
            this.dataColumn6.ColumnName = "ResumeId";
            this.dataColumn6.DataType = typeof(int);
            // 
            // dataColumn7
            // 
            this.dataColumn7.ColumnName = "PersonalBankInfoId";
            this.dataColumn7.DataType = typeof(int);
            // 
            // dataColumn8
            // 
            this.dataColumn8.ColumnName = "OpenDate";
            this.dataColumn8.DataType = typeof(System.DateTime);
            // 
            // customerViewBindingSource
            // 
            this.customerViewBindingSource.DataMember = "Customer";
            this.customerViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // personalBankInfoBindingSource
            // 
            this.personalBankInfoBindingSource.DataSource = this.xpCollectionPersonalBankInfo;
            // 
            // housingUnitBindingSource
            // 
            this.housingUnitBindingSource.DataMember = "HousingUnit";
            this.housingUnitBindingSource.DataSource = this.enterpriseDataset;
            // 
            // housingUnitTableAdapter
            // 
            this.housingUnitTableAdapter.ClearBeforeFill = true;
            // 
            // housingUnitsViewTableAdapter
            // 
            this.housingUnitsViewTableAdapter.ClearBeforeFill = true;
            // 
            // houseModelTableAdapter
            // 
            this.houseModelTableAdapter.ClearBeforeFill = true;
            // 
            // contactViewTableAdapter
            // 
            this.contactViewTableAdapter.ClearBeforeFill = true;
            // 
            // customerTableAdapter
            // 
            this.customerTableAdapter.ClearBeforeFill = true;
            // 
            // colHouseLocationModel
            // 
            this.colHouseLocationModel.FieldName = "HouseLocationModel";
            this.colHouseLocationModel.Name = "colHouseLocationModel";
            this.colHouseLocationModel.Visible = true;
            this.colHouseLocationModel.VisibleIndex = 0;
            this.colHouseLocationModel.Width = 323;
            // 
            // colHousingUnitId
            // 
            this.colHousingUnitId.FieldName = "HousingUnitId";
            this.colHousingUnitId.Name = "colHousingUnitId";
            // 
            // colCustomerName
            // 
            this.colCustomerName.FieldName = "CustomerName";
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.Visible = true;
            this.colCustomerName.VisibleIndex = 1;
            this.colCustomerName.Width = 248;
            // 
            // colContactName
            // 
            this.colContactName.FieldName = "ContactName";
            this.colContactName.Name = "colContactName";
            this.colContactName.Visible = true;
            this.colContactName.VisibleIndex = 2;
            this.colContactName.Width = 250;
            // 
            // lookUpEditHouseUnit
            // 
            this.lookUpEditHouseUnit.Location = new System.Drawing.Point(459, 54);
            this.lookUpEditHouseUnit.Name = "lookUpEditHouseUnit";
            this.lookUpEditHouseUnit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditHouseUnit.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditHouseUnit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditHouseUnit.Properties.DataSource = this.housingUnitsViewBindingSource;
            this.lookUpEditHouseUnit.Properties.DisplayMember = "HouseLocationModel";
            this.lookUpEditHouseUnit.Properties.NullText = "none selected";
            this.lookUpEditHouseUnit.Properties.ValueMember = "HousingUnitId";
            this.lookUpEditHouseUnit.Properties.View = this.searchLookUpEdit1View;
            this.lookUpEditHouseUnit.Size = new System.Drawing.Size(270, 24);
            this.lookUpEditHouseUnit.StyleController = this.layoutControlPageHousingInfo;
            this.lookUpEditHouseUnit.TabIndex = 13;
            this.lookUpEditHouseUnit.EditValueChanged += new System.EventHandler(this.lookUpEditHouseUnit_EditValueChanged);
            // 
            // searchLookUpEdit1View
            // 
            this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // xctlPersonalInfoHousing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "xctlPersonalInfoHousing";
            this.Size = new System.Drawing.Size(1061, 626);
            this.Load += new System.EventHandler(this.xctlPersonalInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageBasicInfo)).EndInit();
            this.layoutControlPageBasicInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditApplicant.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditBirthPlace.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCitizenship.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditYearsOfStay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupSex.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCivilStatus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBirthDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBirthDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem22)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem29)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem30)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem31)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem32)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem33)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCitizenship)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBirthPlace)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPhoto)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageEmploymentInfo)).EndInit();
            this.layoutControlPageEmploymentInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditAssignedDepartment.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDesignation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkedListBoxControlEconomicActivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassportNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditHDMFNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCTCIssuePlace.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditOtherIncome.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditIncomePerMonth.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantGSISNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantSSNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCommTaxCertNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantTIN.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApplicantOccupation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditLengthOfStay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditEmployerOrBusinessName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCTCIssueDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCTCIssueDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCTCIIssueDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCTCIssuePlace)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHDMFNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassportNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEconomicActivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAssignedDepartment)).EndInit();
            this.xtraTabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageSpouseInfo)).EndInit();
            this.layoutControlPageSpouseInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseDesignation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditSpouseOtherIncome.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseCitizenship.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditSpouseSalary.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseTIN.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseBirthPlace.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseOccupation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSpouseEmployerOrBusinessName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditSpouseDateOfBirth.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditSpouseDateOfBirth.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem35)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem36)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem37)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseEmployerBusinessContactInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseBirthPlace)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseOtherIncome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseOccupation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseCitizenship)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSpouseTIN)).EndInit();
            this.xtraTabPage8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlDependents)).EndInit();
            this.layoutControlDependents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem18)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem17)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem38)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupDependent5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem39)).EndInit();
            this.xtraTabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlParentInfo)).EndInit();
            this.layoutControlParentInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemFather)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemMother)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem11)).EndInit();
            this.xtraTabPage6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlCharacterReference)).EndInit();
            this.layoutControlCharacterReference.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference3Phone.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference2Phone.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference1Phone.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference3Address.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference2Name.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference2Address.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference1Name.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference1Address.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference3Name.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference1Address)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference1ContactNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference2Name)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference2Address)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference2ContactNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference3Name)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference3Address)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference3ContactNo)).EndInit();
            this.xtraTabPage7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPersonalBankInfo)).EndInit();
            this.layoutControlPersonalBankInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControlPersonalBankInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBankInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPersonalBankInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBoxAccountType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditOpenDate.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditOpenDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditADB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBankAccounts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem24)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem27)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem17)).EndInit();
            this.xtraTabPageHousingApp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlPageHousingInfo)).EndInit();
            this.layoutControlPageHousingInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.calcEditCornerLotFee.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditExcessLotAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditDiscount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupMonthsToPay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditInstallmentAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEdittoBePaidAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditEquityInterest.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditTotalContractPrice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditProcessingFeeIsAddOn.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsReservationFeeAddOn.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupPaymentMethod.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditCommssionPercentage.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditCommissionAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditSetCommission.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditLotArea.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfTakeOut.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfTakeOut.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditFinancingInstitution.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditAmountLoanApproved.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateLoanApproved.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateLoanApproved.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditLoanAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditContact.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.contactViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditProcessingAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSubDivision.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSubDivision)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupIsCornerLot.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditEquityAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditPackagePrice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditReservedAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditTermsOfPayment.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditBlockNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditHouseModel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.houseModelBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditLotNos.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.housingUnitsViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupApplication)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateLoanApproved)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateOfTakeOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCommissionAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCommissionPercentage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupHouseInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem26)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem25)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProcessingAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem40)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem41)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTotalContractPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentTerm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLoanAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEquity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAmountToBePaid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemInstallmentAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEquityInterest)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTermOfPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemExcessLot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCornerLotFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup17)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem21)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHouseModel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHousingUnits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem23)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tr54)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLotArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem28)).EndInit();
            this.xtraTabPage9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlCustomerContact)).EndInit();
            this.layoutControlCustomerContact.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditCustomerContactTitle.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCustomerContactName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem19)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem20)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem34)).EndInit();
            this.xtraTabPage10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditReservationContractWitness1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReservationContractWitness2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupReservationContract)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReservationContractWitness1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReservationContractWitness2)).EndInit();
            this.xtraTabPage11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl2)).EndInit();
            this.layoutControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spinEditGracePeriod.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSalesContractWitness1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPlaceOfContract.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPlaceOfLitigation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditProjectStart.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditProjectStart.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDesignName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSalesContractWitness2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfContract.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateOfContract.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditProjectDuration.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesContractWitness2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDesignName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProjectStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProjectDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPlaceOfLitigation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPlaceOfContract)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateOfContract)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesContractWitness1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemGracePeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollectionPersonalBankInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PersonalBankInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personalBankInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.housingUnitBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditHouseUnit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
            this.ResumeLayout(false);

        }

        public static void FillSalesContract(int customerId, int HousingUnitId, string xlsxFile = null, Session session = null)
        {
            try
            {
                if (session == null)
                    session = new Session();

                Customer customer = (Customer)session.GetObjectByKey(typeof(Customer), customerId);



                if (xlsxFile == null)
                //if (Enterprise.Controls.Properties.Settings.Default.InfoSheetFilePath != null)
                //    xlsxFile = global::Enterprise.Controls.Properties.Settings.Default.InfoSheetFilePath.ToString();
                //else
                {
                    xlsxFile = McREAD.Utilities.VBFunctions.OpenFile("Source Information Sheet", "Excel Files|*.xlsx").FileName;
                    Enterprise.Controls.Properties.Settings.Default.InfoSheetFilePath = xlsxFile;
                    Enterprise.Controls.Properties.Settings.Default.Save();
                }

                Biodata persData;
                uint lineNumber = 0;
                persData = new Biodata(session);
                int resumeId = Convert.ToInt32(customer.ResumeId);
                ArrayList cells = new ArrayList();
                if (resumeId > 0)
                {
                    // customer = new Types.GeneratedTypes.XPO.Customer();
                    McREAD.Utilities.CellInfo cell;

                    persData = persData.Session.GetObjectByKey(persData.ClassInfo, resumeId) as Biodata;

                    McREAD.Utilities.CellInfo c1 = null;
                    //McREAD.Utilities.CellInfo c2 = null;
                    //McREAD.Utilities.CellInfo c3 = null;
                    lineNumber = 7;
                    if (customer.LastName != null)
                    {
                        c1 = new McREAD.Utilities.CellInfo { Text = customer.FullNameWithMiddleInitial().ToUpper(), ColumnName = "C", RowIndex = lineNumber }; cells.Add(c1);
                    }
                    lineNumber = 8;
                    Enterprise.Types.NameInfo spouse = null;
                    if (persData.SpouseName != null)
                    {
                        spouse = new Enterprise.Types.NameInfo();
                        spouse.LastName = persData.SpouseLastName;
                        spouse.FirstName = persData.SpouseFirstName;
                        spouse.MiddleName = persData.SpouseMiddleName;
                        spouse.NameSuffix = persData.SpouseNameSuffix;

                        cell = new McREAD.Utilities.CellInfo() { Text = spouse.FullName.ToString().ToUpper(), ColumnName = "C", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                    }
                    ContactInfo contactInfo = new ContactInfo();
                    if (customer.ContactInfoId > 0)
                        contactInfo = contactInfo.Load(Convert.ToInt32(customer.ContactInfoId));
                    lineNumber = 9;

                    if (contactInfo != null)
                    {
                        if (contactInfo.Address1 != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Address1.ToString(), ColumnName = "A", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                    }

                    #region omitted
                    //if (customer.FirstName != null)
                    //{
                    //    string fname = customer.FirstName;
                    //    if (customer.NameSuffix != null)
                    //        fname += " " + customer.NameSuffix;
                    //    c2 = new McREAD.Utilities.CellInfo { Text = fname.ToUpper(), ColumnName = "D", RowIndex = 5 }; cells.Add(c2);
                    //}
                    //if (customer.MiddleName != null)
                    //{
                    //    c3 = new McREAD.Utilities.CellInfo { Text = customer.MiddleName.ToUpper(), ColumnName = "G", RowIndex = 5 }; cells.Add(c3);
                    //}




                    ////this.CustomerId = persData.CustomerId;
                    //      string sex = "";
                    //if (persData.Sex == 'M')
                    //    sex = "MALE";
                    //else
                    //    sex = "FEMALE";

                    //cell = new McREAD.Utilities.CellInfo() { Text = sex, ColumnName = "B", RowIndex = 7 };
                    //cells.Add(cell); cell = null;
                    //if (persData.CivilStatus != null)
                    //{
                    //    string status = "";
                    //    switch (persData.CivilStatus)
                    //    {
                    //        case 'S':
                    //            status = "SINGLE";
                    //            break;
                    //        case 'M':
                    //            status = "MARRIED";
                    //            break;
                    //        case 'W':
                    //            status = "WIDOWED";
                    //            break;
                    //        case 'D':
                    //            status = "SEPARATED";
                    //            break;

                    //    }
                    //    cell = new McREAD.Utilities.CellInfo() { Text = status.ToString(), ColumnName = "F", RowIndex = 7 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(persData.Birthdate).Date.ToShortDateString().ToString(), ColumnName = "B", RowIndex = 8 };
                    //cells.Add(cell); cell = null;

                    //if (persData.BirthPlace != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.BirthPlace.ToString(), ColumnName = "E", RowIndex = 8 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (contactInfo != null)
                    //{
                    //    if (contactInfo.Address1 != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Address1.ToString(), ColumnName = "B", RowIndex = 9 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    if (persData.ResidenceDuration > 0)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = persData.ResidenceDuration.ToString(), ColumnName = "D", RowIndex = 10 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    if (persData.Citizenship != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = persData.Citizenship.ToString(), ColumnName = "G", RowIndex = 10 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    if (contactInfo.Phone != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Phone.ToString(), ColumnName = "B", RowIndex = 11 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    if (contactInfo.Email != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Email.ToString(), ColumnName = "E", RowIndex = 11 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    if (contactInfo.facebookId != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.facebookId.ToString(), ColumnName = "B", RowIndex = 12 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    //cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.facebookId.ToString(), ColumnName = "B", RowIndex = 12 };
                    //    //cells.Add(cell); cell = null;
                    //}

                    //if (persData.EconomicActivity != null)
                    //{
                    //    string[] ecoAct = persData.EconomicActivity.ToString().Split(',');
                    //    string ecoActivity = "";
                    //    foreach (string item in ecoAct)
                    //    {
                    //        switch (item)
                    //        {
                    //            case "L":
                    //                if (ecoActivity == "")
                    //                    ecoActivity = "Local Employment";
                    //                else
                    //                    ecoActivity += ", " + "Local Employment";

                    //                break;
                    //            case "O":
                    //                if (ecoActivity == "")
                    //                    ecoActivity = "Overseas Employment";
                    //                else
                    //                    ecoActivity += ", " + "Overseas Employment";
                    //                break;
                    //            case "B":
                    //                if (ecoActivity == "")

                    //                    ecoActivity = "Business";
                    //                else
                    //                    ecoActivity += ", " + "Business";

                    //                break;
                    //            case "S":
                    //                if (ecoActivity == "")
                    //                    ecoActivity = "Self-Employed";
                    //                else
                    //                    ecoActivity += ", " + "Self-Employed";

                    //                break;
                    //        }
                    //    }
                    //    cell = new McREAD.Utilities.CellInfo() { Text = ecoActivity.ToString(), ColumnName = "B", RowIndex = 14 };
                    //    cells.Add(cell); cell = null;

                    //}

                    //if (persData.Occupation != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Occupation.ToString(), ColumnName = "F", RowIndex = 14 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.EmployerBusinessName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.EmployerBusinessName.ToString(), ColumnName = "C", RowIndex = 15 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.Designation != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Designation.ToString(), ColumnName = "B", RowIndex = 16 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.AssignedDepartment != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.AssignedDepartment.ToString(), ColumnName = "F", RowIndex = 16 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //ContactInfo employerContactInfo = new ContactInfo();
                    //if (persData.EmployerBusinessContactInfoId > 0)
                    //{
                    //    employerContactInfo = employerContactInfo.Load(Convert.ToInt32(persData.EmployerBusinessContactInfoId));
                    //    if (employerContactInfo.Address1 != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = employerContactInfo.Address1.ToString(), ColumnName = "C", RowIndex = 17 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    if (employerContactInfo.Phone != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = employerContactInfo.Phone.ToString(), ColumnName = "C", RowIndex = 18 };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //}

                    //if (persData.EmploymentDuration != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.EmploymentDuration.ToString(), ColumnName = "F", RowIndex = 19 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.Salary > 0)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Salary.ToString("#,##0"), ColumnName = "B", RowIndex = 20 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.OtherIncome > 0)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.OtherIncome.ToString("#,##0"), ColumnName = "G", RowIndex = 20 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.TIN != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.TIN.ToString(), ColumnName = "B", RowIndex = 21 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.CTCNo != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.CTCNo.ToString(), ColumnName = "B", RowIndex = 22 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.CTCIssueDate != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(persData.CTCIssueDate).Date.ToShortDateString(), ColumnName = "F", RowIndex = 22 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.CTCIssuePlace != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.CTCIssuePlace.ToString(), ColumnName = "H", RowIndex = 22 };
                    //    cells.Add(cell); cell = null;
                    //}
                    //lineNumber = 23;
                    //if (persData.PassportNo != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.PassportNo.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}

                    //if (persData.HDMFNo != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.HDMFNo.ToString(), ColumnName = "F", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}
                    //lineNumber++;
                    //if (persData.SSS != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SSS.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.GSISNo != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.GSISNo.ToString(), ColumnName = "F", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}

                    //lineNumber++;
                    //cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(persData.SpouseDateOfBirth).Date.ToShortDateString(), ColumnName = "B", RowIndex = lineNumber };
                    //cells.Add(cell); cell = null;
                    //if (persData.SpouseBirthPlace != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseBirthPlace.ToString(), ColumnName = "F", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}
                    //lineNumber++;
                    //if (persData.SpouseOccupation != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseOccupation.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.SpouseDesignation != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseDesignation.ToString(), ColumnName = "G", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //} lineNumber++;
                    //if (persData.SpouseTIN != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseTIN.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}
                    //if (persData.SpouseCitizenship != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseCitizenship.ToString(), ColumnName = "G", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}
                    //lineNumber++;
                    //if (persData.SpouseEmployerOrBusinessName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseEmployerOrBusinessName.ToString(), ColumnName = "C", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}

                    ////    this.xctlContactInfoEmployer.DisplayContactInfo(Convert.ToInt32(persData.EmployerBusinessContactInfoId));

                    //ContactInfo espouseEmployerContactInfo = new ContactInfo();
                    //lineNumber++;
                    //if (persData.SpouseEmployerBusinessContactInfoId > 0)
                    //{
                    //    espouseEmployerContactInfo = espouseEmployerContactInfo.Load(Convert.ToInt32(persData.SpouseEmployerBusinessContactInfoId));
                    //    if (espouseEmployerContactInfo.Address1 != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = espouseEmployerContactInfo.Address1.ToString(), ColumnName = "C", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //    lineNumber++;
                    //    if (espouseEmployerContactInfo.Phone != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = espouseEmployerContactInfo.Phone.ToString(), ColumnName = "C", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //}
                    //ContactInfo espouseContactInfo = new ContactInfo();
                    //lineNumber++;
                    //if (persData.SpouseContactInfoId > 0)
                    //    espouseContactInfo = espouseContactInfo.Load(Convert.ToInt32(persData.SpouseContactInfoId));

                    //if (espouseContactInfo != null)
                    //{
                    //    if (espouseContactInfo.Phone != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.Phone.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;
                    //    }

                    //    if (espouseContactInfo.Email != null)
                    //    {
                    //        cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.Email.ToString(), ColumnName = "F", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;
                    //    }
                    //}
                    //lineNumber++;

                    //if (espouseContactInfo.facebookId != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.facebookId.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}

                    //if (persData.SpouseSalary > 0)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseSalary.ToString("#,##0"), ColumnName = "E", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}

                    //if (persData.SpouseOtherIncome > 0)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseOtherIncome.ToString("#,##0"), ColumnName = "H", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;
                    //}

                    ////Dependents Info

                    //lineNumber = 37;
                    //if (persData.Dependent1Id != null)
                    //{
                    //    Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                    //    Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent1Id));
                    //    if (dep1 != null)
                    //    {
                    //        name1.LastName = dep1.Lastname;
                    //        name1.FirstName = dep1.Firstname;
                    //        name1.MiddleName = dep1.Middlename;
                    //        name1.NameSuffix = dep1.NameSuffix;

                    //        cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;

                    //    }
                    //}
                    //lineNumber++;
                    //if (persData.Dependent2Id != null)
                    //{
                    //    Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                    //    Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent2Id));
                    //    if (dep1 != null)
                    //    {
                    //        name1.LastName = dep1.Lastname;
                    //        name1.FirstName = dep1.Firstname;
                    //        name1.MiddleName = dep1.Middlename;
                    //        name1.NameSuffix = dep1.NameSuffix;

                    //        cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;

                    //    }
                    //}
                    //lineNumber++;
                    //if (persData.Dependent3Id != null)
                    //{
                    //    Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                    //    Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent3Id));
                    //    if (dep1 != null)
                    //    {
                    //        name1.LastName = dep1.Lastname;
                    //        name1.FirstName = dep1.Firstname;
                    //        name1.MiddleName = dep1.Middlename;
                    //        name1.NameSuffix = dep1.NameSuffix;

                    //        cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;

                    //    }
                    //}
                    //lineNumber++;
                    //if (persData.Dependent4Id != null)
                    //{
                    //    Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                    //    Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent4Id));
                    //    if (dep1 != null)
                    //    {
                    //        name1.LastName = dep1.Lastname;
                    //        name1.FirstName = dep1.Firstname;
                    //        name1.MiddleName = dep1.Middlename;
                    //        name1.NameSuffix = dep1.NameSuffix;

                    //        cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;

                    //    }
                    //}

                    //lineNumber++;
                    //if (persData.Dependent5Id != null)
                    //{
                    //    Enterprise.Types.NameInfo name1 = new Enterprise.Types.NameInfo();
                    //    Dependent dep1 = (Dependent)session.GetObjectByKey(typeof(Dependent), Convert.ToInt32(persData.Dependent5Id));
                    //    if (dep1 != null)
                    //    {
                    //        name1.LastName = dep1.Lastname;
                    //        name1.FirstName = dep1.Firstname;
                    //        name1.MiddleName = dep1.Middlename;
                    //        name1.NameSuffix = dep1.NameSuffix;

                    //        cell = new McREAD.Utilities.CellInfo() { Text = name1.FullName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                    //        cells.Add(cell); cell = null;

                    //    }
                    //}


                    //if (persData.FatherLastName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.FatherLastName.ToString(), ColumnName = "A", RowIndex = 44 };
                    //    cells.Add(cell); cell = null;

                    //}
                    //if (persData.FatherFirstName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.FatherFirstName.ToString(), ColumnName = "D", RowIndex = 44 };
                    //    cells.Add(cell); cell = null;

                    //}
                    //if (persData.FatherMiddleName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.FatherMiddleName.ToString(), ColumnName = "G", RowIndex = 44 };
                    //    cells.Add(cell); cell = null;

                    //}

                    //if (persData.MotherLastName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.MotherLastName.ToString(), ColumnName = "A", RowIndex = 47 };
                    //    cells.Add(cell); cell = null;

                    //}
                    //if (persData.MotherFirstName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.MotherFirstName.ToString(), ColumnName = "D", RowIndex = 47 };
                    //    cells.Add(cell); cell = null;

                    //}
                    //if (persData.MotherMiddleName != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.MotherMiddleName.ToString(), ColumnName = "G", RowIndex = 47 };
                    //    cells.Add(cell); cell = null;

                    //}
                    //XPCollection personalBankInfo = new XPCollection(session, typeof(PersonalBankInfo), CriteriaOperator.Parse("ResumeId=" + persData.ResumeID));
                    //lineNumber = 52;
                    //if (personalBankInfo.Count > 0)
                    //    foreach (PersonalBankInfo item in personalBankInfo)
                    //    {
                    //        if (item.BankName != null)
                    //        {
                    //            cell = new McREAD.Utilities.CellInfo() { Text = item.BankName.ToString(), ColumnName = "A", RowIndex = lineNumber };
                    //            cells.Add(cell); cell = null;
                    //        }
                    //        if (item.BankBranch != null)
                    //        {
                    //            cell = new McREAD.Utilities.CellInfo() { Text = item.BankBranch.ToString(), ColumnName = "C", RowIndex = lineNumber };
                    //            cells.Add(cell); cell = null;
                    //        }
                    //        if (item.AccountType != null)
                    //        {
                    //            cell = new McREAD.Utilities.CellInfo() { Text = item.AccountType.ToString(), ColumnName = "E", RowIndex = lineNumber };
                    //            cells.Add(cell); cell = null;
                    //        }
                    //        if (item.AccountNo != null)
                    //        {
                    //            cell = new McREAD.Utilities.CellInfo() { Text = item.AccountNo.ToString(), ColumnName = "F", RowIndex = lineNumber };
                    //            cells.Add(cell); cell = null;
                    //        }
                    //        if (item.OpenDate != null)
                    //        {
                    //            cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(item.OpenDate).Date.ToShortDateString(), ColumnName = "G", RowIndex = lineNumber };
                    //            cells.Add(cell); cell = null;
                    //        }
                    //        if (item.AverageDailyBalance != null)
                    //        {
                    //            cell = new McREAD.Utilities.CellInfo() { Text = item.AverageDailyBalance.ToString("#,##0"), ColumnName = "I", RowIndex = lineNumber };
                    //            cells.Add(cell); cell = null;
                    //        }
                    //        lineNumber++;
                    //    }
                    //lineNumber = 58;
                    //if (persData.Refer1Name != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer1Name.ToString(), ColumnName = "A", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}

                    //if (persData.Refer1Address != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer1Address.ToString(), ColumnName = "D", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}

                    //if (persData.Refer1Phone != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer1Phone.ToString(), ColumnName = "H", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}
                    //lineNumber++;
                    //if (persData.Refer2Name != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer2Name.ToString(), ColumnName = "A", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}

                    //if (persData.Refer2Address != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer2Address.ToString(), ColumnName = "D", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}

                    //if (persData.Refer2Phone != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer2Phone.ToString(), ColumnName = "H", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}

                    //lineNumber++;
                    //if (persData.Refer3Name != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer3Name.ToString(), ColumnName = "A", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}

                    //if (persData.Refer3Address != null)
                    //{
                    //    cell = new McREAD.Utilities.CellInfo() { Text = persData.Refer3Address.ToString(), ColumnName = "D", RowIndex = lineNumber };
                    //    cells.Add(cell); cell = null;

                    //}
                    #endregion




                    lineNumber = 32;
                    if (customer.HousingUnitId > 0)
                    {
                        housing.HousingUnit house = housing.HousingUnit.Load(HousingUnitId);
                        //if (house.SubdivisionId > 0)
                        //{
                        //    SubDivision subdivision = (SubDivision)session.GetObjectByKey(typeof(SubDivision), Convert.ToInt32(house.SubdivisionId));
                        //    cell = new McREAD.Utilities.CellInfo() { Text = subdivision.SubDivisionName.ToString().ToUpper() + " SUBDIVISION", ColumnName = "A", RowIndex = 3 };
                        //    cells.Add(cell); cell = null; subdivision = null;

                        //}
                        if (house.HouseModelId > 0)
                        {
                            housing.HouseModel houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));
                            cell = new McREAD.Utilities.CellInfo() { Text = houseModel.HouseModelName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                        lineNumber = 33;
                        if (house.TitleNo != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = house.TitleNo.ToString(), ColumnName = "C", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }


                        //if (house.LotNo > 0)
                        //{
                        //    cell = new McREAD.Utilities.CellInfo() { Text = house.LotNo.ToString(), ColumnName = "E", RowIndex = lineNumber };
                        //    cells.Add(cell); cell = null;

                        //}

                        //if (house.LotArea > 0)
                        //{
                        //    cell = new McREAD.Utilities.CellInfo() { Text = house.LotNo.ToString(), ColumnName = "G", RowIndex = lineNumber };
                        //    cells.Add(cell); cell = null;

                        //}
                        //lineNumber++;
                        //if (house.Housing.HouseModelId > 0)
                        //{
                        //    HouseModel houseModel = (HouseModel)session.GetObjectByKey(typeof(HouseModel), Convert.ToInt32(house.HouseModelId));
                        //    cell = new McREAD.Utilities.CellInfo() { Text = houseModel.HouseModelName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                        //    cells.Add(cell); cell = null;

                        //}
                        lineNumber = 48;
                        if (house.UnitPrice > 0)
                        {
                            string strPrice = McREAD.Utilities.CFunctions.changeToWords(house.UnitPrice.ToString(), pointString: "& ", endStr: "Pesos");
                            cell = new McREAD.Utilities.CellInfo() { Text = strPrice, ColumnName = "C", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                            cell = new McREAD.Utilities.CellInfo() { Text = house.UnitPrice.ToString("#,##0.##"), ColumnName = "C", RowIndex = ++lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        lineNumber = 55;
                        if (house.ProcessingAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = house.ProcessingAmount.ToString("#,##0"), ColumnName = "E", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }

                        //if (house.EquityAmount > 0)
                        //{
                        //    cell = new McREAD.Utilities.CellInfo() { Text = house.EquityAmount.ToString("#,##0"), ColumnName = "G", RowIndex = lineNumber };
                        //    cells.Add(cell); cell = null;

                        //}
                        lineNumber = 128;
                        if (customer.ContactPerson != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = customer.ContactPerson.ToString().ToUpper(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;


                        }
                        else
                            if (customer.CustomerName != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = customer.FullNameWithMiddleInitial().ToString().ToUpper(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }

                        lineNumber = 132;
                        if (persData.SpouseName != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = spouse.FullName.ToString().ToUpper(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }

                        //if (house.DateOfReservation.HasValue)
                        //{
                        //    cell = new McREAD.Utilities.CellInfo() { Text = Convert.ToDateTime(house.DateOfReservation).Date.ToShortDateString(), ColumnName = "E", RowIndex = lineNumber };
                        //    cells.Add(cell); cell = null;

                        //}
                        //if (house.ContactId > 0)
                        //{
                        //    Contact contact = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(house.ContactId));
                        //    cell = new McREAD.Utilities.CellInfo() { Text = contact.ContactName.ToString().ToUpper(), ColumnName = "G", RowIndex = lineNumber };
                        //    cells.Add(cell); cell = null;

                        //}
                        // house = null;
                        lineNumber = 117;
                        if (house.DateOfReservation != null)
                        {
                            //int day = Convert.ToDateTime(house.DateOfReservation).Day;
                            string dateasOrdinal = Convert.ToDateTime(house.DateOfReservation).DateAsOrdinal();
                            cell = new McREAD.Utilities.CellInfo() { Text = dateasOrdinal.ToString(), ColumnName = "H", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }


                    }
                }

                string destFile = Application.UserAppDataPath + "\\SalesContract - " + customer.FullNameWithMiddleName() + ".xlsx";
                string outputPath = Application.UserAppDataPath + "\\SalesContract - " + customer.FullNameWithMiddleName() + ".pdf";
                File.Copy(xlsxFile, destFile, true);
                File.SetAttributes(destFile, FileAttributes.Normal);

                McREAD.Utilities.CFunctions.FillWorksheet(destFile, cells);
                persData = null;
                Microsoft.Office.Interop.Excel.Application excelApplication;
                Microsoft.Office.Interop.Excel.Workbook excelWorkbook;
                // Create new instance of Excel
                excelApplication = new Microsoft.Office.Interop.Excel.Application();

                // Make the process invisible to the user
                excelApplication.ScreenUpdating = false;

                // Make the process silent
                excelApplication.DisplayAlerts = false;

                // Open the workbook that you wish to export to PDF
                excelWorkbook = excelApplication.Workbooks.Open(destFile);

                // If the workbook failed to open, stop, clean up, and bail out
                if (excelWorkbook == null)
                {
                    excelApplication.Quit();

                    excelApplication = null;
                    excelWorkbook = null;

                    //  return false;
                }

                var exportSuccessful = true;
                try
                {
                    // Call Excel's native export function (valid in Office 2007 and Office 2010, AFAIK)
                    excelWorkbook.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, outputPath);
                    // excelWorkbook.PrintPreview();
                }
                catch (System.Exception ex)
                {
                    // Mark the export as failed for the return value...
                    exportSuccessful = false;

                    // Do something with any exceptions here, if you wish...
                    // MessageBox.Show...        
                }
                finally
                {
                    // Close the workbook, quit the Excel, and clean up regardless of the results...
                    excelWorkbook.Close();
                    excelApplication.Quit();

                    excelApplication = null;
                    excelWorkbook = null;
                }

                // You can use the following method to automatically open the PDF after export if you wish
                // Make sure that the file actually exists first...
                if (System.IO.File.Exists(outputPath))
                {
                    System.Diagnostics.Process.Start(outputPath);
                    //  excelApplication.Quit();
                }
                // '~~> Printing the Excel Sheet
                // xlWorkSheet.PrintOut(From: 1, To: 1, Copies: 1, Collate: true);
            }
            catch (Exception err)
            {
                string userName = "";
                if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                {
                    userName = Enterprise.Controls.Globals.LoggedPersonnel.Username;
                    Enterprise.Controls.Globals.LogError(err, userName);
                }
                MessageBox.Show(err.Message);
            }
        }

        public static void GenerateSalesContract(int customerId, int HousingUnitId, string xlsxFile = null, Session session = null)
        {
            try
            {
                if (session == null)
                    session = new Session();

                Customer customer = (Customer)session.GetObjectByKey(typeof(Customer), customerId);


                Biodata persData;
                uint lineNumber = 0;
                persData = new Biodata(session);
                int resumeId = Convert.ToInt32(customer.ResumeId);
                ArrayList cells = new ArrayList();
                if (resumeId > 0)
                {
                    // customer = new Types.GeneratedTypes.XPO.Customer();
                    McREAD.Utilities.CellInfo cell;

                    persData = persData.Session.GetObjectByKey(persData.ClassInfo, resumeId) as Biodata;

                    McREAD.Utilities.CellInfo c1 = null;
                    //McREAD.Utilities.CellInfo c2 = null;
                    //McREAD.Utilities.CellInfo c3 = null;
                    lineNumber = 7;
                    if (customer.LastName != null)
                    {
                        c1 = new McREAD.Utilities.CellInfo { Text = customer.FullNameWithMiddleInitial().ToUpper(), ColumnName = "C", RowIndex = lineNumber }; cells.Add(c1);
                    }
                    lineNumber = 8;
                    Enterprise.Types.NameInfo spouse = null;
                    if (persData.SpouseName != null)
                    {
                        spouse = new Enterprise.Types.NameInfo();
                        spouse.LastName = persData.SpouseLastName;
                        spouse.FirstName = persData.SpouseFirstName;
                        spouse.MiddleName = persData.SpouseMiddleName;
                        spouse.NameSuffix = persData.SpouseNameSuffix;

                        cell = new McREAD.Utilities.CellInfo() { Text = spouse.FullName.ToString().ToUpper(), ColumnName = "C", RowIndex = lineNumber };
                        cells.Add(cell); cell = null;
                    }
                    ContactInfo contactInfo = new ContactInfo();
                    if (customer.ContactInfoId > 0)
                        contactInfo = contactInfo.Load(Convert.ToInt32(customer.ContactInfoId));
                    lineNumber = 9;

                    if (contactInfo != null)
                    {
                        if (contactInfo.Address1 != null)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Address1.ToString(), ColumnName = "A", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }
                    }

                    lineNumber = 32;
                    if (customer.HousingUnitId > 0)
                    {
                        housing.HousingUnit house = housing.HousingUnit.Load(HousingUnitId);
                        if (house.HouseModelId > 0)
                        {
                            housing.HouseModel houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));
                            cell = new McREAD.Utilities.CellInfo() { Text = houseModel.HouseModelName.ToString(), ColumnName = "B", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }



                        lineNumber = 48;
                        if (house.UnitPrice > 0)
                        {
                            string strPrice = McREAD.Utilities.CFunctions.changeToWords(house.UnitPrice.ToString(), pointString: "& ", endStr: "Pesos");
                            cell = new McREAD.Utilities.CellInfo() { Text = strPrice, ColumnName = "C", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                            cell = new McREAD.Utilities.CellInfo() { Text = house.UnitPrice.ToString("#,##0.##"), ColumnName = "C", RowIndex = ++lineNumber };
                            cells.Add(cell); cell = null;

                        }
                        lineNumber = 55;
                        if (house.ProcessingAmount > 0)
                        {
                            cell = new McREAD.Utilities.CellInfo() { Text = house.ProcessingAmount.ToString("#,##0"), ColumnName = "E", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;

                        }

                        //if (house.EquityAmount > 0)
                        //{
                        //    cell = new McREAD.Utilities.CellInfo() { Text = house.EquityAmount.ToString("#,##0"), ColumnName = "G", RowIndex = lineNumber };
                        //    cells.Add(cell); cell = null;

                        //}

                        if (house.DateOfReservation != null)
                        {
                            //int day = Convert.ToDateTime(house.DateOfReservation).Day;
                            string dateasOrdinal = Convert.ToDateTime(house.DateOfReservation).DateAsOrdinal();
                            cell = new McREAD.Utilities.CellInfo() { Text = dateasOrdinal.ToString(), ColumnName = "H", RowIndex = lineNumber };
                            cells.Add(cell); cell = null;
                        }


                    }
                }

                string destFile = Application.UserAppDataPath + "\\SalesContract - " + customer.FullNameWithMiddleName() + ".xlsx";
                string outputPath = Application.UserAppDataPath + "\\SalesContract - " + customer.FullNameWithMiddleName() + ".pdf";
                File.Copy(xlsxFile, destFile, true);
                File.SetAttributes(destFile, FileAttributes.Normal);

                McREAD.Utilities.CFunctions.FillWorksheet(destFile, cells);
                persData = null;
                Microsoft.Office.Interop.Excel.Application excelApplication;
                Microsoft.Office.Interop.Excel.Workbook excelWorkbook;
                // Create new instance of Excel
                excelApplication = new Microsoft.Office.Interop.Excel.Application();

                // Make the process invisible to the user
                excelApplication.ScreenUpdating = false;

                // Make the process silent
                excelApplication.DisplayAlerts = false;

                // Open the workbook that you wish to export to PDF
                excelWorkbook = excelApplication.Workbooks.Open(destFile);

                // If the workbook failed to open, stop, clean up, and bail out
                if (excelWorkbook == null)
                {
                    excelApplication.Quit();

                    excelApplication = null;
                    excelWorkbook = null;

                    //  return false;
                }

                var exportSuccessful = true;
                try
                {
                    // Call Excel's native export function (valid in Office 2007 and Office 2010, AFAIK)
                    excelWorkbook.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, outputPath);
                    // excelWorkbook.PrintPreview();
                }
                catch (System.Exception ex)
                {
                    // Mark the export as failed for the return value...
                    exportSuccessful = false;

                    // Do something with any exceptions here, if you wish...
                    // MessageBox.Show...        
                }
                finally
                {
                    // Close the workbook, quit the Excel, and clean up regardless of the results...
                    excelWorkbook.Close();
                    excelApplication.Quit();

                    excelApplication = null;
                    excelWorkbook = null;
                }

                // You can use the following method to automatically open the PDF after export if you wish
                // Make sure that the file actually exists first...
                if (System.IO.File.Exists(outputPath))
                {
                    System.Diagnostics.Process.Start(outputPath);
                    //  excelApplication.Quit();
                }
                // '~~> Printing the Excel Sheet
                // xlWorkSheet.PrintOut(From: 1, To: 1, Copies: 1, Collate: true);
            }
            catch (Exception err)
            {
                string userName = "";
                if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                {
                    userName = Enterprise.Controls.Globals.LoggedPersonnel.Username;
                    Enterprise.Controls.Globals.LogError(err, userName);
                }
                MessageBox.Show(err.Message);
            }
        }

        public static void MailMergeReservationContract(int customerId, int HousingUnitId, Object TemplateFile = null, Session session = null)
        {
            //OBJECT OF MISSING "NULL VALUE"
            try
            {
                if (session == null)
                    session = new Session();

                Object oMissing = System.Reflection.Missing.Value;

                Customer customer = (Customer)session.GetObjectByKey(typeof(Customer), customerId);

                if (TemplateFile == null)
                    if (Enterprise.Controls.Properties.Settings.Default.ReservationContractTemplateFilePath != null)
                        if (File.Exists(global::Enterprise.Controls.Properties.Settings.Default.ReservationContractTemplateFilePath.ToString()))
                            TemplateFile = global::Enterprise.Controls.Properties.Settings.Default.ReservationContractTemplateFilePath.ToString();
                        else
                        {
                            TemplateFile = McREAD.Utilities.VBFunctions.OpenFile("Source Reservation Contract Template", "Template Files|*.dotx").FileName;
                            Enterprise.Controls.Properties.Settings.Default.ReservationContractTemplateFilePath = TemplateFile.ToString();
                            Enterprise.Controls.Properties.Settings.Default.Save();
                        }



                Object oTemplatePath = (Object)TemplateFile;



                if (session == null)
                    session = new Session();

                Biodata persData;
                housing.HousingUnit house = null;
                housing.SubDivision subDivision = null;
                housing.HouseModel houseModel = null;
                ContactInfo customerContactInfo = null;
                Contact agentBroker = null;
                uint lineNumber = 0;
                persData = new Biodata(session);
                int resumeId = Convert.ToInt32(customer.ResumeId);
                if (resumeId > 0)
                {

                    persData = (Biodata)session.GetObjectByKey(typeof(Biodata), resumeId);
                    if (customer.ContactInfoId > 0)
                        customerContactInfo = (ContactInfo)session.GetObjectByKey(typeof(ContactInfo), Convert.ToInt32(customer.ContactInfoId));
                    if (customer.HousingUnitId > 0)
                        house = (housing.HousingUnit)session.GetObjectByKey(typeof(housing.HousingUnit), Convert.ToInt32(HousingUnitId));
                    if (house != null)
                    {
                        if (house.SubdivisionId > 0)
                            subDivision = (housing.SubDivision)session.GetObjectByKey(typeof(housing.SubDivision), Convert.ToInt32(house.SubdivisionId));
                        if (house.HouseModelId > 0)
                            houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));

                        if (house.ContactId > 0)
                            agentBroker = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(house.ContactId));
                    }

                    //ChangeTextInCell(oTemplatePath.ToString(), "this is a test");

                    Word.Application wordApp = new Word.Application();
                    Word.Document wordDoc = new Word.Document();

                    wordDoc = wordApp.Documents.Add(ref oTemplatePath, ref oMissing, ref oMissing, ref oMissing);

                    foreach (Word.Table tbl in wordDoc.Tables)
                    {

                        string header = tbl.Cell(1, 1).Range.Text;
                        if (header.Contains("999"))
                        {
                            decimal amount = house.EquityAmount - Convert.ToDecimal(house.EquityAmount * house.EquityPaymentTerm / 100);
                            tbl.Cell(1, 1).Range.Text = "";
                            tbl.Cell(1, 3).Range.Text = "PhP " + house.EquityInstallment.ToString("#,###.00");
                            if (house.EquityPaymentTerm != 0)
                            {
                                tbl.Cell(1, 4).Range.Text = "Per Month / " + house.EquityInterest.ToString() + "% Interest";
                                tbl.Cell(1, 2).Range.Text = house.EquityPaymentTerm.ToString() + " Months to pay";

                            }
                            if (house.EquityPaymentTerm == 0)
                            {
                                tbl.Cell(1, 3).Range.Text = "PhP " + house.TotalEquityAmount.ToString("#,###.00");
                                tbl.Cell(1, 2).Range.Text = " Spot Cash";
                                tbl.Cell(1, 4).Range.Text = "";
                            }
                            //string cellText1 = ;
                            //           string cellText2 = tbl.Cell(2, 2).Range.Text;
                            //           string cellText3 = tbl.Cell(3, 2).Range.Text;
                        }

                    }

                    foreach (Word.Field myMergeField in wordDoc.Fields)
                    {


                        Word.Range rngFieldCode = myMergeField.Code;

                        String fieldText = rngFieldCode.Text;



                        // ONLY GETTING THE MAILMERGE FIELDS

                        if (fieldText.StartsWith(" MERGEFIELD"))
                        {

                            // THE TEXT COMES IN THE FORMAT OF

                            // MERGEFIELD  MyFieldName  \\* MERGEFORMAT

                            // THIS HAS TO BE EDITED TO GET ONLY THE FIELDNAME "MyFieldName"

                            Int32 endMerge = fieldText.IndexOf("\\");

                            Int32 fieldNameLength = fieldText.Length - endMerge;

                            String fieldName = fieldText.Substring(11, endMerge - 11);

                            // GIVES THE FIELDNAMES AS THE USER HAD ENTERED IN .dot FILE

                            fieldName = fieldName.Trim();

                            // **** FIELD REPLACEMENT IMPLEMENTATION GOES HERE ****//

                            // THE PROGRAMMER CAN HAVE HIS OWN IMPLEMENTATIONS HERE

                            switch (fieldName)
                            {
                                case "ProjectName":
                                    if (subDivision != null)
                                    {
                                        myMergeField.Select(); wordApp.Selection.TypeText(subDivision.SubDivisionName);
                                    }
                                    break;
                                case "ProjectLocation":
                                    if (subDivision != null)
                                        if (subDivision.Address != null)
                                        {
                                            myMergeField.Select(); wordApp.Selection.TypeText(subDivision.Address.ToString());
                                        }
                                    break;
                                case "CustomerName":

                                    myMergeField.Select();
                                    wordApp.Selection.TypeText(customer.FullNameWithMiddleInitial().ToString().ToUpper());

                                    break;
                                case "BuyerAttyInFactName":
                                    myMergeField.Select();
                                    if (customer.ContactPerson != null)
                                        wordApp.Selection.TypeText(customer.ContactPerson.ToString().ToUpper());
                                    else
                                        wordApp.Selection.TypeText(" ");

                                    break;
                                case "CustomerAddress":

                                    myMergeField.Select();
                                    wordApp.Selection.TypeText(customerContactInfo.Address1.ToString());

                                    break;
                                case "CustomerPhone":
                                    myMergeField.Select();
                                    if (customerContactInfo.Phone != null)
                                    {
                                        wordApp.Selection.TypeText(customerContactInfo.Phone.ToString());
                                    }
                                    else
                                        wordApp.Selection.TypeText(" ");

                                    break;
                                case "CustomerTIN":
                                    myMergeField.Select();
                                    if (persData != null)
                                        if (persData.TIN != null)
                                            if (persData.TIN != "")
                                            {
                                                wordApp.Selection.TypeText(persData.TIN.ToString());
                                            }
                                            else
                                                wordApp.Selection.TypeText(" ");

                                    break;
                                case "BrokerName":
                                    myMergeField.Select();
                                    if (agentBroker != null)
                                    {
                                        wordApp.Selection.TypeText(agentBroker.ContactName.ToString().ToUpper());
                                    }
                                    else
                                        wordApp.Selection.TypeText(" ");

                                    break;
                                case "LotArea":
                                    if (house != null)
                                        if (house.LotArea != null)
                                        {
                                            myMergeField.Select();
                                            wordApp.Selection.TypeText(house.LotArea.ToString());
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");

                                    break;
                                case "BlockNo":
                                    myMergeField.Select();
                                    if (house != null)
                                        if (house.BlockNo != null)
                                        {
                                            wordApp.Selection.TypeText(house.BlockNo.ToString());
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    break;
                                case "LotNo":
                                    if (house != null)
                                        myMergeField.Select();
                                    if (house.LotNo != null)
                                    {
                                        wordApp.Selection.TypeText(house.LotNo.ToString());
                                    }
                                    else
                                        wordApp.Selection.TypeText(" ");
                                    break;
                                case "TitleNo":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.TitleNo != null)
                                            wordApp.Selection.TypeText(house.TitleNo.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "HouseModelName":
                                    if (houseModel != null)
                                    {
                                        myMergeField.Select();
                                        if (houseModel.HouseModelName != null)
                                            wordApp.Selection.TypeText(houseModel.HouseModelName.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "FloorArea":
                                    if (houseModel != null)
                                    {
                                        myMergeField.Select();
                                        if (houseModel.FloorArea != null)
                                            wordApp.Selection.TypeText(houseModel.FloorArea.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ContractPrice":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.UnitPrice != null)
                                            wordApp.Selection.TypeText(house.UnitPrice.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "Discount":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.DiscountAmount != null)
                                            wordApp.Selection.TypeText(house.DiscountAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ReservationFee":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ReservationAmount != null)
                                            wordApp.Selection.TypeText(house.ReservationAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ReserveFeeComment":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.IsAddOnReservationFee)
                                            wordApp.Selection.TypeText("/Add On");
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "FinancingScheme":
                                    if (house != null)
                                    {
                                        if (house.FinancingInstitutionCustomerId > 0)
                                        {
                                            myMergeField.Select();
                                            if (house.FinancingInstitutionCustomerId == customer.CustomerId)
                                                wordApp.Selection.TypeText("Self Financing");
                                            else
                                            {
                                                Customer FinancingCustomer = Customer.GetByCustomerId(Convert.ToInt32(house.FinancingInstitutionCustomerId));
                                                wordApp.Selection.TypeText(FinancingCustomer.CustomerName.ToString().Trim());
                                                FinancingCustomer = null;

                                            }
                                        }
                                        else
                                            wordApp.Selection.TypeText("  ");

                                    }
                                    else
                                        wordApp.Selection.TypeText("  ");

                                    break;
                                case "ProcessFeeComment":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.IsAddOnProcessingFee)
                                            wordApp.Selection.TypeText("/Add On");
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;

                                case "ProcessingFee":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ProcessingAmount != null)
                                            wordApp.Selection.TypeText(house.ProcessingAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "LoanableAmount":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.LoanAmount != null)
                                            wordApp.Selection.TypeText(house.LoanAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ExcessLotAmount":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ExcessLotAmount != null)
                                            wordApp.Selection.TypeText(house.ExcessLotAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "CornerLotFee":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.CornerLotFee != null)
                                            wordApp.Selection.TypeText(house.CornerLotFee.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "EquityAmount":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                            wordApp.Selection.TypeText(house.EquityAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "SpotCash":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = house.EquityAmount - Convert.ToDecimal(house.EquityAmount * 3 / 100);
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "6MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount) / 6;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "12MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount + Convert.ToDecimal(house.EquityAmount * 12 / 100)) / 12;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "18MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount + Convert.ToDecimal(house.EquityAmount * 16 / 100)) / 18;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "24MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount + Convert.ToDecimal(house.EquityAmount * 18 / 100)) / 24;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "TotalContractPrice":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.UnitPrice != null)
                                            wordApp.Selection.TypeText(house.UnitPrice.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "TotalContractPriceInWords":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.UnitPrice != null)
                                            wordApp.Selection.TypeText(house.UnitPrice.ToString().ToWords().ToUpper());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "Witness1":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ReservationContractWitness1 != null)
                                            wordApp.Selection.TypeText(Convert.ToString(house.ReservationContractWitness1));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "Witness2":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ReservationContractWitness2 != null)
                                            wordApp.Selection.TypeText(Convert.ToString(house.ReservationContractWitness2));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ContractDateAsOrdinal":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.UnitPrice != null)
                                            wordApp.Selection.TypeText(Convert.ToDateTime(house.DateOfReservation).DateAsOrdinal().ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;

                                case "ReservationDayAsOrdinal":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.DateOfReservation != null)
                                            wordApp.Selection.TypeText(Convert.ToDateTime(house.DateOfReservation).Day.Ordinal().ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ReservationMonthYear":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.DateOfReservation != null)
                                            wordApp.Selection.TypeText(Convert.ToDateTime(house.DateOfReservation).DateAsMonthYearPart().ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                            }


                        }

                    }
                    string destFile = Application.UserAppDataPath + "\\ReservationContract - " + customer.FullNameWithMiddleName() + ".docx";
                    string outputPath = Application.UserAppDataPath + "\\ReservationContract - " + customer.FullNameWithMiddleName() + ".pdf";
                    // File.Copy(xlsxFile, destFile, true);
                    //File.SetAttributes(destFile, FileAttributes.Normal);

                    wordDoc.SaveAs(destFile);
                    // wordApp.Documents.Open("myFile.doc");
                    //wordApp.Application.Quit();
                    var exportSuccessful = true;
                    try
                    {

                        wordDoc.ExportAsFixedFormat(outputPath, Word.WdExportFormat.wdExportFormatPDF);
                        // excelWorkbook.PrintPreview();
                    }
                    catch (System.Exception ex)
                    {
                        // Mark the export as failed for the return value...
                        exportSuccessful = false;

                        // Do something with any exceptions here, if you wish...
                        // MessageBox.Show...        
                    }
                    finally
                    {
                        // Close the workbook, quit the Excel, and clean up regardless of the results...
                        wordDoc.Close();
                        wordApp.Quit();

                        wordDoc = null;
                        wordApp = null;
                    }

                    // You can use the following method to automatically open the PDF after export if you wish
                    // Make sure that the file actually exists first...
                    if (System.IO.File.Exists(destFile))
                    {
                        System.Diagnostics.Process.Start(destFile);
                        //  excelApplication.Quit();
                    }
                }


            }

            catch (Exception err)
            {
                string userName = "";
                if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                {
                    userName = Enterprise.Controls.Globals.LoggedPersonnel.Username;
                    Enterprise.Controls.Globals.LogError(err, userName);
                }
                MessageBox.Show(err.Message);

            }

        }
        public static void MailMergeSalesContract(int customerId, int HousingUnitId, Object TemplateFile = null, Session session = null)
        {
            //OBJECT OF MISSING "NULL VALUE"
            try
            {
                if (session == null)
                    session = new Session();

                Object oMissing = System.Reflection.Missing.Value;

                Customer customer = (Customer)session.GetObjectByKey(typeof(Customer), customerId);

                if (TemplateFile == null)
                    if (Enterprise.Controls.Properties.Settings.Default.SalesContractTemplateFilePath != null)
                        if (File.Exists(global::Enterprise.Controls.Properties.Settings.Default.SalesContractTemplateFilePath.ToString()))
                            TemplateFile = global::Enterprise.Controls.Properties.Settings.Default.SalesContractTemplateFilePath.ToString();
                        else
                        {
                            TemplateFile = McREAD.Utilities.VBFunctions.OpenFile("Source House and Lot Sales Contract Template", "Template Files|*.dotx").FileName;
                            Enterprise.Controls.Properties.Settings.Default.SalesContractTemplateFilePath = TemplateFile.ToString();
                            Enterprise.Controls.Properties.Settings.Default.Save();
                        }


                Object oTemplatePath = (Object)TemplateFile;

                if (session == null)
                    session = new Session();

                Biodata persData;
                housing.HousingUnit house = null;
                housing.SubDivision subDivision = null;
                housing.HouseModel houseModel = null;
                ContactInfo customerContactInfo = null;
                Contact agentBroker = null;
                uint lineNumber = 0;
                //persData = new Biodata(session);
                int resumeId = Convert.ToInt32(customer.ResumeId);
                if (resumeId > 0)
                {

                    persData = (Biodata)session.GetObjectByKey(typeof(Biodata), resumeId);
                    if (customer.ContactInfoId > 0)
                        customerContactInfo = (ContactInfo)session.GetObjectByKey(typeof(ContactInfo), Convert.ToInt32(customer.ContactInfoId));
                    if (customer.HousingUnitId > 0)
                        house = (housing.HousingUnit)session.GetObjectByKey(typeof(housing.HousingUnit), Convert.ToInt32(HousingUnitId));
                    if (house != null)
                    {
                        if (house.SubdivisionId > 0)
                            subDivision = (housing.SubDivision)session.GetObjectByKey(typeof(housing.SubDivision), Convert.ToInt32(house.SubdivisionId));
                        if (house.HouseModelId > 0)
                            houseModel = (housing.HouseModel)session.GetObjectByKey(typeof(housing.HouseModel), Convert.ToInt32(house.HouseModelId));

                        if (house.ContactId > 0)
                            agentBroker = (Contact)session.GetObjectByKey(typeof(Contact), Convert.ToInt32(house.ContactId));
                        if (house.PlaceOfContract == "")
                            house.PlaceOfContract = "";
                        if (house.PlaceOfLitigation == "")
                            house.PlaceOfLitigation = " ";
                    }
                    Word.Application wordApp = new Word.Application();
                    Word.Document wordDoc = new Word.Document();

                    wordDoc = wordApp.Documents.Add(ref oTemplatePath, ref oMissing, ref oMissing, ref oMissing);


                    foreach (Word.Table tbl in wordDoc.Tables)
                    {

                        string header = tbl.Cell(1, 1).Range.Text;
                        if (header.Contains("xx"))
                        {
                            tbl.Cell(1, 1).Range.Text = "";
                            if (customer.ContactPerson != null)
                            {

                                tbl.Cell(3, 2).Range.Text = "Attorney-In-Fact";
                            }
                            else
                                if (persData.CivilStatus == 'S')
                            {
                                tbl.Cell(2, 2).Range.Text = "";
                                tbl.Cell(3, 2).Range.Text = "";
                            }

                        }
                    }


                    foreach (Word.Field myMergeField in wordDoc.Fields)
                    {


                        Word.Range rngFieldCode = myMergeField.Code;

                        String fieldText = rngFieldCode.Text;



                        // ONLY GETTING THE MAILMERGE FIELDS

                        if (fieldText.StartsWith(" MERGEFIELD"))
                        {

                            // THE TEXT COMES IN THE FORMAT OF

                            // MERGEFIELD  MyFieldName  \\* MERGEFORMAT

                            // THIS HAS TO BE EDITED TO GET ONLY THE FIELDNAME "MyFieldName"

                            Int32 endMerge = fieldText.IndexOf("\\");

                            Int32 fieldNameLength = fieldText.Length - endMerge;

                            String fieldName = fieldText.Substring(11, endMerge - 11);

                            // GIVES THE FIELDNAMES AS THE USER HAD ENTERED IN .dot FILE

                            fieldName = fieldName.Trim();

                            // **** FIELD REPLACEMENT IMPLEMENTATION GOES HERE ****//

                            // THE PROGRAMMER CAN HAVE HIS OWN IMPLEMENTATIONS HERE

                            switch (fieldName)
                            {
                                case "ProjectName":
                                    if (subDivision != null)
                                    {
                                        myMergeField.Select(); wordApp.Selection.TypeText(subDivision.SubDivisionName);
                                    }
                                    break;
                                case "ProjectLocation":
                                    if (subDivision != null)
                                        if (subDivision.Address != null)
                                        {
                                            myMergeField.Select(); wordApp.Selection.TypeText(subDivision.Address.ToString());
                                        }
                                    break;
                                case "CustomerName":

                                    myMergeField.Select();
                                    wordApp.Selection.TypeText(customer.FullNameWithMiddleInitial().ToString().ToUpper());

                                    break;
                                case "BuyerAttyInFactName":
                                    myMergeField.Select();
                                    if (customer.ContactPerson != null)
                                        wordApp.Selection.TypeText(customer.ContactPerson.ToString().ToUpper());
                                    else
                                        wordApp.Selection.TypeText(" ");

                                    break;
                                case "CustomerAddress":

                                    myMergeField.Select();
                                    wordApp.Selection.TypeText(customerContactInfo.Address1.ToString());

                                    break;
                                case "MailNoticeAddress":

                                    myMergeField.Select();
                                    wordApp.Selection.TypeText(customerContactInfo.Address1.ToString());

                                    break;
                                case "CustomerPhone":
                                    myMergeField.Select();
                                    if (customerContactInfo.Phone != null)
                                    {
                                        wordApp.Selection.TypeText(customerContactInfo.Phone.ToString());
                                    }
                                    else
                                        wordApp.Selection.TypeText(" ");
                                    break;
                                case "CustomerTIN":
                                    myMergeField.Select();
                                    if (persData != null)
                                        if (persData.TIN != null)
                                        {
                                            wordApp.Selection.TypeText(persData.TIN.ToString());
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    break;
                                case "SpouseName":
                                    myMergeField.Select();
                                    if (persData != null)
                                        if (persData.SpouseName != null)
                                            if (persData.CivilStatus == 'M')
                                                wordApp.Selection.TypeText(persData.SpouseName.ToString());
                                            else
                                                wordApp.Selection.TypeText(" ");
                                    break;
                                case "ContactPerson":
                                    myMergeField.Select();
                                    if (customer.ContactPerson != null)
                                        wordApp.Selection.TypeText(customer.ContactPerson.ToString());
                                    else
                                        if (persData != null)
                                        if (persData.SpouseName != null)
                                            if (persData.CivilStatus == 'M')
                                                wordApp.Selection.TypeText(persData.SpouseName.ToString());
                                            else
                                                wordApp.Selection.TypeText(" ");
                                    break;
                                case "MaritalStatus":
                                    myMergeField.Select();
                                    if (persData != null)
                                        if (persData.CivilStatus != null)
                                        {
                                            if (persData.CivilStatus == 'S')
                                                wordApp.Selection.TypeText("single");
                                            else if (persData.CivilStatus == 'M')
                                                wordApp.Selection.TypeText("married to");
                                            else if (persData.CivilStatus == 'W')
                                                wordApp.Selection.TypeText("widow");
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    break;
                                case "BrokerName":
                                    myMergeField.Select();
                                    if (agentBroker != null)
                                    {
                                        wordApp.Selection.TypeText(agentBroker.ContactName.ToString().ToUpper());
                                    }
                                    else
                                        wordApp.Selection.TypeText(" ");

                                    break;
                                case "LotArea":
                                    if (house != null)
                                        if (house.LotArea != null)
                                        {
                                            myMergeField.Select();
                                            wordApp.Selection.TypeText(house.LotArea.ToString());
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");

                                    break;
                                case "BlockNo":
                                    myMergeField.Select();
                                    if (house != null)
                                        if (house.BlockNo != null)
                                        {
                                            wordApp.Selection.TypeText(house.BlockNo.ToString());
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    break;
                                case "LotNo":
                                    if (house != null)
                                        myMergeField.Select();
                                    if (house.LotNo != null)
                                    {
                                        wordApp.Selection.TypeText(house.LotNo.ToString());
                                    }
                                    else
                                        wordApp.Selection.TypeText(" ");
                                    break;
                                case "LotTitleNo":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.TitleNo != null)
                                            wordApp.Selection.TypeText(house.TitleNo.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "DesignName":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.DesignName != null)
                                            wordApp.Selection.TypeText(house.DesignName.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "HouseModelName":
                                    if (houseModel != null)
                                    {
                                        myMergeField.Select();
                                        if (houseModel.HouseModelName != null)
                                            wordApp.Selection.TypeText(houseModel.HouseModelName.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "FloorArea":
                                    if (houseModel != null)
                                    {
                                        myMergeField.Select();
                                        if (houseModel.FloorArea != null)
                                            wordApp.Selection.TypeText(houseModel.FloorArea.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "Period":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.GracePeriod != null)
                                            wordApp.Selection.TypeText(house.GracePeriod.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "PlaceOfContract":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.PlaceOfContract != null)
                                            wordApp.Selection.TypeText(house.PlaceOfContract.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "PlaceOfLitigation":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.PlaceOfLitigation != null)
                                            wordApp.Selection.TypeText(house.PlaceOfLitigation.ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ContractPrice":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.UnitPrice != null)
                                            wordApp.Selection.TypeText(house.UnitPrice.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ReservationFee":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ReservationAmount != null)
                                            wordApp.Selection.TypeText(house.ReservationAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ReserveFeeComment":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.IsAddOnReservationFee)
                                            wordApp.Selection.TypeText("/Add On");
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ProcessFeeComment":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.IsAddOnProcessingFee)
                                            wordApp.Selection.TypeText("/Add On");
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;

                                case "ProcessingFee":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ProcessingAmount != null)
                                            wordApp.Selection.TypeText(house.ProcessingAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "EquityAmount":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                            wordApp.Selection.TypeText(house.EquityAmount.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "SpotCash":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = house.EquityAmount - Convert.ToDecimal(house.EquityAmount * 3 / 100);
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "6MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount) / 6;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "12MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount + Convert.ToDecimal(house.EquityAmount * 12 / 100)) / 12;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "18MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount + Convert.ToDecimal(house.EquityAmount * 16 / 100)) / 18;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "24MonthTerm":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.EquityAmount != null)
                                        {
                                            decimal amount = 0;
                                            amount = (house.EquityAmount + Convert.ToDecimal(house.EquityAmount * 18 / 100)) / 24;
                                            wordApp.Selection.TypeText(amount.ToString("#,##0.00"));
                                        }
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "TotalContractPrice":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.UnitPrice != null)
                                            wordApp.Selection.TypeText(house.UnitPrice.ToString("#,##0.00"));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "TotalContractPriceInWords":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.UnitPrice != null)
                                            wordApp.Selection.TypeText(house.UnitPrice.ToString().ToWords().ToUpper());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "Witness1":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.SalesContractWitness1 != null)
                                            wordApp.Selection.TypeText(Convert.ToString(house.SalesContractWitness1));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "Witness2":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.SalesContractWitness2 != null)
                                            wordApp.Selection.TypeText(Convert.ToString(house.SalesContractWitness2));
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ContractDateAsOrdinal":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.SalesContractDate != null)
                                            wordApp.Selection.TypeText(Convert.ToDateTime(house.SalesContractDate).DateAsOrdinal().ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ProjectStartDate":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ProjectStartDate != null)
                                            wordApp.Selection.TypeText(Convert.ToDateTime(house.ProjectStartDate).Date.ToLongDateString().ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ProjectDuration":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.ProjectDuration != null)
                                            wordApp.Selection.TypeText(Convert.ToInt32(house.ProjectDuration).ToString() + " days");
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ContractDayAsOrdinal":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.SalesContractDate != null)
                                            wordApp.Selection.TypeText(Convert.ToDateTime(house.SalesContractDate).Day.Ordinal().ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                                case "ContractMonthYear":
                                    if (house != null)
                                    {
                                        myMergeField.Select();
                                        if (house.SalesContractDate != null)
                                            wordApp.Selection.TypeText(Convert.ToDateTime(house.SalesContractDate).DateAsMonthYearPart().ToString());
                                        else
                                            wordApp.Selection.TypeText(" ");
                                    }
                                    break;
                            }


                        }

                    }
                    string destFile = Application.UserAppDataPath + "\\HouseAndLotPurchaseAgreement - " + customer.FullNameWithMiddleName() + ".docx";
                    string outputPath = Application.UserAppDataPath + "\\HouseAndLotPurchaseAgreement - " + customer.FullNameWithMiddleName() + ".pdf";
                    // File.Copy(xlsxFile, destFile, true);
                    //File.SetAttributes(destFile, FileAttributes.Normal);

                    wordDoc.SaveAs(destFile);
                    // wordApp.Documents.Open("myFile.doc");
                    //wordApp.Application.Quit();
                    var exportSuccessful = true;
                    try
                    {

                        wordDoc.ExportAsFixedFormat(outputPath, Word.WdExportFormat.wdExportFormatPDF);
                        // excelWorkbook.PrintPreview();
                    }
                    catch (System.Exception ex)
                    {
                        // Mark the export as failed for the return value...
                        exportSuccessful = false;

                        // Do something with any exceptions here, if you wish...
                        // MessageBox.Show...        
                    }
                    finally
                    {
                        // Close the workbook, quit the Excel, and clean up regardless of the results...
                        wordDoc.Close();
                        wordApp.Quit();

                        wordDoc = null;
                        wordApp = null;
                    }

                    // You can use the following method to automatically open the PDF after export if you wish
                    // Make sure that the file actually exists first...
                    if (System.IO.File.Exists(destFile))
                    {
                        System.Diagnostics.Process.Start(destFile);
                        //  excelApplication.Quit();
                    }
                }


            }

            catch (Exception err)
            {
                string userName = "";
                if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                {
                    userName = Enterprise.Controls.Globals.LoggedPersonnel.Username;
                    Enterprise.Controls.Globals.LogError(err, userName);
                }
                MessageBox.Show(err.Message);

            }

        }
        //public static void ChangeTextInCell(string filepath, string txt)
        //{
        //    // Use the file name and path passed in as an argument to 
        //    // open an existing document.            
        //    using (WordprocessingDocument doc =
        //        WordprocessingDocument.Open(filepath, true))
        //    {
        //        // Find the first table in the document.
        //        Table table =
        //            doc.MainDocumentPart.Document.Body.Elements<Table>().Last(); // First();

        //        // Find the second row in the table.
        //        TableRow row = table.Elements<TableRow>().ElementAt(1);

        //        // Find the third cell in the row.
        //        TableCell cell = row.Elements<TableCell>().ElementAt(2);

        //        // Find the first paragraph in the table cell.
        //        Paragraph p = cell.Elements<Paragraph>().First();

        //        // Find the first run in the paragraph.
        //        Run r = p.Elements<Run>().First();

        //        // Set the text for the run.
        //        Text t = r.Elements<Text>().First();
        //        t.Text = txt;
        //    }
        //}
        private void spinEditTermsOfPayment_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {
            if (Convert.ToDouble(this.calcEditEquityAmount.EditValue) > 0)
            {
                computeInstallment();
            }
        }
        private void computeInstallment()
        {
            double instAmount = 0;
            if (Convert.ToDouble(this.spinEditEquityInterest.EditValue) > 0 && Convert.ToDouble(this.spinEditTermsOfPayment.EditValue) > 0)
                this.calcEdittoBePaidAmount.EditValue = MoreFunctions.ComputeInterestCompounded(Convert.ToDouble(this.calcEditEquityAmount.EditValue) - Convert.ToDouble(this.calcEditDiscount.EditValue), Convert.ToDecimal(this.spinEditEquityInterest.EditValue), Convert.ToDouble(this.spinEditTermsOfPayment.EditValue), ref instAmount);
            else if (Convert.ToDouble(this.spinEditEquityInterest.EditValue) == 0 && Convert.ToDouble(this.spinEditTermsOfPayment.EditValue) > 0)
            {
                this.calcEdittoBePaidAmount.EditValue = Convert.ToDouble(this.calcEditEquityAmount.EditValue) - Convert.ToDouble(this.calcEditDiscount.EditValue);
                instAmount = (double)this.calcEdittoBePaidAmount.EditValue / Convert.ToDouble(this.spinEditTermsOfPayment.EditValue);

            }


            //    this.calcEdittoBePaidAmount.EditValue = Convert.ToDouble(this.calcEditEquityAmount.EditValue) + (Convert.ToDouble(this.calcEditEquityAmount.EditValue) * Convert.ToDouble() / 100);
            else
                this.calcEdittoBePaidAmount.EditValue = Convert.ToDouble(this.calcEditEquityAmount.EditValue) - Convert.ToDouble(this.calcEditDiscount.EditValue);

            double intAmount = Convert.ToDouble(this.calcEdittoBePaidAmount.EditValue) / Convert.ToDouble(this.spinEditTermsOfPayment.EditValue);
            if (Convert.ToInt32(this.spinEditTermsOfPayment.EditValue) == 0)
                this.calcEditInstallmentAmount.EditValue = 0;
            else
                this.calcEditInstallmentAmount.EditValue = instAmount;
        }
        private void spinEditEquityInterest_EditValueChanged(object sender, EventArgs e)
        {
            computeInstallment();

        }
        private void checkEditIsReservationFeeAddOn_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                ComputeAddOn();
                ComputeEquity();
                computeInstallment();
            }
        }
        private void ComputeAddOn(bool IncludeEquity = true)
        {
            double totalPrice = Convert.ToDouble(this.calcEditPackagePrice.EditValue);

            double equityAmount = Convert.ToDouble(this.calcEditPackagePrice.EditValue) - Convert.ToDouble(this.calcEditLoanAmount.EditValue);

            //if (Convert.ToInt32(this.radioGroupPaymentMethod.EditValue) != 3)
            //    equityAmount -= Convert.ToDouble(this.calcEditDiscount.EditValue);
            //else
            //    totalPrice -= Convert.ToDouble(this.calcEditDiscount.EditValue);

            double totalAddOn = 0;

            if (this.checkEditIsReservationFeeAddOn.Checked)
                totalAddOn += Convert.ToDouble(this.calcEditReservedAmount.EditValue);
            if (this.checkEditProcessingFeeIsAddOn.Checked)
                totalAddOn += Convert.ToDouble(this.calcEditProcessingAmount.EditValue);

            totalAddOn += Convert.ToDouble(this.calcEditExcessLotAmount.EditValue);
            totalAddOn += Convert.ToDouble(this.calcEditCornerLotFee.EditValue);

            if (IncludeEquity)
                this.calcEditEquityAmount.EditValue = equityAmount + totalAddOn;
            else
                this.calcEditEquityAmount.EditValue = 0;

            this.calcEditTotalContractPrice.EditValue = totalPrice + totalAddOn;

        }
        private void checkEditProcessingFeeIsAddOn_CheckedChanged(object sender, EventArgs e)
        {
            ComputeAddOn();
            ComputeEquity();
            computeInstallment();

        }
        private void radioGroupPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(this.radioGroupPaymentMethod.EditValue) == 1)
            {
                this.radioGroupMonthsToPay.Enabled = true;
                this.spinEditEquityInterest.Enabled = true;
                this.spinEditTermsOfPayment.Enabled = true;
                this.layoutControlItemLoanAmount.Enabled = true;
                this.layoutControlItemPaymentTerm.Enabled = true;
                this.radioGroupMonthsToPay.EditValue = 0;
                //computeInstallment();

            }
            if (Convert.ToInt32(this.radioGroupPaymentMethod.EditValue) == 2)
            {
                this.radioGroupMonthsToPay.EditValue = null;
                this.radioGroupMonthsToPay.Enabled = true;
                this.spinEditEquityInterest.Enabled = true;
                this.spinEditEquityInterest.EditValue = 0;
                this.spinEditTermsOfPayment.Enabled = false;
                this.layoutControlItemLoanAmount.Enabled = true;
                this.layoutControlItemPaymentTerm.Enabled = false;
                //this.radioGroupMonthsToPay.EditValue = 0;
                this.spinEditTermsOfPayment.EditValue = 0;
                this.calcEditInstallmentAmount.EditValue = 0;

            }
            else if (Convert.ToInt32(this.radioGroupPaymentMethod.EditValue) == 3)
            {
                this.radioGroupMonthsToPay.EditValue = null;
                this.calcEdittoBePaidAmount.EditValue = this.calcEditTotalContractPrice.EditValue;
                this.calcEditLoanAmount.EditValue = 0;
                this.spinEditEquityInterest.EditValue = 0;
                this.layoutControlItemLoanAmount.Enabled = false;
                this.layoutControlItemPaymentTerm.Enabled = false;
                this.radioGroupMonthsToPay.EditValue = null;
                this.calcEditInstallmentAmount.EditValue = 0;
                this.spinEditTermsOfPayment.EditValue = 0;
                this.calcEditEquityAmount.EditValue = 0;
                this.layoutControlItemEquity.Enabled = false;
                ComputeAddOn(false);
            }
            // ComputeAddOn();

        }
        private void radioGroupMonthsToPay_EditValueChanged(object sender, EventArgs e)
        {
            if (this.radioGroupMonthsToPay.EditValue != null)
                switch (this.radioGroupMonthsToPay.EditValue.ToString())
                {
                    case "0":
                        this.spinEditTermsOfPayment.EditValue = 6;
                        this.spinEditEquityInterest.EditValue = 0;
                        break;
                    case "12":
                        this.spinEditTermsOfPayment.EditValue = 12;
                        this.spinEditEquityInterest.EditValue = 12;
                        break;
                    case "16":
                        this.spinEditTermsOfPayment.EditValue = 18;
                        this.spinEditEquityInterest.EditValue = 16;
                        break;
                    case "18":
                        this.spinEditTermsOfPayment.EditValue = 24;
                        this.spinEditEquityInterest.EditValue = 18;
                        break;
                }
        }
        private void calcEditDiscount_EditValueChanged(object sender, EventArgs e)
        {
            ComputeAddOn();
            ComputeEquity();
            computeInstallment();
        }
        private void radioGroupPaymentMethod_EditValueChanged(object sender, EventArgs e)
        {
            ComputeAddOn();
            ComputeEquity();
            computeInstallment();
        }
        private void calcEditExcessLotAmount_EditValueChanged(object sender, EventArgs e)
        {
            ComputeAddOn();
            ComputeEquity();
            computeInstallment();
        }
    
        private bool IsPhotoChanged = false;
        private bool IsInit = true;
        private void pictureEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (!IsInit)
                IsPhotoChanged = true;

        }

        private void xctlContactInfoApplicant_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton_BankDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete?", "Delete Bank Information", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DataViewRecord dvr = (DataViewRecord)this.gridViewPersonalBankInfo.GetFocusedRow();
                new Session().ExecuteNonQuery("Delete FROM PersonalBankInfo where PersonalBankInfoId=" + dvr["PersonalBankInfoId"].ToString());
                LoadBankInfo(Convert.ToInt32(persData.ResumeID));
                dvr = null;
            }
        }
   
        
        private void gridControlPersonalBankInfo_Click(object sender, EventArgs e)
        {

        }

        private void simpleButtonBankEdit_Click(object sender, EventArgs e)
        {



            DataViewRecord dvr = (DataViewRecord)this.gridViewPersonalBankInfo.GetFocusedRow();
            PersonalBankInfo bank = (PersonalBankInfo)new Session().GetObjectByKey(typeof(PersonalBankInfo), Convert.ToInt32(dvr["PersonalBankInfoId"]));

            xdlgBank xdlg = new xdlgBank();
            xdlg.IsSaveUponSavings = false;
            xdlg.formAlias = "PersonalBankInfo";
            xdlg.RestoreLayout();

            xdlg.BankInfo = new Bank();
            xdlg.BankInfo.BankName = bank.BankName;
            xdlg.BankInfo.BankBranch = bank.BankBranch;
            xdlg.BankInfo.AccountType = bank.AccountType;
            xdlg.BankInfo.AccountNumber = bank.AccountNo;
            xdlg.LoadControls();
            xdlg.ShowDialog();
            if (xdlg.DialogResult == DialogResult.OK)
            {
                bank.BankBranch = xdlg.BankInfo.BankBranch;
                bank.BankName = xdlg.BankInfo.BankName;
                bank.AccountType = xdlg.BankInfo.AccountType;
                bank.AccountNo = xdlg.BankInfo.AccountNumber;

                //bank.ResumeId = Convert.ToInt32(customer.ResumeId);
                bank.Save();
                LoadBankInfo(Convert.ToInt32(persData.ResumeID));
            }
            bank = null;
            xdlg = null;
            dvr = null;
        }

        private void simpleButtonBankAdd_Click(object sender, EventArgs e)
        {
            xdlgBank xdlg = new xdlgBank();
            xdlg.formAlias = "PersonalBankInfo";
            xdlg.IsSaveUponSavings = false;
            xdlg.RestoreLayout();
            xdlg.ShowDialog();
            if (xdlg.DialogResult == DialogResult.OK)
            {

                Customer customer = (Customer)new Session().GetObjectByKey(typeof(Customer), CustomerId);


                PersonalBankInfo bank = new PersonalBankInfo(XpoDefault.Session);
                bank.BankName = xdlg.BankInfo.BankName;
                bank.BankBranch = xdlg.BankInfo.BankBranch;
                bank.AccountType = xdlg.BankInfo.AccountType;
                bank.AccountNo = xdlg.BankInfo.AccountNumber;
                bank.ResumeId = Convert.ToInt32(customer.ResumeId);
                bank.Save();
                LoadBankInfo(Convert.ToInt32(customer.ResumeId));

                bank = null;
            }
            xdlg = null;

        }

        private void calcEditCornerLotFee_EditValueChanged(object sender, EventArgs e)
        {
            ComputeAddOn();
            ComputeEquity();
            computeInstallment();
        }

        public void SetHousingApp(bool IsEnabled)
        {
            this.layoutControlGroupHouseInfo.Enabled = IsEnabled;
        }
    }
}
