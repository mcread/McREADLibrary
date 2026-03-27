using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DevExpress.XtraGrid.Views.Base;

namespace Enterprise.Controls.InheritedControls
{
    public partial class GridColumn : DevExpress.XtraGrid.Columns.GridColumn 
    {
        public GridColumn()
        {
            InitializeComponent();
        }
        public decimal ColumnWidthRate
        {
            get;
            set;
        }
        //public GridColumn(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}

        //  [XtraSerializableProperty()]

        protected override void Assign(DevExpress.XtraGrid.Columns.GridColumn column)
        {

            base.Assign(column);

            //if (column is GridColumn)
            //{

            //    this.CustomData = ((MyGridColumn)column).CustomData;

            //}

        }
    }





public class GridColumnCollection : DevExpress.XtraGrid.Columns.GridColumnCollection
    {

        public GridColumnCollection(ColumnView view) : base(view) { }



        protected override DevExpress.XtraGrid.Columns.GridColumn CreateColumn()
        {

            return new GridColumn();

        }

    }

}
