using System;
using System.Drawing;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Data;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Enterprise.Controls.DerivedClasses;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing.Printing;
using System.Globalization;
using DevExpress.XtraReports.Expressions;

namespace Enterprise.Controls.Reports
{

    public partial class XtraReport1 : DevExpress.XtraReports.UI.XtraReport
    {

        private int year = 0;
        private int month = 0;

        private DateTimeFormatInfo formatInfo = DateTimeFormatInfo.CurrentInfo;

        public XtraReport1()
        {
            InitializeComponent();
        }
 
        public XtraReport1(Enterprise.Controls.InheritedControls.GridView gv)
        {
            InitializeComponent();

            xrLabelReportTitle.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelBranchName.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelAddress.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelCompanyName.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelReportSubHeader.AnchorHorizontal = HorizontalAnchorStyles.Both;

            xrLabelReportTitle.Text = gv.ViewTitle;
            xrLabelReportSubHeader.Text = gv.ViewSubTitle;

            ArrayList columnAL = new ArrayList();
            int pagewidth = Convert.ToInt32(gv.IsLandscape ? PageHeight : PageWidth - (Margins.Left + Margins.Right));
            viscols.Clear();
            this.DataSource = gv.DataSource;
            // this.DataMember = gridData.Tables[0].TableName;
            //gv.GetGridViewVisibleWidth();
            for (int i = gv.GroupCount - 1; i >= 0; i--)
                InsertGroupBand(gv.GroupedColumns[i], i, gv);
            for (int i = 0; i < gv.Columns.Count; i++)
            {
                var ccol = gv.Columns[i] as GridColumn;

                if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
                {
                    VisibleColumn col = new VisibleColumn();
                    if (ccol.Caption != "")
                        col.Caption = ccol.Caption;
                    else
                        col.Caption = ccol.FieldName;

                    if (ccol.ColumnType.ToString() == "System.Decimal")
                    {
                        ccol.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                        ccol.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                        ccol.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    }
                    else
                    {
                        ccol.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                        ccol.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    }

                    col.FieldName = ccol.FieldName;
                    col.Visible = ccol.Visible;
                    col.DisplayIndex = ccol.VisibleIndex;
                    col.Width = ccol.Width;
                    TotalWidth += ccol.Width;
                    col.DisplayFormat = ccol.DisplayFormat;
                    col.AppearanceCell = ccol.AppearanceCell;
                    // col.AppearanceCell.
                    col.AppearanceHeader = ccol.AppearanceHeader;
                    col.TextOptions = ccol.AppearanceCell.TextOptions;
                    col.GridColumn = ccol;
                    viscols.Add(col);
                }
            }
            viscols.Sort(delegate (VisibleColumn x, VisibleColumn y)
            { return x.DisplayIndex.CompareTo(y.DisplayIndex); });

            foreach (VisibleColumn col in viscols)
            {
                //  if (gv.Columns[i].Caption != "")
                columnAL.Add(col.Caption);
                //   else
                //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
            }

            //for (int i = 0; i < gv.Columns.Count; i++)
            //    if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
            //    {
            //        string caption = gv.Columns[i].Caption;
            //        //  if (gv.Columns[i].Caption != "")
            //        columnAL.Add(caption);
            //        //   else
            //        //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
            //    }
            InitTables(columnAL, gv);
            //ArrayList columnAL = new ArrayList();
            //this.DataSource = gv.DataSource;
            //int pagewidth = (PageWidth - (Margins.Left + Margins.Right));
            //gv.GetGridViewVisibleWidth();
            //// this.DataMember = gridData.Tables[0].TableName;
            //for (int i = gv.GroupCount - 1; i >= 0; i--)
            //    InsertGroupBand(gv.GroupedColumns[i], i);
            //for (int i = 0; i < gv.Columns.Count; i++)
            //    if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
            //    {
            //        string caption = gv.Columns[i].Caption;

            //        columnAL.Add(caption);
            //    }
            //InitTables(columnAL, gv);
        }

        public XtraReport1(McGridView gv, string reportTitle=null, string reportSubTitle=null)
        {
            InitializeComponent();

            //this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            //this.xrPictureBoxLogo,
            //this.xrLabelBranchName,
            //this.xrLabelReportSubHeader,
            //this.xrLabelReportTitle,
            //this.xrLabelAddress,
            //this.xrLabelCompanyName});

            // this.ReportHeader.HeightF = 123.9583F;

            xrLabelReportTitle.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelBranchName.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelAddress.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelCompanyName.AnchorHorizontal = HorizontalAnchorStyles.Both;
            xrLabelReportSubHeader.AnchorHorizontal = HorizontalAnchorStyles.Both;

            xrLabelReportTitle.Text = gv.ViewTitle;
            xrLabelReportSubHeader.Text = gv.ViewSubTitle;

            ArrayList columnAL = new ArrayList();
            int pagewidth = Convert.ToInt32(gv.IsLandscape ? PageHeight : PageWidth - (Margins.Left + Margins.Right));
            viscols.Clear();
            this.DataSource = gv.DataSource;
            // this.DataMember = gridData.Tables[0].TableName;
            //gv.GetGridViewVisibleWidth();

            for (int i = gv.GroupCount - 1; i >= 0; i--)
                InsertGroupBand(gv.GroupedColumns[i], i, gv);
            for (int i = 0; i < gv.Columns.Count; i++)
            {
                var ccol = gv.Columns[i] as McGridColumn;
                if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0 && ccol.OptionsColumn.Printable != DevExpress.Utils.DefaultBoolean.False)
                {

                    VisibleColumn col = new VisibleColumn();
                    if (ccol.Caption != "")
                        col.Caption = ccol.Caption;
                    else
                        col.Caption = ccol.FieldName;

                    //if (ccol.ColumnType.ToString() == "System.Decimal" ||
                    //    ccol.ColumnType.ToString() == "System.Int16" ||
                    //    ccol.ColumnType.ToString() == "System.Int32")
                    //{
                    //    ccol.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                    //    ccol.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    //    ccol.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    //}
                    //else
                    //{
                    //    ccol.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    //    ccol.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    //}

                    col.FieldName = ccol.FieldName;
                    col.Visible = ccol.Visible;
                    col.DisplayIndex = ccol.VisibleIndex;
                    col.Width = ccol.Width;
                    TotalWidth += ccol.Width;
                    col.DisplayFormat = ccol.DisplayFormat;
                    col.AppearanceCell = ccol.AppearanceCell;
                    col.AppearanceHeader = ccol.AppearanceHeader;
                    col.TextOptions = ccol.AppearanceCell.TextOptions;
                    col.GridColumn = ccol;

                    viscols.Add(col);

                }
            }
            viscols.Sort(delegate (VisibleColumn x, VisibleColumn y)
            { return x.DisplayIndex.CompareTo(y.DisplayIndex); });

            foreach (VisibleColumn col in viscols)
            {
                //  if (gv.Columns[i].Caption != "")
                columnAL.Add(col.Caption);
                //   else
                //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
            }

            //for (int i = 0; i < gv.Columns.Count; i++)
            //    if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
            //    {
            //        string caption = gv.Columns[i].Caption;
            //        //  if (gv.Columns[i].Caption != "")
            //        columnAL.Add(caption);
            //        //   else
            //        //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
            //    }

            InitTables(columnAL, gv);
            //ArrayList columnAL = new ArrayList();
            //this.DataSource = gv.DataSource;
            //int pagewidth = (PageWidth - (Margins.Left + Margins.Right));
            //gv.GetGridViewVisibleWidth();
            //// this.DataMember = gridData.Tables[0].TableName;
            //for (int i = gv.GroupCount - 1; i >= 0; i--)
            //    InsertGroupBand(gv.GroupedColumns[i], i);
            //for (int i = 0; i < gv.Columns.Count; i++)
            //    if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
            //    {
            //        string caption = gv.Columns[i].Caption;

            //        columnAL.Add(caption);
            //    }
            //InitTables(columnAL, gv);
        }

        //public XtraReport1(GridView gv)
        //    {
        //        InitializeComponent();


        //        //xrLabelReportTitle.Text = gv.ViewTitle;
        //        //xrLabelReportSubHeader.Text = gv.ViewSubTitle;

        //        ArrayList columnAL = new ArrayList();
        //        int pagewidth = (gv.IsLandscape ? PageHeight : PageWidth - (Margins.Left + Margins.Right));
        //        viscols.Clear();
        //        this.DataSource = gv.DataSource;
        //        // this.DataMember = gridData.Tables[0].TableName;
        //        //gv.GetGridViewVisibleWidth();
        //        for (int i = gv.GroupCount - 1; i >= 0; i--)
        //            InsertGroupBand(gv.GroupedColumns[i], i, gv);
        //        for (int i = 0; i < gv.Columns.Count; i++)
        //        {
        //            var ccol = gv.Columns[i] as GridColumn;
        //            if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
        //            {
        //                VisibleColumn col = new VisibleColumn();
        //                if (ccol.Caption != "")
        //                    col.Caption = ccol.Caption;
        //                else
        //                    col.Caption = ccol.FieldName;

