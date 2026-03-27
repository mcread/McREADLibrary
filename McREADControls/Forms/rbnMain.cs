using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Helpers;
using Enterprise.Controls;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views;
using System.Collections;
using System;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;


namespace Enterprise.Controls.Forms
{
    public partial class rbnMain : RibbonForm
    {
        static FormCollection openForms = Application.OpenForms;
        RibbonPage selectedPage;
        static Personnel LoggedPersonnel;
        public rbnMain()
        {
                 InitializeComponent();
                 this.defaultLookAndFeel1.LookAndFeel.SkinName = Enterprise.Controls.Globals.DefaultSkinName;

            splashScreenManager1.ShowWaitForm();
  
            InitSkinGallery();

            McREAD.Utilities.CFunctions.RestoreRibbonLayoutFromXML(this, ref this.ribbonControl);

            //InitGrid();
            string imagefilePath = ""; //Enterprise.Controls.Globals.BackgroundImagePath.ToString();
            if (imagefilePath != "")
                this.BackgroundImage = new System.Drawing.Bitmap(@imagefilePath);
            imagefilePath = "";
            //  this.BackgroundImage = global::Enterprise.UI.Properties.Resources.EDMsmall;

            //this.Appearance.Options.UseBackColor = false;
            //this.Appearance.Options.UseImage = true;


                   // this.inewNewPRet.Enabled= Enterprise.Controls.Globals.CanEnterPRet();

           // this.repositoryItemLookUpEditBranch.DataSource = Branch.GetLookUpOfficeBranches();

        }
        void InitSkinGallery()
        {
              SkinHelper.InitSkinGallery(rgbiSkins, true);
        }
      
        private void iExit_ItemClick(object sender, ItemClickEventArgs e)
        {
            this.Dispose();
            this.Close();
        }
       
        private void ribbonControl_ItemClick(object sender, ItemClickEventArgs e)
        {
            RibbonControl rbn = sender as RibbonControl;
        }
        private void ribbonControl_Merge(object sender, RibbonMergeEventArgs e)
        {
            selectedPage = e.MergedChild.SelectedPage;
            ArrayList visiblePages = ribbonControl.TotalPageCategory.GetVisiblePages();
            foreach (RibbonPage page in visiblePages)
            {
                if (page.Text != e.MergedChild.SelectedPage.Text)
                {
                    page.Visible = false;

                }
            }


        }
        private void rgbiSkins_Gallery_ItemClick(object sender, GalleryItemClickEventArgs e)
        {
            Enterprise.Controls.Globals.DefaultSkinName = e.Item.Caption;
            //global::Enterprise.UI.Properties.Settings.Default.Save();
        }
        private void rbnfrmMain_Load(object sender, System.EventArgs e)
        {
            //LoggedPersonnel = this.Tag as Personnel;

            //if (LoggedPersonnel.PersonnelType == 'M')
            //{
             
            //}
         
        }

        private void ribbonControl_UnMerge(object sender, RibbonMergeEventArgs e)
        {

            //ArrayList visiblePages = ribbonControl.TotalPageCategory.GetVisiblePages();
            foreach (RibbonPage page in ribbonControl.TotalPageCategory.Pages)
            {
                if (page.Tag == null)
                {
                    page.Visible = true;
                    //break;
                }
                else
                    page.Visible = Convert.ToBoolean(page.Tag);
            }
            //   this.ribbonControl.SelectedPage = selectedPage ;
        }
        private void ribbonControl_SelectedPageChanging(object sender, RibbonPageChangingEventArgs e)
        {
            //   this.ribbonControl.SelectedPage = selectedPage;
        }
        static bool IsFormLoaded(string formName)
        {
            foreach (Form frm in openForms)
            {
                if (frm.Name == formName)
                    return true;

            }
            return false;
        }

        private void rbnfrmMain_Shown(object sender, EventArgs e)
        {
            //this.BackgroundImage = global::Enterprise.UI.Properties.Resources.EDMsmall;

        }

        private void rbnfrmMain_BackgroundImageChanged(object sender, EventArgs e)
        {

        }

        private void changeBackgroundToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // McREAD.Utilities.VBFunctions fn = new Functions();
            OpenFileDialog backgroundImagePath = McREAD.Utilities.VBFunctions.OpenFile("Change Background Image", "Image Files|*.jpg");
            if (backgroundImagePath.FileName != "")
            {
                this.BackgroundImage = new System.Drawing.Bitmap(@backgroundImagePath.FileName);
                Enterprise.Controls.Globals.BackgroundImagePath = backgroundImagePath.FileName;
               // Enterprise.Controls.Globals.Settings.Default.Save();

            }
        }
        private void rbnfrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveRibbonLayoutToXML(this, this.ribbonControl);
        }
        private void rbnfrmMain_Shown_1(object sender, EventArgs e)
        {
            splashScreenManager1.CloseWaitForm();
        }
  
        private void iBackupDatabase_ItemClick(object sender, ItemClickEventArgs e)
        {
            string dbName = Enterprise.Controls.Globals.LocalDatabaseName;

            // string folder = Environment.SpecialFolder;
            //string target = folder + "\\DatabaseBackup\\" + dbName + ".bak";
            SaveFileDialog sfd = McREAD.Utilities.MoreFunctions.SaveFile("Backup Database", dbName + DateTime.Now.ToFileTime().ToString(), "BAK | *.bak", "bak");
            if (sfd!=null)
            {
                string strSQL = "BACKUP DATABASE " + dbName + " TO DISK = '" + sfd.FileName + "'";
                new DevExpress.Xpo.Session().ExecuteNonQuery(strSQL);
                MessageBox.Show("Database backup successful");

            }
        }

        private void iChangePassword_ItemClick(object sender, ItemClickEventArgs e)
        {
            Enterprise.Controls.Forms.xfrmUserCredential dlg = new Controls.Forms.xfrmUserCredential();
            dlg.formName = "ChangePassword";
            dlg.Personnel = Enterprise.Controls.Globals.LoggedPersonnel;
            dlg.ChangeCaption("Change Password for " + dlg.Personnel.Username);
            dlg.UsernameFlagReadOnly(true);
            dlg.ShowDialog();

        }

    }
}
   

