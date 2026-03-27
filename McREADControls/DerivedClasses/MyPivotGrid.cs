using DevExpress.PivotGrid.Printing;
using DevExpress.Utils.Menu;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;
using DevExpress.XtraPivotGrid.Printing;
using DevExpress.XtraPivotGrid.ViewInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Enterprise.Controls.Helpers;
using Enterprise.Controls.Interfaces;
using DevExpress.XtraEditors.Repository;
using System.IO;
using System.Drawing.Text;
using DevExpress.CodeParser;
using System.ComponentModel;
using System.Windows.Forms.Design;
using DevExpress.Utils;

namespace Enterprise.Controls.DerivedClasses
{
    [ToolboxItem(true)]
    [Designer(typeof(ControlDesigner))]
    public class McPivotGridControl : PivotGridControl
    {      

        public string ParentFormName
        {
            get;
            set;
        }

        private Stream stream
        {
            get;set;
        }
        
        public McPivotGridControl() : base() 
        {
            this.InitializeComponent();
        }
        public McPivotGridControl(PivotGridViewInfoData viewInfoData) : base(viewInfoData) { }

        protected override PivotGridViewInfoData CreateData()
        {
            return new MyPivotGridViewInfoData(this);
        }
        protected override PivotGridPrinter CreatePrinter()
        {
            MyPivotGridPrinter printer = new MyPivotGridPrinter(this);
            printer.Owner = this;
            return printer;
        }

        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // McPivotGridControl
            // 
            this.Appearance.FieldHeader.Options.UseTextOptions = true;
            this.Appearance.FieldHeader.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.Appearance.FieldHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.Appearance.FieldValue.Options.UseTextOptions = true;
            this.Appearance.FieldValue.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.Appearance.FieldValue.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.OptionsBehavior.BestFitMode = ((DevExpress.XtraPivotGrid.PivotGridBestFitMode)((DevExpress.XtraPivotGrid.PivotGridBestFitMode.FieldHeader | DevExpress.XtraPivotGrid.PivotGridBestFitMode.Cell)));
            this.OptionsFilter.ShowCustomFunctions = DevExpress.Utils.DefaultBoolean.True;
            this.OptionsLayout.StoreAllOptions = true;
            this.OptionsLayout.StoreAppearance = true;
            this.OptionsLayout.StoreFormatRules = true;
            this.OptionsLayout.StoreLayoutOptions = true;
            this.OptionsMenu.EnableFormatRulesMenu = true;
            this.OptionsPrint.PageSettings.Landscape = true;
            this.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.OptionsPrint.UsePrintAppearance = true;
            this.OptionsSelection.EnableAppearanceFocusedCell = true;
            this.OptionsView.AllowHtmlDrawFieldValues = true;
            this.OptionsView.AllowHtmlDrawHeaders = true;
            this.OptionsView.ShowCustomTotalsForSingleValues = true;
            this.OptionsView.ShowDataHeaders = false;
            this.OptionsView.ShowFilterHeaders = false;
            this.LayoutUpgrade += new DevExpress.Utils.LayoutUpgradeEventHandler(this.McPivotGridControl_LayoutUpgrade);
            this.CellClick += new DevExpress.XtraPivotGrid.PivotCellEventHandler(this.McPivotGridControl_CellClick);
            this.FocusedCellChanged += new System.EventHandler(this.McPivotGridControl_FocusedCellChanged);
            this.PopupMenuShowing += new DevExpress.XtraPivotGrid.PopupMenuShowingEventHandler(this.McPivotGridControl_PopupMenuShowing);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        PivotGridHitInfo gHitInfo;


        public void McPivotGridControl_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            gHitInfo = e.HitInfo;

            if (Enterprise.Controls.Globals.IsConfigure)
            {
                e.Menu.Items.Add(new DXMenuItem("Design Grid", designGrid));
                e.Menu.Items.Add(new DXMenuItem("Populate Fields", populateFields));
            }
            ///   this.McPivotGridControl_PopupMenuShowing(sender, e);


            DXSubMenuItem subMenuPivotGridOptions = new DXSubMenuItem("PivotGrid Options");

            DXSubMenuItem subMenuFont = new DXSubMenuItem("Font Settings");
            DXSubMenuItem subMenuHorizontalAlignment = new DXSubMenuItem("Horizontal Alignment");
            DXSubMenuItem subMenuVerticalAlignment = new DXSubMenuItem("Vertical Alignment");

            DXSubMenuItem subMenuLayout = new DXSubMenuItem("Layout Settings");


            subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Larger", gridFontsLarger) { BeginGroup = true });
            subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Smaller", gridFontsSmaller));
            subMenuFont.Items.Add(new DXMenuItem("Fonts Larger") { BeginGroup = true });
            subMenuFont.Items.Add(new DXMenuItem("Fonts Smaller"));
            subMenuFont.Items.Add(new DXMenuItem("Set Grid Font", setGridFont) { BeginGroup = true });
            subMenuFont.Items.Add(new DXMenuItem("Set Print Font", setPrintFont));