        //                //if (ccol.ColumnType.ToString() == "System.Decimal" ||
        //                //    ccol.ColumnType.ToString() == "System.Int16" ||
        //                //    ccol.ColumnType.ToString() == "System.Int32")
        //                //{
        //                //    ccol.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

        //                //    ccol.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        //                //    ccol.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
        //                //}
        //                //else
        //                //{
        //                //    ccol.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
        //                //    ccol.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
        //                //}

        //                col.FieldName = ccol.FieldName;
        //                col.Visible = ccol.Visible;
        //                col.DisplayIndex = ccol.VisibleIndex;
        //                col.Width = ccol.Width;
        //                TotalWidth += ccol.Width;
        //                col.DisplayFormat = ccol.DisplayFormat;
        //                col.AppearanceCell = ccol.AppearanceCell;
        //                col.AppearanceHeader = ccol.AppearanceHeader;
        //                col.TextOptions = ccol.AppearanceCell.TextOptions;
        //                col.GridColumn = ccol;
        //                viscols.Add(col);
        //            }
        //        }
        //        viscols.Sort(delegate (VisibleColumn x, VisibleColumn y)
        //        { return x.DisplayIndex.CompareTo(y.DisplayIndex); });

        //        foreach (VisibleColumn col in viscols)
        //        {
        //            //  if (gv.Columns[i].Caption != "")
        //            columnAL.Add(col.Caption);
        //            //   else
        //            //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
        //        }

        //        //for (int i = 0; i < gv.Columns.Count; i++)
        //        //    if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
        //        //    {
        //        //        string caption = gv.Columns[i].Caption;
        //        //        //  if (gv.Columns[i].Caption != "")
        //        //        columnAL.Add(caption);
        //        //        //   else
        //        //        //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
        //        //    }
        //        InitTables(columnAL, gv);
        //        //ArrayList columnAL = new ArrayList();
        //        //this.DataSource = gv.DataSource;
        //        //int pagewidth = (PageWidth - (Margins.Left + Margins.Right));
        //        //gv.GetGridViewVisibleWidth();
        //        //// this.DataMember = gridData.Tables[0].TableName;
        //        //for (int i = gv.GroupCount - 1; i >= 0; i--)
        //        //    InsertGroupBand(gv.GroupedColumns[i], i);
        //        //for (int i = 0; i < gv.Columns.Count; i++)
        //        //    if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
        //        //    {
        //        //        string caption = gv.Columns[i].Caption;

        //        //        columnAL.Add(caption);
        //        //    }
        //        //InitTables(columnAL, gv);
        //    }

        int TotalWidth = 0;

        List<VisibleColumn> viscols = new List<VisibleColumn>();
 
        public class VisibleColumn
        {
            public GridColumn GridColumn
            { get; set; }

            public string Caption
            { get; set; }

            public string FieldName
            { get; set; }
 
            public int DisplayIndex
            {
                get; set;
            }

            public bool Visible
            { get; set; }

            public bool IsDoNotPrint
            {
                get;
                set;
            }
 
            public int Width
            { get; set; }
 
            public DevExpress.Utils.FormatInfo DisplayFormat
            { get; set; }

            public Font Font
            {
                get; set;
            }

            public DevExpress.Utils.TextOptions TextOptions
            { get; set; }

            public DevExpress.Utils.AppearanceObjectEx AppearanceCell
            {
                get; set;
            }
 
            public DevExpress.Utils.AppearanceObject AppearanceHeader
            {
                get; set;
            }

        }

        public class DisplayIndexComparer : IComparer<VisibleColumn>
        {
            public int Compare(VisibleColumn x, VisibleColumn y)
            {
                int retval = 0;
                if (x.DisplayIndex == 0)
                {
                    if (y.DisplayIndex == 0)
                    {
                        // If x is null and y is null, they're
                        // equal. 
                        return 0;
                    }
                    else
                    {
                        // If x is null and y is not null, y
                        // is greater. 
                        return -1;
                    }
                }
                else
                {
                    // If x is not null...
                    //
                    if (y.DisplayIndex == 0)
                    // ...and y is null, x is greater.
                    {
                        return 1;
                    }
                    else
                    {
                        // ...and y is not null, compare the 
                        // lengths of the two strings.
                        //
                        if (x.DisplayIndex > y.DisplayIndex)
                        {
                            retval = 1;
                        }
                        else
                        {
                            retval = -1;
                        }
                        return retval;
                    }
                }
            }
 
        }

        public XtraReport1(object gridData, Enterprise.Controls.InheritedControls.GridView gv)
        {
            InitializeComponent();

            xrLabelReportTitle.Text = gv.ViewTitle;
            xrLabelReportSubHeader.Text = gv.ViewSubTitle;


            ArrayList columnAL = new ArrayList();
            int pagewidth = (PageWidth - Convert.ToInt32(Margins.Left + Margins.Right));
            viscols.Clear();
            this.DataSource = gridData;
            // this.DataMember = gridData.Tables[0].TableName;
            //gv.GetGridViewVisibleWidth();
            for (int i = gv.GroupCount - 1; i >= 0; i--)
                InsertGroupBand(gv.GroupedColumns[i], i, gv);
            for (int i = 0; i < gv.Columns.Count; i++)
            {
                var ccol = gv.Columns[i] as GridColumn;
                if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
                {
                    VisibleColumn col = new VisibleColumn();
                    if (ccol.Caption != "")
                        col.Caption = ccol.Caption;
                    else
                        col.Caption = ccol.FieldName;

                    col.FieldName = ccol.FieldName;
                    col.Visible = ccol.Visible;
                    col.DisplayIndex = ccol.VisibleIndex;
                    col.Width = ccol.Width;
                    TotalWidth += ccol.Width;
                    col.DisplayFormat = ccol.DisplayFormat;
                    col.AppearanceCell = ccol.AppearanceCell;
                    col.AppearanceHeader = ccol.AppearanceHeader;
                    col.TextOptions = ccol.AppearanceCell.TextOptions;
                    col.GridColumn = ccol;

                    viscols.Add(col);
                }
            }
            viscols.Sort(delegate (VisibleColumn x, VisibleColumn y)
            { return x.DisplayIndex.CompareTo(y.DisplayIndex); });

            foreach (VisibleColumn col in viscols)
            {
                //  if (gv.Columns[i].Caption != "")
                columnAL.Add(col.Caption);
                //   else
                //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
            }

            //for (int i = 0; i < gv.Columns.Count; i++)
            //    if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
            //    {
            //        string caption = gv.Columns[i].Caption;
            //        //  if (gv.Columns[i].Caption != "")
            //        columnAL.Add(caption);
            //        //   else
            //        //      columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
            //    }
            InitTables(columnAL, gv);
        }

        public XtraReport1(object gridData, GridView gv)
        {

            InitializeComponent();

            //  xrLabelReportTitle.Text = gv.ViewTitle;
            //  xrLabelReportSubHeader.Text = gv.ViewSubTitle;


            ArrayList columnAL = new ArrayList();
            this.DataSource = gridData;
            int pagewidth = (PageWidth - Convert.ToInt32(Margins.Left + Margins.Right));
            //this.DataMember = gridData.Tables[0].TableName;
            for (int i = gv.GroupCount - 1; i >= 0; i--)
                InsertGroupBand(gv.GroupedColumns[i], i);
            for (int i = 0; i < gv.Columns.Count; i++)
                if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
                {
                    columnAL.Add(gv.Columns[i].Caption);
                }
            InitTables(columnAL);
        }

        public int pagewidth;

        public XtraReport1(DevExpress.Xpo.XPDataView gridData, Enterprise.Controls.InheritedControls.GridView gv)
        {
            InitializeComponent();
            ArrayList columnAL = new ArrayList();
            this.DataSource = gridData;
            pagewidth = ((int)PageWidth - Convert.ToInt32(Margins.Left + Margins.Right));
            gv.GetGridViewVisibleWidth();
            // this.DataMember = gridData.Tables[0].TableName;
            for (int i = gv.GroupCount - 1; i >= 0; i--)
                InsertGroupBand(gv.GroupedColumns[i], i);
            for (int i = 0; i < gv.Columns.Count; i++)
                if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
                {
                    columnAL.Add(gv.Columns[i].CustomizationSearchCaption);
                }
            InitTables(columnAL, gv);
        }

        public XtraReport1(DevExpress.Xpo.XPCollection gridData, GridView gv)
        {
            InitializeComponent();
            ArrayList columnAL = new ArrayList();
            this.DataSource = gridData;
            int pagewidth = (PageWidth - Convert.ToInt32(Margins.Left + Margins.Right));
            // this.DataMember = gridData.Tables[0].TableName;
            for (int i = gv.GroupCount - 1; i >= 0; i--)
                InsertGroupBand(gv.GroupedColumns[i], i);
            for (int i = 0; i < gv.Columns.Count; i++)
                if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
                {
                    string caption = gv.Columns[i].Caption;

                    columnAL.Add(caption);
                }
            InitTables(columnAL);
        }

