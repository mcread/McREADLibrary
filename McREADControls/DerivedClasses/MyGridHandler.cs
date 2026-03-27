using System;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;

namespace Enterprise.Controls.DerivedClasses
{
	public class McGridHandler : DevExpress.XtraGrid.Views.Grid.Handler.GridHandler {
		public McGridHandler(DevExpress.XtraGrid.Views.Grid.GridView gridView) : base(gridView) {}

		protected override void OnKeyDown(KeyEventArgs e) {
			base.OnKeyDown(e);
			if(e.KeyData == Keys.Delete && View.State == GridState.Normal)
				View.DeleteRow(View.FocusedRowHandle);
		}
	}
}
