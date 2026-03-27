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
    [UserRepositoryItem("RegisterMcSearchLookUpEdit")]
    public class RepositoryItemMcSearchLookUpEdit : RepositoryItemSearchLookUpEdit
    {
        static RepositoryItemMcSearchLookUpEdit()
        {
            RegisterMcSearchLookUpEdit();
        }

        public const string CustomEditName = "McSearchLookUpEdit";

        public RepositoryItemMcSearchLookUpEdit()
        {
        }

        public override string EditorTypeName => CustomEditName;

        public static void RegisterMcSearchLookUpEdit()
        {
            Image img = null;
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(CustomEditName, typeof(McSearchLookUpEdit), typeof(RepositoryItemMcSearchLookUpEdit), typeof(McSearchLookUpEditViewInfo), new McSearchLookUpEditPainter(), true, img));
        }

        public override void Assign(RepositoryItem item)
        {
            BeginUpdate();
            try
            {
                base.Assign(item);
                RepositoryItemMcSearchLookUpEdit source = item as RepositoryItemMcSearchLookUpEdit;
                if (source == null) return;
                //
            }
            finally
            {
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
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // RepositoryItemMcSearchLookUpEdit
            // 
            this.PopupWidthMode = DevExpress.XtraEditors.PopupWidthMode.ContentWidth;
            this.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.RepositoryItemMcSearchLookUpEdit_CloseUp);
            this.Popup += new System.EventHandler(this.RepositoryItemMcSearchLookUpEdit_Popup);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        private void RepositoryItemMcSearchLookUpEdit_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (e.PressedButton == BlobSimpleButtonType.Ok)
            {
                McSearchLookUpEdit source = (McSearchLookUpEdit)sender;
                McGridView view = source.Properties.View as McGridView;
                if (view != null)
                {
                    source.SaveGridLayout(source.Name, viewName: view.Name);
                }
            }
        }

        private void RepositoryItemMcSearchLookUpEdit_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit source = (McSearchLookUpEdit)sender;
            McGridView view = source.Properties.View as McGridView;
            if (view != null)
            {
                source.RestoreGridLayout(source.Name, viewName: view.Name);
            }
        }
    }

    [ToolboxItem(true)]
    public class McSearchLookUpEdit : SearchLookUpEdit
    {
        static McSearchLookUpEdit()
        {
            RepositoryItemMcSearchLookUpEdit.RegisterMcSearchLookUpEdit();
        }

        public McSearchLookUpEdit()
        {
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public new RepositoryItemMcSearchLookUpEdit Properties => base.Properties as RepositoryItemMcSearchLookUpEdit;

        public override string EditorTypeName => RepositoryItemMcSearchLookUpEdit.CustomEditName;

        protected override PopupBaseForm CreatePopupForm()
        {
            return new McSearchLookUpEditPopupForm(this);
        }
    }

    public class McSearchLookUpEditViewInfo : SearchLookUpEditBaseViewInfo
    {
        public McSearchLookUpEditViewInfo(RepositoryItem item) : base(item)
        {
        }
    }

    public class McSearchLookUpEditPainter : ButtonEditPainter
    {
        public McSearchLookUpEditPainter()
        {
        }
    }

    public class McSearchLookUpEditPopupForm : PopupSearchLookUpEditForm
    {
        public McSearchLookUpEditPopupForm(McSearchLookUpEdit ownerEdit) : base(ownerEdit)
        {
        }
    }
}