        private void HeaderGroupBeforePrint(object sender, CancelEventArgs e)
        {
            var thismonth = Convert.ToDateTime(GetCurrentColumnValue("TransactionDate")).Month;
            var thisyear = Convert.ToDateTime(GetCurrentColumnValue("TransactionDate")).Year;
            e.Cancel = (month == thismonth && year == thisyear);
        }

        private void InsertGroupBand(GridColumn gridColumn, int i, GridView gv = null)
        {
            GroupHeaderBand gb = new GroupHeaderBand();
            XRTable table = new XRTable();
            XRTableRow row = new XRTableRow();

            gb.Height = 25;


            //fb.HeightF= height
            gb.RepeatEveryPage = true;
            XRTableCell l = new XRTableCell();
            var colType = gridColumn.ColumnType;
            var colTypName = gridColumn.ColumnType.ToString();
            CalculatedField calcField = null;
            if (gridColumn.FieldName != "")
                if (colTypName == "System.DateTime")
                {
                    l.DataBindings.Add("Text", this.DataSource, gridColumn.FieldName, "{0:MMMM  yyyy}");
                    // Create a calculated field, and add it to the report's collection
                    calcField = new CalculatedField(this.DataSource, this.DataMember);
                    this.CalculatedFields.Add(calcField);

                    // Define its name, field type and expression.
                    // Note that numerous built-in date-time functions are supported.
                    calcField.Name = "monthYear";
                    calcField.FieldType = FieldType.String;
                    calcField.Expression = "GetMonth([" + gridColumn.FieldName + "])+GetYear([" + gridColumn.FieldName + "])";
                    gb.BeforePrint += new BeforePrintEventHandler(HeaderGroupBeforePrint);
                }
                else

                    l.DataBindings.Add("Text", this.DataSource, gridColumn.FieldName, gridColumn.DisplayFormat.FormatString.ToString());
            else
                l.DataBindings.Add("Text", this.DataSource, gridColumn.CustomizationSearchCaption);

            //XRLabel m = new XRLabel()
            // l.Size = new Size(300, 25);

            // l.Location = new Point(0 + i * 20, 0);
            //l.BackColor = Color.Beige;

            l.Width = PageWidth - Convert.ToInt32(Margins.Left - Margins.Right);
            if (gv != null)
                l.Font = gv.AppearancePrint.GroupRow.Font;
            else
                l.Font = gridColumn.AppearanceHeader.Font;
            row.Cells.Add(l);
            //gb.Controls.Add(l);

            //   XRTableCell xrTableCell16 = new XRTableCell();
            //   XRSummary xrSummary1 = new XRSummary();
            //  if (gridColumn.SummaryItem.SummaryType == SummaryItemType.Sum)
            //{
            // xrTableCell16
            // 

            //xrTableCell16.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            //new DevExpress.XtraReports.UI.XRBinding("Text", null, "Balance")});
            //xrTableCell16.Name = "xrTableCell16";
            //xrSummary1.FormatString = "{0:n2}";
            //xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
            //xrTableCell16.Summary = xrSummary1;
            //xrTableCell16.Weight = 0.15384615384615386D;
            // 
            //m.DataBindings.Add("Text", this.DataSource, gridColumn.FieldName, gridColumn.DisplayFormat.FormatString.ToString());
            //m.Summary = new XRSummary(SummaryRunning.Group, SummaryFunc.Sum, "{0:n2}");
            //m.Size = new Size(30, 25);
            ////m.Location = new Point(0 + i * 20, 0);
            //m.BackColor = Color.Aqua;
            //gb.Controls.Add(m);
            //}

            // row.Cells.Add(xrTableCell16);
            table.Rows.Add(row);
            gb.Controls.Add(table);

            GroupField gf;
            if (gridColumn.SortOrder == ColumnSortOrder.Ascending)
                if (colTypName == "System.DateTime")
                {
                    gf = new GroupField();
                    gf.FieldName = "monthYear";
                    gf.SortOrder = XRColumnSortOrder.Ascending;

                }
                else

                    gf = new GroupField(gridColumn.FieldName, XRColumnSortOrder.Ascending);
            else
            {
                if (colTypName == "System.DateTime")
                {
                    gf = new GroupField("monthYear", XRColumnSortOrder.Descending);
                }
                else
                    gf = new GroupField(gridColumn.FieldName, XRColumnSortOrder.Descending);
            }
            gb.GroupFields.Add(gf);


            this.Bands.Add(gb);
        }

        private void InsertFooterBand(GridColumn gridColumn, int i, GridView gv = null)
        {
            GroupFooterBand gb = new GroupFooterBand();

            gb.Height = 25;
            //fb.HeightF= height
            gb.RepeatEveryPage = true;
            XRLabel l = new XRLabel();

            if (gridColumn.FieldName != "")
                l.DataBindings.Add("Text", this.DataSource, gridColumn.FieldName, gridColumn.DisplayFormat.FormatString.ToString());
            else
                l.DataBindings.Add("Text", this.DataSource, gridColumn.CustomizationSearchCaption);

            l.Size = new Size(300, 25);
            l.Location = new Point(0 + i * 20, 0);
            l.BackColor = Color.Beige;
            if (gv != null)
                l.Font = gv.Appearance.GroupPanel.Font;
            else
                l.Font = gridColumn.AppearanceHeader.Font;

            gb.Controls.Add(l);
            GroupField gf;
            if (gridColumn.SortOrder == ColumnSortOrder.Ascending)
                gf = new GroupField(gridColumn.FieldName, XRColumnSortOrder.Ascending);
            else
                gf = new GroupField(gridColumn.FieldName, XRColumnSortOrder.Descending);
            //gb.GroupFields.Add(gf);


            this.Bands.Add(gb);
        }

        //public void InitTables(ArrayList columns, GridView vw = null)
        //{
        //    int colCount = columns.Count;
        //    int pagewidth = (PageWidth - (Margins.Left + Margins.Right));
        //    int colWidth = pagewidth / colCount;

        //    XRTable table = new XRTable();
        //    XRTableRow row = new XRTableRow();
        //    XRTable table2 = new XRTable();
        //    XRTableRow row2 = new XRTableRow();
        //    XRTable table3 = new XRTable();
        //    XRTableRow row3 = new XRTableRow();

        //    foreach (VisibleColumn vcol in viscols)
        //    {
        //        //calculate column Width according to rate 
        //        colWidth = Convert.ToInt32(Convert.ToDecimal(pagewidth) * Convert.ToDecimal((Decimal)vcol.Width / (Decimal)TotalWidth));
        //        var weight = Convert.ToDouble((Decimal)vcol.Width / (Decimal)TotalWidth);
        //        XRTableCell cell = new XRTableCell();
        //        cell.Width = (int)colWidth;
        //        cell.Text = vcol.Caption;

        //        if (vw != null)
        //            cell.Font = vw.AppearancePrint.HeaderPanel.Font;
        //        else
        //            cell.Font = vcol.AppearanceHeader.Font;

        //        switch (vcol.TextOptions.HAlignment)
        //        {
        //            case DevExpress.Utils.HorzAlignment.Center:
        //                cell.TextAlignment = TextAlignment.MiddleCenter;
        //                break;
        //            case DevExpress.Utils.HorzAlignment.Far:
        //                cell.TextAlignment = TextAlignment.MiddleRight;
        //                break;
        //            case DevExpress.Utils.HorzAlignment.Near:
        //                cell.TextAlignment = TextAlignment.MiddleLeft;
        //                break;
        //            case DevExpress.Utils.HorzAlignment.Default:
        //                cell.TextAlignment = TextAlignment.TopLeft;
        //                break;
        //        }


        //        row.Cells.Add(cell);

        //        XRTableCell cell2 = new XRTableCell();
        //        cell2.Width = (int)colWidth;

        //        if (vw != null)
        //            cell2.Font = vw.AppearancePrint.Row.Font;
        //        else
        //            cell2.Font = vcol.AppearanceCell.Font;

        //        switch (vcol.TextOptions.HAlignment)
        //        {
        //            case DevExpress.Utils.HorzAlignment.Center:
        //                cell2.TextAlignment = TextAlignment.MiddleCenter;
        //                break;
        //            case DevExpress.Utils.HorzAlignment.Far:
        //                cell2.TextAlignment = TextAlignment.MiddleRight;
        //                break;
        //            case DevExpress.Utils.HorzAlignment.Near:
        //                cell2.TextAlignment = TextAlignment.MiddleLeft;
        //                break;
        //            case DevExpress.Utils.HorzAlignment.Default:
        //                cell2.TextAlignment = TextAlignment.MiddleLeft;
        //                break;

        //        }

        //        switch (vcol.TextOptions.VAlignment)
        //        {
        //            case DevExpress.Utils.VertAlignment.Center:
        //                cell2.TextAlignment = TextAlignment.MiddleCenter;
        //                break;
        //            //case DevExpress.Utils.VertAlignment.Far:
        //            //    cell2.TextAlignment = TextAlignment.MiddleRight;
        //            //    break;
        //            case DevExpress.Utils.VertAlignment.Top:
        //                cell2.TextAlignment = TextAlignment.TopLeft;
        //                break;
        //            case DevExpress.Utils.VertAlignment.Default:
        //                cell2.TextAlignment = TextAlignment.TopLeft;
        //                break;

