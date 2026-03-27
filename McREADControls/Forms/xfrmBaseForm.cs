
using DevExpress.DataAccess.DataFederation;
using DevExpress.Xpo;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.ViewInfo;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPrinting;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Dialogs;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Enterprise;
using Enterprise.Types.GeneratedTypes.XPO ;
using McREAD.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using static Enterprise.Controls.Helpers.FormHelper;

namespace Enterprise.Controls.Forms
{
    public partial class xfrmBaseForm : McREAD.Utilities.xfrmBaseForm
    {
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnStartingDateChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnStartingDateChangedEventHandler OnStartingDateChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnStartingDateChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnStartingDateChangedEvent != null)
                OnStartingDateChangedEvent(this, new EventArgs());
        }

  // Declare the delegate (if using non-generic pattern).
        public delegate void OnSMSSendEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSMSSendEventHandler OnSMSSendEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSMSSendEvent()
        {
            // Raise the event by using the () operator.
            if (OnSMSSendEvent != null)
                OnSMSSendEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnEndingDateChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnEndingDateChangedEventHandler OnEndingDateChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnEndingDateChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnEndingDateChangedEvent != null)
                OnEndingDateChangedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnShowFooterCheckChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnShowFooterCheckChangedEventHandler OnShowFooterCheckChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnShowFooterCheckChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnShowFooterCheckChangedEvent != null)
                OnShowFooterCheckChangedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnShowGroupFooterCheckChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnShowGroupFooterCheckChangedEventHandler OnShowGroupFooterCheckChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnShowGroupFooterCheckChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnShowGroupFooterCheckChangedEvent != null)
                OnShowGroupFooterCheckChangedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSaveLayoutToCommonEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSaveLayoutToCommonEventHandler OnSaveLayoutToCommonEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSaveLayoutToCommonEvent()
        {
            // Raise the event by using the () operator.
            if (OnSaveLayoutToCommonEvent != null)
                OnSaveLayoutToCommonEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnRestoreLayoutFromCommonEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRestoreLayoutFromCommonEventHandler OnRestoreLayoutFromCommonEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRestoreLayoutFromCommonEvent()
        {
            // Raise the event by using the () operator.
            if (OnRestoreLayoutFromCommonEvent != null)
                OnRestoreLayoutFromCommonEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnHostBranchesSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnHostBranchesSelectedEventHandler OnHostBranchesSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnHostBranchesSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnHostBranchesSelectedEvent != null)
                OnHostBranchesSelectedEvent(this, new EventArgs());
        }

        public xfrmBaseForm()
        {
            InitializeComponent();

            this.ribbonControl0.SetDefaultOptions2(this, ref barManager0);
            if (Globals.SMSClient != null)
            {
                this.iSendSMS.Visibility = BarItemVisibility.Never;
            }
            else
                this.iSendSMS.Visibility = BarItemVisibility.Never;
           // this.Text = $"[{Enterprise.Controls.Globals.DefaultBranch.BranchName}] - {this.Text}";

        }

        #region "Handle Drag and Drop"

        private bool designModeActive = false;
        public bool DesignModeActive
        {
            get => designModeActive;
            set
            {
                designModeActive = value;
                this.Text = designModeActive ? this.Text.Split('[')[0].Trim() + " [Design Mode]" : this.Text.Replace(" [Design Mode]", "");
                ApplyDesignMode(this, designModeActive);
            }
        }

        private void ApplyDesignMode(Control parent, bool enabled)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is McControl dragCtrl)
                    dragCtrl.DesignModeActive = enabled;

                if (ctrl.HasChildren)
                    ApplyDesignMode(ctrl, enabled);
            }
        }

        #endregion "handle Drag and Drop"


        public void AssignParentName(Control parent, string parentFormName)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is McControl dragCtrl)
                    dragCtrl.ParentFormName = parentFormName;

                if (ctrl.HasChildren)
                    AssignParentName(parent: ctrl, parentFormName: parentFormName);
            }
        }



        public void SetFormSkin(string formName)
        {
            base.InitLookAndFeel();
            var skin = Enterprise.Controls.Helpers.FormHelper.GetSkin(formName);
            if (skin != null)
            {
                
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = Convert.ToString(skin);
                
                this.defaultLookAndFeel1.LookAndFeel.SkinName = Convert.ToString(skin);
            }
        }
        //public McREAD.Utilities.CFunctions cfunc = new McREAD.Utilities.CFunctions();

        public bool IsGetPermission = true;
        private void xfrmBaseForm_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                if (IsGetPermission)
                {
                    if (Enterprise.Controls.Globals.DataSessions != null)
                    {
                        if (Enterprise.Controls.Globals.DataSessions.SessionCloud == null)
                            Enterprise.Controls.Globals.DataSessions.SessionCloud = new Session();


                        this.GetPermission(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                    }
                    else
                    {
                        if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                            this.GetPermission(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                   
                    }
                }
                if (Enterprise.Controls.Globals.DefaultCompany != null)
                {
                    if (Enterprise.Controls.Globals.DefaultBranch != null)
                    {
                        this.CompanyBusinessName = Enterprise.Controls.Globals.DefaultCompany.CompanyName;
                        if (Enterprise.Controls.Globals.DefaultBranch.BranchAddress != null)
                            this.CompanyAddress = Enterprise.Controls.Globals.DefaultBranch.BranchAddress;
                        if (Enterprise.Controls.Globals.BranchContactInfo != null)
                        {
                            this.CompanyAddress = Enterprise.Controls.Globals.BranchContactInfo.Address1;
                            this.CompanyAddress2 = Enterprise.Controls.Globals.BranchContactInfo.Address2;
                        }
                    }
                }
                else
                {
                    this.CompanyBusinessName = "Company Name";
                    this.CompanyAddress = "Company Address";
                }

                if (Enterprise.Controls.Globals.DefaultBranch != null)
                {
                    if (Enterprise.Controls.Globals.DefaultBranch.BranchName != null)
                    {
                        this.CompanyBusinessName = Enterprise.Controls.Globals.DefaultCompany.CompanyName;
                        this.BranchName = Enterprise.Controls.Globals.DefaultBranch.BranchName;
                    }
                    if (Enterprise.Controls.Globals.DefaultBranch.BranchAddress != null)
                        this.CompanyAddress = Enterprise.Controls.Globals.DefaultBranch.BranchAddress;
                }
                if (this.ribbonPage0 != null)
                    this.ribbonPage0.Text = this.Text;
                if (Globals.IsConfigure)
                    this.iSendSMS.Visibility = BarItemVisibility.Always;

                //this.repositoryItemLookUpEditBranch.DataSource = Branch.GetLookUpOfficeBranches();
                this.repositoryItemCheckedComboBoxEdit1.DataSource = Branch.GetLookUpOfficeBranches();
                //this.repositoryItemLookUpEditBranch.DisplayMember = "BranchCode";
                //this.repositoryItemLookUpEditBranch.ValueMember = "BranchId";
                //branchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                if (Branch.GetRowCount() == 1)
                    this.ribbonPageGroupBranchSelection.Visible = false;

            }
        }

        private void xfrmBaseForm_OnPrintPreviewActivatedEvent(object sender, EventArgs e)
        {


        }

        public new void  printableComponentLink1_CreateReportHeaderArea(object sender, DevExpress.XtraPrinting.CreateAreaEventArgs e)
        {
            base.printableComponentLink1_CreateReportHeaderArea(sender, e);
        }



        private void xfrmBaseForm_OnShowWaitFormActivatedEvent(object sender, EventArgs e)
        {
            //ShowWaitForm();
        }

        private void xfrmBaseForm_OnCloseWaitFormActivatedEvent(object sender, EventArgs e)
        {
            CloseWaitForm();
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Dispose();
            this.Close();
        }

        private void printableComponentLink1_CreateReportHeaderArea_1(object sender, DevExpress.XtraPrinting.CreateAreaEventArgs e)
        {

        }

        private void printableComponentLink1_CreateMarginalFooterArea(object sender, CreateAreaEventArgs e)
        {


        }

        //#region Font manipulation

        //public void GetFontLarger(object sender, ref Font e)
        //{
        //    float currentFontSize = e.Size;

        //    currentFontSize += 1.0F;

        //    Font newFont = e as Font;

        //    e = new Font(newFont.Name, currentFontSize, newFont.Style, newFont.Unit);
        //}

        //public void GetFontSmaller(object sender, ref Font e)
        //{
        //    float currentFontSize = e.Size;

        //    currentFontSize -= 1.0F;

        //    Font newFont = e as Font;

        //    e = new Font(newFont.Name, currentFontSize, newFont.Style, newFont.Unit);
        //}

        //public void MakeCaptionBigger(object sender)
        //{
        //    if (sender is DevExpress.XtraBars.Ribbon.RibbonControl)
        //    {

        //        DevExpress.XtraBars.Ribbon.RibbonControl rbn = (DevExpress.XtraBars.Ribbon.RibbonControl)sender;

        //        foreach (var item in rbn.Items)
        //        {
        //            if (item is DevExpress.XtraBars.BarButtonItem)
        //            {
        //                var itm = item as DevExpress.XtraBars.BarButtonItem;
        //                var font = itm.Font;
        //                GetFontLarger(item, ref font);
        //                itm.Appearance.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }
        //        }
        //    }

        //}

        //public void MakeCaptionSmaller(object sender)
        //{
        //    if (sender is DevExpress.XtraBars.Ribbon.RibbonControl)
        //    {

        //        DevExpress.XtraBars.Ribbon.RibbonControl rbn = (DevExpress.XtraBars.Ribbon.RibbonControl)sender;

        //        foreach (var item in rbn.Items)
        //        {
        //            if (item is DevExpress.XtraBars.BarButtonItem)
        //            {
        //                var itm = item as DevExpress.XtraBars.BarButtonItem;
        //                var font = itm.Font;
        //                GetFontSmaller(item, ref font);
        //                itm.Appearance.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }
        //        }
        //    }

        //}

        //public void GridSetFont(GridView gridView1, Font font)
        //{
        //    if (gridView1 is GridView)
        //    {

        //        float currentHeaderSize = font.Size;
        //        float currentRowSize = font.Size;
        //        float currentFocusedRowSize = font.Size;

        //        Font headerFont = font;
        //        Font rowFont = font;
        //        Font focusedFont = font;

        //        gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
        //        gridView1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        gridView1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

        //    }
        //}
        //public void GridSetPrintFont(GridView gridView1, Font font)
        //{
        //    if (gridView1 is GridView)
        //    {

        //        float currentHeaderSize = font.Size;
        //        float currentRowSize = font.Size;
        //        float currentFocusedRowSize = font.Size;

        //        Font headerFont = font;
        //        Font rowFont = font;
        //        Font focusedFont = font;

        //        gridView1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.AppearancePrint.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        //gridView1.AppearancePrint.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
        //        gridView1.AppearancePrint.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        //gridView1.AppearancePrint.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        //gridView1.AppearancePrint.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.AppearancePrint.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.AppearancePrint.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.AppearancePrint.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

        //    }
        //}

        //public void GridSetFont(GridView gridView1, GridHitInfo hitInfo, Font font)
        //{
        //    if (gridView1 is GridView)
        //    {
        //        float currentFontSize = font.Size;

        //        if (hitInfo.InColumnPanel)
        //            gridView1.Appearance.HeaderPanel.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //        if (hitInfo.InRow || hitInfo.InRowCell)
        //        {
        //            gridView1.Appearance.Row.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            gridView1.Appearance.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //        }
        //        if (hitInfo.InGroupRow)
        //            gridView1.AppearancePrint.GroupRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //    }
        //}

        //public void GridFontGrowOrShrink(GridView gridView1, bool IsGrow = true)
        //{
        //    if (gridView1 is GridView)
        //    {

        //        float currentHeaderSize = gridView1.Appearance.HeaderPanel.Font.Size;
        //        float currentRowSize = gridView1.Appearance.Row.Font.Size;
        //        float currentFocusedRowSize = gridView1.Appearance.FocusedRow.Font.Size;

        //        if (IsGrow)
        //        {
        //            currentRowSize += 1.0F;
        //            currentHeaderSize += 1.0F;
        //            currentFocusedRowSize += 1.0F;
        //        }
        //        else
        //        {
        //            currentRowSize -= 1.0F;
        //            currentHeaderSize -= 1.0F;
        //            currentFocusedRowSize -= 1.0F;
        //        }

        //        Font headerFont = gridView1.Appearance.HeaderPanel.Font;
        //        Font rowFont = gridView1.Appearance.Row.Font;
        //        Font focusedFont = gridView1.Appearance.FocusedRow.Font;


        //        gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
        //        gridView1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        gridView1.AppearancePrint.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        gridView1.AppearancePrint.GroupRow.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

        //    }
        //}

        //public void GridFontGrowOrShrink(GridView gridView1, GridHitInfo hitInfo, bool IsGrow = true)
        //{
        //    if (gridView1 is GridView)
        //    {

        //        float currentHeaderSize = gridView1.Appearance.HeaderPanel.Font.Size;
        //        float currentRowSize = gridView1.Appearance.Row.Font.Size;
        //        float currentFocusedRowSize = gridView1.Appearance.FocusedRow.Font.Size;
        //        float currentGroupRowSize = gridView1.Appearance.GroupRow.Font.Size;


        //        if (IsGrow)
        //        {
        //            currentRowSize += 1.0F;
        //            currentHeaderSize += 1.0F;
        //            currentFocusedRowSize += 1.0F;
        //            currentGroupRowSize += 1.0F;
        //        }
        //        else
        //        {
        //            currentRowSize -= 1.0F;
        //            currentHeaderSize -= 1.0F;
        //            currentFocusedRowSize -= 1.0F;
        //            currentGroupRowSize -= 1.0F;
        //        }

        //        Font headerFont = gridView1.Appearance.HeaderPanel.Font;
        //        Font rowFont = gridView1.Appearance.Row.Font;
        //        Font focusedRowFont = gridView1.Appearance.FocusedRow.Font;
        //        Font GroupRowFont = gridView1.Appearance.GroupRow.Font;

        //        if (hitInfo.InColumnPanel)
        //            gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        if (hitInfo.InRowCell || hitInfo.InRow)
        //        {
        //            gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //            gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
        //        }
        //        if (hitInfo.InGroupRow)
        //            gridView1.AppearancePrint.GroupRow.Font = new Font(GroupRowFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

        //    }
        //}

        //#endregion

        private void ribbonControl1_DoubleClick(object sender, EventArgs e)
        {
            this.ribbonPageGroupFonts.Visible = !this.ribbonPageGroupFonts.Visible;
        }

        private void barButtonItemFontBig_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.ribbonControl0.MakeCaptionBigger();
        }

        private void barButtonItemFontSmall_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.ribbonControl0.MakeCaptionSmaller();
        }    



        private void iShowFooter_CheckedChanged(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.RaiseOnShowFooterCheckChangedEvent();
        }

        private void iShowGroupFooter_CheckedChanged(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.RaiseOnShowGroupFooterCheckChangedEvent();
        }

        private void ribbonControl0_ShowCustomizationMenu(object sender, DevExpress.XtraBars.Ribbon.RibbonCustomizationMenuEventArgs e)
        {
            Enterprise.Controls.Helpers.FormHelper.SetCustomizationMenu(ref this.barManager0, ref e);

            //BarButtonItem itemHide = new BarButtonItem(barManager0, "Hide", 0);
            //itemHide.Name = "HideItem";
            ////itemHide.ItemClick += itemHide_ItemClick;
            
            //e.CustomizationMenu.AddItem(itemHide);
            //BarButtonItem itemToggle = new BarButtonItem(barManager0, "Toggle", 1);
            //itemToggle.Name = "ToggleItem";
            //itemToggle.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemToggle_ItemClick;
            //e.CustomizationMenu.AddItem(itemToggle);

            //BarButtonItem itemsHidden = new BarButtonItem(barManager0, "Shown Hidden Item");
            //itemsHidden.Name = "ShowHidden";
            ////itemsHidden.ItemClick += itemsHidden_ItemClick;
            //e.CustomizationMenu.AddItem(itemsHidden);
            //itemsHidden.Links[0].BeginGroup = true;
        }

        //                    Enterprise.Controls.ServiceReferenceSMS SMS_Service = new Controls.ServiceReferenceSMS();

        private void iSendSMS_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (Globals.SMSClient != null)
            {   
                Globals.SendSMS();
            }
            else
            {
                if (Globals.IsModemPresent)
                {
                    //this.RaiseOnSMSSendEvent();
                    MessageBox.Show("SMS UI was disabled");
                    //GSMSMS.frmMain xfrm = new GSMSMS.frmMain();
                    //xfrm.Show();
                }
            }
        }

        private void ribbonControl0_CustomizeQatMenu(object sender, DevExpress.XtraBars.Ribbon.CustomizeQatMenuEventArgs e)
        {

        }

        private void ribbonControl0_ScreenModeChanged(object sender, DevExpress.XtraBars.Ribbon.ScreenModeChangedEventArgs e)
        {
          
        }

        private void xfrmBaseForm_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {

        }

        public string strAND
        {
            get;
            set;
        }
      public string strRange
        {
            get;
            set;
        }
        public string strWhere
        {
            get;
            set;
        }

        public string DateColumn
        {
            get;
            set;
        }

        public string BranchIdColumn
        {
            get;
            set;
        }

        public string SelectedHostBranchIds
        {
            get;
            set;
        }

        public void buildWhereClause(string whereClause=null)
        {
            strWhere = whereClause;
           
            if (string.IsNullOrEmpty(strWhere))
            {
                if (this.iBranchSelection.EditValue != null)
                    strWhere = " " + (BranchIdColumn == null ? "HostBranchId" : BranchIdColumn) + " IN (" + this.iBranchSelection.EditValue.ToString() + ")";
                else
                    strWhere = " " + (BranchIdColumn== null ? "HostBranchId":BranchIdColumn) +"=" + Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString();
            }

            if (!string.IsNullOrEmpty(strAND))
                strWhere += (string.IsNullOrEmpty(strWhere) ? "" : " AND ") + strAND;

            if (!string.IsNullOrEmpty(strRange))
                strWhere += (string.IsNullOrEmpty(strWhere) ? "" : " AND ") + strRange;
        }
        public void buildDateRange()
        {
            string dat1 = "";
            string dat2 = "";
            string AM = " 12:00:00 AM";
            string PM = " 11:59:59 PM";
            if (biStartingDate.Enabled)
                if (biStartingDate.EditValue != null)
                {
                    DateTime date = Convert.ToDateTime(biStartingDate.EditValue);
                    var month = date.Month;
                    var year = date.Year;
                    var day = date.Day;
                    dat1 = month.ToString() + "/" + day.ToString() + "/" + year.ToString();

                    biStartingDate.EditValue = MoreFunctions.ConvertDateTime(dat1);

                }
            if (biEndingDate.Enabled)
                if (biEndingDate.EditValue != null)
                {
                    DateTime date = Convert.ToDateTime(biEndingDate.EditValue);
                    var month = date.Month;
                    var year = date.Year;
                    var day = date.Day;
                    dat2 = month.ToString() + "/" + day.ToString() + "/" + year.ToString();
                    biEndingDate.EditValue = MoreFunctions.ConvertDateTime(dat2);
                }

            if (DateColumn == null)
                DateColumn = "TransactionDate";

            if (dat1 != "" && dat2 != "")
            {
                if (date1 <= date2)
                    strRange = " " + DateColumn + " BETWEEN '" + dat1 + AM + "' AND '" + dat2 + PM + "'";
                else
                    strRange = "";
            }
            else if (dat1 != "" && dat2 == "")
                strRange = " " + DateColumn + " >= '" + dat1 + AM + "' ";
            else if (dat1 == "" && dat2 != "")
                strRange = " " + DateColumn + " <= '" + dat2 + PM + "' ";
            else
                strRange = "";

            if (biStartingDate.EditValue != null && biEndingDate.EditValue != null)
                this.SubHeading3 = McREAD.Utilities.MoreFunctions.DateAsPeriodCovered(Convert.ToDateTime(biStartingDate.EditValue), Convert.ToDateTime(biEndingDate.EditValue));

        }

        private DateTime date1;
        private DateTime date2;

        private void biStartingDate_EditValueChanged(object sender, EventArgs e)
        {
            buildDateRange();
            RaiseOnStartingDateChangedEvent();
        }

        private void biEndingDate_EditValueChanged(object sender, EventArgs e)
        {
            buildDateRange();
            RaiseOnEndingDateChangedEvent();
        }

        private void skinRibbonGalleryBarItem1_GalleryItemClick(object sender, GalleryItemClickEventArgs e)
        {
            if (this.FormName != null)
                this.SetSkin(this.FormName, e.Item.Caption);
        }

        private void iClearSkin_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.FormName != null)
                this.ClearSkin(this.FormName);
        }

        private void iSaveLayoutToCommon_ItemClick(object sender, ItemClickEventArgs e)
        {
            RaiseOnSaveLayoutToCommonEvent();
        }

        private void iRestoreFromCommon_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
                RaiseOnRestoreLayoutFromCommonEvent();
        }

        public void ShowCommonLayoutButton(bool IsShow)
        {
            if (IsShow)
            {
                if (Enterprise.Controls.Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)) || Enterprise.Controls.Globals.IsConfigure)
                {
                    this.iSaveLayoutToCommon.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                }
                this.iRestoreLayoutFromCommon.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            }
            else
            {
                this.iSaveLayoutToCommon.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                this.iRestoreLayoutFromCommon.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }
        }

        private void iBranchSelection_EditValueChanged(object sender, EventArgs e)
        {
            BarEditItem  sourceObject = (BarEditItem)sender;

            if (sourceObject!=null)
                    SelectedHostBranchIds = (string)sourceObject.EditValue;

            buildWhereClause();

            RaiseOnHostBranchesSelectedEvent();
        }

        public void LoadData(ref XPDataView dataView, string strSQL, Session session = null, string whereClause=null)
        {
            if (!McREAD.Utilities.Database.CFunctions.IsSqlSyntaxValid(sqlQuery:strSQL, sqlConnection:Enterprise.Controls.Globals.DefaultSqlConnection))
            {
                return;
            }
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            // buildDateRange();
            //  buildWhereClause();

            

            if (strSQL.Contains(DateColumn == null? "TransactionDate" : DateColumn))
            {
                buildDateRange();
                this.ribbonPageGroupPeriodCovered.Visible = true;
            }
                buildWhereClause(whereClause: whereClause);

            if (strSQL.Contains(BranchIdColumn == null? "HostBranchId" : BranchIdColumn))
            {
                this.ribbonPageGroupBranchSelection.Visible = Enterprise.Controls.Globals.LoggedPersonnel.UserAccountIsRoaming;
            }
            // string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(dataView) + " FROM StockReceiptDetailView ";
            if (!string.IsNullOrEmpty(strWhere))
                strSQL += " WHERE " + strWhere;

            dataView.LoadData(session.ExecuteQuery(strSQL));

        }


        public void LoadData(ref Enterprise.Controls.InheritedControls.XPDataView dataView2, string strSQL, Session session = null, string whereClause = null)
        {
            if (!McREAD.Utilities.Database.CFunctions.IsSqlSyntaxValid(sqlQuery: strSQL, sqlConnection: Enterprise.Controls.Globals.DefaultSqlConnection))
            {
                return;
            }
        
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
          
            // buildDateRange();
            //  buildWhereClause();



            if (strSQL.Contains(DateColumn == null ? "TransactionDate" : DateColumn))
            {
                buildDateRange();
                this.ribbonPageGroupPeriodCovered.Visible = true;
            }
            buildWhereClause(whereClause: whereClause);

            if (strSQL.Contains(BranchIdColumn == null ? "HostBranchId" : BranchIdColumn))
            {
                this.ribbonPageGroupBranchSelection.Visible = Enterprise.Controls.Globals.LoggedPersonnel.UserAccountIsRoaming;
            }
            // string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(dataView) + " FROM StockReceiptDetailView ";
            if (!string.IsNullOrEmpty(strWhere) && !strSQL.Contains("WHERE"))
                strSQL += " WHERE " + strWhere;

            dataView2.LoadData(session.ExecuteQuery(strSQL));

        }





        //public void LoadData(ref Enterprise.Controls.InheritedControls.XPDataView dataView, string strSQL, Session session = null)
        //{



        //    if (session == null)
        //    { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

        //    if (strSQL.Contains(DateColumn == null ? "TransactionDate" : DateColumn))
        //    {
        //        buildDateRange();
        //        this.ribbonPageGroupPeriodCovered.Visible = true;
        //    }
        //    if (strSQL.Contains(BranchIdColumn == null ? "HostBranchId" : BranchIdColumn))
        //    {
        //        buildWhereClause();
        //        this.ribbonPageGroupBranchSelection.Visible = Enterprise.Controls.Globals.LoggedPersonnel.UserAccountIsRoaming;
        //    }
        //    // string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(dataView) + " FROM StockReceiptDetailView ";
        //    if (!string.IsNullOrEmpty(strWhere))
        //        strSQL += " WHERE " + strWhere;


        //    //if (!McREAD.Utilities.Database.CFunctions.IsSqlSyntaxValid(sqlQuery: strSQL, sqlConnection: Enterprise.Controls.Globals.DefaultSqlConnection))
        //    //{
        //    //    return;
        //    //}

        //    dataView.LoadData(session.ExecuteQuery(strSQL));

        //}

        private void xfrmBaseForm_Shown(object sender, EventArgs e)
        {
            //if (OnSaveLayoutToCommonEvent != null)
            //    this.iSaveLayoutToCommon.Visibility = BarItemVisibility.Always;
            //else
            //    this.iSaveLayoutToCommon.Visibility = BarItemVisibility.Never;

            //if (OnRestoreLayoutFromCommonEvent != null)
            //    this.iRestoreLayoutFromCommon.Visibility = BarItemVisibility.Always;
            //else
            //    this.iRestoreLayoutFromCommon.Visibility = BarItemVisibility.Never;


            // this.ribbonPageGroupBranchSelection.Visible = Enterprise.Controls.Globals.LoggedPersonnel.UserAccountIsRoaming;

            if (Globals.IsModemPresent)
                this.iSendSMS.Visibility = BarItemVisibility.Always;
            else
             this.iSendSMS.Visibility = BarItemVisibility.Never;



            if (OnSaveLayoutToCommonEvent != null)
            {
                if (McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.WriteData))
                    this.iSaveLayoutToCommon.Visibility = BarItemVisibility.Always;
                else if (McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.WriteData))
                    this.iSaveLayoutToCommon.Visibility = BarItemVisibility.Always;
                else

                    this.iSaveLayoutToCommon.Visibility = BarItemVisibility.Never;
            }
            else
                this.iSaveLayoutToCommon.Visibility = BarItemVisibility.Never;

            if (OnRestoreLayoutFromCommonEvent != null)
            {
                if (McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.ReadData))
                    this.iRestoreLayoutFromCommon.Visibility = BarItemVisibility.Always;
                else
                    this.iRestoreLayoutFromCommon.Visibility = BarItemVisibility.Never;
            }
            else
                this.iRestoreLayoutFromCommon.Visibility = BarItemVisibility.Never;

        }

        private void iSaveAsNewLayout_ItemClick(object sender, ItemClickEventArgs e)
        {
            object controlType = null;
            if (this.HasGridControl(out controlType))
            {
                var xdlg = new xdlgReportConfig();
                xdlg.ParentFormName = this.GetType().FullName;
                xdlg.baseObject = controlType;
                xdlg.ShowDialog(this);
               

            }
        }



        public void LoadMenuItems(Form form) //, DevExpress.Xpo.Session session )
        {
            //  if (session == null)
            Session session = new Session();
            List<menuObject> pageGroups = new List<menuObject>();
            foreach (Control control in form.Controls)
            {
                if (control is DevExpress.XtraBars.Ribbon.RibbonControl)
                {
                    CurrentRibbon = control as DevExpress.XtraBars.Ribbon.RibbonControl;

                    #region "ribbon Page"
                    foreach (DevExpress.XtraBars.Ribbon.RibbonPageCategory item in CurrentRibbon.PageCategories)
                    {

                        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;


                        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                        key.ItemName = item.Name;
                        key.Namespace = form.GetType().Namespace;

                        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(item.Name, form.GetType().Namespace, out access, session: session))
                        if (access != null)
                        {
                            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                            key2.ItemName = item.Name;
                            key2.Namespace = form.GetType().Namespace;
                            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                            // var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(item.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                            if (ctrl != null)
                            {
                                if (ctrl.Enabled != null)
                                { }
                                //   item.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                if (ctrl.Visible != null)
                                {
                                    item.Visible = Convert.ToBoolean(ctrl.Visible);
                                    if (!item.Visible)
                                    {
                                        AppendToItemsMenu(item.Text + "-" + item.GetType().ToString(), item.Name);
                                        hiddenItems.Add(item);
                                    }
                                }
                            }
                            else
                            {
                                if (!Enterprise.Controls.Globals.IsConfigure)
                                {
                                    if (!access.HasAccess(Globals.LoggedPersonnel))
                                        item.Visible = false;
                                    else
                                        item.Visible = true;
                                }
                            }
                        }

                        foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)
                        {
                            access = null;
                            if (page is DevExpress.XtraBars.Ribbon.RibbonPage)
                            {
                                key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                                key.ItemName = item.Name;
                                key.Namespace = form.GetType().Namespace;

                                access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                                //if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(page.Name, form.GetType().Namespace, out access, session: session))

                                if (access != null)
                                {
                                    var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                    key2.ItemName = page.Name;
                                    key2.Namespace = form.GetType().Namespace;
                                    key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                    var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                    //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                    if (ctrl != null)
                                    {
                                        if (ctrl.Enabled != null)
                                        {
                                            bool isEnabled = HasAccess(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

                                            foreach (RibbonPageGroup Group in page.Groups)
                                            {
                                                Group.Enabled = isEnabled;
                                            }
                                        }
                                        //  itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                        if (ctrl.Visible != null)
                                        {
                                            page.Visible = Convert.ToBoolean(ctrl.Visible);
                                            if (!page.Visible)
                                            {
                                                AppendToItemsMenu(page.Text + "-" + page.GetType().ToString(), page.Name);
                                                hiddenItems.Add(item);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!access.HasAccess(Globals.LoggedPersonnel))
                                            page.Visible = false;
                                        else
                                            page.Visible = true;
                                    }
                                }

                            }

                        }

                        break;
                    }

                    //foreach (RibbonPage item in CurrentRibbon.Pages)
                    //{
                    //    if (item is DevExpress.XtraBars.Ribbon.RibbonPage)
                    //    {
                    //        DevExpress.XtraBars.Ribbon.RibbonPage itm = item as DevExpress.XtraBars.Ribbon.RibbonPage;
                    //        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                    //        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //        key.ItemName = itm.Name;
                    //        key.Namespace = form.GetType().Namespace;

                    //        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                    //        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, form.GetType().Namespace, out access, session: session))
                    //        if (access != null)
                    //        {
                    //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //            key2.ItemName = itm.Name;
                    //            key2.Namespace = form.GetType().Namespace;
                    //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;


                    //            //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //            if (ctrl != null)
                    //            {
                    //                if (ctrl.Enabled != null)
                    //                {
                    //                }
                    //                if (ctrl.Visible != null)
                    //                {
                    //                    itm.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                    if (!itm.Visible)
                    //                    {
                    //                        AppendToItemsMenu(itm.Text + "-" + itm.GetType().ToString(), itm.Name);
                    //                        hiddenItems.Add(item);
                    //                    }
                    //                }
                    //                //    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                //if (!isAllowed)
                    //                //{
                    //                //    itm.Visible = false;
                    //                //    AppendToItemsMenu(itm.Text, itm.Name);
                    //                //    hiddenItems.Add(item);
                    //                //}
                    //                //else
                    //                //    itm.Visible = true;
                    //            }
                    //            else
                    //            {
                    //                if (!Enterprise.Controls.Globals.IsConfigure)
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                    if (!isAllowed)
                    //                    {
                    //                        itm.Visible = false;
                    //                        AppendToItemsMenu(itm.Text + "-" + itm.GetType().ToString(), itm.Name);
                    //                        hiddenItems.Add(item);
                    //                    }
                    //                    else
                    //                        itm.Visible = true;
                    //                }
                    //                else
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                    Font font = itm.Appearance.Font;
                    //                    if (!isAllowed)
                    //                    {
                    //                        itm.Appearance.Font = new Font(font, FontStyle.Strikeout);
                    //                        // itm.Visible = false;
                    //                    }
                    //                    else
                    //                        itm.Visible = true;
                    //                }
                    //            }
                    //        }
                    //    }

                    //    foreach (RibbonPageGroup itmGrp in item.Groups)
                    //    {
                    //        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                    //        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //        key.ItemName = itmGrp.Name;
                    //        key.Namespace = form.GetType().Namespace;

                    //        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                    //        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmGrp.Name, form.GetType().Namespace, out access, session: session))
                    //        if (access != null)
                    //        {
                    //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //            key2.ItemName = itmGrp.Name;
                    //            key2.Namespace = form.GetType().Namespace;
                    //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                    //            // var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmGrp.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //            if (ctrl != null)
                    //            {
                    //                if (ctrl.Enabled != null)
                    //                    itmGrp.Enabled = Convert.ToBoolean(ctrl.Enabled);
                    //                if (ctrl.Visible != null)
                    //                {
                    //                    itmGrp.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                    if (!itmGrp.Visible)
                    //                    {
                    //                        AppendToItemsMenu(itmGrp.Text + "-" + itmGrp.GetType().ToString(), itmGrp.Name);
                    //                        hiddenItems.Add(itmGrp);
                    //                    }
                    //                }
                    //            }
                    //            else
                    //            {
                    //                //bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                if (!Enterprise.Controls.Globals.IsConfigure)
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);

                    //                    if (!isAllowed)
                    //                        itmGrp.Visible = false;
                    //                    else
                    //                        itmGrp.Visible = true;
                    //                }
                    //                else
                    //                {

                    //                    //Font font = itmGrp..Appearance.Font;
                    //                    //if (!isAllowed)
                    //                    //    itmGrp.Appearance.Font = new Font(font, FontStyle.Strikeout));

                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    #endregion "ribbon Page"



                    foreach (var item in CurrentRibbon.Items)
                    {

                        DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
                        DevExpress.XtraBars.Ribbon.RibbonPageGroup pageGroup = null;
                        DevExpress.XtraBars.BarItem itm = item as DevExpress.XtraBars.BarItem;
                        if (itm != null)
                        {
                            if (itm.Links.Count > 0)
                            {
                                collection = itm.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;

                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }


                        }

                        if (item is DevExpress.XtraBars.BarItem)
                        {
                            DevExpress.XtraBars.BarItem itmA = item as DevExpress.XtraBars.BarItem;

                            if (itmA.Links.Count > 0)
                            {
                                collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }


                        }

                        #region skipped, Commented
                        if (item is DevExpress.XtraBars.BarButtonItem)
                        {
                            DevExpress.XtraBars.BarButtonItem itmA = item as DevExpress.XtraBars.BarButtonItem;


                            if (itmA.Links.Count > 0)
                            {
                                collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }

                        }

                        if (item is DevExpress.XtraBars.BarToggleSwitchItem)
                        {
                            DevExpress.XtraBars.BarToggleSwitchItem itmB = item as DevExpress.XtraBars.BarToggleSwitchItem;
                            if (itmB.Links.Count > 0)
                            {
                                collection = itmB.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }




                        }

                        if (item is DevExpress.XtraBars.BarEditItem)
                        {
                            DevExpress.XtraBars.BarEditItem itmC = item as DevExpress.XtraBars.BarEditItem;
                            if (itmC.Links.Count > 0)
                            {
                                collection = itmC.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }



                        }

                        if (item is DevExpress.XtraBars.BarButtonGroup)
                        {
                            DevExpress.XtraBars.BarButtonGroup itmD = item as DevExpress.XtraBars.BarButtonGroup;
                            if (itmD.Links.Count > 0)
                            {
                                collection = itmD.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }



                        }
                        #endregion



                        if (pageGroup != null)
                        {
                            XPCollection menuItems = CustomMenuItem.GetByPageGroupName(pageGroup.Name);
                            if (menuItems.Count > 0)
                            {
                                if (IsPageGroupExist(pageGroups, pageGroup))
                                {
                                    continue;
                                }
                                var menu = new menuObject();
                                menu.pageGroup = pageGroup;
                                menu.menuItemList = new List<object>();

                                foreach (CustomMenuItem menuItem in menuItems)
                                {
                                    BarButtonItem itemNewButtonA = new BarButtonItem();
                                    itemNewButtonA.Caption = menuItem.Caption;
                                    itemNewButtonA.Name = menuItem.CompositeKeyField.MenuItemName;

                                    menuItem.Tag += "," + Convert.ToInt16(menuItem.IsLoadDataOnOpen);

                                    itemNewButtonA.Tag = Convert.ToString(menuItem.Tag).Split(',');
                                    itemNewButtonA.ItemClick += CustomMenuBarItem_ItemClick;
                                    //pageGroup.ItemLinks.Add(itemNewButtonA);
                                    menu.menuItemList.Add(itemNewButtonA);
                                }

                                pageGroups.Add(menu);
                            }
                        }

                    }


                }
            }

            foreach (menuObject ribbonItem in pageGroups)
            {
                foreach (object obj in ribbonItem.menuItemList)
                    ribbonItem.pageGroup.ItemLinks.Add(obj as BarButtonItem);

            }
            pageGroups = null;

        }

       public bool IsPageGroupExist(List<menuObject> pageGroups, RibbonPageGroup pg)
        {
            bool retVal = false;
            foreach (menuObject itm in pageGroups)
            {
                if (itm.pageGroup.Equals(pg))
                {
                    retVal = true;
                    break;
                }
            }
            return retVal;
        }

       public static void CustomMenuBarItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            // BarButtonItem item = (BarButtonItem)sender;

            string[] p_parameter = (string[])e.Item.Tag;
            if (p_parameter.Length > 0)
            {
                if (p_parameter[0].ToString().Contains("."))
                {
                    Type type = Type.GetType(p_parameter[0].ToString()); //target type

                    if (type != null)//  Enterprise.Controls.Forms.xfrmDataBrowser xfrm;
                    {
                        bool isLoaded = false;
                        string threadName = string.Empty;
                        //if (this.HasChildren)
                        foreach (Form frm in Application.OpenForms)
                        {
                            string nm = frm.GetType().Name;
                            if (frm.GetType().Name.Equals(type.Name))
                            {

                                foreach (Thread thread in Enterprise.Controls.Helpers.FormHelper.Threads)
                                {
                                    if (thread.Name.Equals(e.Item.Name))
                                    {
                                        thread.IsBackground = false;
                                        isLoaded = true;
                                    }
                                }

                                frm.Invoke(new Action(delegate
                                {
                                    frm.Activate();

                                }));
                            }

                        }
                        if (!isLoaded)
                        {
                            //DocumentType docType = DocumentType.GetByDocCode(Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode);
                            //if (docType == null)
                            //{
                            //    MessageBox.Show("Document Code for Check Voucher Not Set");
                            //    return;
                            //}
                            threadName = e.Item.Name;
                            Thread thread = new Thread(x =>
                            {
                                var xfrm = (Form)Activator.CreateInstance(type); // an instance of target type
                                                                                 // x.Name = e.Item.Name;
                                xfrm.Tag = p_parameter;
                                if (xfrm is xtraForm)
                                    if (!((xtraForm)xfrm).IsUseSkin)
                                    {
                                        // ((xtraForm)xfrm).SkinName = Enterprise.Controls.Helpers.FormHelper.GetSkin(e.Item.Name).ToString();
                                        //  ((xtraForm)xfrm).defaultLookAndFeel1.LookAndFeel.SkinName = ((xtraForm)xfrm).SkinName;
                                        // //  xfrm.lookAndFeel = DefaultLookAndFeel.LookAndFeel;
                                    }
                                xfrm.Refresh();
                                xfrm.Focus();
                                xfrm.ShowDialog();
                            });

                            thread.SetApartmentState(ApartmentState.STA);
                            thread.Name = threadName;
                            //  Program.threads.Add(thread);

                            thread.Start();

                        }
                    }

                    else
                    {
                        Enterprise.Controls.Helpers.FormHelper.CustomBarItem_ItemClick(sender, e);
                    }



                }
            }
        }

        private void ribbonControl0_Click(object sender, EventArgs e)
        {

        }

        private void xfrmBaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveRibbonLayoutToXML(this, this.ribbonControl0);

        }

        private void iDesignMode_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        public void ChangeFormCaption()
        {
            // Create a simple input dialog
            string newCaption = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new Form Caption:",
                "Change Form Caption",
                this.Text,
                -1, -1);

            if (!string.IsNullOrEmpty(newCaption))
            {
                this.Text = newCaption;
                SaveFormCaption();
                MessageBox.Show($"Form caption changed to: {newCaption}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public void SaveFormCaption()
        {
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            System.Xml.XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement root = doc.DocumentElement;
            doc.InsertBefore(xmlDeclaration, root);
            XmlElement rootEl = doc.CreateElement(string.Empty, "Caption", string.Empty);

           

                XmlElement level1 = doc.CreateElement(string.Empty, "FormCaption", string.Empty);
                level1.SetAttribute("Title", Convert.ToString(this.Text));
                //level1.SetAttribute("Value", Convert.ToString(ctl.Value));
                //if (ctl.CheckState == CheckState.Checked)
                //    level1.SetAttribute("Checked", Convert.ToString(true));
                //else
                //    level1.SetAttribute("Checked", Convert.ToString(false));

                //level1.SetAttribute("Enabled", Convert.ToString(ctl.Enabled.ToString()));

                rootEl.AppendChild(level1);
          

            doc.AppendChild(rootEl);

            McREAD.Utilities.CFunctions.SaveXML(doc, "FormCaption");

        }

        public void ReadFormCaption()
        {
            XmlDocument xDoc = McREAD.Utilities.CFunctions.LoadXML("FormCaption");
            if (xDoc != null)
                if (xDoc.HasChildNodes)
                {

                    foreach (XmlNode entry in xDoc.DocumentElement.ChildNodes)
                    {
                        this.Text = Convert.ToString(entry.Attributes["Title"]?.InnerText);
                        break;
                    }
                }
        }

        private void iChangeFormCaption_ItemClick(object sender, ItemClickEventArgs e)
        {
            ChangeFormCaption();
        }
    }


}