            DXMenuItem dxMi = null;
            if (e.Field != null)
            {
                dxMi = new DXMenuItem("Increment Column Value Line Count", ColumnValueLineCountIncrement);
                dxMi.Tag = e;

                // dxMi.EditValue = e.Field.ColumnValueLineCount;
                subMenuLayout.Items.Add(dxMi);
                dxMi = new DXMenuItem("Decrement Column Value Line Count", ColumnValueLineCoumtDecrement);
                dxMi.Tag = e;

                //dxMi.EditValue = e.Field.ColumnValueLineCount;
                subMenuLayout.Items.Add(dxMi);

                dxMi = new DXMenuItem("Incrment Row Value Line Count", RowValueLineCountIncrment);
                dxMi.Tag = e;

                // dxMi.EditValue = e.Field.RowValueLineCount;
                subMenuLayout.Items.Add(dxMi);
                dxMi = new DXMenuItem("Decrement Row Value Line Count", RowValueLineCountDecrement);
                dxMi.Tag = e;

                //dxMi.EditValue = e.Field.RowValueLineCount;
                subMenuLayout.Items.Add(dxMi);

                dxMi = new DXMenuItem("Set Word Wrap On Field", SetWordWrapOnField);
                dxMi.Tag = e;
                subMenuLayout.Items.Add(dxMi);

                dxMi = new DXMenuItem("Set Word Wrap On Column Area", SetWordWrapOnColumnArea);
                dxMi.Tag = e;
                subMenuLayout.Items.Add(dxMi);

                dxMi = new DXMenuItem("Set Word Wrap On Row Area", SetWordWrapOnRowArea);
                dxMi.Tag = e;
                subMenuLayout.Items.Add(dxMi);
                subMenuLayout.Items.Add(new DXMenuItem("Format Columns", formatColumns));

            }


            //if (this.ParentName != null)
            //{
            //    setAllowedAccessRoles();
            //    setAllowedUsers();

            //}
            //if (e.HitInfo.Column != null)
            //{
            //    if (e.HitInfo.Column.Fixed == FixedStyle.None)
            //    {
            //        DXMenuItem dxColumnLeftFreeze = new DXMenuItem("Freeze Left", freezeLeft);
            //        dxColumnLeftFreeze.Tag = e;
            //        e.Menu.Items.Add(dxColumnLeftFreeze);

            //        DXMenuItem dxColumnRightFreeze = new DXMenuItem("Freeze Right", freezeRight);
            //        dxColumnRightFreeze.Tag = e;
            //        e.Menu.Items.Add(dxColumnRightFreeze);
            //    }
            //    else
            //    {
            //        DXMenuItem dxColumnUnfreeze = new DXMenuItem("UnFreeze Column", UnfreezeColumn);
            //        dxColumnUnfreeze.Tag = e;
            //        e.Menu.Items.Add(dxColumnUnfreeze);

            //    }
            //    if (e.HitInfo.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.False)
            //    {
            //        DXMenuItem dxColumnPrint = new DXMenuItem("Print Column", PrintColumn);
            //        dxColumnPrint.Tag = e;
            //        e.Menu.Items.Add(dxColumnPrint);
            //    }

            //    if (e.HitInfo.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.True || e.HitInfo.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.Default)
            //    {
            //        DXMenuItem dxColumnPrint = new DXMenuItem("Do Not Print Column", DoNotPrintColumn);
            //        dxColumnPrint.Tag = e;
            //        e.Menu.Items.Add(dxColumnPrint);
            //    }
            //  }

            subMenuFont.Items.Add(new DXMenuItem("Set Header Font", setHeaderFont) { BeginGroup = true });
            subMenuFont.Items.Add(new DXMenuItem("Reset Header Font", resetHeaderFont));
            subMenuFont.Items.Add(new DXMenuItem("Set Print Header Font", setPrintHeaderFont));

            DXMenuItem dxColumnHeaderFont = new DXMenuItem("Set Field Header Font", setFieldHeaderFont) { BeginGroup = true };
            dxColumnHeaderFont.Tag = e;
            subMenuFont.Items.Add(dxColumnHeaderFont);
            DXMenuItem dxFieldFont = new DXMenuItem("Set Field Font", setValueFont);// { BeginGroup = true };
            dxFieldFont.Tag = e;
            subMenuFont.Items.Add(dxFieldFont);

            DXMenuItem dxResetColumnHeaderFont = new DXMenuItem("Reset Field Header Font", resetFieldHeaderFont) { BeginGroup = true };
            dxResetColumnHeaderFont.Tag = e;
            subMenuFont.Items.Add(dxResetColumnHeaderFont);
            DXMenuItem dxResetFieldFont = new DXMenuItem("Reset Field Font", resetFieldFont);
            dxResetFieldFont.Tag = e;
            subMenuFont.Items.Add(dxResetFieldFont);

            DXMenuItem dxColumnCellFont = new DXMenuItem("Set Cell Font", setCellFont);
            dxColumnCellFont.Tag = e;
            subMenuFont.Items.Add(dxColumnCellFont);

            DXMenuItem dxResetColumnCellFont = new DXMenuItem("ReSet Cell Font", resetCellFont);
            dxResetColumnCellFont.Tag = e;
            subMenuFont.Items.Add(dxResetColumnCellFont);

            DXMenuItem dxLeft = new DXMenuItem("Left", setHorizontalLeftAlignment);
            dxLeft.Tag = e;
            subMenuHorizontalAlignment.Items.Add(dxLeft);
            DXMenuItem dxCenter = new DXMenuItem("Center", setHorizontalCenterAlignment);
            dxCenter.Tag = e;
            subMenuHorizontalAlignment.Items.Add(dxCenter);
            DXMenuItem dxRight = new DXMenuItem("Right", setHorizontalRightAlignment);
            dxRight.Tag = e;
            subMenuHorizontalAlignment.Items.Add(dxRight);
            DXMenuItem dxDefault = new DXMenuItem("Default", setHorizontalDefaultAlignment);
            dxDefault.Tag = e;
            subMenuHorizontalAlignment.Items.Add(dxDefault);