        //        }
        //        string varType = vcol.GridColumn.ColumnType.ToString();
        //        if (vcol.GridColumn.ColumnType.ToString() == "System.DateTime")
        //        {
        //            if (vcol.GridColumn.DisplayFormat.FormatString == string.Empty)
        //                cell2.DataBindings.Add("Text", null, vcol.FieldName, "{0:MM/dd/yyyy}");
        //            //cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:MMM dd, yyyy}");
        //            else
        //                cell2.DataBindings.Add("Text", null, vcol.FieldName, vcol.DisplayFormat.FormatString);
        //            //cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, vcol.GridColumn.DisplayFormat.FormatString);
        //            // cell2.DataBindings.Add("Text", null, vcol.FieldName, vcol.DisplayFormat.FormatString);

        //        }
        //        else

        //            cell2.DataBindings.Add("Text", null, vcol.FieldName, vcol.DisplayFormat.FormatString);
        //        row2.Cells.Add(cell2);


        //        XRTableCell xrTableCell = new XRTableCell();
        //        xrTableCell.Width = (int)colWidth;
        //        xrTableCell.Font = vw.AppearancePrint.FooterPanel.Font;

        //        if (vcol.GridColumn.SummaryItem.SummaryType != SummaryItemType.None)
        //        {
        //            switch (vcol.GridColumn.SummaryItem.SummaryType)
        //            {
        //                case SummaryItemType.Sum:
        //                    XRSummary xrSummary1 = new XRSummary();
        //                    xrTableCell.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[]
        //                    { new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
        //                    //xrTableCell16.Name = "xrTableCell16";
        //                    xrSummary1.FormatString = vcol.DisplayFormat.FormatString;
        //                    xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
        //                    xrTableCell.Summary = xrSummary1;
        //                    xrTableCell.Weight = weight;


        //                    break;
        //                case SummaryItemType.Average:
        //                    XRSummary xrSummary2 = new XRSummary();

        //                    xrTableCell.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[]
        //                    { new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
        //                    xrSummary2.FormatString = vcol.DisplayFormat.FormatString;
        //                    xrTableCell.StylePriority.UseFont = false;
        //                    xrTableCell.StylePriority.UseTextAlignment = false;
        //                    xrSummary2.Func = DevExpress.XtraReports.UI.SummaryFunc.Avg;
        //                    xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
        //                    xrTableCell.Summary = xrSummary2;
        //                    xrTableCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        //                    xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
        //                    xrTableCell.Summary = xrSummary2;
        //                    xrTableCell.Weight = weight;
        //                    break;

        //            }
        //            row3.Cells.Add(xrTableCell);
        //        }
        //        {

        //        }
        //    }
        //    //for (int i = 0; i < colCount; i++)
        //    //{
        //    //    XRTableCell cell = new XRTableCell();
        //    //    cell.Width = (int)colWidth;
        //    //    cell.Text = columns[i].ToString();
        //    //    row.Cells.Add(cell);

        //    //    XRTableCell cell2 = new XRTableCell();
        //    //    cell2.Width = (int)colWidth;
        //    //    cell2.DataBindings.Add("Text", null, columns[i].ToString());
        //    //    row2.Cells.Add(cell2);
        //    //}


        //    table.Rows.Add(row);
        //    table.Width = pagewidth;
        //    table.Borders = BorderSide.Bottom;

        //    table2.Rows.Add(row2);
        //    table2.Width = pagewidth;

        //    if (row3.Cells.Count > 0)
        //    {
        //        table3.Rows.Add(row3);

        //        table3.Width = pagewidth;


        //        if (Bands[BandKind.GroupFooter] == null)
        //        {
        //            GroupFooterBand gfb = new GroupFooterBand();
        //            gfb.Height = 25;

        //            this.Bands.Add(gfb);
        //        }
        //        Bands[BandKind.GroupFooter].Controls.Add(table3);

        //    }


        //    Bands[BandKind.PageHeader].Controls.Add(table);
        //    Bands[BandKind.Detail].Controls.Add(table2);
        //}

