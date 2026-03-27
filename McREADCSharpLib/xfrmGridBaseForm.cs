using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraPrinting;
using DevExpress.XtraBars ;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraVerticalGrid;

namespace McREAD.Utilities
{
    public partial class xfrmBaseForm : McREAD.Utilities.xtraForm
    {
        public xfrmBaseForm()
        {
            InitializeComponent();

            base.progressBarControl0 = new DevExpress.XtraEditors.ProgressBarControl();
            this.iClose.Tag = this.Tag;
            this.iNew.Tag = this.Tag;
            this.iRefresh.Tag = this.Tag;
            this.iPrint.Tag = this.Tag;
            this.iPrintPreview.Tag = this.Tag;
            this.iSave.Tag = this.Tag;
            
            
        }


        public bool IsSaveLayoutToElseWhere
        {
            get;
            set;
        }

        public bool IsRestoreLayoutFromElseWhere
        {
            get;
            set;
        }

        public StringAlignment SubHeadingAlignnment
        {
            get { return _Alignmenet; }
            set
            {
                _Alignmenet = value;
            }
        }



        public StringAlignment SubHeading2Allignment
        {
            get { return _SubHeading2Allignment; }
            set
            {
                _SubHeading2Allignment = value;
            }
        }


        public string SubHeading2
        {
            get { return _SubHeading2; }
            set
            {
                _SubHeading2 = value;
            }
        }

        public string SubHeading3
        {
            get { return _SubHeading3; }
            set
            {
                _SubHeading3 = value;
            }
        }

        public StringAlignment SubHeading3Allignment
        {
            get { return _SubHeading2Allignment; }
            set
            {
                _SubHeading2Allignment = value;
            }
        }


        public string ReportHeader
        {
            get { return _ReportHeaderName; }
            set
            {
                _ReportHeaderName = value;
            }
        }


        public string SubHeading
        {
            get { return _SubHeading; }
            set
            {
                _SubHeading = value;
            }
        }


        public string CompanyAddress
        {
            get { return _CompanyAddress; }
            set
            {
                _CompanyAddress = value;
            }
        }
        public string CompanyAddress2
        {
            get { return _CompanyAddress2; }
            set
            {
                _CompanyAddress2 = value;
            }
        }

        public string CompanyBusinessName
        {
            get { return _CompanyName; }
            set
            {
                _CompanyName = value;
            }
        }

        string _BranchName;
        public string BranchName
        {
            get { return _BranchName; }
            set
            {
                _BranchName = value;
            }
        }
        public string InnerPageFooter
        {
            get { return _InnerPageFooter; }
            set
            {
                _InnerPageFooter = value;
            }
        }

        public StringAlignment InnerPageFooterAlignment
        {
            get { return _InnerPageFooterAlignment; }
            set
            {
                _InnerPageFooterAlignment = value;
            }
        }


        private StringAlignment _InnerPageFooterAlignment;
        private string _InnerPageFooter;
        private StringAlignment _SubHeading2Allignment;
        private StringAlignment _SubHeading3Allignment;
        private StringAlignment _Alignmenet;
        private string _SubHeading2;
        private string _SubHeading3;
        private string _SubHeading;
        private string _CompanyAddress;
        private string _CompanyAddress2;
        private string _CompanyName;
        private string _ReportHeaderName;

