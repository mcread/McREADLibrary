using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Popup;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Views.Base;
using Enterprise.Controls.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;

namespace Enterprise.Controls.DerivedClasses
{
    [UserRepositoryItem("RegisterMcSearchLokUpEditCostCenter")]
    public class RepositoryItemMcSearchLokUpEditCostCenter : RepositoryItemSearchLookUpEdit
    {
        static RepositoryItemMcSearchLokUpEditCostCenter()
        {
            RegisterMcSearchLokUpEditCostCenter();
        }

        private InheritedControls.XPDataView xpDataViewCostCenter;
        public const string CustomEditName = "McSearchLokUpEditCostCenter";

        public RepositoryItemMcSearchLokUpEditCostCenter()
        {
        }

        public override string EditorTypeName => CustomEditName;

        public static void RegisterMcSearchLokUpEditCostCenter()
        {
            Image img = null;
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(CustomEditName, typeof(McSearchLokUpEditCostCenter), typeof(RepositoryItemMcSearchLokUpEditCostCenter), typeof(McSearchLokUpEditCostCenterViewInfo), new McSearchLokUpEditCostCenterPainter(), true, img));
        }

        public override void Assign(RepositoryItem item)
        {
            BeginUpdate();
            try
            {
                base.Assign(item);
                RepositoryItemMcSearchLokUpEditCostCenter source = item as RepositoryItemMcSearchLokUpEditCostCenter;
                if (source == null) return;
                //
            }
            finally
            {
                if (xpDataViewCostCenter == null)
                    InitializeComponent();
                if (xpDataViewCostCenter.Count==0)
                    LoadCostCenter();

                EndUpdate();
            }
        }

        protected override ColumnView CreateViewInstance()
        {
            return new McGridView();

        }
        protected override DevExpress.XtraGrid.GridControl CreateGrid()
        {
            return new McGridControl();
        }

        private void InitializeComponent()
        {
            this.xpDataViewCostCenter = new Enterprise.Controls.InheritedControls.XPDataView();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // xpDataViewCostCenter
            // 
            this.xpDataViewCostCenter.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CostCenterId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CostCenterName", typeof(string))});
            this.xpDataViewCostCenter.session = null;
            this.xpDataViewCostCenter.ViewName = "CostCenterView";
            this.xpDataViewCostCenter.WhereClause = null;
            // 
            // RepositoryItemMcSearchLokUpEditCostCenter
            // 
            this.DataSource = this.xpDataViewCostCenter;
            this.DisplayMember = "CostCenterName";
            this.ValueMember = "CostCenterId";
            this.NullText = "";
            this.PopupWidthMode = DevExpress.XtraEditors.PopupWidthMode.ContentWidth;
            //this.ValueMember = "CostCenterId";
           // this.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.RepositoryItemMcSearchLokUpEditCostCenter_CloseUp);
           // this.Popup += new System.EventHandler(this.RepositoryItemMcSearchLokUpEditCostCenter_Popup);
           // this.BeforePopup += new System.EventHandler(this.RepositoryItemMcSearchLokUpEditCostCenter_BeforePopup);
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        private void RepositoryItemMcSearchLokUpEditCostCenter_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (e.PressedButton == BlobSimpleButtonType.Ok)
            {
                McSearchLokUpEditCostCenter source = (McSearchLokUpEditCostCenter)sender;
                McGridView view = source.Properties.View as McGridView;
                if (view != null)
                {
                    source.SaveGridLayout(source.Name, viewName: view.Name);
                }
            }
        }

        private void RepositoryItemMcSearchLokUpEditCostCenter_Popup(object sender, EventArgs e)
        {
            McSearchLokUpEditCostCenter source = (McSearchLokUpEditCostCenter)sender;
            McGridView view = source.Properties.View as McGridView;
            if (view != null)
            {
                source.RestoreGridLayout(source.Name, viewName: view.Name);
            }
        }

        private void RepositoryItemMcSearchLokUpEditCostCenter_BeforePopup(object sender, EventArgs e)
        {
            if (xpDataViewCostCenter.Count == 0)
                LoadCostCenter();
        }

        public string SelectedHostBranchIds
        {
            get;
            set;
        }

        public void LoadCostCenter()
        {
            if (string.IsNullOrEmpty(SelectedHostBranchIds))
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive=1 AND HostBranchId=" + Globals.DefaultBranch.BranchId;
            }
            else
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive = 1 AND HostBranchId IN (" + SelectedHostBranchIds + ")";
            }            


            this.xpDataViewCostCenter.LoadData();

        }


    }

    [ToolboxItem(true)]
    public class McSearchLokUpEditCostCenter : SearchLookUpEdit
    {
        static McSearchLokUpEditCostCenter()
        {
            RepositoryItemMcSearchLokUpEditCostCenter.RegisterMcSearchLokUpEditCostCenter();
        }

        public McSearchLokUpEditCostCenter()
        {
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public new RepositoryItemMcSearchLokUpEditCostCenter Properties => base.Properties as RepositoryItemMcSearchLokUpEditCostCenter;

        public override string EditorTypeName => RepositoryItemMcSearchLokUpEditCostCenter.CustomEditName;

        protected override PopupBaseForm CreatePopupForm()
        {
            return new McSearchLokUpEditCostCenterPopupForm(this);
        }
    }

    public class McSearchLokUpEditCostCenterViewInfo : SearchLookUpEditBaseViewInfo
    {
        public McSearchLokUpEditCostCenterViewInfo(RepositoryItem item) : base(item)
        {
        }
    }

    public class McSearchLokUpEditCostCenterPainter : ButtonEditPainter
    {
        public McSearchLokUpEditCostCenterPainter()
        {
        }
    }

    public class McSearchLokUpEditCostCenterPopupForm : PopupSearchLookUpEditForm
    {
        public McSearchLokUpEditCostCenterPopupForm(McSearchLokUpEditCostCenter ownerEdit) : base(ownerEdit)
        {
        }
    }
}
