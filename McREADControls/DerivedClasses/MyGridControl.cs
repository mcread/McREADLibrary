using System;
using System.ComponentModel;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Registrator;
using DevExpress.Xpo;

namespace Enterprise.Controls.DerivedClasses
{
    [ToolboxItem(true)]

    public class McGridControl : DevExpress.XtraGrid.GridControl {    


        public Session session
        {
            get;
            set;
        }
        public McGridControl() :base()
        {

        }
        public string ParentFormName
        {
            get;
            set;
        }
        public int GridViewWidth
        {
            get;
            set;
        }

        public string DatabaseObjectName
        {
            get;
            set;
        }

        public string DatabaseObjectType
        {
            get;
            set;
        }

        protected override BaseView CreateDefaultView() {
			return CreateView("McGridView");
		}
        protected override void RegisterAvailableViewsCore(InfoCollection collection)
        {
            base.RegisterAvailableViewsCore(collection);
            collection.Add(new McGridViewInfoRegistrator());
        }

        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