        //  public McREAD.Utilities.CFunctions cfunctions = new CFunctions();

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnRestoreDefaultLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRestoreDefaultLayoutActivatedEventHandler OnRestoreDefaultLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRestoreDefaultLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnRestoreDefaultLayoutActivatedEvent != null)
                OnRestoreDefaultLayoutActivatedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        //  public delegate void OnShowWaitFormActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public new event OnShowWaitFormActivatedEventHandler OnShowWaitFormActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected new virtual void RaiseOnShowWaitFormActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnShowWaitFormActivatedEvent != null)
                OnShowWaitFormActivatedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        // public delegate void OnCloseWaitFormActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public new event OnCloseWaitFormActivatedEventHandler OnCloseWaitFormActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected new virtual void RaiseOnCloseWaitFormActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCloseWaitFormActivatedEvent != null)
                OnCloseWaitFormActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnRestoreLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRestoreLayoutActivatedEventHandler OnRestoreLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRestoreLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnRestoreLayoutActivatedEvent != null)
                OnRestoreLayoutActivatedEvent(this, new EventArgs());
        }

        public delegate void OnRefreshDataActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRefreshDataActivatedEventHandler OnRefreshDataActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRefreshDataActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnRefreshDataActivatedEvent != null)
                OnRefreshDataActivatedEvent(this, new EventArgs());
        }



        public delegate void OnNewEntryActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnNewEntryActivatedEventHandler OnNewEntryActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnNewEntryActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnNewEntryActivatedEvent != null)
                OnNewEntryActivatedEvent(this, new EventArgs());
        }



        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSaveLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSaveLayoutActivatedEventHandler OnSaveLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSaveLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSaveLayoutActivatedEvent != null)
                OnSaveLayoutActivatedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSaveActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSaveActivatedEventHandler OnSaveActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSaveActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSaveActivatedEvent != null)
                OnSaveActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPrintActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPrintActivatedEventHandler OnPrintActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPrintActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPrintActivatedEvent != null)
                OnPrintActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPrintPreviewActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPrintPreviewActivatedEventHandler OnPrintPreviewActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPrintPreviewActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPrintPreviewActivatedEvent != null)
                OnPrintPreviewActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnReportHeaderExtendEventHandler(object sender, ref CreateAreaEventArgs e);

        // Declare the event.
        public event OnReportHeaderExtendEventHandler OnReportHeaderExtendEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnDeleteLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDeleteLayoutActivatedEventHandler OnDeleteLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDeleteLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDeleteLayoutActivatedEvent != null)
                OnDeleteLayoutActivatedEvent(this, new EventArgs());
        }



        protected virtual void RaiseOnReportHeaderExtendEvent(ref CreateAreaEventArgs e)
        {
            // Raise the event by using the () operator.
            if (OnReportHeaderExtendEvent != null)
                OnReportHeaderExtendEvent(this, ref e);
        }


        public delegate void OnAcceptActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnAcceptActivatedEventHandler OnAcceptActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnAcceptActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnAcceptActivatedEvent != null)
                OnAcceptActivatedEvent(this, new EventArgs());
        }



        public delegate void OnEditEntryActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnEditEntryActivatedEventHandler OnEditEntryActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnEditEntryActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnEditEntryActivatedEvent != null)
                OnEditEntryActivatedEvent(this, new EventArgs());
        }



        public delegate void OnDeleteEntryActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDeleteEntryActivatedEventHandler OnDeleteEntryActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDeleteEntryActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDeleteEntryActivatedEvent != null)
                OnDeleteEntryActivatedEvent(this, new EventArgs());
        }


        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        private void iPrint_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnPrintActivatedEvent();
        }

        private void iPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnPrintPreviewActivatedEvent();
        }

        private void iSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnSaveActivatedEvent();
        }


        private void iSaveToXML_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnSaveLayoutActivatedEvent();
        }

        private void iRestoreLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnRestoreLayoutActivatedEvent();
        }

        private void iRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnRefreshDataActivatedEvent();
        }

        protected virtual void printableComponentLink1_CreateReportHeaderArea(object sender, CreateAreaEventArgs e)
        {
            int x = 0; int y = 0; int z = 2;
            e.Graph.Modifier = BrickModifier.InnerPageHeader;
            e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Center);

            int i = 0;

            if (this.CompanyBusinessName != null)
            {
                e.Graph.Font = new Font("Tahoma", 12, FontStyle.Bold);

                RectangleF rec = new RectangleF(x, y, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);

                // e.Graph.Modifier = BrickModifier.ReportHeader;
                e.Graph.DrawString(CompanyBusinessName, Color.Black, rec, BorderSide.None);

                if (this.BranchName != null)
                {
                    i++;
                    y += e.Graph.Font.Height + z;
                    e.Graph.Font = new Font("Tahoma", 10, FontStyle.Bold);
                    RectangleF rec2 = new RectangleF(x, y * 1, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);
                    e.Graph.DrawString(BranchName, Color.Black, rec2, BorderSide.None);
                }

                if (this.CompanyAddress != null)
                {
                    i++;
                    y += e.Graph.Font.Height + z;
                    e.Graph.Font = new Font("Tahoma", 10, FontStyle.Regular);
                    RectangleF rec2 = new RectangleF(x, y * 1, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);
                    e.Graph.DrawString(CompanyAddress, Color.Black, rec2, BorderSide.None);
                }
                if (this.CompanyAddress2 != null)
                {
                    i++;
                    y += e.Graph.Font.Height + z;
                    e.Graph.Font = new Font("Tahoma", 10, FontStyle.Regular);
                    RectangleF rec2 = new RectangleF(x, y * 1, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);
                    e.Graph.DrawString(CompanyAddress2, Color.Black, rec2, BorderSide.None);
                }


            }
            i++;
            y += Convert.ToInt32((e.Graph.Font.Height * 1.5));
            e.Graph.Font = new Font("Tahoma", 14, FontStyle.Bold);
            e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Center);
            RectangleF rec1 = new RectangleF(x, y * 1, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);
            //e.Graph.Modifier = BrickModifier.InnerPageHeader;
            if (ReportHeader == null)
                ReportHeader = this.Text.Trim();
            e.Graph.DrawString(ReportHeader, Color.Black, rec1, BorderSide.None);

            if (SubHeading != null)
            {
                i++;
                y += Convert.ToInt32((e.Graph.Font.Height * 1.5));
                e.Graph.Font = new Font("Courier", 10, FontStyle.Regular);
                RectangleF rec3 = new RectangleF(x, y, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);
                e.Graph.StringFormat = new BrickStringFormat(this.SubHeadingAlignnment);
                e.Graph.Modifier = BrickModifier.InnerPageHeader;
                e.Graph.DrawString(SubHeading, Color.Black, rec3, BorderSide.None);

            }
            if (SubHeading2 != null)
            {
                i++;
                y += e.Graph.Font.Height + z;
                e.Graph.Font = new Font("Courier", 10, FontStyle.Regular);
                RectangleF rec3 = new RectangleF(x, y, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);
                e.Graph.StringFormat = new BrickStringFormat(this.SubHeading2Allignment);
                // e.Graph.Modifier = BrickModifier.InnerPageHeader;
                e.Graph.DrawString(SubHeading2, Color.Black, rec3, BorderSide.None);
            }
            if (SubHeading3 != null)
            {
                i++;
                y += e.Graph.Font.Height + z;
                e.Graph.Font = new Font("Courier", 10, FontStyle.Regular);
                RectangleF rec3 = new RectangleF(x, y, e.Graph.ClientPageSize.Width, e.Graph.Font.Height);
                e.Graph.StringFormat = new BrickStringFormat(this.SubHeading3Allignment);
                // e.Graph.Modifier = BrickModifier.InnerPageHeader;
                e.Graph.DrawString(SubHeading3, Color.Black, rec3, BorderSide.None);
            }
        }

        protected virtual void CreateHeaderArea(object sender, CreateAreaEventArgs e)
        {

        }



        public virtual void xfrmBaseForm_Load(object sender, EventArgs e)
        {
            ShowWaitForm();
            ReportHeader = this.Text;

        }

        private void printingSystem1_BeforeBuildPages(object sender, EventArgs e)
        {

        }

        private void iNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnNewEntryActivatedEvent();
        }

        private void bsiUtil_ItemDoubleClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BarSubItem bar = e.Item as BarSubItem;
            bar.Enabled = !bar.Enabled;
        }

        private void iDefaultLayout_ItemClick(object sender, ItemClickEventArgs e)
        {
            RaiseOnRestoreDefaultLayoutActivatedEvent();
        }

        private void xfrmBaseForm_Shown(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                //Hide buttons which have no event handler
                if (OnSaveLayoutActivatedEvent != null)
                    this.iSaveToXML.Visibility = BarItemVisibility.Always;
                else
                    this.iSaveToXML.Visibility = BarItemVisibility.Never;

                if (OnRestoreLayoutActivatedEvent != null)
                    this.iRestoreLayout.Visibility = BarItemVisibility.Always;
                else
                    this.iRestoreLayout.Visibility = BarItemVisibility.Never;

                if (OnRestoreDefaultLayoutActivatedEvent != null)
                    this.iDefaultLayout.Visibility = BarItemVisibility.Always;
                else
                    this.iDefaultLayout.Visibility = BarItemVisibility.Never;

                if (OnDeleteLayoutActivatedEvent != null)
                    this.iDeleteLayout.Visibility = BarItemVisibility.Always;
                else
                    this.iDeleteLayout.Visibility = BarItemVisibility.Never;

                if (OnRefreshDataActivatedEvent != null)
                    this.iRefresh.Visibility = BarItemVisibility.Always;
                else
                    this.iRefresh.Visibility = BarItemVisibility.Never;

                if (OnPrintPreviewActivatedEvent != null)
                    this.iPrintPreview.Visibility = BarItemVisibility.Always;
                else
                    this.iPrintPreview.Visibility = BarItemVisibility.Never;

                if (OnPrintActivatedEvent != null)
                    this.iPrint.Visibility = BarItemVisibility.Always;
                else
                    this.iPrint.Visibility = BarItemVisibility.Never;

                if (OnSaveActivatedEvent != null)
                    this.iSave.Visibility = BarItemVisibility.Always;
                else
                    this.iSave.Visibility = BarItemVisibility.Never;

                if (OnNewEntryActivatedEvent != null)
                    this.iNew.Visibility = BarItemVisibility.Always;
                else
                    this.iNew.Visibility = BarItemVisibility.Never;

                if (OnEditEntryActivatedEvent != null)
                    this.iEdit.Visibility = BarItemVisibility.Always;
                else
                    this.iEdit.Visibility = BarItemVisibility.Never;

                if (OnDeleteEntryActivatedEvent != null)
                    this.iDelete.Visibility = BarItemVisibility.Always;
                else
                    this.iDelete.Visibility = BarItemVisibility.Never;

                if (this.OnAcceptActivatedEvent != null)
                    this.iOK.Visibility = BarItemVisibility.Always;
                else
                    this.iOK.Visibility = BarItemVisibility.Never;

                List<Control> allGridView = GetAllControls(this);

                CloseWaitForm();
            }
        }

        private List<Control> GetAllControls(Control container, List<Control> list)
        {
            foreach (Control c in container.Controls)
            {
                if (c is SearchLookUpEdit)
                {
                    if (((SearchLookUpEdit)c).Properties.View.GetType().GetProperty("ParentFormName") != null)
                        ((SearchLookUpEdit)c).Properties.View.GetType().GetProperty("ParentFormName").SetValue(((SearchLookUpEdit)c).Properties.View, this.Name);
                    list.Add(c);
                }

                if (c is DevExpress.XtraGrid.GridControl)
                {
                    if (c.GetType().GetProperty("ParentFormName") != null)
                        c.GetType().GetProperty("ParentFormName").SetValue(c, this.Name);

                    foreach (BaseView view in ((DevExpress.XtraGrid.GridControl)c).Views)
                    {
                        if (view.GetType().GetProperty("ParentFormName") != null)
                            view.GetType().GetProperty("ParentFormName").SetValue(view, this.Name);
                        list.Add(c);
                    }
                }
                if (c is DevExpress.XtraVerticalGrid.VGridControl)
                {
                    if (c.GetType().GetProperty("ParentFormName") != null)
                        c.GetType().GetProperty("ParentFormName").SetValue(c, this.Name);
                }

                if (c.Controls.Count > 0)
                    list = GetAllControls(c, list);
            }

            return list;
        }
        private List<Control> GetAllControls(Control container)
        {
            return GetAllControls(container, new List<Control>());
        }

        protected virtual void printableComponentLink1_CreateMarginalFooterArea(object sender, CreateAreaEventArgs e)
        {
            //RectangleF rec3 = new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 20);
            //e.Graph.Font = new Font("Tahoma", 10, FontStyle.Regular);
            //e.Graph.StringFormat = new BrickStringFormat(this.InnerPageFooterAlignment);
            //e.Graph.Modifier = BrickModifier.InnerPageFooter;
            //e.Graph.DrawString(InnerPageFooter, Color.Black, rec3, BorderSide.None);
        }

        private void xfrmBaseForm_OnCloseWaitFormActivatedEvent(object sender, EventArgs e)
        {
            RaiseOnDeleteEntryActivatedEvent();
        }

        private void xfrmBaseForm_OnShowWaitFormActivatedEvent(object sender, EventArgs e)
        {

        }

        private void iDeleteLayout_ItemClick(object sender, ItemClickEventArgs e)
        {
            RaiseOnDeleteLayoutActivatedEvent();
        }

        private void iOK_ItemClick(object sender, ItemClickEventArgs e)
        {
            // iOK.Tag = null;
            //  DialogResult = DialogResult.OK;
            RaiseOnAcceptActivatedEvent();
        }

        private void iEdit_ItemClick(object sender, ItemClickEventArgs e)
        {
            RaiseOnEditEntryActivatedEvent();
        }

        private void iDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            RaiseOnDeleteEntryActivatedEvent();
        }

        public OpenFileDialog openFileDialog
        {
            get;
            set;
        }

        public string folderPath
        {
            get;
            set;
        }
        private void xfrmBaseForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.S && e.Alt && e.Control)
            {
                IsSaveLayoutToElseWhere = !IsSaveLayoutToElseWhere;
                MessageBox.Show("Save Layout To ElseWhere is " + (IsSaveLayoutToElseWhere ? "Activated" : "De-Activated"));
                if (IsSaveLayoutToElseWhere)
                    folderPath = McREAD.Utilities.CFunctions.GetFolderPath(IsForWriteAccess: true);

            }
            if (e.KeyCode == Keys.R && e.Alt && e.Control)
            {
                IsRestoreLayoutFromElseWhere = !IsRestoreLayoutFromElseWhere;
                MessageBox.Show("Restore Layout From ElseWhere is " + (IsRestoreLayoutFromElseWhere ? "Activated" : "De-Activated"));
                if (IsRestoreLayoutFromElseWhere)
                    openFileDialog = McREAD.Utilities.CFunctions.OpenFile(dlgTitle: "Restore Layout", dlgFilter: "XML Files|*.xml");

            }
        }

        private void xfrmBaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Check a condition (e.g., a flag) to determine if the form should be closed or not
            if (ShouldCloseWithoutDisposing)
            {
                // Set e.Cancel to true to prevent the form from being closed and disposed
                e.Cancel = true;

                // Optionally hide the form instead of closing
                this.Hide();
            }
        }


        public void restoreRibbonLayout(XtraForm source, DevExpress.XtraBars.Ribbon.RibbonControl ribbon)

        {
            //Xtraform frm = this as Xtraform;
            McREAD.Utilities.CFunctions.RestoreRibbonLayoutFromXML(xtraForm:source, rbn:ref ribbon);

        }

        public void SaveRibbonLayout(XtraForm source, DevExpress.XtraBars.Ribbon.RibbonControl ribbon)
        {
            McREAD.Utilities.CFunctions.SaveRibbonLayoutToXML(xtraForm: source, rbn: ribbon);

        }



    }
}
