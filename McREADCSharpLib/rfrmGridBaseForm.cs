using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraPrinting;

namespace McREAD.Utilities
{
    public partial class rfrmGridBaseForm : DevExpress.XtraEditors.XtraForm 
    {
        public rfrmGridBaseForm()
        {
            InitializeComponent();
            this.iClose.Tag = this.Tag;
            this.iNew.Tag = this.Tag;
            this.iRefresh.Tag = this.Tag;
            this.iPrint.Tag = this.Tag;
            this.iPrintPreview.Tag = this.Tag;
            this.iSave.Tag = this.Tag;




        }
    //    public McREAD.Utilities.CFunctions cfunctions = new CFunctions();
        // Declare the delegate (if using non-generic pattern).

        public delegate void OnRefreshDataActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRefreshDataActivatedEventHandler OnRefreshDataActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRefreshDataActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnRefreshDataActivatedEvent != null)
                OnRefreshDataActivatedEvent(this, new EventArgs());
        }

        
        public delegate void OnRestoreLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRestoreLayoutActivatedEventHandler OnRestoreLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRestoreLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnRestoreLayoutActivatedEvent != null)
                OnRestoreLayoutActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSaveLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSaveLayoutActivatedEventHandler OnSaveLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSaveLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSaveLayoutActivatedEvent != null)
                OnSaveLayoutActivatedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSaveActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSaveActivatedEventHandler OnSaveActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSaveActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSaveActivatedEvent!=null)
            OnSaveActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPrintActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPrintActivatedEventHandler OnPrintActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPrintActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPrintActivatedEvent != null)
                OnPrintActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPrintPreviewActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPrintPreviewActivatedEventHandler OnPrintPreviewActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPrintPreviewActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPrintPreviewActivatedEvent != null)
                OnPrintPreviewActivatedEvent(this, new EventArgs());
        }


        public delegate void OnNewEntryActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnNewEntryActivatedEventHandler OnNewEntryActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnNewEntryActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnNewEntryActivatedEvent != null)
                OnNewEntryActivatedEvent(this, new EventArgs());
        }


        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        private void iPrint_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnPrintActivatedEvent();
        }

        private void iPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnPrintPreviewActivatedEvent();
        }

        private void iSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnSaveActivatedEvent();
        }

        //public void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm,  DevExpress.XtraGrid.Views.Grid.GridView grd)
        //{
        //    McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, grd);
        //}
        public void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm,  DevExpress.XtraGrid.Views.Grid.GridView grd)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm, grd);
        }

        private void iSaveToXML_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnSaveLayoutActivatedEvent();
        }

        private void iRestoreLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnRestoreLayoutActivatedEvent();
        }

        private void iRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnRefreshDataActivatedEvent();
        }

        private void barCheckItemTopMost_CheckedChanged(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.TopMost = this.barCheckItemTopMost.Checked;

        }

        public void restoreRibbonLayout()

        {
            //Xtraform frm = this as Xtraform;
            McREAD.Utilities.CFunctions.RestoreRibbonLayoutFromXML(this , ref this.ribbonControl1);
  
        }

        public void SaveRibbonLayout()
        {
          McREAD.Utilities.CFunctions.SaveRibbonLayoutToXML(this, this.ribbonControl1);
  
        }

        private void iNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnNewEntryActivatedEvent();
        }
    }
}
