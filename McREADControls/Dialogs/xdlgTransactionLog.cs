using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgTransactionLog : Forms.xfrmDataBrowser
    {

        public int DocumentId = 0;

        public xdlgTransactionLog()
        {
            InitializeComponent();
        }

        private void xdlgTransactionLog_OnRefreshDataActivatedEvent(object sender, EventArgs e)
        {
            this.xpDataViewData.WhereClause = $"DocumentId={this.DocumentId}";
            this.LoadData(ViewName:CurrentViewName, IsLoadProperties: true, IsLoadData: true);
        }

        private void xdlgTransactionLog_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {

        }

        private void xdlgTransactionLog_OnSaveLayoutToCommonEvent(object sender, EventArgs e)
        {

        }

        private void xdlgTransactionLog_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {

        }

        private void xdlgTransactionLog_OnRestoreLayoutFromCommonEvent(object sender, EventArgs e)
        {

        }

        private void xdlgTransactionLog_Load(object sender, EventArgs e)
        {
            this.iRefresh.PerformClick();
        }
    }
}
