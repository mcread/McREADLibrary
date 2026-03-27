using DevExpress.XtraEditors;

namespace Enterprise.Controls.Helpers
{
    public static class EditHelper
    {
        /// <remarks>Application-specific logic to check for default int as most keys used as EditValue are int.</remarks>
        public static bool IsNewEditValue(this BaseEdit edit)
        {
            return edit.EditValue == null || (edit.EditValue is int && (int)edit.EditValue == default(int));
        }

        public static void SetEditValueToFirstItem(this LookUpEdit lookup)
        {
            lookup.EditValue = lookup.Properties.GetDataSourceValue(lookup.Properties.ValueMember, 0);
        }


    }
}
