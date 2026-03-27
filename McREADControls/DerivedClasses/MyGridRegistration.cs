using System;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.Handler;
using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraGrid.Registrator;

namespace Enterprise.Controls.DerivedClasses
{
	public class McGridViewInfoRegistrator : GridInfoRegistrator {
		public override string ViewName { get { return "McGridView"; } }
		public override BaseView CreateView(DevExpress.XtraGrid.GridControl grid) 
		{ 
			var view = new McGridView(grid as DevExpress.XtraGrid.GridControl);

			return view;
		}
		public override BaseViewInfo CreateViewInfo(BaseView view) { return new McGridViewInfo(view as McGridView); } 
		public override BaseViewHandler CreateHandler(BaseView view) { return new McGridHandler(view as McGridView); }
	}
}