        public void InitTables(ArrayList columns, GridView vw = null)
        {
            int colCount = columns.Count;
            //   pagewidth = ((int)(vw.IsLandscape ? PageHeight : PageWidth) - (int)(Margins.Left + Margins.Right));
            pagewidth = PageWidth - (int)(Margins.Left + Margins.Right);
            int colWidth = pagewidth / colCount;

            XRTable tableColumnHeader = new XRTable();
            XRTableRow rowColumnHeader = new XRTableRow();
            XRTable tableDetail = new XRTable();
            XRTableRow rowColumnDetail = new XRTableRow();
            XRTable tableGroupFooter = new XRTable();
            XRTableRow rowGroupFooter = new XRTableRow();
            XRTable tablePageFooter = new XRTable();
            XRTableRow rowPageFooter = new XRTableRow();
            XRTable tableReportFooter = new XRTable();
            XRTableRow rowReportFooter = new XRTableRow();

            foreach (VisibleColumn vcol in viscols)
            {
                colWidth = (Convert.ToInt32(Convert.ToDecimal(pagewidth) * Convert.ToDecimal((Decimal)vcol.Width / (Decimal)TotalWidth)));
                var weight = Convert.ToDouble((Decimal)vcol.Width / (Decimal)TotalWidth);

                XRTableCell cellHeader = new XRTableCell();
                cellHeader.Width = (int)colWidth;
                cellHeader.Text = vcol.Caption;
                cellHeader.Font = vw.AppearancePrint.HeaderPanel.Font;

                XRTableCell cellGroupFooter = new XRTableCell();
                cellGroupFooter.Width = (int)colWidth;
                cellGroupFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                XRTableCell cellPageFooter = new XRTableCell();
                cellPageFooter.Width = (int)colWidth;
                cellPageFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                XRTableCell cellReportFooter = new XRTableCell();
                cellReportFooter.Width = (int)colWidth;
                cellReportFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                if (vw != null)
                    cellHeader.Font = vw.AppearancePrint.HeaderPanel.Font;
                else
                    cellHeader.Font = vcol.AppearanceHeader.Font;

                switch (vcol.TextOptions.HAlignment)
                {
                    case DevExpress.Utils.HorzAlignment.Center:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    case DevExpress.Utils.HorzAlignment.Far:
                        cellHeader.TextAlignment = TextAlignment.MiddleRight;
                        break;
                    case DevExpress.Utils.HorzAlignment.Near:
                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                        break;
                    case DevExpress.Utils.HorzAlignment.Default:
                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                        break;
                }

                rowColumnHeader.Cells.Add(cellHeader);

                XRTableCell cellDetail = new XRTableCell();
                cellDetail.Width = (int)colWidth;
                // if (vw != null)
                cellDetail.Font = vw.AppearancePrint.Row.Font;
                //else
                //   cellDetail.Font = vcol.AppearancePrint.Row.Font;
                switch (vcol.TextOptions.HAlignment)
                {
                    case DevExpress.Utils.HorzAlignment.Center:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        cellDetail.TextAlignment = TextAlignment.MiddleCenter;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    case DevExpress.Utils.HorzAlignment.Far:
                        cellHeader.TextAlignment = TextAlignment.MiddleJustify;
                        cellDetail.TextAlignment = TextAlignment.MiddleJustify;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleJustify;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleJustify;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleJustify;
                        break;
                    case DevExpress.Utils.HorzAlignment.Near:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        cellDetail.TextAlignment = TextAlignment.MiddleLeft;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;


                        break;
                    case DevExpress.Utils.HorzAlignment.Default:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        cellDetail.TextAlignment = TextAlignment.MiddleLeft;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;

                        break;
                }

                switch (vcol.TextOptions.VAlignment)
                {
                    case DevExpress.Utils.VertAlignment.Center:
                        // cell2.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    //case DevExpress.Utils.VertAlignment.Far:
                    //    cell2.TextAlignment = TextAlignment.MiddleRight;
                    //    break;
                    case DevExpress.Utils.VertAlignment.Top:
                        //   cell2.TextAlignment = TextAlignment.TopLeft;
                        break;
                    case DevExpress.Utils.VertAlignment.Default:
                        cellDetail.TextAlignment = TextAlignment.TopLeft;
                        break;

                }

                string varType = vcol.GridColumn.ColumnType.ToString();
                if (vcol.GridColumn.ColumnType.ToString() == "System.DateTime")
                {
                    if (vcol.GridColumn.DisplayFormat.FormatString == string.Empty)
                        cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:MM/dd/yyyy}");
                    else
                        cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:" + vcol.GridColumn.DisplayFormat.FormatString + "}");
                    cellDetail.TextAlignment = TextAlignment.TopCenter;

                }
                else if (varType == "System.Int32" || varType == "System.Boolean" || varType == "System.DateTime")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName);
                    cellHeader.TextAlignment = TextAlignment.BottomLeft;
                    cellDetail.TextAlignment = TextAlignment.TopCenter;
                    cellGroupFooter.TextAlignment = TextAlignment.MiddleCenter;
                    cellPageFooter.TextAlignment = TextAlignment.MiddleCenter;
                    cellReportFooter.TextAlignment = TextAlignment.MiddleCenter;
                }
                else if (varType == "System.String")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName);
                    cellHeader.TextAlignment = TextAlignment.BottomLeft;
                    cellDetail.TextAlignment = TextAlignment.TopLeft;
                    cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                    cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                    cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;
                }
                else if (varType == "System.Decimal" || varType == "System.Double")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:n2}");
                    cellHeader.TextAlignment = TextAlignment.BottomRight;
                    cellDetail.TextAlignment = TextAlignment.TopRight;
                    cellGroupFooter.TextAlignment = TextAlignment.MiddleRight;
                    cellPageFooter.TextAlignment = TextAlignment.MiddleRight;
                    cellReportFooter.TextAlignment = TextAlignment.MiddleRight;
                }
                else
                    cellDetail.DataBindings.Add("Text", null, vcol.FieldName, vcol.DisplayFormat.FormatString);

                // cellDetail.BackColor = System.Drawing.Color.LightGray;
                // cellDetail.BorderColor = System.Drawing.Color.LightGray;
                cellDetail.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
                cellDetail.Borders = BorderSide.None;// ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
                //| DevExpress.XtraPrinting.BorderSide.Bottom)));
                cellDetail.BorderWidth = 2F;

                rowColumnDetail.Cells.Add(cellDetail);

                switch (vcol.GridColumn.SummaryItem.SummaryType)
                {
                    case SummaryItemType.Sum:
                        XRSummary xrSummaryGroup = new XRSummary();
                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName,"{0:n2}" )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryGroup.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryGroup.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummaryGroup;
                        //xrTableCell.Weight = weight;
                        cellGroupFooter.Borders = BorderSide.Top | BorderSide.Bottom;

                        XRSummary xrSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrSummaryPage;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;

                        XRSummary xrSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName,"{0:n2}" )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrSummaryReport;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;

                        break;
                    case SummaryItemType.Average:
                        XRSummary xrSummary2 = new XRSummary();

                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        xrSummary2.FormatString = vcol.DisplayFormat.FormatString;
                        cellGroupFooter.StylePriority.UseFont = false;
                        cellGroupFooter.StylePriority.UseTextAlignment = false;
                        xrSummary2.Func = DevExpress.XtraReports.UI.SummaryFunc.Avg;
                        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummary2;
                        cellGroupFooter.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummary2;
                        cellGroupFooter.Borders = BorderSide.Top;

                        XRSummary xrAveSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrAveSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrAveSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrAveSummaryPage;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;
                        XRSummary xrAveSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrAveSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrAveSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrAveSummaryReport;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;


                        // xrTableCell.Weight = weight;
                        break;

                    case SummaryItemType.Custom:
                        xrSummaryGroup = new XRSummary();
                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryGroup.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryGroup.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummaryGroup;
                        //xrTableCell.Weight = weight;
                        cellGroupFooter.Borders = BorderSide.Top;

                        xrSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrSummaryPage;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;

                        xrSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrSummaryReport;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;

                        break;
                }

                if (vw.GroupCount > 0)
                {
                    rowGroupFooter.Cells.Add(cellGroupFooter);
                }

                rowPageFooter.Cells.Add(cellPageFooter);

                rowReportFooter.Cells.Add(cellReportFooter);


            }
            //for (int i = 0; i < colCount; i++)

            tableColumnHeader.Rows.Add(rowColumnHeader);
            tableColumnHeader.Width = pagewidth;
            tableColumnHeader.Borders = BorderSide.Bottom;

            tableDetail.Rows.Add(rowColumnDetail);
            tableDetail.Width = pagewidth;

            if (rowGroupFooter.Cells.Count > 0)
            {
                tableGroupFooter.Rows.Add(rowGroupFooter);

                tableGroupFooter.Width = pagewidth;


                if (Bands[BandKind.GroupFooter] == null)
                {
                    GroupFooterBand gfb = new GroupFooterBand();
                    gfb.Height = 25;

                    this.Bands.Add(gfb);
                }
                Bands[BandKind.GroupFooter].Controls.Add(tableGroupFooter);

            }

            if (rowPageFooter.Cells.Count > 0)
            {
                tablePageFooter.Rows.Add(rowPageFooter);

                tablePageFooter.Width = pagewidth;


                if (Bands[BandKind.PageFooter] == null)
                {
                    PageFooterBand rfb = new PageFooterBand();
                    rfb.Height = 25;

                    this.Bands.Add(rfb);
                }
                Bands[BandKind.PageFooter].Controls.Add(tablePageFooter);

            }

            if (rowReportFooter.Cells.Count > 0)
            {
                tableReportFooter.Rows.Add(rowReportFooter);

                tableReportFooter.Width = pagewidth;

                if (Bands[BandKind.ReportFooter] == null)
                {
                    ReportFooterBand rfb = new ReportFooterBand();
                    rfb.Height = 25;

                    this.Bands.Add(rfb);
                }
                Bands[BandKind.ReportFooter].Controls.Add(tableReportFooter);

            }
            Bands[BandKind.PageHeader].SubBands[0].Controls.Add(tableColumnHeader);
            Bands[BandKind.PageHeader].SubBands[0].HeightF = tableColumnHeader.HeightF;
            Bands[BandKind.Detail].Controls.Add(tableDetail);
        }

        public void InitTables(ArrayList columns, Enterprise.Controls.InheritedControls.GridView vw)
        {
            int colCount = columns.Count;
            pagewidth = ((int)(vw.IsLandscape ? PageHeight : PageWidth) - (int)(Margins.Left + Margins.Right));
            int colWidth = pagewidth / colCount;

            XRTable tableColumnHeader = new XRTable();
            XRTableRow rowColumnHeader = new XRTableRow();
            XRTable tableDetail = new XRTable();
            XRTableRow rowColumnDetail = new XRTableRow();
            XRTable tableGroupFooter = new XRTable();
            XRTableRow rowGroupFooter = new XRTableRow();
            XRTable tablePageFooter = new XRTable();
            XRTableRow rowPageFooter = new XRTableRow();
            XRTable tableReportFooter = new XRTable();
            XRTableRow rowReportFooter = new XRTableRow();

            foreach (VisibleColumn vcol in viscols)
            {
                colWidth = (Convert.ToInt32(Convert.ToDecimal(pagewidth) * Convert.ToDecimal((Decimal)vcol.Width / (Decimal)TotalWidth)));
                var weight = Convert.ToDouble((Decimal)vcol.Width / (Decimal)TotalWidth);

                XRTableCell cellHeader = new XRTableCell();
                cellHeader.Width = (int)colWidth;
                cellHeader.Text = vcol.Caption;
                cellHeader.Font = vw.AppearancePrint.HeaderPanel.Font;

                XRTableCell cellGroupFooter = new XRTableCell();
                cellGroupFooter.Width = (int)colWidth;
                cellGroupFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                XRTableCell cellPageFooter = new XRTableCell();
                cellPageFooter.Width = (int)colWidth;
                cellPageFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                XRTableCell cellReportFooter = new XRTableCell();
                cellReportFooter.Width = (int)colWidth;
                cellReportFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                if (vw != null)
                    cellHeader.Font = vw.AppearancePrint.HeaderPanel.Font;
                else
                    cellHeader.Font = vcol.AppearanceHeader.Font;

                switch (vcol.TextOptions.HAlignment)
                {
                    case DevExpress.Utils.HorzAlignment.Center:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    case DevExpress.Utils.HorzAlignment.Far:
                        cellHeader.TextAlignment = TextAlignment.MiddleRight;
                        break;
                    case DevExpress.Utils.HorzAlignment.Near:
                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                        break;
                    case DevExpress.Utils.HorzAlignment.Default:
                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                        break;
                }

                rowColumnHeader.Cells.Add(cellHeader);

                XRTableCell cellDetail = new XRTableCell();
                cellDetail.Width = (int)colWidth;
                // if (vw != null)
                cellDetail.Font = vw.AppearancePrint.Row.Font;
                //else
                //   cellDetail.Font = vcol.AppearancePrint.Row.Font;
                switch (vcol.TextOptions.HAlignment)
                {
                    case DevExpress.Utils.HorzAlignment.Center:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        cellDetail.TextAlignment = TextAlignment.MiddleCenter;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    case DevExpress.Utils.HorzAlignment.Far:
                        cellHeader.TextAlignment = TextAlignment.MiddleJustify;
                        cellDetail.TextAlignment = TextAlignment.MiddleJustify;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleJustify;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleJustify;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleJustify;
                        break;
                    case DevExpress.Utils.HorzAlignment.Near:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        cellDetail.TextAlignment = TextAlignment.MiddleLeft;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;


                        break;
                    case DevExpress.Utils.HorzAlignment.Default:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        cellDetail.TextAlignment = TextAlignment.MiddleLeft;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;

                        break;
                }

                string varType = vcol.GridColumn.ColumnType.ToString();
                if (vcol.GridColumn.ColumnType.ToString() == "System.DateTime")
                {
                    if (vcol.GridColumn.DisplayFormat.FormatString == string.Empty)
                        cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:MM/dd/yyyy}");
                    else
                        cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:" + vcol.GridColumn.DisplayFormat.FormatString + "}");
                    cellDetail.TextAlignment = TextAlignment.TopCenter;

                }
                else if (varType == "System.Int32" || varType == "System.Boolean" || varType == "System.DateTime")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName);
                    cellHeader.TextAlignment = TextAlignment.BottomCenter;
                    //cellHeader.TextAlignment = TextAlignment.TopCenter;
                    cellDetail.TextAlignment = TextAlignment.TopCenter;
                    cellGroupFooter.TextAlignment = TextAlignment.MiddleCenter;
                    cellPageFooter.TextAlignment = TextAlignment.MiddleCenter;
                    cellReportFooter.TextAlignment = TextAlignment.MiddleCenter;
                }
                else if (varType == "System.String")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName);
                    cellHeader.TextAlignment = TextAlignment.BottomLeft;
                    //  cellHeader.TextAlignment = TextAlignment.TopLeft;
                    cellDetail.TextAlignment = TextAlignment.TopLeft;
                    cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                    cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                    cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;
                }
                else if (varType == "System.Decimal" || varType == "System.Double")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:n2}");
                    //cellHeader.TextAlignment = TextAlignment.TopRight;
                    cellHeader.TextAlignment = TextAlignment.BottomRight;
                    cellDetail.TextAlignment = TextAlignment.TopRight;
                    cellGroupFooter.TextAlignment = TextAlignment.MiddleRight;
                    cellPageFooter.TextAlignment = TextAlignment.MiddleRight;
                    cellReportFooter.TextAlignment = TextAlignment.MiddleRight;
                }
                else
                    cellDetail.DataBindings.Add("Text", null, vcol.FieldName, vcol.DisplayFormat.FormatString);

                // cellDetail.BackColor = System.Drawing.Color.LightGray;
                // cellDetail.BorderColor = System.Drawing.Color.LightGray;
                cellDetail.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
                cellDetail.Borders = BorderSide.None;// ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
                //| DevExpress.XtraPrinting.BorderSide.Bottom)));
                cellDetail.BorderWidth = 2F;

                rowColumnDetail.Cells.Add(cellDetail);

                switch (vcol.GridColumn.SummaryItem.SummaryType)
                {
                    case SummaryItemType.Sum:
                        XRSummary xrSummaryGroup = new XRSummary();
                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName,"{0:n2}" )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryGroup.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryGroup.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummaryGroup;
                        //xrTableCell.Weight = weight;
                        cellGroupFooter.Borders = BorderSide.Top | BorderSide.Bottom;

                        XRSummary xrSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrSummaryPage;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;

                        XRSummary xrSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName,"{0:n2}" )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrSummaryReport;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;

                        break;
                    case SummaryItemType.Average:
                        XRSummary xrSummary2 = new XRSummary();

                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        xrSummary2.FormatString = vcol.DisplayFormat.FormatString;
                        cellGroupFooter.StylePriority.UseFont = false;
                        cellGroupFooter.StylePriority.UseTextAlignment = false;
                        xrSummary2.Func = DevExpress.XtraReports.UI.SummaryFunc.Avg;
                        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummary2;
                        cellGroupFooter.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummary2;
                        cellGroupFooter.Borders = BorderSide.Top;

                        XRSummary xrAveSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrAveSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrAveSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrAveSummaryPage;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;
                        XRSummary xrAveSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrAveSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrAveSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrAveSummaryReport;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;


                        // xrTableCell.Weight = weight;
                        break;

                    case SummaryItemType.Custom:
                        xrSummaryGroup = new XRSummary();
                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryGroup.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryGroup.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummaryGroup;
                        //xrTableCell.Weight = weight;
                        cellGroupFooter.Borders = BorderSide.Top;

                        xrSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrSummaryPage;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;

                        xrSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrSummaryReport;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;

                        break;
                }

                if (vw.GroupCount > 0)
                {
                    rowGroupFooter.Cells.Add(cellGroupFooter);
                }

                rowPageFooter.Cells.Add(cellPageFooter);

                rowReportFooter.Cells.Add(cellReportFooter);


            }
            //for (int i = 0; i < colCount; i++)

            tableColumnHeader.Rows.Add(rowColumnHeader);
            tableColumnHeader.Width = pagewidth;
            tableColumnHeader.Borders = BorderSide.Bottom;

            tableDetail.Rows.Add(rowColumnDetail);
            tableDetail.Width = pagewidth;

            if (rowGroupFooter.Cells.Count > 0)
            {
                tableGroupFooter.Rows.Add(rowGroupFooter);

                tableGroupFooter.Width = pagewidth;


                if (Bands[BandKind.GroupFooter] == null)
                {
                    GroupFooterBand gfb = new GroupFooterBand();
                    gfb.Height = 25;

                    this.Bands.Add(gfb);
                }
                Bands[BandKind.GroupFooter].Controls.Add(tableGroupFooter);

            }

            if (rowPageFooter.Cells.Count > 0)
            {
                tablePageFooter.Rows.Add(rowPageFooter);

                tablePageFooter.Width = pagewidth;


                if (Bands[BandKind.PageFooter] == null)
                {
                    PageFooterBand rfb = new PageFooterBand();
                    rfb.Height = 25;

                    this.Bands.Add(rfb);
                }
                Bands[BandKind.PageFooter].Controls.Add(tablePageFooter);

            }

            if (rowReportFooter.Cells.Count > 0)
            {
                tableReportFooter.Rows.Add(rowReportFooter);

                tableReportFooter.Width = pagewidth;

                if (Bands[BandKind.ReportFooter] == null)
                {
                    ReportFooterBand rfb = new ReportFooterBand();
                    rfb.Height = 25;

                    this.Bands.Add(rfb);
                }
                Bands[BandKind.ReportFooter].Controls.Add(tableReportFooter);

            }
            Bands[BandKind.PageHeader].SubBands[0].Controls.Add(tableColumnHeader);
            Bands[BandKind.PageHeader].SubBands[0].HeightF = tableColumnHeader.HeightF;
            Bands[BandKind.Detail].Controls.Add(tableDetail);
        }

        public void InitTables(ArrayList columns, McGridView vw)
        {
            this.VerticalContentSplitting = VerticalContentSplitting.Smart;
            int colCount = columns.Count;
            pagewidth = ((int)(vw.IsLandscape ? PageHeight : PageWidth) - (int)(Margins.Left + Margins.Right));
            int colWidth = pagewidth / colCount;

            XRTable tableColumnHeader = new XRTable();
            XRTableRow rowColumnHeader = new XRTableRow();
            XRTable tableDetail = new XRTable();
            XRTableRow rowColumnDetail = new XRTableRow();
            XRTable tableGroupFooter = new XRTable();
            XRTableRow rowGroupFooter = new XRTableRow();
            XRTable tablePageFooter = new XRTable();
            XRTableRow rowPageFooter = new XRTableRow();
            XRTable tableReportFooter = new XRTable();
            XRTableRow rowReportFooter = new XRTableRow();
            int totalWidth = 0;
            foreach (VisibleColumn vcol in viscols)
            {

                totalWidth += vcol.Width;
                colWidth = vcol.Width; // (Convert.ToInt32(Convert.ToDecimal(pagewidth) * Convert.ToDecimal((Decimal)vcol.Width / (Decimal)TotalWidth)));
                var weight = Convert.ToDouble((Decimal)vcol.Width / (Decimal)TotalWidth);

                XRTableCell cellHeader = new XRTableCell();
                cellHeader.Width = (int)colWidth;
                cellHeader.Text = vcol.Caption;
                cellHeader.Font = vw.AppearancePrint.HeaderPanel.Font;


                XRTableCell cellGroupFooter = new XRTableCell();
                cellGroupFooter.Width = (int)colWidth;
                cellGroupFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                XRTableCell cellPageFooter = new XRTableCell();
                cellPageFooter.Width = (int)colWidth;
                cellPageFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                XRTableCell cellReportFooter = new XRTableCell();
                cellReportFooter.Width = (int)colWidth;
                cellReportFooter.Font = vw.AppearancePrint.FooterPanel.Font;

                if (vw != null)
                    cellHeader.Font = vw.AppearancePrint.HeaderPanel.Font;
                else
                    cellHeader.Font = vcol.AppearanceHeader.Font;

                switch (vcol.TextOptions.HAlignment)
                {
                    case DevExpress.Utils.HorzAlignment.Center:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    case DevExpress.Utils.HorzAlignment.Far:
                        cellHeader.TextAlignment = TextAlignment.MiddleRight;
                        cellHeader.Padding = new PaddingInfo(0, 5, 0, 2);

                        break;
                    case DevExpress.Utils.HorzAlignment.Near:
                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                        cellHeader.Padding = new PaddingInfo(5, 2, 0, 0);
                        break;
                    case DevExpress.Utils.HorzAlignment.Default:
                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                        break;
                }

                rowColumnHeader.Cells.Add(cellHeader);

                XRTableCell cellDetail = new XRTableCell();
                cellDetail.Width = (int)colWidth;
                // if (vw != null)
                cellDetail.Font = vw.AppearancePrint.Row.Font;
                //else
                //   cellDetail.Font = vcol.AppearancePrint.Row.Font;
                switch (vcol.TextOptions.HAlignment)
                {
                    case DevExpress.Utils.HorzAlignment.Center:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;

                        cellDetail.TextAlignment = TextAlignment.MiddleCenter;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    case DevExpress.Utils.HorzAlignment.Far:
                        cellHeader.TextAlignment = TextAlignment.MiddleRight;
                        cellHeader.Padding = new PaddingInfo(0, 5, 0, 2);

                        cellDetail.TextAlignment = TextAlignment.MiddleRight;
                        cellDetail.Padding = new PaddingInfo(0, 5, 0, 2);

                        cellGroupFooter.TextAlignment = TextAlignment.MiddleRight;

                        cellPageFooter.TextAlignment = TextAlignment.MiddleRight;
                        cellPageFooter.Padding = new PaddingInfo(0, 5, 0, 2);
                        cellReportFooter.TextAlignment = TextAlignment.MiddleRight;
                        cellReportFooter.Padding = new PaddingInfo(0, 5, 0, 2);

                        break;
                    case DevExpress.Utils.HorzAlignment.Near:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;
                        cellHeader.Padding = new PaddingInfo(5, 2, 0, 0);

                        cellDetail.TextAlignment = TextAlignment.MiddleLeft;
                        cellDetail.Padding = new PaddingInfo(5, 2, 0, 0);

                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellGroupFooter.Padding = new PaddingInfo(5, 2, 0, 0);
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.Padding = new PaddingInfo(5, 2, 0, 0);
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.Padding = new PaddingInfo(5, 2, 0, 0);


                        break;
                    case DevExpress.Utils.HorzAlignment.Default:
                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                        cellDetail.TextAlignment = TextAlignment.MiddleLeft;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;

                        cellHeader.Padding = new PaddingInfo(5, 2, 0, 0);

                        cellDetail.Padding = new PaddingInfo(5, 2, 0, 0);

                        cellGroupFooter.Padding = new PaddingInfo(5, 2, 0, 0);
                        cellPageFooter.Padding = new PaddingInfo(5, 2, 0, 0);
                        cellReportFooter.Padding = new PaddingInfo(5, 2, 0, 0);

                        break;
                }


                switch (vcol.AppearanceHeader.TextOptions.HAlignment)
                {
                    case DevExpress.Utils.HorzAlignment.Center:
                        cellHeader.TextAlignment = TextAlignment.MiddleCenter;

                        cellDetail.TextAlignment = TextAlignment.TopCenter;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleCenter;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleCenter;
                        break;
                    case DevExpress.Utils.HorzAlignment.Far:

                        cellHeader.TextAlignment = TextAlignment.MiddleRight;

                        cellDetail.TextAlignment = TextAlignment.TopRight;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleRight;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleRight;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleRight;
                        break;
                    case DevExpress.Utils.HorzAlignment.Near:

                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;

                        cellDetail.TextAlignment = TextAlignment.TopLeft;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;
                        break;

                    case DevExpress.Utils.HorzAlignment.Default:

                        cellHeader.TextAlignment = TextAlignment.MiddleLeft;

                        cellDetail.TextAlignment = TextAlignment.TopLeft;
                        cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                        cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;
                        break;
                }



                string varType = vcol.GridColumn.ColumnType.ToString();

                if (vcol.GridColumn.ColumnType.ToString() == "System.DateTime")
                {
                    if (vcol.GridColumn.DisplayFormat.FormatString == string.Empty)
                        cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:MM/dd/yyyy}");
                    else
                        cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:" + vcol.GridColumn.DisplayFormat.FormatString + "}");
                    cellDetail.TextAlignment = TextAlignment.TopCenter;

                }
                else if (varType == "System.Int32" ||
                    varType == "System.Int16" ||
                    varType == "System.Boolean" ||
                    varType == "System.DateTime")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName);
                    // cellHeader.TextAlignment = TextAlignment.TopCenter;
                }
                else if (varType == "System.String")
                {
                    cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName);
                    // cellHeader.TextAlignment = TextAlignment.TopLeft;
                    //cellHeader.TextAlignment = TextAlignment.MiddleLeft;
                    //cellDetail.TextAlignment = TextAlignment.TopLeft;
                    //cellGroupFooter.TextAlignment = TextAlignment.MiddleLeft;
                    //cellPageFooter.TextAlignment = TextAlignment.MiddleLeft;
                    //cellReportFooter.TextAlignment = TextAlignment.MiddleLeft;
                }
                else if (varType == "System.Decimal" || varType == "System.Double")
                {
                    if (vcol.GridColumn.UnboundExpression != string.Empty)
                    {
                        var expr = new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString('{0:n2}'," + vcol.GridColumn.UnboundExpression + ")");
                        cellDetail.ExpressionBindings.Add(expr);



                    }

                    else
                        cellDetail.DataBindings.Add("Text", this.DataSource, vcol.FieldName, "{0:n2}");
                    //cellHeader.TextAlignment = TextAlignment.TopRight;
                    //cellHeader.TextAlignment = TextAlignment.MiddleRight;
                    cellDetail.TextAlignment = TextAlignment.TopRight;
                    //cellGroupFooter.TextAlignment = TextAlignment.MiddleRight;
                    //cellPageFooter.TextAlignment = TextAlignment.MiddleRight;
                    //cellReportFooter.TextAlignment = TextAlignment.MiddleRight;
                }
                else
                    cellDetail.DataBindings.Add("Text", null, vcol.FieldName, vcol.DisplayFormat.FormatString);

                // cellDetail.BackColor = System.Drawing.Color.LightGray;
                // cellDetail.BorderColor = System.Drawing.Color.LightGray;
                cellDetail.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
                cellDetail.Borders = BorderSide.None;// ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
                //| DevExpress.XtraPrinting.BorderSide.Bottom)));
                cellDetail.BorderWidth = 2F;

                rowColumnDetail.Cells.Add(cellDetail);

                switch (vcol.GridColumn.SummaryItem.SummaryType)
                {
                    case SummaryItemType.Sum:
                        var expr = new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString('{0:n2}'," + vcol.GridColumn.UnboundExpression + ")");

                        XRSummary xrSummaryGroup = new XRSummary();
                        if (vcol.GridColumn.UnboundExpression != string.Empty)
                        {
                            cellGroupFooter.ExpressionBindings.Add(expr);
                            cellPageFooter.ExpressionBindings.Add(expr);
                            cellReportFooter.ExpressionBindings.Add(expr);
                            cellPageFooter.TextAlignment = TextAlignment.TopRight;
                            cellGroupFooter.TextAlignment = TextAlignment.TopRight;
                            cellReportFooter.TextAlignment = TextAlignment.TopRight;

                        }
                        else
                        {
                            cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] { new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName, "{0:n2}") });
                            cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                            cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName,"{0:n2}" )});
                        }
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryGroup.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryGroup.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummaryGroup;
                        cellGroupFooter.Padding = cellDetail.Padding;
                        //xrTableCell.Weight = weight;
                        cellGroupFooter.Borders = BorderSide.Top | BorderSide.Bottom;

                        XRSummary xrSummaryPage = new XRSummary();
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrSummaryPage;
                        cellPageFooter.Padding = cellDetail.Padding;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;

                        XRSummary xrSummaryReport = new XRSummary();
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrSummaryReport;
                        cellReportFooter.Padding = cellDetail.Padding;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;

                        break;


                    case SummaryItemType.Average:
                        XRSummary xrSummary2 = new XRSummary();

                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        xrSummary2.FormatString = vcol.DisplayFormat.FormatString;
                        cellGroupFooter.StylePriority.UseFont = false;
                        cellGroupFooter.StylePriority.UseTextAlignment = false;
                        xrSummary2.Func = DevExpress.XtraReports.UI.SummaryFunc.Avg;
                        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummary2;
                        cellGroupFooter.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummary2;
                        cellGroupFooter.Borders = BorderSide.Top;
                        cellGroupFooter.Padding = cellDetail.Padding;

                        XRSummary xrAveSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrAveSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrAveSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrAveSummaryPage;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;
                        cellPageFooter.Padding = cellDetail.Padding;
                        XRSummary xrAveSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrAveSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrAveSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrAveSummaryReport;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;
                        cellReportFooter.Padding = cellDetail.Padding;


                        // xrTableCell.Weight = weight;
                        break;

                    case SummaryItemType.Custom:
                        xrSummaryGroup = new XRSummary();
                        cellGroupFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryGroup.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryGroup.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                        cellGroupFooter.Summary = xrSummaryGroup;
                        //xrTableCell.Weight = weight;
                        cellGroupFooter.Borders = BorderSide.Top;
                        cellGroupFooter.Padding = cellDetail.Padding;

                        xrSummaryPage = new XRSummary();
                        cellPageFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryPage.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryPage.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                        cellPageFooter.Summary = xrSummaryPage;
                        cellPageFooter.Padding = cellDetail.Padding;
                        //xrTableCell.Weight = weight;
                        cellPageFooter.Borders = BorderSide.Top;
                        xrSummaryReport = new XRSummary();
                        cellReportFooter.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
                    new DevExpress.XtraReports.UI.XRBinding("Text", null, vcol.FieldName )});
                        //xrTableCell16.Name = "xrTableCell16";
                        xrSummaryReport.FormatString = vcol.DisplayFormat.FormatString;
                        xrSummaryReport.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                        cellReportFooter.Summary = xrSummaryReport;
                        cellReportFooter.Padding = cellDetail.Padding;
                        //xrTableCell.Weight = weight;
                        cellReportFooter.Borders = BorderSide.All;

                        break;
                }

                if (vw.GroupCount > 0)
                {
                    rowGroupFooter.Cells.Add(cellGroupFooter);
                }

                rowPageFooter.Cells.Add(cellPageFooter);

                rowReportFooter.Cells.Add(cellReportFooter);


            }
            //for (int i = 0; i < colCount; i++)

            tableColumnHeader.Rows.Add(rowColumnHeader);
            tableColumnHeader.Width = pagewidth;
            tableColumnHeader.Borders = BorderSide.All;

            tableDetail.Rows.Add(rowColumnDetail);
            tableDetail.Width = pagewidth;

            if (rowGroupFooter.Cells.Count > 0)
            {
                tableGroupFooter.Rows.Add(rowGroupFooter);

                tableGroupFooter.Width = pagewidth;


                if (Bands[BandKind.GroupFooter] == null)
                {
                    GroupFooterBand gfb = new GroupFooterBand();
                    gfb.Height = 25;

                    this.Bands.Add(gfb);
                }
                Bands[BandKind.GroupFooter].Controls.Add(tableGroupFooter);

            }

            if (rowPageFooter.Cells.Count > 0)
            {
                tablePageFooter.Rows.Add(rowPageFooter);

                tablePageFooter.Width = pagewidth;


                if (Bands[BandKind.PageFooter] == null)
                {
                    PageFooterBand rfb = new PageFooterBand();
                    rfb.Height = 25;

                    this.Bands.Add(rfb);
                }
                Bands[BandKind.PageFooter].Controls.Add(tablePageFooter);

            }

            if (rowReportFooter.Cells.Count > 0)
            {
                tableReportFooter.Rows.Add(rowReportFooter);

                tableReportFooter.Width = pagewidth;

                if (Bands[BandKind.ReportFooter] == null)
                {
                    ReportFooterBand rfb = new ReportFooterBand();
                    rfb.Height = 25;

                    this.Bands.Add(rfb);
                }
                Bands[BandKind.ReportFooter].Controls.Add(tableReportFooter);

            }
            Bands[BandKind.PageHeader].SubBands[0].Controls.Add(tableColumnHeader);
            Bands[BandKind.PageHeader].SubBands[0].HeightF = tableColumnHeader.HeightF;
            Bands[BandKind.Detail].Controls.Add(tableDetail);
        }

        public void InitHeaders()
        {
            // 
            // xrLabel6
            // 
            XRLabel xrLabel6 = new XRLabel();
            xrLabel6.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "DocumentInfoView.BranchName")});
            xrLabel6.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            xrLabel6.LocationFloat = new DevExpress.Utils.PointFloat(18.81758F, 0F);
            xrLabel6.Name = "xrLabel6";
            xrLabel6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel6.SizeF = new System.Drawing.SizeF(745.0743F, 23F);
            xrLabel6.StylePriority.UseFont = false;
            xrLabel6.StylePriority.UseTextAlignment = false;
            xrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel7
            // 
            XRLabel xrLabel7 = new XRLabel();
            xrLabel7.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "DocumentInfoView.BranchAddress")});
            xrLabel7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(18.81758F, 23F);
            xrLabel7.Name = "xrLabel7";
            xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel7.SizeF = new System.Drawing.SizeF(745.0743F, 23F);
            xrLabel7.StylePriority.UseFont = false;
            xrLabel7.StylePriority.UseTextAlignment = false;
            xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

        }

        private void xrLabel1_BeforePrint(object sender, CancelEventArgs e)
        {
            int factor;
            Graphics gr = Graphics.FromHwnd(IntPtr.Zero);
            if (this.ReportUnit == ReportUnit.HundredthsOfAnInch)
            {
                gr.PageUnit = GraphicsUnit.Inch;
                factor = 100;
            }
            else
            {
                gr.PageUnit = GraphicsUnit.Millimeter;
                factor = 10;
            }
            SizeF size = gr.MeasureString(((XRLabel)sender).Text,
            ((XRLabel)sender).Font);
            ((XRLabel)sender).Width = Convert.ToInt32(size.Width * factor);
            gr.Dispose();
        }

        private void XtraReport1_BeforePrint(object sender, CancelEventArgs e)
        {
            if (Enterprise.Controls.Globals.DefaultBranch != null)
            {
                xrLabelCompanyName.Text = Enterprise.Controls.Globals.DefaultCompany.CompanyName;
                xrLabelBranchName.Text = Enterprise.Controls.Globals.DefaultBranch.BranchName;
                xrLabelCompanyName.TextAlignment = TextAlignment.MiddleCenter;

                xrLabelAddress.Text = Enterprise.Controls.Globals.DefaultBranch.BranchAddress;
                xrLabelAddress.TextAlignment = TextAlignment.MiddleCenter;
            }
            //xrLabelReportTitle.Text 

        }

        private void GroupHeader1_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void xrPictureBoxLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(Enterprise.Controls.Globals.DefaultCompany.CompanyLogo);
            if (image != null)
            {
                (sender as XRPictureBox).Image = image;
                (sender as XRPictureBox).ImageAlignment = ImageAlignment.MiddleCenter;
                (sender as XRPictureBox).Visible = true;
            }
        }

        private void xrLabelReportSubHeader_BeforePrint(object sender, CancelEventArgs e)
        {
            var label = sender as XRLabel;

        }

        private void xrPageInfoUserName_BeforePrint(object sender, CancelEventArgs e)
        {

        }
    }

    //public partial class XtraReport1 : XtraReport
    //{
    //    public XtraReport1()
    //    {
    //        InitializeComponent();
    //    }
    //    public XtraReport1(object gridData, GridView gv)
    //    {
    //        InitializeComponent();
    //        ArrayList columnAL = new ArrayList();
    //        this.DataSource = gridData;
    //        //this.DataMember = gridData.Tables[0].TableName;
    //        for (int i = gv.GroupCount - 1; i >= 0; i--)
    //            InsertGroupBand(gv.GroupedColumns[i], i);
    //        for (int i = 0; i < gv.Columns.Count; i++)
    //            if (gv.Columns[i].Visible && gv.Columns[i].GroupIndex < 0)
    //            {
    //                string caption = gv.Columns[i].Caption;
    //                columnAL.Add(caption);
    //            }
    //        InitTables(columnAL);
    //    }

    //    private void InsertGroupBand(GridColumn gridColumn, int i)
    //    {
    //        GroupHeaderBand gb = new GroupHeaderBand();
    //        gb.Height = 25;
    //        gb.RepeatEveryPage = true;
    //        XRLabel l = new XRLabel();
    //        l.DataBindings.Add("Text", this.DataSource, gridColumn.Caption);
    //        l.Size = new Size(300, 25);
    //        l.Location = new Point(0 + i * 20, 0);
    //        l.BackColor = Color.Beige;
    //        gb.Controls.Add(l);
    //        GroupField gf;
    //        if (gridColumn.SortOrder == ColumnSortOrder.Ascending)
    //            gf = new GroupField(gridColumn.FieldName, XRColumnSortOrder.Ascending);
    //        else
    //            gf = new GroupField(gridColumn.FieldName, XRColumnSortOrder.Descending);
    //        gb.GroupFields.Add(gf);
    //        this.Bands.Add(gb);
    //    }
    //    public void InitTables(ArrayList columns)
    //    {

    //        int colCount = columns.Count;
    //        int pagewidth = (PageWidth - (Margins.Left + Margins.Right));
    //        int colWidth = pagewidth / colCount;

    //        XRTable table = new XRTable();
    //        XRTableRow row = new XRTableRow();
    //        XRTable table2 = new XRTable();
    //        XRTableRow row2 = new XRTableRow();

    //        for (int i = 0; i < colCount; i++)
    //        {
    //            XRTableCell cell = new XRTableCell();
    //            cell.Width = (int)colWidth;
    //            cell.Text = columns[i].ToString();
    //            row.Cells.Add(cell);

    //            XRTableCell cell2 = new XRTableCell();
    //            cell2.Width = (int)colWidth;
    //            XRBinding bind = new XRBinding();               
    //            cell2.DataBindings.Add("Text", null, columns[i].ToString());
    //            row2.Cells.Add(cell2);
    //        }
    //        table.Rows.Add(row);
    //        table.Width = pagewidth;
    //        table.Borders = BorderSide.Bottom;

    //        table2.Rows.Add(row2);
    //        table2.Width = pagewidth;

    //        Bands[BandKind.PageHeader].Controls.Add(table);
    //        Bands[BandKind.Detail].Controls.Add(table2);
    //    }
    //}


}
