using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.Generated.XPO.PersonalData;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Controls
{
    public partial class xctlPersonalInfo : DevExpress.XtraEditors.XtraUserControl
    {
        private Nullable<int> _ResumeId;
        private Nullable<int> _PersonnelId;
        private Nullable<int> _ContactId;
        private Nullable<int> _CustomerId;
        protected Biodata persData;
        private Dependent dep1;
        private Dependent dep2;
        private Dependent dep3;
        private Dependent dep4;
        private Dependent dep5;

        public xctlPersonalInfo()
        {
            InitializeComponent();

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

     //   private McREAD.Utilities.CFunctions fnc = new McREAD.Utilities.CFunctions();
        private void xctlPersonalInfo_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.subDivisionTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.houseModelTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.contactViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.subDivisionTableAdapter.Fill(this.enterpriseDataset.SubDivision);
                this.houseModelTableAdapter.Fill(this.enterpriseDataset.HouseModel);
                this.contactViewTableAdapter.Fill(this.enterpriseDataset.ContactView);
                RestoreLayout();
            }
        }
        public void RestoreLayout()
        {
            
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlPageBasicInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlPageEmploymentInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlPageSpouseInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlCharacterReference, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, ref this.layoutControlParentInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridViewPersonalBankInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xctlContactInfoPersonnel.RestoreLayout(this.Name);
            this.xctlContactInfoEmployer.RestoreLayout(this.Name);
            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.RestoreLayout(this.Name);
            this.xctlNameInfoPersonnel.RestoreLayout(this.Name);
            this.xctlNameInfoFather.RestoreLayout(this.Name);
            this.xctlNameInfoMother.RestoreLayout(this.Name);
            this.xctlNameInfoSpouse.RestoreLayout(this.Name);
        }

     

        private Enterprise.Types.GeneratedTypes.XPO.Customer customer;

         private Enterprise.Types.GeneratedTypes.XPO.Personnel personnel;

        public void SetPersonnel()
        {
            if (PersonnelId != null)
            {
                personnel = Personnel.GetByPersonnelId((int)PersonnelId);
                DisplayPersonnel(personnel.PersonnelId);
            }
        }

        //public void SaveCustomer(int customerId)
        //{
        //    if (persData == null)
        //    {
        //        persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
        //    }
        //    customer = new Types.GeneratedTypes.XPO.Customer();
        //    customer = customer.Load(customerId);

        //    persData.CustomerId = customerId;
        //    persData.ContactId = ContactId;
        //    persData.PersonnelId = PersonnelId;
        //    this.xctlContactInfoApplicant.SaveContactInfo();
        //    if (this.xctlContactInfoApplicant.contactInfo != null)
        //    {
        //        persData.ContactInfoId = this.xctlContactInfoApplicant.contactInfo.ContactInfoId;
        //        customer.ContactInfoId = persData.ContactInfoId;
        //        customer.Save();
        //    }
        //    this.xctlContactInfoEmployer.SaveContactInfo();
        //    if (this.xctlContactInfoEmployer.contactInfo != null)
        //        persData.EmployerBusinessContactInfoId = this.xctlContactInfoEmployer.contactInfo.ContactInfoId;

        //    this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.SaveContactInfo();
        //    if (this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo != null)
        //        persData.EmployerBusinessContactInfoId = this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo.ContactInfoId;

        //    //persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
        //    persData.LastName = this.xctlNameInfoApplicant.LastName;
        //    persData.FirstName = this.xctlNameInfoApplicant.FirstName;
        //    persData.MiddleName = this.xctlNameInfoApplicant.MiddleName;
        //    persData.Suffix = this.xctlNameInfoApplicant.NameSuffix;

        //    persData.Sex = Convert.ToChar(this.radioGroupSex.EditValue);
        //    persData.CivilStatus = Convert.ToChar(this.radioGroupCivilStatus.EditValue);
        //    persData.Citizenship = Convert.ToString(this.textEditCitizenship.EditValue);
        //    persData.ResidenceDuration = Convert.ToDouble(this.spinEditYearsOfStay.EditValue);
        //    if (this.dateEditBirthDate.EditValue != null)
        //        persData.Birthdate = Convert.ToDateTime(this.dateEditBirthDate.EditValue);
        //   persData.BirthPlace =Convert.ToString(this.textEditBirthPlace.EditValue) ;
          
        //    if (this.dateEditCTCIssueDate.EditValue != null)
        //        persData.CTCIssueDate = Convert.ToDateTime(this.dateEditCTCIssueDate.EditValue);
        //    persData.CTCIssuePlace = Convert.ToString(textEditCTCIssuePlace.EditValue);
        //    persData.CTCNo = Convert.ToString(this.textEditCommTaxCertNo.EditValue);
        //    persData.TIN = Convert.ToString(this.textEditApplicantTIN.EditValue);
        //    persData.SSS = Convert.ToString(this.textEditApplicantSSNo.EditValue);

        //    persData.GSISNo = Convert.ToString(this.textEditApplicantGSISNo.EditValue);
        //    persData.PassportNo = Convert.ToString(this.textEditPassportNo.EditValue);
        //    persData.HDMFNo = Convert.ToString(this.textEditHDMFNo.EditValue);

        //    persData.SpouseName = this.xctlNameInfoSpouse.NameDetails.FullName;
        //    persData.SpouseTIN = Convert.ToString(this.textEditSpouseTIN.EditValue);
        //    if (this.dateEditSpouseDateOfBirth.EditValue != null)
        //        persData.SpouseDateOfBirth = Convert.ToDateTime(this.dateEditSpouseDateOfBirth.EditValue);
        //    persData.SpouseBirthPlace = Convert.ToString(this.textEditSpouseBirthPlace.EditValue);
        //    //employment info
        //    persData.Occupation = Convert.ToString(this.textEditApplicantOccupation.EditValue);
        //    persData.EmployerBusinessName = Convert.ToString(this.textEditEmployerOrBusinessName.EditValue);
        //    persData.EmploymentDuration = Convert.ToDouble(this.spinEditLengthOfStay.EditValue);
        //    persData.SpouseEmployerOrBusinessName = Convert.ToString(this.textEditEmployerOrBusinessName.EditValue);
        //    persData.SpouseOccupation = Convert.ToString(this.textEditSpouseOccupation.EditValue);
        //    persData.SpouseSalary = Convert.ToDouble(this.calcEditSpouseSalary.EditValue);
        //    //parentsinfo
        //    persData.FatherLastName = this.xctlNameInfoFather.LastName;
        //    persData.FatherFirstName = this.xctlNameInfoFather.FirstName;
        //    persData.FatherMiddleName = this.xctlNameInfoFather.MiddleName;
        //    persData.MotherLastName = this.xctlNameInfoMother.LastName;
        //    persData.MotherFirstName = this.xctlNameInfoMother.FirstName;
        //    persData.MotherMiddleName = this.xctlNameInfoMother.MiddleName;

        //    //ReferenceInfo
        //    persData.Refer1Name = Convert.ToString(this.textEditReference1Name.EditValue);
        //    persData.Refer2Name = Convert.ToString(this.textEditReference2Name.EditValue);
        //    persData.Refer3Name = Convert.ToString(this.textEditReference3Name.EditValue);

        //    persData.Refer1Address = Convert.ToString(this.textEditReference1Address.EditValue);
        //    persData.Refer2Address = Convert.ToString(this.textEditReference2Address.EditValue);
        //    persData.Refer3Address = Convert.ToString(this.textEditReference3Address.EditValue);

        //    persData.Refer1Phone = Convert.ToString(this.textEditReference1Phone.EditValue);
        //    persData.Refer2Phone = Convert.ToString(this.textEditReference2Phone.EditValue);
        //    persData.Refer3Phone = Convert.ToString(this.textEditReference3Phone.EditValue);


        //    //persData.EmployerBusinessContactInfoId = Convert.ToInt32(this.xctlContactInfoEmployer.contactInfo.ContactInfoId);
        //    //persData.SpouseEmployerBusinessContactInfoId  = Convert.ToInt32(this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo.ContactInfoId);

        //    persData.Save();
        //    ResumeId = persData.ResumeID;

        //    if (this.lookUpEditHouseUnit.EditValue != null)
        //    {

        //        customer.HousingUnitId = Convert.ToInt32(this.lookUpEditHouseUnit.EditValue);
        //        customer.Save();

        //        Enterprise.Types.Generated.XPO.Enterprise.Housing.HousingUnit house = Enterprise.Types.Generated.XPO.Enterprise.Housing.HousingUnit.Load(Convert.ToInt32(customer.HousingUnitId));
        //        house.CustomerId =Convert.ToInt32( customer.CustomerId);
        //        house.UnitPrice = Convert.ToDecimal(this.calcEditPackagePrice.EditValue);
        //        house.ReservationAmount = Convert.ToDecimal(this.calcEditReservedAmount.EditValue);
        //        house.ProcessingAmount = Convert.ToDecimal(this.calcEditProcessingAmount.EditValue);
        //        house.EquityAmount = Convert.ToDecimal(this.calcEditEquityAmount.EditValue);
        //        house.ContactId = Convert.ToInt32(this.lookUpEditContact.EditValue);
        //        house.Save();

        //    }


        //}

        public void SavePersonnelInfo(Session session=null)
        {
            if (session == null)
                session = new Session();

            if (persData == null)
            {
                persData = new Biodata(session);
            }
            if (PersonnelId != null)
                personnel = Personnel.GetByPersonnelId((int)PersonnelId);

            if (CustomerId != null)
            {
                customer = new Types.GeneratedTypes.XPO.Customer();
                customer = customer.Load((int)CustomerId);
            }

            persData.CustomerId = CustomerId;
            persData.ContactId = ContactId;
            persData.PersonnelId = PersonnelId;
            this.xctlContactInfoPersonnel.SaveContactInfo();
            
            if (this.xctlContactInfoPersonnel.contactInfo != null)
            {
                 persData.ContactInfoId = this.xctlContactInfoPersonnel.contactInfo.ContactInfoId;
                if (customer != null)
                {
                    customer.ContactInfoId = persData.ContactInfoId;
                    customer.Save();
                }
                if (personnel!=null)
                {
                    personnel.ContactInfoId =persData.ContactInfoId;
                    personnel.Save();
                }
            }
       
            this.xctlContactInfoEmployer.SaveContactInfo();
    
            if (this.xctlContactInfoEmployer.contactInfo != null)
                persData.EmployerBusinessContactInfoId = this.xctlContactInfoEmployer.contactInfo.ContactInfoId;

            this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.SaveContactInfo();
            if (this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo != null)
                persData.EmployerBusinessContactInfoId = this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.contactInfo.ContactInfoId;

            //persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
            persData.LastName = this.xctlNameInfoPersonnel.LastName;
            persData.FirstName = this.xctlNameInfoPersonnel.FirstName;
            persData.MiddleName = this.xctlNameInfoPersonnel.MiddleName;
            persData.Suffix = this.xctlNameInfoPersonnel.NameSuffix;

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
            persData.TIN = Convert.ToString(this.textEditApplicantTIN.EditValue);
            persData.SSS = Convert.ToString(this.textEditApplicantSSNo.EditValue);

            persData.GSISNo = Convert.ToString(this.textEditApplicantGSISNo.EditValue);
            persData.PassportNo = Convert.ToString(this.textEditPassportNo.EditValue);
            persData.HDMFNo = Convert.ToString(this.textEditHDMFNo.EditValue);

            persData.SpouseName = this.xctlNameInfoSpouse.NameDetails.FullName;
            persData.SpouseFirstName = this.xctlNameInfoSpouse.NameDetails.FirstName;
            persData.SpouseMiddleName = this.xctlNameInfoSpouse.NameDetails.MiddleName;
            persData.SpouseLastName = this.xctlNameInfoSpouse.NameDetails.LastName;
            persData.SpouseNameSuffix = this.xctlNameInfoSpouse.NameDetails.NameSuffix;
            persData.SpouseTIN = Convert.ToString(this.textEditSpouseTIN.EditValue);
            if (this.dateEditSpouseDateOfBirth.EditValue != null)
                persData.SpouseDateOfBirth = Convert.ToDateTime(this.dateEditSpouseDateOfBirth.EditValue);
            persData.SpouseBirthPlace = Convert.ToString(this.textEditSpouseBirthPlace.EditValue);
            //employment info
            persData.Occupation = Convert.ToString(this.textEditApplicantOccupation.EditValue);
            persData.Designation = Convert.ToString(this.textEditDesignation.EditValue);
            persData.EmployerBusinessName = Convert.ToString(this.textEditEmployerOrBusinessName.EditValue);
            persData.EmploymentDuration = Convert.ToDouble(this.spinEditLengthOfStay.EditValue);
            persData.SpouseEmployerOrBusinessName = Convert.ToString(this.textEditEmployerOrBusinessName.EditValue);
            persData.SpouseOccupation = Convert.ToString(this.textEditSpouseOccupation.EditValue);
            persData.SpouseSalary = Convert.ToDouble(this.calcEditSpouseSalary.EditValue);
            //parentsinfo
            persData.FatherLastName = this.xctlNameInfoFather.LastName;
            persData.FatherFirstName = this.xctlNameInfoFather.FirstName;
            persData.FatherMiddleName = this.xctlNameInfoFather.MiddleName;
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
            persData.Reload();
            ResumeId = persData.ResumeID;
            if (personnel != null)
            {
                personnel.ResumeId = ResumeId;
                personnel.Save();
                personnel.Reload();
            }
            if (customer!=null)
            {
                customer.ResumeId = ResumeId;
                customer.Save();
                customer.Reload();
            }
            bool isChanged = false;

            this.xpCollectionPersonalBankInfo.Session = session;
            this.xpCollectionPersonalBankInfo.Reload();
            if (this.xpCollectionPersonalBankInfo.Count > 0)
                foreach (PersonalBankInfo item in xpCollectionPersonalBankInfo)
                {
                    if (item.ResumeId == 0)
                        item.ResumeId = persData.ResumeID;
                    item.Save();
                    item.Reload();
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
                dep1.Reload();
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
                dep2.Reload();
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
                dep3.Reload();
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
                dep4.Reload();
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
                dep5.Reload();
                persData.Dependent5Id = dep5.DependentId;
                isChanged = true;
            }
            if (isChanged)
            {
                persData.Save();
                persData.Reload();
            }
        }

        public void SaveLayout()
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlPageBasicInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlPageEmploymentInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.layoutControlPageSpouseInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this,  this.layoutControlCharacterReference);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this,  this.layoutControlParentInfo);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridViewPersonalBankInfo);
            this.xctlContactInfoPersonnel.SaveLayout(this.Name);
            this.xctlContactInfoEmployer.SaveLayout(this.Name); this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.SaveLayout(this.Name);
            this.xctlNameInfoPersonnel.SaveLayout(this.Name);
            this.xctlNameInfoFather.SaveLayout(this.Name);
            this.xctlNameInfoMother.SaveLayout(this.Name);
            this.xctlNameInfoSpouse.SaveLayout(this.Name);
        }
        public void Display(ref Enterprise.Types.GeneratedTypes.XPO.Customer customer)
        {

            persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
            int resumeId = Convert.ToInt32(customer.ResumeId);
            persData.ContactInfoId = customer.ContactInfoId;
            this.xctlContactInfoPersonnel.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));
            if (resumeId > 0)
            {
                // customer = new Types.GeneratedTypes.XPO.Customer();

                persData = persData.Session.GetObjectByKey(persData.ClassInfo, resumeId) as Biodata;
                this.CustomerId = persData.CustomerId;


                if (persData.CustomerId != null)
                    customer = customer.Load(Convert.ToInt32(persData.CustomerId));

                if (customer.ContactInfoId > 0 && persData.ContactInfoId == 0)
                {
                    persData.ContactInfoId = customer.ContactInfoId;
                    persData.Save();
                }
                if (customer.ContactInfoId == 0 && persData.ContactInfoId > 0)
                {
                    customer.ContactInfoId = persData.ContactInfoId;
                    customer.Save();
                }
                this.ContactId = persData.ContactId;
                this.PersonnelId = persData.PersonnelId;

                if (persData.ContactInfoId > 0)
                    this.xctlContactInfoPersonnel.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));

                if (persData.EmployerBusinessContactInfoId > 0)
                    this.xctlContactInfoEmployer.DisplayContactInfo(Convert.ToInt32(persData.EmployerBusinessContactInfoId));

                if (persData.SpouseEmployerBusinessContactInfoId > 0)
                    this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.DisplayContactInfo(Convert.ToInt32(persData.SpouseEmployerBusinessContactInfoId));


                //persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
                this.xctlNameInfoPersonnel.LastName = persData.LastName;
                this.xctlNameInfoPersonnel.FirstName = persData.FirstName;
                this.xctlNameInfoPersonnel.MiddleName = persData.MiddleName;

                this.radioGroupSex.EditValue = persData.Sex;
                this.radioGroupCivilStatus.EditValue = persData.CivilStatus;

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

                this.dateEditCTCIssueDate.EditValue = persData.CTCIssueDate;
                this.textEditCTCIssuePlace.EditValue = persData.CTCIssuePlace;
                this.textEditCommTaxCertNo.EditValue = persData.CTCNo;

                this.textEditApplicantTIN.EditValue = persData.TIN;
                this.textEditApplicantSSNo.EditValue = persData.SSS;

                persData.GSISNo = Convert.ToString(this.textEditApplicantGSISNo.EditValue);
                persData.PassportNo = Convert.ToString(this.textEditPassportNo.EditValue);
                persData.HDMFNo = Convert.ToString(this.textEditHDMFNo.EditValue);

                //persData.SpouseName = this.xctlNameInfoSpouse.NameDetails.FullName;

                this.textEditSpouseTIN.EditValue = persData.SpouseTIN;
                if (this.dateEditSpouseDateOfBirth.EditValue != null)
                    this.dateEditSpouseDateOfBirth.EditValue = persData.SpouseDateOfBirth;
                this.textEditSpouseBirthPlace.EditValue = persData.SpouseBirthPlace;
                //employment info
                this.textEditApplicantOccupation.EditValue = persData.Occupation;
                this.textEditEmployerOrBusinessName.EditValue = persData.EmployerBusinessName;
                this.spinEditLengthOfStay.EditValue = persData.EmploymentDuration;
                this.textEditEmployerOrBusinessName.EditValue = persData.SpouseEmployerOrBusinessName;
                this.textEditSpouseOccupation.EditValue = persData.SpouseOccupation;
                this.calcEditSpouseSalary.EditValue = persData.SpouseSalary;
                //parentsinfo
                this.xctlNameInfoFather.LastName = persData.FatherLastName;
                this.xctlNameInfoFather.FirstName = persData.FatherFirstName;
                this.xctlNameInfoFather.MiddleName = persData.FatherMiddleName;
                this.xctlNameInfoMother.LastName = persData.MotherLastName;
                this.xctlNameInfoMother.FirstName = persData.MotherFirstName;
                this.xctlNameInfoMother.MiddleName = persData.MotherMiddleName;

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
            }
            //if (persData.CustomerId != null)
            //{
            //    Enterprise.Types.GeneratedTypes.XPO.Customer customr = new Types.GeneratedTypes.XPO.Customer();
            //    customer = customer.Load(Convert.ToInt32(persData.CustomerId));
       
        }


        public void DisplayPersonnel(int personnelId, Session session = null)
        {
            if (!this.IsInDesignMode())
            {
                IsInit = false;
                if (session == null)
                    session = new Session();

                if (personnel == null)
                    personnel = (Personnel)session.GetObjectByKey(typeof(Personnel), personnelId);

                 this.xctlNameInfoPersonnel.DisplayAsPerson(personnelId);
             
                if (personnel.Photo != null)
                {
                    this.pictureEditPhoto.EditValue = McREAD.Utilities.MoreFunctions.ByteArrayToImage(personnel.Photo);
                }

                if (personnel.ContactInfoId != null)
                    this.xctlContactInfoPersonnel.DisplayContactInfo(Convert.ToInt32(personnel.ContactInfoId));



                int resumeId = Convert.ToInt32(personnel.ResumeId);

                if (resumeId == 0)
                {
                    persData = new Biodata(session);
                    if (personnel.ContactInfoId > 0)
                    {
                        persData.ContactInfoId = personnel.ContactInfoId;
                        this.xctlContactInfoPersonnel.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));
                    }

                    //if (Personnel.ContactInfoId > 0)
                    //{
                    //    persData.ContactInfoId = Personnel.ContactInfoId;
                    //    // persData.Save();
                    //}

                    //if (Personnel.ContactInfoId == 0 && persData.ContactInfoId > 0)
                    //{
                    //    Personnel.ContactInfoId = Convert.ToInt32(persData.ContactInfoId);
                    //    Personnel.Save();
                    //}

                    //if (Personnel.ContactPerson != null)
                    //    this.textEditPersonnelContactName.EditValue = Convert.ToString(Personnel.ContactPerson);
                    //if (Personnel.ContactTitle != null)
                    //    this.textEditPersonnelContactTitle.EditValue = Convert.ToString(Personnel.ContactTitle);
                    //if (Personnel.PersonnelContactInfoId > 0)
                    //{
                    //    this.xctlContactInfoPersonnelContact.DisplayContactInfo(Convert.ToInt32(Personnel.ContactPersonContactId));

                    //}
                }
                else if (resumeId > 0)
                {
                    // Personnel = new Types.GeneratedTypes.XPO.Personnel();

                    persData = Biodata.GetByBiodataId(resumeId);
                    this.PersonnelId = persData.PersonnelId;

                    if (persData.Photograph != null)
                    {
                        this.pictureEditPhoto.Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(persData.Photograph);

                    }

                    //if (persData.PersonnelId != null)
                    //    Personnel = (Personnel)session.GetObjectByKey(typeof(Personnel), Convert.ToInt32(persData.PersonnelId));



                    this.ContactId = persData.ContactId;
                    this.PersonnelId = persData.PersonnelId;

                    if (persData.ContactInfoId > 0)
                        this.xctlContactInfoPersonnel.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));

                    if (persData.EmployerBusinessContactInfoId > 0)
                        this.xctlContactInfoEmployer.DisplayContactInfo(Convert.ToInt32(persData.EmployerBusinessContactInfoId));

                    if (persData.SpouseEmployerBusinessContactInfoId > 0)
                        this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.DisplayContactInfo(Convert.ToInt32(persData.SpouseEmployerBusinessContactInfoId));

                    if (persData.SpouseContactInfoId > 0)
                        this.xctlContactInfoSpouse.DisplayContactInfo(Convert.ToInt32(persData.SpouseContactInfoId));

                    //persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
                    this.xctlNameInfoPersonnel.LastName = persData.LastName;
                    this.xctlNameInfoPersonnel.FirstName = persData.FirstName;
                    this.xctlNameInfoPersonnel.MiddleName = persData.MiddleName;
                    this.xctlNameInfoPersonnel.NameSuffix = persData.Suffix;
                    this.xctlNameInfoPersonnel.LoadControls();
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

            }
        }

        private bool IsPhotoChanged = false;
        private bool IsInit = true;
        private void pictureEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (!IsInit)
                IsPhotoChanged = true;

        }
        public void SavePersonnelInfo(int PersonnelId, Session session = null)
        {
            if (session == null)
                session = new Session();
            if (persData == null)
            {
                persData = new Biodata(session);
             persData.PersonnelId = PersonnelId;   
            }

            personnel = (Personnel)session.GetObjectByKey(typeof(Personnel), Convert.ToInt32(PersonnelId));

 
            persData.ContactId = ContactId;
            persData.PersonnelId = PersonnelId;

            if (IsPhotoChanged)
                if (pictureEditPhoto.Image != null)
                    persData.Photograph = McREAD.Utilities.MoreFunctions.ImageToByteArray(pictureEditPhoto.Image);
            this.xctlContactInfoPersonnel.SaveContactInfo();

            if (this.xctlContactInfoPersonnel.contactInfo != null)
            {
                persData.ContactInfoId = this.xctlContactInfoPersonnel.contactInfo.ContactInfoId;
                personnel.ContactInfoId = Convert.ToInt32(persData.ContactInfoId);
                personnel.Save();
            }

         
            //persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
            persData.LastName = this.xctlNameInfoPersonnel.LastName;
            persData.FirstName = this.xctlNameInfoPersonnel.FirstName;
            persData.MiddleName = this.xctlNameInfoPersonnel.MiddleName;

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



        public static void FillPersonalInfoSheet(ref Enterprise.Types.GeneratedTypes.XPO.Customer customer, string xlsxFile)
        {
            Biodata persData;
            persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
            int resumeId = Convert.ToInt32(customer.ResumeId);
            ArrayList cells = new ArrayList();
            //persData.ContactInfoId = customer.ContactInfoId;
            //this.xctlContactInfoApplicant.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));
            if (resumeId > 0)
            {
                // customer = new Types.GeneratedTypes.XPO.Customer();
                McREAD.Utilities.CellInfo cell;

                persData = persData.Session.GetObjectByKey(persData.ClassInfo, resumeId) as Biodata;
                //this.CustomerId = persData.CustomerId;
                ContactInfo contactInfo = new ContactInfo();
                if (customer.ContactInfoId > 0)
                    contactInfo = contactInfo.Load(Convert.ToInt32(customer.ContactInfoId));

                cell = new McREAD.Utilities.CellInfo() { Text = persData.Sex.ToString(), ColumnName = "A", RowIndex = 6 };
                cells.Add(cell); cell = null;
                if (persData.CivilStatus != null)
                {
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.CivilStatus.ToString(), ColumnName = "B", RowIndex = 7 };
                    cells.Add(cell); cell = null;
                }
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.Birthdate.ToString(), ColumnName = "B", RowIndex = 8 };
                    cells.Add(cell); cell = null;
                
                if (persData.BirthPlace != null)
                {
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.BirthPlace.ToString(), ColumnName = "G", RowIndex = 8 };
                    cells.Add(cell); cell = null;
                }
                if (contactInfo != null)
                {
                    if (contactInfo.Address1 != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = contactInfo.Address1.ToString(), ColumnName = "B", RowIndex = 9 };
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
                if (persData.EmployerBusinessName != null)
                {
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.EmployerBusinessName.ToString(), ColumnName = "C", RowIndex = 13 };
                    cells.Add(cell); cell = null;
                }
                //cell = new McREAD.Utilities.CellInfo() { Text = persData.EmployerBusinessName.ToString(), ColumnName = "C", RowIndex = 13 };
                //cells.Add(cell); cell = null;
                ////if (persData.CustomerId != null)
                //    customer = customer.Load(Convert.ToInt32(persData.CustomerId));

                //if (customer.ContactInfoId > 0 && persData.ContactInfoId == 0)
                //{
                //    persData.ContactInfoId = customer.ContactInfoId;
                //    persData.Save();
                //}
                //if (customer.ContactInfoId == 0 && persData.ContactInfoId > 0)
                //{
                //    customer.ContactInfoId = persData.ContactInfoId;
                //    customer.Save();
                //}
                //this.ContactId = persData.ContactId;
                //this.PersonnelId = persData.PersonnelId;

                //if (persData.ContactInfoId > 0)
                //    this.xctlContactInfoApplicant.DisplayContactInfo(Convert.ToInt32(persData.ContactInfoId));
                ContactInfo employerContactInfo = new ContactInfo();
                if (persData.EmployerBusinessContactInfoId > 0)
                {
                    employerContactInfo = employerContactInfo.Load(Convert.ToInt32(persData.EmployerBusinessContactInfoId));
                    if (employerContactInfo.Address1 != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = employerContactInfo.Address1.ToString(), ColumnName = "C", RowIndex = 14 };
                        cells.Add(cell); cell = null;
                    }
                    if (employerContactInfo.Phone != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = employerContactInfo.Phone.ToString(), ColumnName = "C", RowIndex = 15 };
                        cells.Add(cell); cell = null;
                    }
                }     //    this.xctlContactInfoEmployer.DisplayContactInfo(Convert.ToInt32(persData.EmployerBusinessContactInfoId));

                ContactInfo espouseContactInfo = new ContactInfo();

                if (persData.SpouseEmployerBusinessContactInfoId > 0)
                {
                    espouseContactInfo = espouseContactInfo.Load(Convert.ToInt32(persData.SpouseEmployerBusinessContactInfoId));
                    if (espouseContactInfo.Address1 != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.Address1.ToString(), ColumnName = "C", RowIndex = 29 };
                        cells.Add(cell); cell = null;
                    }
                    if (espouseContactInfo.Phone != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.Phone.ToString(), ColumnName = "B", RowIndex = 31 };
                        cells.Add(cell); cell = null;
                    }
                    if (espouseContactInfo.Email != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.Email.ToString(), ColumnName = "F", RowIndex = 31 };
                        cells.Add(cell); cell = null;
                    }
                    if (espouseContactInfo.FacebookId != null)
                    {
                        cell = new McREAD.Utilities.CellInfo() { Text = espouseContactInfo.FacebookId.ToString(), ColumnName = "B", RowIndex = 32 };
                        cells.Add(cell); cell = null;

                    }
                }
                if (persData.EmploymentDuration != null)
                {
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.EmploymentDuration.ToString(), ColumnName = "E", RowIndex = 16 };
                    cells.Add(cell); cell = null;
                }
                if (persData.SpouseName != null)
                {
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseName.ToString(), ColumnName = "B", RowIndex = 24 };
                    cells.Add(cell); cell = null;
                }
                cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseDateOfBirth.ToString(), ColumnName = "B", RowIndex = 25 };
                cells.Add(cell); cell = null;
                //cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseDateOfBirth.ToString(), ColumnName = "F", RowIndex = 25 };
                //cells.Add(cell); cell = null;
                if (persData.SpouseOccupation != null)
                {
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseOccupation.ToString(), ColumnName = "B", RowIndex = 26 };
                    cells.Add(cell); cell = null;
                }
                if (persData.SpouseEmployerOrBusinessName != null)
                {
                    cell = new McREAD.Utilities.CellInfo() { Text = persData.SpouseEmployerOrBusinessName.ToString(), ColumnName = "C", RowIndex = 28 };
                    cells.Add(cell); cell = null;
                }

                //    this.xctlContactInfoSpouseEmployerOrBusinessContactInfo.DisplayContactInfo(Convert.ToInt32(persData.SpouseEmployerBusinessContactInfoId));


                ////persData = new Biodata(DevExpress.Xpo.XpoDefault.Session);
                //this.xctlNameInfoApplicant.LastName = persData.LastName;
                //this.xctlNameInfoApplicant.FirstName = persData.FirstName;
                //this.xctlNameInfoApplicant.MiddleName = persData.MiddleName;

                //this.radioGroupSex.EditValue = persData.Sex;
                //this.radioGroupCivilStatus.EditValue = persData.CivilStatus;

                //this.dateEditBirthDate.EditValue = persData.Birthdate;
                //this.dateEditCTCIssueDate.EditValue = persData.CTCIssueDate;
                //this.textEditCTCIssuePlace.EditValue = persData.CTCIssuePlace;
                //this.textEditCommTaxCertNo.EditValue = persData.CTCNo;
                //this.textEditApplicantGSISNo.EditValue = persData.GSISNo;


                //this.dateEditSpouseDateOfBirth.EditValue = persData.SpouseDateOfBirth;
                //// this.xctlNameInfoSpouse.NameDetails.FullName = persData.SpouseName;
                //this.textEditEmployerOrBusinessName.EditValue = persData.SpouseEmployerOrBusinessName;

                //this.textEditSpouseOccupation.EditValue = persData.SpouseOccupation;
                //this.spinEditLengthOfStay.EditValue = persData.EmploymentDuration;
            }
            //if (persData.CustomerId != null)
            //{
            //    Enterprise.Types.GeneratedTypes.XPO.Customer customr = new Types.GeneratedTypes.XPO.Customer();
            //    customer = customer.Load(Convert.ToInt32(persData.CustomerId));
            if (Convert.ToInt32(customer.HousingUnitId) > 0)
            {
                Enterprise.Types.Generated.XPO.Enterprise.Housing.HousingUnit house = Enterprise.Types.Generated.XPO.Enterprise.Housing.HousingUnit.Load(Convert.ToInt32(customer.HousingUnitId));

                //this.lookUpEditSubDivision.EditValue = house.SubdivisionId;
                //this.lookUpEditHouseUnit.EditValue = house.HousingUnitId;
                //this.textEditHouseModel.EditValue = house.HouseModelId;
                //this.spinEditBlockNo.EditValue = house.BlockNo;
                //this.spinEditLotNo.EditValue = house.LotNo;
                //this.radioGroupIsCornerLot.EditValue = house.IsCornerLot;
                //this.calcEditReservedAmount.EditValue = house.ReservationAmount;
                //this.calcEditProcessingAmount.EditValue = house.ProcessingAmount;
                //this.calcEditEquityAmount.EditValue = house.EquityAmount;
                //this.calcEditPackagePrice.EditValue = house.UnitPrice;
                //this.lookUpEditContact.EditValue = house.ContactId;

            }

            McREAD.Utilities.CFunctions.FillWorksheet(xlsxFile, cells);

        }

        private void layoutControlItemContactInfo_Showing(object sender, EventArgs e)
        {
       
        }
    }



}