            DXMenuItem dxVLeft = new DXMenuItem("Top", setVerticalTopAlignment);
            dxVLeft.Tag = e;
            subMenuVerticalAlignment.Items.Add(dxVLeft);
            DXMenuItem dxVCenter = new DXMenuItem("Center", setVerticalCenterAlignment);
            dxVCenter.Tag = e;
            subMenuVerticalAlignment.Items.Add(dxVCenter);
            DXMenuItem dxVRight = new DXMenuItem("Bottom", setVerticalBottomAlignment);
            dxVRight.Tag = e;
            subMenuVerticalAlignment.Items.Add(dxVRight);
            DXMenuItem dxVDefault = new DXMenuItem("Default", setVerticalDefaultAlignment);
            dxVDefault.Tag = e;
            subMenuVerticalAlignment.Items.Add(dxVDefault);

            DXMenuItem dxHideGTotal = new DXMenuItem("Hide/Unhide Grand Total", setGrandTotalVisible);
            dxHideGTotal.Tag = e;
            subMenuVerticalAlignment.Items.Add(dxHideGTotal);

            DXMenuItem dxSetGTotalFont = new DXMenuItem("Set Grand Total Font", setGrandTotalFont);
            dxSetGTotalFont.Tag = e;
            subMenuFont.Items.Add(dxSetGTotalFont);
            //subMenuHorizontalAlignment.Items.Add(new DXMenuItem("Right", setHorizontalRightAlignment));
            // subMenuFont.Items.Add(new DXMenuItem("Set Grand Total Font", setGrandTotalFont));
            //subMenuFont.Items.Add(new DXMenuItem("Rename Column Header", renameColumnHeader));

            if (e.HitInfo.HitTest == PivotGridHitTest.HeadersArea)
            {
                DXEditMenuItem dxMiEdit = new DXEditMenuItem("New Header Caption", new RepositoryItemTextEdit() { Tag = e },
         new EventHandler(OnEditValueChanged), null, null, 100, 0);



                // dxMi.Tag = e;
                //var chk = new RepositoryItemCheckEdit();
                //var bl = ((McGridColumn)e.HitInfo.Column);

                //DXEditMenuItem dxIsDoNotPrint = new DXEditMenuItem("Do No Print This Column", chk,
                //new EventHandler(OnEditValueChanged), null, null, 100, 0);
                dxMiEdit.Tag = e;
                if (e.HitInfo.HeaderField != null)
                    dxMiEdit.EditValue = e.HitInfo.HeaderField.GetCaption();
                // dxIsDoNotPrint.Tag = e;
                e.Menu.Items.Add(dxMiEdit);
                // e.Menu.Items.Add(dxIsDoNotPrint);

            }


//            DXEditMenuItem dxM2i = new DXEditMenuItem("New Column Display Format", new RepositoryItemTextEdit(),
//new EventHandler(OnColumnDisplayFormatChanged), null, null, 100, 0);
//            dxM2i.Tag = e.HitInfo;    //new EventHandler(OnEditValueChanged), null, null, 100, 0);
//            if (e.HitInfo.HitTest  == PivotGridHitTest.Cell)
//                if (e.HitInfo.CellInfo.ColumnField.DisplayFormat != null)
//                    if (e.HitInfo.Column.DisplayFormat.FormatString != null)
//                        dxM2i.EditValue = e.HitInfo.Column.DisplayFormat.FormatString;

            subMenuLayout.Items.Add(new DXMenuItem("Save Layout", saveGridLayout) { BeginGroup = true });
            // subMenuLayout.Items.Add(new DXMenuItem("Save Appearance", saveAppearanceLayout));
            //subMenuLayout.Items.Add(new DXMenuItem("Save Print Appearance", savePrintAppearanceLayout));
            subMenuLayout.Items.Add(new DXMenuItem("Reset Layout", resetGridView));
            subMenuLayout.Items.Add(new DXMenuItem("Load Grid Layout", loadGridLayout));
            //  if (e.HitInfo.InColumnPanel)
            // {
            //setAllowedAccessRoles();
            //subMenuLayout.Items.Add(new DXMenuItem("Allowed Users", setAllowedUsers));
            // subMenuLayout.Items.Add(new DXMenuItem("Allowed Access Roles", setAllowedAccessRoles));
            subMenuLayout.Items.Add(subMenuHorizontalAlignment);
            subMenuLayout.Items.Add(subMenuVerticalAlignment);

            // }
            if (e.Menu == null)
                e.Menu = new DevExpress.XtraPivotGrid.PivotGridMenu(this);
            //if (this.ParentName != null)
            //{
            //    e.Menu.Items.Add(subMenuUsers);
            //    e.Menu.Items.Add(subMenuRoles);
            //}
            //  e.Menu.Items.Add(new DXMenuItem("Print Preview", printPreview));

            //if (Enterprise.Controls.Globals.IsConfigure)
            //{
            //    e.Menu.Items.Add(new DXMenuItem("Design Grid", designGrid));
            //    e.Menu.Items.Add(new DXMenuItem("Design Report", designReport));
            //}

            subMenuFont.Items.Add(new DXMenuItem("Set GridPart Font", ChangeGridPartFont) { BeginGroup = true });
            subMenuFont.Items.Add(new DXMenuItem("Set PrintPart Font", ChangePrintPartFont));

