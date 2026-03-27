using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DevExpress.XtraGrid.Views.Base;
using Microsoft.Office.Interop.Word;
using static Enterprise.Controls.Reports.XtraReport1;

namespace Enterprise.Controls.DerivedClasses
{
    public partial class McGridColumn : DevExpress.XtraGrid.Columns.GridColumn 
    {
        public McGridColumn()
        {
            //InitializeComponent();
        }
        public decimal ColumnWidthRate
        {
            get;
            set;
        }

        public string AccessRoleIds
        {
            get;
            set;
        }

        public bool IsVariableDisplayFormat
        {
            get;
            set;
        }

        protected override void Assign(DevExpress.XtraGrid.Columns.GridColumn column)
        {

            base.Assign(column);

            //if (column is GridColumn)
            //{

            //    this.CustomData = ((MyGridColumn)column).CustomData;

            //}

        }

        private void InitializeComponent()
        {
            // 
            // McGridColumn
            // 
            this.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.True;

        }

    }





    public class McGridColumnCollection : DevExpress.XtraGrid.Columns.GridColumnCollection
    {

        public McGridColumnCollection(ColumnView view) : base(view) { }



        protected override DevExpress.XtraGrid.Columns.GridColumn CreateColumn()
        {

            return new McGridColumn();

        }

    }

}
