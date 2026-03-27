using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Enterprise.Controls.Helpers
{
    public static class ColorHelper
    {
        public class ColorPickerItem
        {
            public string EmptyString { get { return String.Empty; } }
            public string EditValue { get; set; }
            public string DisplayValue { get; set; }
            public Color Color { get { return _color.HasValue ? _color.Value : (_color = ColorTranslator.FromHtml(EditValue)).Value; } }
            private Nullable<Color> _color;
            public Color ForeColor { get { return _foreColor.HasValue ? _foreColor.Value : (_foreColor = PerceivedBrightness(Color) > 130 ? Color.Black : Color.White).Value; } }
            private Nullable<Color> _foreColor;
            private int PerceivedBrightness(Color c)
            {
                return (int)Math.Sqrt(
                c.R * c.R * .299 +
                c.G * c.G * .587 +
                c.B * c.B * .114);
            }

            public ColorPickerItem(string editValue, string displayValue)
            {
                EditValue = editValue;
                DisplayValue = displayValue;
            }
        }

        private static List<ColorPickerItem> _colorsList;
        public static List<ColorPickerItem> ColorsList
        {
            get
            {
                if (_colorsList != null) return _colorsList;

                _colorsList = new List<ColorPickerItem>()
                {
                    new ColorPickerItem("#000000", "Black"),
                    new ColorPickerItem("#aa4000","Brown"),
                    new ColorPickerItem("#404000","Olive Green"),
                    new ColorPickerItem("#004000","Dark Green"),
                    new ColorPickerItem("#004055","Dark Teal"),
                    new ColorPickerItem("#000080","Dark Blue"),
                    new ColorPickerItem("#4040aa","Indigo"),
                    new ColorPickerItem("#404040","Grey-80%"),
                    new ColorPickerItem("#800000","Dark Red"),
                    new ColorPickerItem("#ff5500","Orange"),
                    new ColorPickerItem("#808000","Dark Yellow"),
                    new ColorPickerItem("#00aa00","Green"),
                    new ColorPickerItem("#008080","Teal"),
                    new ColorPickerItem("#0000ff","Blue"),
                    new ColorPickerItem("#5555aa","Blue-Grey"),
                    new ColorPickerItem("#808080","Grey-50%"),
                    new ColorPickerItem("#ff0000","Red"),
                    new ColorPickerItem("#ffaa00","Light Orange"),
                    new ColorPickerItem("#aabf00","Lime"),
                    new ColorPickerItem("#40aa55","Sea Green"),
                    new ColorPickerItem("#40bfbf","Aqua"),
                    new ColorPickerItem("#4055ff","Light Blue"),
                    new ColorPickerItem("#800080","Violet"),
                    new ColorPickerItem("#aaaaaa","Grey-40%"),
                    new ColorPickerItem("#ff00ff","Pink"),
                    new ColorPickerItem("#ffbf00","Gold"),
                    new ColorPickerItem("#ffff00","Yellow"),
                    new ColorPickerItem("#00ff00","Bright Green"),
                    new ColorPickerItem("#00ffff","Turquoise"),
                    new ColorPickerItem("#00bfff","Sky Blue"),
                    new ColorPickerItem("#aa4055","Plum"),
                    new ColorPickerItem("#bfbfbf","Grey-25%"),
                    new ColorPickerItem("#ffaabf","Rose"),
                    new ColorPickerItem("#ffbfaa","Tan"),
                    new ColorPickerItem("#ffffaa","Light Yellow"),
                    new ColorPickerItem("#bfffbf","Light Green"),
                    new ColorPickerItem("#bfffff","Light Turquoise"),
                    new ColorPickerItem("#aabfff","Pale Blue"),
                    new ColorPickerItem("#bfaaff","Lavender"),
                    new ColorPickerItem("#ffffff","White")
                };
                return _colorsList;
            }
        }

        public static void SetupAsDropDownColorControl(this RepositoryItemGridLookUpEdit colorPickerItem)
        {
            colorPickerItem.DisplayMember = "EmptyString";
            colorPickerItem.ValueMember = "EditValue";
            colorPickerItem.DataSource = ColorHelper.ColorsList;
            colorPickerItem.PopulateViewColumns();
            colorPickerItem.View.Columns["EmptyString"].Visible = false;
            colorPickerItem.View.Columns["EditValue"].Visible = false;
            colorPickerItem.View.Columns["Color"].Visible = false;
            colorPickerItem.View.Columns["ForeColor"].Visible = false;
            
            colorPickerItem.View.OptionsView.ShowIndicator = false;
            colorPickerItem.View.OptionsView.ShowColumnHeaders = false;
            colorPickerItem.NullText = "";
            
            colorPickerItem.View.RowStyle += ColorPickerItemsView_RowStyle;
        }

        private static void ColorPickerItemsView_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            var view = sender as GridView;
            if (view == null) return;
            var row = view.GetRow(e.RowHandle) as ColorPickerItem;
            if (row == null) return;
            e.Appearance.BackColor = row.Color;
            e.Appearance.ForeColor = row.ForeColor;
            e.HighPriority = true;
        }

        public static void SetupAsColorColumn(this GridColumn column)
        {
            var view = column.View as GridView;
            if (view == null) return;
            var columnToPass = column;
            view.RowCellStyle += (s, e) =>
            {
                if (e.RowHandle < 0 || e.Column != columnToPass || e.CellValue == null) return;

                var colorItem = ColorHelper.ColorsList.FirstOrDefault(x => x.EditValue == (string)e.CellValue);
                if (colorItem != null)
                {
                    e.Appearance.BackColor = colorItem.Color;
                    e.Appearance.BackColor2 = colorItem.Color;
                    e.Appearance.ForeColor = colorItem.ForeColor;
                }
            };
            
        }

        public static Color GetHighlightSearchColor()
        {
            EnsureHighlighColors();
            return _highlightSearchColor.Value;
        }

        public static Color GetHighlightSearchTextColor()
        {
            EnsureHighlighColors();
            return _highlightSearchTextColor.Value;
        }

        private static Color? _highlightSearchColor = null;
        private static Color? _highlightSearchTextColor = null;

        private static void EnsureHighlighColors()
        {
            if (_highlightSearchColor != null && _highlightSearchTextColor != null) return;

            //UserLookAndFeel ulf = provider as UserLookAndFeel;
            //if (useRegularHighlight || ulf == null || ulf.ActiveStyle != ActiveLookAndFeelStyle.Skin)
            //{
            //    return new AppearanceDefault(Color.Black, Color.FromArgb(255, 210, 0));
            //}
            Skin skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
            if (!skin.Colors.Contains(CommonColors.HighlightSearch))
            {
                _highlightSearchColor = Color.Black;
                _highlightSearchTextColor = Color.FromArgb(255, 210, 0);
                return;
            }
            _highlightSearchColor = skin.Colors.GetColor(CommonColors.HighlightSearch);
            _highlightSearchTextColor = skin.Colors.GetColor(CommonColors.HighlightSearchText);
        }
    }

}