            subMenuPivotGridOptions.Items.Add(new DXMenuItem("Customize Pivot Grid Appearance", custommizeGridAppearance));
            subMenuPivotGridOptions.Items.Add(new DXMenuItem("Customize Pivot Print Appearance", custommizePrintAppearance));
           DXMenuItem dxPivotGridField = new DXMenuItem("Customize Pivot Grid Fied", custommizePivotGridField);
            dxPivotGridField.Tag = e;
            subMenuPivotGridOptions.Items.Add(dxPivotGridField);

            DXMenuItem dxDesignPivotGrid = new DXMenuItem("Show/Hide Design Pivot Grid", designPivotGrid);
            dxDesignPivotGrid.Tag = e;
            subMenuPivotGridOptions.Items.Add(dxDesignPivotGrid);

            DXMenuItem dxHideFilterFields = new DXMenuItem("Hide/Unhide Filter Header", setFilterHeaderVisibility);
            dxHideFilterFields.Tag = e;
            subMenuPivotGridOptions.Items.Add(dxHideFilterFields);
            DXMenuItem dxDataHeader = new DXMenuItem("Hide/Unhide Data Header", setDataHeaderVisibility);
            dxDataHeader.Tag = e;
            subMenuPivotGridOptions.Items.Add(dxDataHeader);
            DXMenuItem dxColumnHeader = new DXMenuItem("Hide/Unhide Column Header", setColumnHeaderVisibility);
            dxColumnHeader.Tag = e;
            subMenuPivotGridOptions.Items.Add(dxColumnHeader);
            DXMenuItem dxRowHeader = new DXMenuItem("Hide/Unhide Row Header", setRowHeaderVisibility);
            dxRowHeader.Tag = e;
            subMenuPivotGridOptions.Items.Add(dxRowHeader);

            e.Menu.Items.Add(subMenuPivotGridOptions);
            e.Menu.Items.Add(subMenuFont);
            e.Menu.Items.Add(subMenuLayout);



        }


        private void formatColumns(object sender, EventArgs e)
        {
            this.FormatColumns();
        }

        public void FormatColumns()
        {
            foreach (PivotGridField field in this.Fields)
            {
                Type getType = field.DataType;
                if (getType.Name.ToString().Contains("Decimal"))
                {
                    field.CellFormat.FormatString = "{0:n2}";
                    field.CellFormat.FormatType = FormatType.Custom;
                    field.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    field.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                }
                if (getType.Name.ToString().Contains("Bool"))
                {
                    field.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    field.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                }
                if (getType.Name.ToString().Contains("Int"))
                {
                    field.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    field.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                }
            }
        }




        private void OnColumnDisplayFormatChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void SetWordWrapOnField(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField field = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (field != null)
                {
                    field.Appearance.Cell.Options.UseTextOptions = true;
                    //field.Appearance.Cell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                    //field.CellFormat.FormatString = "{0:n2}";
                    //field.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
                    //field.RowValueLineCount = 2;
                    field.Appearance.Value.Options.UseTextOptions = true;
                    field.Appearance.Value.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
                    field.Appearance.Value.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                }
            }
        }

        private void SetWordWrapOnRowArea(object sender, EventArgs e)
        {
            SetWordWrapOnRowArea(null);
        }

        private void RowValueLineCountDecrement(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    if (col.RowValueLineCount > 1)
                        col.RowValueLineCount--;

                }
            }
        }

        private void RowValueLineCountIncrment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    if (col.RowValueLineCount > 0)
                        col.RowValueLineCount++;

                }
            }
        }

        private void ColumnValueLineCoumtDecrement(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    if (col.ColumnValueLineCount > 1)
                        col.ColumnValueLineCount--;

                }
            }
        }

        private void ColumnValueLineCountIncrement(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    if (col.ColumnValueLineCount > 0)
                        col.ColumnValueLineCount++;
                }
            }
        }

        private void SetWordWrapOnColumnArea(object sender, EventArgs e)
        {
           SetWordWrapOnColumnArea(null); ;
        }

        bool IsPivotDesignMode = false;
        private void designPivotGrid(object sender, EventArgs e)
        {
            IsPivotDesignMode = !IsPivotDesignMode;
            ShowDesignHeaders(IsDesignMode: IsPivotDesignMode);
        }

        public void ShowDesignHeaders(bool IsDesignMode)
        {
            this.OptionsView.ShowFilterHeaders = IsDesignMode;
            this.OptionsView.ShowDataHeaders = IsDesignMode;
            this.OptionsView.ShowColumnHeaders = IsDesignMode;
            this.OptionsView.ShowRowHeaders = true;// IsDesignMode;
        }

        public void CheckPivotDesignStatus()
        {
            //if ()
        }

        private void setRowHeaderVisibility(object sender, EventArgs e)
        {
            this.OptionsView.ShowRowHeaders = !this.OptionsView.ShowRowHeaders;
        }

        private void setColumnHeaderVisibility(object sender, EventArgs e)
        {
            this.OptionsView.ShowColumnHeaders = !this.OptionsView.ShowColumnHeaders;


        }

        private void setDataHeaderVisibility(object sender, EventArgs e)
        {
            this.OptionsView.ShowDataHeaders = !this.OptionsView.ShowDataHeaders;
        }

        private void setFilterHeaderVisibility(object sender, EventArgs e)
        {
            this.OptionsView.ShowFilterHeaders = !this.OptionsView.ShowFilterHeaders;
        }

        private void custommizePivotGridField(object sender, EventArgs e)
        {

            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField pivotField = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (pivotField != null)
                {
                    var xdlg = new Enterprise.Controls.Dialogs.dlgPropertyEditor();
                    xdlg.propertyGridControl1.SelectedObject = pivotField;
                    xdlg.ShowDialog();
                }

            }
        }

        private void setGrandTotalVisible(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Options.ShowGrandTotal = !col.Options.ShowGrandTotal;

                }
            }
        }


        private void populateFields(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        public void PopulatePivotFields(string viewName = null, InheritedControls.XPDataView xpDataView = null)
        {
            this.Fields.Clear();
            if (xpDataView == null && viewName != null)
                McREAD.Utilities.Database.CFunctions.PopulatePivotGridFields(this, McREAD.Utilities.Database.CFunctions.GetViewSchema(viewName, sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
            if (xpDataView != null && viewName == null)
                McREAD.Utilities.Database.CFunctions.PopulatePivotGridFields(this, xpDataView: xpDataView);

            
        }
        //public void ChangeGridFont(PivotGridHitInfo hitInfo)
        //{
        //    FontDialog fontDlg = new FontDialog();


        //    fontDlg.ShowApply = true;
        //    fontDlg.ShowEffects = true;
        //    fontDlg.FontMustExist = true;
        //    fontDlg.ShowColor = true;
        //    fontDlg.AllowSimulations = true;
        //    fontDlg.ShowDialog();
        //    ///this.GridSetFont(fontDlg.Font);
        //    this.GridSetFont(hitInfo, fontDlg.Font);
        //    this.GridSetFontColor(hitInfo, fontDlg.Color);

        //    //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);
        //}


        //public void ChangePrintFont(PivotGridHitInfo hitInfo)
        //{
        //    FontDialog fontDlg = new FontDialog();

        //    //if (hitInfo.InGroupPanel)
        //    //    fontDlg.Font = this.AppearancePrint.GroupPanel.Font;
        //    fontDlg.ShowApply = true;
        //    fontDlg.ShowEffects = true;
        //    fontDlg.FontMustExist = true;
        //    fontDlg.AllowSimulations = true;
        //    fontDlg.ShowColor = true;
        //    fontDlg.ShowDialog();
        //    this.GridSetFont(hitInfo, fontDlg.Font, false);
        //    this.GridSetFontColor(hitInfo, fontDlg.Color, false);

        //    //this.GridSetPrintFont(fontDlg.Font);
        //    //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);

        //}


        #region "pivotGrid Methods"
        private void OnEditValueChanged(object sender, EventArgs e)
        {
            DXEditMenuItem menuItem = sender as DXEditMenuItem;
            if (menuItem != null)
                if (menuItem.Tag != null)
                {
                    PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                    if (col != null)
                    {
                        //if (item.EditValue is Boolean)
                        //    col.IsDoNotPrint = Convert.ToBoolean(item.EditValue);
                        //else
                        //{
                        col.Caption = menuItem.EditValue.ToString();
                        col.Tag = true;
                        //}
                    }
                }
        }

        private void OnColumnLineValueChanged(object sender, EventArgs e)
        {
            var menuItem = sender as DXEditMenuItem;
            if (menuItem != null)
                if (menuItem.Tag != null)
                {
                    PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                    if (col != null)
                    {
                        //if (item.EditValue is Boolean)
                        //    col.IsDoNotPrint = Convert.ToBoolean(item.EditValue);
                        //else
                        //{
                        col.ColumnValueLineCount = Convert.ToInt32(menuItem.EditValue);
                        col.Tag = true;
                        //}
                    }
                }
        }

        private void OnRowLineValueChanged(object sender, EventArgs e)
        {
            var menuItem = sender as DXEditMenuItem;
            if (menuItem != null)
                if (menuItem.Tag != null)
                {
                    PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                    if (col != null)
                    {
                        //if (item.EditValue is Boolean)
                        //    col.IsDoNotPrint = Convert.ToBoolean(item.EditValue);
                        //else
                        //{
                        col.RowValueLineCount = Convert.ToInt32(menuItem.EditValue);

                        //col.Caption = menuItem.EditValue.ToString();
                        col.Tag = true;
                        //}
                    }
                }
        }




        private void loadGridLayout(object sender, EventArgs e)
        {
            OpenFileDialog txtFileDialog = new OpenFileDialog();
            txtFileDialog.Multiselect = false;
            txtFileDialog = McREAD.Utilities.CFunctions.OpenFile("Load from XML file", "XML Files|*.xml");
            if (txtFileDialog != null)
                if (txtFileDialog.FileName != null)
                {
                    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
                    options.StoreAppearance = true;
                    options.StoreVisualOptions = true;
                    options.StoreAllOptions = true;
                    options.StoreFormatRules = true;

                    string filepath1 = txtFileDialog.FileName;

                    if (System.IO.File.Exists(filepath1))
                        this.RestoreLayoutFromXml(filepath1);
                }
        }

        private void renameColumnHeader(object sender, EventArgs e)
        {
             this.ChangeColumnCaption(gHitInfo);
        }

        private void ChangeColumnCaption(PivotGridHitInfo gHitInfo)
        {
            if (gHitInfo.HeaderField != null)
                gHitInfo.HeaderField.Caption = "ColumnHeader " + gHitInfo.HeaderField.FieldName;
        }

        private void custommizeGridAppearance(object sender, EventArgs e)
        {
              new Forms.Helpers.GridViewApperancesForm(this).Show();
        }
  private void custommizePrintAppearance(object sender, EventArgs e)
        {
              new Forms.Helpers.GridViewApperancesForm(this, IsPrintAppearance: true).Show();
        }

        private void printPreview(object sender, EventArgs e)
        {
            //  this.PrintPreview();
        }

        private void designGrid(object sender, EventArgs e)
        {
            this.OptionsView.ShowFilterHeaders = true;
            this.OptionsView.ShowDataHeaders = true;
            this.OptionsView.ShowColumnHeaders = true;
            this.OptionsView.ShowRowHeaders = true;


            var xdlg = new Enterprise.Controls.Dialogs.dlgPropertyEditor();
            xdlg.propertyGridControl1.SelectedObject = this;
            xdlg.ShowDialog();
            this.OptionsView.ShowFilterHeaders = false;
            this.OptionsView.ShowDataHeaders = false;
            this.OptionsView.ShowColumnHeaders = false;
            this.OptionsView.ShowRowHeaders = true;

        }
        private void designReport(object sender, EventArgs e)
        {
             // this.DesignReport();
          
        }

        private void resetGridView(object sender, EventArgs e)
        {
            if (stream != null)
            {
                this.RestoreLayoutFromStream(stream);
                stream.Seek(0, System.IO.SeekOrigin.Begin);
            }
        }

        public void SaveOriginalLayout()
        {
            if (stream == null)
            {
                stream = new System.IO.MemoryStream();
                this.SaveLayoutToStream(stream);
                stream.Seek(0, System.IO.SeekOrigin.Begin);
            }
        }

        private void savePrintAppearanceLayout(object sender, EventArgs e)
        {
            this.SavePrintAppearance();
        }

        public void SavePrintAppearance(bool IsSaveToCommon = false)
        {
          //  McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }
        private void saveAppearanceLayout(object sender, EventArgs e)
        {
            //  this.SaveAppearance();
        }

        private void saveGridLayout(object sender, EventArgs e)
        {
            string title = "";
            // FormHelper.InputBox("Layout Title", "Enter Layout Title:", ref title);
            string folderPath = McREAD.Utilities.CFunctions.GetFolderPath(IsForWriteAccess: true);
            this.SaveLayoutToXML(name: this.ParentFormName, FolderPath: folderPath);
        }


        //public void RestoreLayoutFromXML(string name,  string HomeFolder = "", bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        //{
        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\pivotgrid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";

        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + this.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + this.Name.ToString() + ".xml";

        //    if (HomeFolder != String.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + this.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + this.Name.ToString() + ".xml";
        //    }
        //    if (RootFolder != string.Empty && FilePath == string.Empty)
        //        filepath2 = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + this.Name.ToString() + ".xml";
        //    if (RootFolder == string.Empty && FilePath != string.Empty)
        //        filepath2 = FilePath;

        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        this.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            this.RestoreLayoutFromXml(filepath1, options);
        //    }
        //}





        #region "Font Settings"

        private void setFieldHeaderFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {


                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    FontDialog fontDlg = new FontDialog();

                    fontDlg.Font = col.Appearance.Header.Font;

                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowApply = true;
                    fontDlg.ShowColor = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.ShowDialog();

                    col.Appearance.Header.Font = fontDlg.Font;
                }


            }
        }
        private void setValueFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {


                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    FontDialog fontDlg = new FontDialog();

                    fontDlg.Font = col.Appearance.Value.Font;

                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowApply = true;
                    fontDlg.ShowColor = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.ShowDialog();

                    col.Appearance.Value.Font = fontDlg.Font;
                }


            }
        }

        private void setGrandTotalFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    FontDialog fontDlg = new FontDialog();

                    fontDlg.Font = col.Appearance.CellGrandTotal.Font;
                    

                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowApply = true;
                    fontDlg.ShowColor = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.ShowDialog();

                    col.Appearance.CellGrandTotal.Font = fontDlg.Font;
                    col.Appearance.ValueGrandTotal.Font = fontDlg.Font;
                    //col.Appearance.CellGrandTotal.Font = fontDlg.Font;
                    //col.AppearancePrint.ValueGrandTotal.Font = fontDlg.Font;
                }


            }
        }
        private void resetFieldHeaderFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.Reset();
                }
                // this.Appearance.FieldHeader.Reset();
            }
        }


        public void SetHeaderFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Cell.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowColor = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridHeaderSetFont(fontDlg.Font);
            this.GridHeaderSetFontColor(fontDlg.Color);
        }
        public void ResetHeaderFont()
        {
            //FontDialog fontDlg = new FontDialog();
            //fontDlg.Font = this.Appearance.Cell.Font;
            //fontDlg.ShowApply = true;
            //fontDlg.ShowEffects = true;
            //fontDlg.ShowColor = true;
            //fontDlg.FontMustExist = true;
            //fontDlg.AllowSimulations = true;
            //fontDlg.ShowDialog();
            //this.GridHeaderSetFont(fontDlg.Font);
            //this.GridHeaderSetFontColor(fontDlg.Color);
            this.Appearance.FieldHeader.Reset();
        }

        public void SetPrintHeaderFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Cell.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            this.GridHeaderSetPrintFont(fontDlg.Font);
            this.GridHeaderSetPrintFontColor(fontDlg.Color);
        }
        public void SetPrintFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.AppearancePrint.Cell.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridSetPrintFont(fontDlg.Font);
            this.GridSetPrintFontColor(fontDlg.Color);

        }

        public void SetGridFont(Controls.DerivedClasses.McPivotGridControl view)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = view.Appearance.Cell.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            view.GridSetFont(fontDlg.Font);
        }
        private void resetFieldFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Value.Reset();
                }
                // this.Appearance.FieldHeader.Reset();
            }
        }

        private void setCellFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {

                    FontDialog fontDlg = new FontDialog();

                    fontDlg.Font = this.Appearance.Cell.Font;

                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowApply = true;
                    fontDlg.ShowColor = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.ShowDialog();

                    //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    col.Appearance.Cell.Font = fontDlg.Font;


                }

            }
        }


        private void resetCellFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Cell.Reset();
                }
            }
        }


        private void ChangeGridPartFont(object sender, EventArgs e)
        {
            // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;

            this.ChangeGridFont(gHitInfo);
        }


        private void ChangePrintPartFont(object sender, EventArgs e)
        {
            this.ChangePrintFont(gHitInfo);
        }


        private void setPrintHeaderFont(object sender, EventArgs e)
        {
            this.SetPrintHeaderFont();
        }

        public void ChangeGridFont(PivotGridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();

            if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
            {
                fontDlg.Font = this.Appearance.ColumnHeaderArea.Font;
            }

            if (hitInfo.HitTest == PivotGridHitTest.Value)
            {
                fontDlg.Font = this.Appearance.FieldValue.Font;
            }
            if (hitInfo.HitTest == PivotGridHitTest.Cell)
            {
                fontDlg.Font = this.Appearance.Cell.Font;
            }

            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            ///this.GridSetFont(fontDlg.Font);
            this.GridSetFont(hitInfo, fontDlg.Font);
            this.GridSetFontColor(hitInfo, fontDlg.Color);

        }

        public void SetWordWrapOnColumnArea(string fieldName)
        {
            if (this.Cells.RowCount > 0)
            {
                for (int i = 0; i < this.Cells.ColumnCount -1; i++)
                {
                    PivotCellEventArgs cellInfo = this.Cells.GetCellInfo(i, 0);
                    foreach (PivotGridField field in this.GetFieldsByArea(PivotArea.ColumnArea))
                    {
                        //   if (field.Appearance.Header.TextOptions.WordWrap == DevExpress.Utils.WordWrap.NoWrap || field.Appearance.Header.TextOptions.WordWrap == DevExpress.Utils.WordWrap.Default)
                        //   {
                        field.Appearance.Cell.Options.UseTextOptions = true;
                        field.Appearance.Cell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                        field.CellFormat.FormatString = "{0:n2}";
                        field.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
                        field.RowValueLineCount = 2;
                        field.Appearance.Value.Options.UseTextOptions = true;
                        field.Appearance.Value.TextOptions.Trimming= DevExpress.Utils.Trimming.Word;
                        field.Appearance.Value.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;


                     //       
                      //  }
                     //   else
                      //  {
                       //     field.Appearance.Header.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Default;
                      //  }
                    }
                }
            }
        }

   public void SetWordWrapOnRowArea(string fieldName)
        {
            if (this.Cells.RowCount > 0)
            {
                for (int i = 0; i < this.Cells.ColumnCount -1; i++)
                {
                    PivotCellEventArgs cellInfo = this.Cells.GetCellInfo(i, 0);
                    foreach (PivotGridField field in this.GetFieldsByArea(PivotArea.RowArea))
                    {
                        //   if (field.Appearance.Header.TextOptions.WordWrap == DevExpress.Utils.WordWrap.NoWrap || field.Appearance.Header.TextOptions.WordWrap == DevExpress.Utils.WordWrap.Default)
                        //   {
                        field.Appearance.Cell.Options.UseTextOptions = true;
                        //field.Appearance.Cell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                        //field.CellFormat.FormatString = "{0:n2}";
                        //field.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
                        //field.RowValueLineCount = 2;
                        field.Appearance.Value.Options.UseTextOptions = true;
                        field.Appearance.Value.TextOptions.Trimming= DevExpress.Utils.Trimming.Word;
                        field.Appearance.Value.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;


                     //       
                      //  }
                     //   else
                      //  {
                       //     field.Appearance.Header.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Default;
                      //  }
                    }
                }
            }
        }


        public void ChangePrintFont(PivotGridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();
            if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
            {
                fontDlg.Font = this.Appearance.ColumnHeaderArea.Font;
            }

            if (hitInfo.HitTest == PivotGridHitTest.Value)
            {
                fontDlg.Font = this.Appearance.FieldValue.Font;
            }
            if (hitInfo.HitTest == PivotGridHitTest.Cell)
            {
                fontDlg.Font = this.Appearance.Cell.Font;
            }

            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            this.GridSetFont(hitInfo, fontDlg.Font, false);
            this.GridSetFontColor(hitInfo, fontDlg.Color, false);

            //this.GridSetPrintFont(fontDlg.Font);
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);

        }


        private void setHeaderFont(object sender, EventArgs e)
        {
            this.SetHeaderFont();
        }
  private void resetHeaderFont(object sender, EventArgs e)
        {
            this.ResetHeaderFont();
        }
        private void setPrintFont(object sender, EventArgs e)
        {
            this.SetPrintFont();
        }

        private void setGridFont(object sender, EventArgs e)
        {
            this.SetGridFont();
        }

        public void SetGridFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.FieldValue.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridSetFont(fontDlg.Font);
        }
        private void gridFontsLarger(object sender, EventArgs e)
        {
            this.GridFontGrowOrShrink(true);
        }
        private void gridFontsSmaller(object sender, EventArgs e)
        {
            this.GridFontGrowOrShrink(false);
        }


        #endregion

        #region "Horizontal"
        private void setHorizontalRightAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                
                PivotGridField col = ((PopupMenuShowingEventArgs )menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.Appearance.CellTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.Appearance.ValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                }

            }

        }

        private void setHorizontalCenterAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.Appearance.CellTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.Appearance.ValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                }
            }
        }

        private void setHorizontalLeftAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.Appearance.CellTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.Appearance.ValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                }

            }
        }

        private void setHorizontalDefaultAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.Appearance.CellTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.Appearance.ValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                }

            }
        }

        #endregion

        #region "Vertical"
        private void setVerticalBottomAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.Appearance.Cell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.Appearance.CellTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.Appearance.CellGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.Appearance.Value.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.Appearance.ValueTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.Appearance.ValueGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                }

            }

        }

        private void setVerticalCenterAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.Appearance.Cell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.Appearance.CellTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.Appearance.CellGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.Appearance.Value.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.Appearance.ValueTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.Appearance.ValueGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                }

            }
        }

        private void setVerticalTopAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.Appearance.Cell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.Appearance.CellTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.Appearance.CellGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.Appearance.Value.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.Appearance.ValueTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.Appearance.ValueGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                }


            }
        }
        private void setVerticalDefaultAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                PivotGridField col = ((PopupMenuShowingEventArgs)menuItem.Tag).Field;
                if (col != null)
                {
                    col.Appearance.Header.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.Appearance.Cell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.Appearance.CellTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.Appearance.CellGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.Appearance.Value.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.Appearance.ValueTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.Appearance.ValueGrandTotal.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                }


            }
        }

        #endregion

        #region "Layout"

        //public static void RestoreLayoutFromXML(this Enterprise.Controls.DerivedClasses.McPivotGridControl pivotGridControl, Form form, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{
        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    pivotGridControl.SaveOriginalLayout();

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";

        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + form.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + form.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //    if (HomeFolder != String.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + form.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + form.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        pivotGridControl.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            pivotGridControl.RestoreLayoutFromXml(filepath1, options);
        //    }
        //}


        //public static void RestoreLayoutFromXML(this Enterprise.Controls.DerivedClasses.McPivotGridControl pivotGridControl, string frmName, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{
        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    pivotGridControl.SaveOriginalLayout();

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";

        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //    if (HomeFolder != String.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        pivotGridControl.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            pivotGridControl.RestoreLayoutFromXml(filepath1, options);
        //    }
        //}



        #endregion

        #endregion

        private void McPivotGridControl_FocusedCellChanged(object sender, EventArgs e)
        {

        }

        private void McPivotGridControl_CellClick(object sender, PivotCellEventArgs e)
        {

        }

        private void McPivotGridControl_CustomFilterPopupItems(object sender, PivotCustomFilterPopupItemsEventArgs e)
        {
           
                //for (int i = e.Items.Count - 1; i >= 0; i--)
                //{
                //    if (object.Equals(e.Items[i].Value, "Beverages"))
                //    {
                //        e.Items.RemoveAt(i);
                //        break;
                //    }
                //}
           
        }

        private void McPivotGridControl_LayoutUpgrade(object sender, DevExpress.Utils.LayoutUpgradeEventArgs e)
        {
            
        }
    }

    public class MyPivotGridViewInfoData : PivotGridViewInfoData
    {
        public MyPivotGridViewInfoData() : base() { }
        public MyPivotGridViewInfoData(IViewInfoControl control) : base(control) { }

        protected override FieldMeasures CreateFieldMeasures(PivotGridViewInfoData data, PivotGridAppearancesBase appearances, PivotVisualItems visualItems)
        {
            return new MyFieldMeasures(data, appearances, visualItems);
        }
    }

    public class MyFieldMeasures : FieldMeasures
    {
        public MyFieldMeasures(PivotGridViewInfoData data, PivotGridAppearancesBase appearances, PivotVisualItems visualItems) : base(data, appearances, visualItems) { }

        protected override int CalculateHeaderHeight(PivotFieldItemBase field)
        {
            //  return 75;
            int height;
            height = base.CalculateHeaderHeight(field);
            return height;
        }
    }

    public class MyPivotGridPrinter : PivotGridPrinter
    {
        public MyPivotGridPrinter(PivotGridControl pivotGridControl) : base(pivotGridControl) { }


        //protected override DevExpress.XtraPrinting.IVisualBrick DrawHeaderBrick(PivotFieldItemBase field, System.Drawing.Rectangle bounds)
        //{
        //    return base.DrawHeaderBrick(field, bounds);
        //}
        protected override PivotPrintBestFitter CreatePivotPrintBestFitter()
        {
            return new MyPivotPrintBestFitter(Data, this);
        }
    }

    public class MyPivotPrintBestFitter : PivotPrintBestFitter
    {
        public MyPivotPrintBestFitter(PivotGridData data, PivotGridPrinterBase printer)
            : base(data, printer, new MyPrintCellSizeProvider(data, data.VisualItems, printer))
        {
        }
    }

    public class MyPrintCellSizeProvider : PrintCellSizeProvider
    {
        public MyPrintCellSizeProvider(PivotGridData data, PivotVisualItemsBase visualItems, PivotGridPrinterBase printer)
            : base(data, visualItems, printer) { }

        protected override int CalculateHeaderHeight(PivotFieldItemBase field)
        {
            //return 75;
            //    private PivotGridPrinterBase printer;
            //int height = MeasureAppearance(printer.GetFieldAppearance(field), (field == null) ? GetMeasureCaption(1) : field.HeaderDisplayText, printer).Height + 6;
            int height = base.CalculateHeaderHeight(field);
            return height;
        }
    }
}
