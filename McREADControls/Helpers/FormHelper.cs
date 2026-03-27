using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars;
using McREAD.Utilities;
using System.Drawing;
using System.Configuration;
using Microsoft.Win32;
using DevExpress.XtraBars.Ribbon.ViewInfo;
using DevExpress.Xpo;
using System.Diagnostics;
using static Enterprise.Controls.Helpers.GridHelper;
using System.Threading.Tasks;
using System.Threading;
using DevExpress.CodeParser;
using DevExpress.XtraLayout;
using DevExpress.Xpo.DB;
using System.IO;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.LookAndFeel;
using Enterprise.Types.Generated.XPO.Enterprise;
using DevExpress.Compression;
using DevExpress.DataProcessing;

namespace Enterprise.Controls.Helpers
{
    public static class FormHelper
    {
        //public static void SaveDataOnClose(this Form frm, IaeFacilitatorContext context, CancelEventArgs e)
        //{
        //    SaveDataOnClose(frm, context, e, String.Format(Messages.SavePendingChangesOnClose, frm.Text));
        //}

        //public static void SaveDataOnClose(this Form frm, IaeFacilitatorContext context, CancelEventArgs e, string warningMessage)
        //{
        //    if (context.ChangeTracker.HasChanges())
        //    {
        //        var result = XtraMessageBox.Show(
        //                        owner: frm,
        //                        text: warningMessage, 
        //                        caption: "Save Changes - " + frm.Text,
        //                        buttons: MessageBoxButtons.YesNoCancel,
        //                        icon: MessageBoxIcon.Warning);

        //        switch (result)
        //        {
        //            case DialogResult.Cancel:
        //                e.Cancel = true;
        //                break;
        //            case DialogResult.No:
        //                context.UndoAll();
        //                break;
        //            case DialogResult.Yes:
        //                try
        //                {
        //                    context.SaveChanges();
        //                }
        //                catch
        //                {
        //                    XtraMessageBox.Show(
        //                        "There were errors on saving the data. Please correct the issues marked on grid and save the data.", "Error",
        //                        MessageBoxButtons.OK, MessageBoxIcon.Error);

        //                    e.Cancel = true;
        //                }
        //                break;
        //        }
        //    }
        //}

        //public static void Save(aeFacilitatorContext context)
        //{
        //    // TODO: Implement this functionality
        //    throw new NotImplementedException();

        //}

        public static TChildForm ShowOrCreateMdiChildForm<TChildForm>(this Form mdiForm)
            where TChildForm : Form, new()
        {
            return ShowOrCreateMdiChildForm<TChildForm>(mdiForm, null);
        }

        public static TChildForm ShowOrCreateMdiChildForm<TChildForm>(this Form mdiForm, Action<Form, Form> initOnCreate)
            where TChildForm : Form, new()
        {
            TChildForm childForm = null;
            if (mdiForm != null && mdiForm.IsMdiContainer)
            {
                foreach (Form f in mdiForm.MdiChildren)
                {
                    if (f is TChildForm)
                    {
                        childForm = (TChildForm)f;
                        childForm.Show();
                        childForm.Focus();
                        return childForm;
                    }
                }
            }

            childForm = new TChildForm { MdiParent = mdiForm };
            if (initOnCreate != null)
                initOnCreate(mdiForm, childForm);
            childForm.Show();
            childForm.Focus();
            return childForm;
        }

        //public static XtraForm GetActiveXtraForm()
        //{
        //    return Injector.Resolve<MainForm>().ActiveMdiChild as XtraForm;
        //}

        public static Control GetRootParent(this Control control)
        {
            var result = control;
            var next = control;
            while ((next = next.Parent) != null)
            {
                result = next;
            }
            return result;
        }


        public static void SaveChildControlSettings(DevExpress.XtraEditors.XtraForm frm)
        {
            RegistryTools.SaveChildSettings(string.Format("{0}.{1}", Application.CompanyName, Application.ProductName), frm);
        }
        public static void SaveChildControlSettings(DevExpress.XtraEditors.XtraUserControl frm)
        {
            RegistryTools.SaveChildSettings(string.Format("{0}.{1}", Application.CompanyName, Application.ProductName), frm);
        }
        public static void RestoreChildControlSettings(DevExpress.XtraEditors.XtraForm frm)
        {
            RegistryTools.LoadChildSettings(string.Format("{0}.{1}", Application.CompanyName, Application.ProductName), frm);
        }

        public static void RestoreChildControlSettings(DevExpress.XtraEditors.XtraUserControl frm)
        {
            RegistryTools.LoadChildSettings(string.Format("{0}.{1}", Application.CompanyName, Application.ProductName), frm);
        }
        public static void ChangeBackgroundImage(this Form frm)
        {
            OpenFileDialog backgroundImagePath = McREAD.Utilities.VBFunctions.OpenFile("Change Background Image", "Image Files|*.jpg");
            if (backgroundImagePath.FileName != "")
            {
                string strKey = "Software\\McREAD" + "\\" + Application.ProductName + "\\Form\\" + frm.Name;

                frm.BackgroundImage = new System.Drawing.Bitmap(@backgroundImagePath.FileName);
                frm.BackgroundImageLayout = ImageLayout.Zoom;
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "BackgroundImage", backgroundImagePath.FileName, RegistryValueKind.String);

            }
        }

        public static void ChangeDefaultSkin(this McREAD.Utilities.xtraForm frm, string skinName)
        {
            if (skinName != string.Empty || skinName != null)
            {
                string strKey = "Software\\McREAD" + "\\" + Application.ProductName + "\\Form\\" + frm.Name;

                //   frm.BackgroundImage = new System.Drawing.Bitmap(@backgroundImagePath.FileName);
                //  frm.BackgroundImageLayout = ImageLayout.Zoom;
                frm.LookAndFeel.SetSkinStyle(skinName);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", skinName, RegistryValueKind.String);

            }
        }
        public static void ChangeDefaultSkin(string frmName, string skinName)
        {
            if (skinName != string.Empty || skinName != null)
            {
                string strKey = "Software\\McREAD" + "\\" + Application.ProductName + "\\Form\\" + frmName;

                //   frm.BackgroundImage = new System.Drawing.Bitmap(@backgroundImagePath.FileName);
                //  frm.BackgroundImageLayout = ImageLayout.Zoom;
                //frm.LookAndFeel.SetSkinStyle(skinName);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", skinName, RegistryValueKind.String);

            }
        }
        public static void SetBackground(this Form frm)
        {
            string strKey = "Software\\McREAD" + "\\" + Application.ProductName + "\\Form\\" + frm.Name;

            //string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + frm.Name;
            object bckgrndImage = null;
            RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "BackgroundImage", ref bckgrndImage);
            if (bckgrndImage != null)
            {
                if (McREAD.Utilities.CFunctions.IsValidFilePath(bckgrndImage.ToString()))
                    if (File.Exists(@bckgrndImage.ToString()))
                    {
                        frm.BackgroundImage = new System.Drawing.Bitmap(@bckgrndImage.ToString());
                        frm.BackgroundImageLayout = ImageLayout.Zoom;
                    }
            }

        }


        public static void SetSkin(this McREAD.Utilities.xtraForm frm, string skin)
        {
            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + frm.Name;

            object skinName = null;
            RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", ref skinName);
            if (skinName != null)
            {
                if (skin != null)
                    if (!skin.Equals(Convert.ToString(skinName)))
                        RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", skin, RegistryValueKind.String);

            }
            else
            {
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", skin, RegistryValueKind.String);
            }
            //frm.defaultLookAndFeel1.LookAndFeel.SetSkinStyle(Convert.ToString(skin));
            frm.LookAndFeel.SetSkinStyle(Convert.ToString(skin));

        }

        public static object GetSkin(this McREAD.Utilities.xtraForm frm)
        {
            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + frm.Name;

            object skinName = null;
            RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", ref skinName);

            // frm.LookAndFeel.SetSkinStyle(Convert.ToString(skin));
            return skinName;
        }
        public static object GetSkin(string frmName)
        {
            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + frmName;

            object skinName = null;
            RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", ref skinName);

            // frm.LookAndFeel.SetSkinStyle(Convert.ToString(skin));
            return skinName;
        }

        public static bool HasAccess(this Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission, Enterprise.Types.GeneratedTypes.XPO.Personnel targetPerson)
        {

            bool isAllowed = false;
            if (accessPermission.AccessRoleIds != null)
            {
                if (targetPerson.AccessRoleId != null)
                {
                    List<String> fn = new List<String>(targetPerson.AccessRoleId.Split(','));
                    List<String> mi = new List<String>(accessPermission.AccessRoleIds.Split(','));
                    foreach (string accessRoleId in fn)
                    {
                        //  foreach (string accessPrmission in mi)
                        //  {
                        isAllowed = accessPermission.AccessRoleIds.Contains(accessRoleId.ToString().Trim());
                        if (isAllowed)
                            break;
                        //  }
                    }


                    //isAllowed = accessPermission.AccessRoleIds.Contains(targetPerson.AccessRoleId.ToString());
                    // isAllowed = targetPerson.AccessRoleId.Contains(accessPermission.AccessRoleIds.ToString());

                }
                //   else
                //     isAllowed = true;
            }
            return isAllowed;
        }

        public static bool IsAllBarItemsHidden(this RibbonPageGroup pageGroup)
        {
            bool retVal = true;
            foreach (var barItem in pageGroup.ItemLinks)
            {
                if (barItem is BarItemLink)
                {
                    BarItemLink barItmm = barItem as BarItemLink;
                    if (barItmm.Visible)
                    {
                        retVal = false;
                        break;
                    }

                }
                else
                {

                }

            }


            return retVal;
        }

        public static bool HasAccess(this Enterprise.Types.GeneratedTypes.XPO.Personnel targetPerson, int targetAccessRoleId)
        {

            bool isAllowed = false;
            //if (accessPermission.AccessRoleIds != null)
            //{
            if (targetPerson.AccessRoleId != null)
            {
                List<String> fn = new List<String>(targetPerson.AccessRoleId.Split(','));
                foreach (string accessRoleId in fn)
                {
                    isAllowed = targetPerson.AccessRoleId.Contains(targetAccessRoleId.ToString().Trim());
                    if (isAllowed)
                        break;
                }

            }
            return isAllowed;
        }

        public static void GetAccessRoles(XPView xpv, Enterprise.Types.GeneratedTypes.XPO.Personnel targetPerson)
        {

            bool isAllowed = false;

            if (targetPerson.AccessRoleId != null)
            {
                List<String> fn = new List<String>(targetPerson.AccessRoleId.Split(','));
                // List<String> mi = new List<String>(accessPermission.AccessRoleIds.Split(','));
                foreach (string accessRoleId in fn)
                {
                    //  foreach (string accessPrmission in mi)
                    //  {
                    //       isAllowed = accessPermission.AccessRoleIds.Contains(accessRoleId.ToString().Trim());
                    if (isAllowed)
                        break;
                    //  }
                }


                //isAllowed = accessPermission.AccessRoleIds.Contains(targetPerson.AccessRoleId.ToString());
                // isAllowed = targetPerson.AccessRoleId.Contains(accessPermission.AccessRoleIds.ToString());

            }
            //   else
            //     isAllowed = true;

        }



        public async static Task<bool> HasAccessAsync(this Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission, Enterprise.Types.GeneratedTypes.XPO.Personnel targetPerson)
        {

            bool isAllowed = false;
            if (accessPermission.AccessRoleIds != null)
            {
                if (targetPerson.AccessRoleId != null)
                {
                    List<String> fn = new List<String>(targetPerson.AccessRoleId.Split(','));
                    List<String> mi = new List<String>(accessPermission.AccessRoleIds.Split(','));
                    foreach (string accessRoleId in fn)
                    {
                        //  foreach (string accessPrmission in mi)
                        //  {
                        isAllowed = await Task.Run(() => accessPermission.AccessRoleIds.Contains(accessRoleId.ToString().Trim()));
                        if (isAllowed)
                            break;
                        //  }
                    }


                    //isAllowed = accessPermission.AccessRoleIds.Contains(targetPerson.AccessRoleId.ToString());
                    // isAllowed = targetPerson.AccessRoleId.Contains(accessPermission.AccessRoleIds.ToString());

                }
                //   else
                //     isAllowed = true;
            }
            return isAllowed;
        }

        public static void GetProgramUsers(string controlName, string typ, object barItem)
        {
            InitUsersMenu();
            usersMenu.ClearLinks();
            foreach (Enterprise.Types.GeneratedTypes.XPO.Personnel user in ProgramUsers)
            {
                if (Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Supervisor)))
                {
                    if (user.BranchId == Globals.LoggedPersonnel.BranchId)
                        AppendToUsersMenu(user.Username, user.PersonnelId.ToString(), HasAccess(controlName, typ, user.PersonnelId), barItem);
                }
                else
                    AppendToUsersMenu(user.Username, user.PersonnelId.ToString(), HasAccess(controlName, typ, user.PersonnelId), barItem);

            }
        }
        public static void GetProgramRoles(string controlName, string typ, object barItem)
        {
            InitRolesMenu();
            rolesMenu.ClearLinks();
            foreach (Enterprise.Types.Generated.XPO.Enterprise.AccessRole role in ProgramRoles)
            {
                if (Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Supervisor)))
                {
                    //if (!(role.Description.ToLower().Contains("supervisor") || role.Description.ToLower().Contains("manager") || role.Description.ToLower().Contains("admin")))
                    //    AppendToRolesMenu(role.Description, role.AccessRoleId.ToString(), HasAccess(role.AccessRoleId.ToString(), controlName, typ), barItem);
                }
                else
                    AppendToRolesMenu(role.Description, role.AccessRoleId.ToString(), HasAccess(role.AccessRoleId.ToString(), controlName, typ), barItem);
            }
        }
        public static void GetPermission(this Form form, int PersonnelId) //, DevExpress.Xpo.Session session )
        {
            //  if (session == null)
            Session session = new Session();

            foreach (Control control in form.Controls)
            {
                if (control is DevExpress.XtraBars.Ribbon.RibbonControl)
                {
                    CurrentRibbon = control as DevExpress.XtraBars.Ribbon.RibbonControl;
                    #region "ribbon Page"
                    //foreach (DevExpress.XtraBars.Ribbon.RibbonPageCategory item in CurrentRibbon.PageCategories)
                    //{

                    //    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;


                    //    var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //    key.ItemName = item.Name;
                    //    key.Namespace = form.GetType().Namespace;

                    //    access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                    //    // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(item.Name, form.GetType().Namespace, out access, session: session))
                    //    if (access != null)
                    //    {
                    //        var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //        key2.ItemName = item.Name;
                    //        key2.Namespace = form.GetType().Namespace;
                    //        key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //        var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                    //        // var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(item.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //        if (ctrl != null)
                    //        {
                    //            if (ctrl.Enabled != null)
                    //            { }
                    //            //   item.Enabled = Convert.ToBoolean(ctrl.Enabled);
                    //            if (ctrl.Visible != null)
                    //            {
                    //                item.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                if (!item.Visible)
                    //                {
                    //                    AppendToItemsMenu(item.Text + "-" + item.GetType().ToString(), item.Name);
                    //                    hiddenItems.Add(item);
                    //                }
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (!Enterprise.Controls.Globals.IsConfigure)
                    //            {
                    //                if (!access.HasAccess(Globals.LoggedPersonnel))
                    //                    item.Visible = false;
                    //                else
                    //                    item.Visible = true;
                    //            }
                    //        }
                    //    }

                    //    foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)
                    //    {
                    //        access = null;
                    //        if (page is DevExpress.XtraBars.Ribbon.RibbonPage)
                    //        {
                    //            key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //            key.ItemName = item.Name;
                    //            key.Namespace = form.GetType().Namespace;

                    //            access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                    //            //if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(page.Name, form.GetType().Namespace, out access, session: session))
                    //            if (access != null)
                    //            {
                    //                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //                key2.ItemName = page.Name;
                    //                key2.Namespace = form.GetType().Namespace;
                    //                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                    //                //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //                if (ctrl != null)
                    //                {
                    //                    if (ctrl.Enabled != null)
                    //                    {
                    //                        bool isEnabled = HasAccess(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

                    //                        foreach (RibbonPageGroup Group in page.Groups)
                    //                        {
                    //                            Group.Enabled = isEnabled;
                    //                        }
                    //                    }
                    //                    //  itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                    //                    if (ctrl.Visible != null)
                    //                    {
                    //                        page.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                        if (!page.Visible)
                    //                        {
                    //                            AppendToItemsMenu(page.Text + "-" + page.GetType().ToString(), page.Name);
                    //                            hiddenItems.Add(item);
                    //                        }
                    //                    }
                    //                }
                    //                else
                    //                {
                    //                    if (!access.HasAccess(Globals.LoggedPersonnel))
                    //                        page.Visible = false;
                    //                    else
                    //                        page.Visible = true;
                    //                }
                    //            }
                    //        }

                    //    }

                    //    break;
                    //}

                    //foreach (RibbonPage item in CurrentRibbon.Pages)
                    //{
                    //    if (item is DevExpress.XtraBars.Ribbon.RibbonPage)
                    //    {
                    //        DevExpress.XtraBars.Ribbon.RibbonPage itm = item as DevExpress.XtraBars.Ribbon.RibbonPage;
                    //        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                    //        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //        key.ItemName = itm.Name;
                    //        key.Namespace = form.GetType().Namespace;

                    //        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                    //        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, form.GetType().Namespace, out access, session: session))
                    //        if (access != null)
                    //        {
                    //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //            key2.ItemName = itm.Name;
                    //            key2.Namespace = form.GetType().Namespace;
                    //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;


                    //            //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //            if (ctrl != null)
                    //            {
                    //                if (ctrl.Enabled != null)
                    //                {
                    //                }
                    //                if (ctrl.Visible != null)
                    //                {
                    //                    itm.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                    if (!itm.Visible)
                    //                    {
                    //                        AppendToItemsMenu(itm.Text + "-" + itm.GetType().ToString(), itm.Name);
                    //                        hiddenItems.Add(item);
                    //                    }
                    //                }
                    //                //    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                //if (!isAllowed)
                    //                //{
                    //                //    itm.Visible = false;
                    //                //    AppendToItemsMenu(itm.Text, itm.Name);
                    //                //    hiddenItems.Add(item);
                    //                //}
                    //                //else
                    //                //    itm.Visible = true;
                    //            }
                    //            else
                    //            {
                    //                if (!Enterprise.Controls.Globals.IsConfigure)
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                    if (!isAllowed)
                    //                    {
                    //                        itm.Visible = false;
                    //                        AppendToItemsMenu(itm.Text + "-" + itm.GetType().ToString(), itm.Name);
                    //                        hiddenItems.Add(item);
                    //                    }
                    //                    else
                    //                        itm.Visible = true;
                    //                }
                    //                else
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                    Font font = itm.Appearance.Font;
                    //                    if (!isAllowed)
                    //                    {
                    //                        itm.Appearance.Font = new Font(font, FontStyle.Strikeout);
                    //                        // itm.Visible = false;
                    //                    }
                    //                    else
                    //                        itm.Visible = true;
                    //                }
                    //            }
                    //        }
                    //    }

                    //    foreach (RibbonPageGroup itmGrp in item.Groups)
                    //    {
                    //        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                    //        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //        key.ItemName = itmGrp.Name;
                    //        key.Namespace = form.GetType().Namespace;

                    //        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                    //        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmGrp.Name, form.GetType().Namespace, out access, session: session))
                    //        if (access != null)
                    //        {
                    //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //            key2.ItemName = itmGrp.Name;
                    //            key2.Namespace = form.GetType().Namespace;
                    //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                    //            // var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmGrp.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //            if (ctrl != null)
                    //            {
                    //                if (ctrl.Enabled != null)
                    //                    itmGrp.Enabled = Convert.ToBoolean(ctrl.Enabled);
                    //                if (ctrl.Visible != null)
                    //                {
                    //                    itmGrp.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                    if (!itmGrp.Visible)
                    //                    {
                    //                        AppendToItemsMenu(itmGrp.Text + "-" + itmGrp.GetType().ToString(), itmGrp.Name);
                    //                        hiddenItems.Add(itmGrp);
                    //                    }
                    //                }
                    //            }
                    //            else
                    //            {
                    //                //bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                if (!Enterprise.Controls.Globals.IsConfigure)
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);

                    //                    if (!isAllowed)
                    //                        itmGrp.Visible = false;
                    //                    else
                    //                        itmGrp.Visible = true;
                    //                }
                    //                else
                    //                {

                    //                    //Font font = itmGrp..Appearance.Font;
                    //                    //if (!isAllowed)
                    //                    //    itmGrp.Appearance.Font = new Font(font, FontStyle.Strikeout));

                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    #endregion "ribbon Page"

                   //RibbonControlIterator.IterateRibbonControl(CurrentRibbon, form.GetType().Namespace);

                    
                    foreach (var item in CurrentRibbon.Items)
                    {
                        DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
                        DevExpress.XtraBars.Ribbon.RibbonPageGroup pageGroup = null;
                        DevExpress.XtraBars.BarItem itm = item as DevExpress.XtraBars.BarItem;

                        if (itm != null)
                        {
                            if (itm.Links.Count > 0)
                            {
                                collection = itm.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;

                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }



                            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;

                            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

                            if (pageGroup != null)
                            {

                                key.ItemName = pageGroup.Name;

                                key.Namespace = form.GetType().Namespace;

                                accessPermission = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);

                                if (accessPermission != null)
                                {
                                    if (!accessPermission.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel))
                                        if (Enterprise.Controls.Globals.IsConfigure)
                                        {
                                            pageGroup.Visible = true;
                                            //pageGroup.ItemsLayout.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                        }
                                        else
                                        {
                                            pageGroup.Visible = true;
                                            pageGroup.Enabled = false;
                                        }
                                    else
                                        pageGroup.Visible = true;
                                }
                            }

                            key.ItemName = itm.Name;

                            key.Namespace = form.GetType().Namespace;

                            accessPermission = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);


                            //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                            // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, form.GetType().Namespace, out access, session: session))

                            if (accessPermission != null)
                            {
                                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                key2.ItemName = itm.Name;
                                key2.Namespace = form.GetType().Namespace;
                                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                //  var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session:session);

                                if (ctrl != null)
                                {
                                    if (ctrl.Enabled != null)
                                        itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                    /// If control's visibility is defined
                                    if (ctrl.Visible != null)
                                    {
                                        if (Convert.ToBoolean(ctrl.Visible))
                                        {
                                            itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            //  if (pageGroup != null)
                                            //      pageGroup.Visible = true;
                                        }
                                        else
                                        {
                                            if (!Enterprise.Controls.Globals.IsConfigure)
                                            {
                                                itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                itm.Enabled = false;
                                                AppendToItemsMenu(itm.Caption + "-" + itm.GetType().ToString(), itm.Name);
                                                hiddenItems.Add(item);
                                                //  if (pageGroup != null)
                                                //      pageGroup.Visible = false;
                                            }
                                            else
                                            {
                                                itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                AppendToItemsMenu(itm.Caption + "-" + itm.GetType().ToString(), itm.Name);
                                                //  hiddenItems.Add(item);
                                                itm.Enabled = false;

                                            }
                                        }
                                    }
                                    else //if visbility not defined
                                    {
                                        if (!Enterprise.Controls.Globals.IsConfigure)
                                        {
                                            bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                            if (!isAllowed)
                                            {
                                                itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                itm.Enabled = false;
                                            }
                                            else
                                            {
                                                itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                if (pageGroup != null)
                                                    pageGroup.Visible = true;
                                            }
                                        }
                                        else
                                        {
                                            bool isAllowed = true;
                                            Font font = itm.Font;
                                            if (!isAllowed && !Enterprise.Controls.Globals.IsConfigure)
                                                itm.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                            else
                                                itm.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                                        }


                                    }

                                }
                                else
                                {
                                    if (!Enterprise.Controls.Globals.IsConfigure)
                                    {
                                        bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                        if (!isAllowed)
                                        {
                                            itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            itm.Enabled = false;
                                        }
                                        else
                                        {
                                            itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            if (pageGroup != null)
                                                pageGroup.Visible = true;
                                        }
                                    }
                                    else
                                    {
                                        bool isAllowed = true;
                                        Font font = itm.Font;
                                        if (!isAllowed && !Enterprise.Controls.Globals.IsConfigure)
                                            itm.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                        else
                                            itm.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                                    }

                                }
                            }



                        }

                        if (item is DevExpress.XtraBars.BarItem)
                        {
                            DevExpress.XtraBars.BarItem itmA = item as DevExpress.XtraBars.BarItem;

                            if (itmA.Links.Count > 0)
                            {
                                collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }

                            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;
                            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                            key.ItemName = itmA.Name;
                            key.Namespace = form.GetType().Namespace;
                            // access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                            accessPermission = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);
                            // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmA.Name, form.GetType().Namespace, out access))
                            if (accessPermission != null)
                            {
                                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                key2.ItemName = itmA.Name;
                                key2.Namespace = form.GetType().Namespace;
                                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmA.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                if (ctrl != null)
                                {
                                    if (ctrl.Enabled != null)

                                        itmA.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                    if (ctrl.Visible != null)
                                    {
                                        if (Convert.ToBoolean(ctrl.Visible))
                                        {
                                            itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            //  if (pageGroup != null)
                                            //      pageGroup.Visible = true;
                                        }
                                        else
                                        {
                                            if (!Enterprise.Controls.Globals.IsConfigure)
                                            {
                                                itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                                AppendToItemsMenu(itmA.Caption + "-" + itmA.GetType().ToString(), itmA.Name);
                                                hiddenItems.Add(item);
                                                //if (pageGroup != null)
                                                //    pageGroup.Visible = false;
                                            }
                                            else
                                            {
                                                itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                itmA.Enabled = false;
                                                AppendToItemsMenu(itmA.Caption + "-" + itmA.GetType().ToString(), itmA.Name);
                                                // hiddenItems.Add(item);
                                            }
                                        }
                                    }

                                    if (itmA.Enabled)
                                        if (pageGroup != null)
                                            if (!pageGroup.Enabled)
                                                pageGroup.Enabled = true;

                                    if (pageGroup != null)
                                    {
                                        if (itmA.Visibility == BarItemVisibility.Always)
                                        {
                                            //if (!pageGroup.Visible)
                                            //    pageGroup.Visible = true;
                                        }
                                        if (pageGroup.Page != null)
                                        {
                                            if (!pageGroup.Page.Visible)
                                                pageGroup.Page.Visible = true;
                                        }
                                    }


                                }
                                else
                                {
                                    // bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                    if (!Enterprise.Controls.Globals.IsConfigure)
                                    {
                                        bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                        if (!isAllowed)
                                        {
                                            itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            itm.Enabled = false;
                                        }
                                        else
                                        {
                                            itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            if (pageGroup != null)
                                                pageGroup.Visible = true;

                                        }
                                    }
                                    else
                                    {
                                        bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                        Font font = itmA.Font;
                                        if (!isAllowed)
                                            itmA.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                    }

                                }
                            }
                        }

                        #region skipped, Commented
                        if (item is DevExpress.XtraBars.BarButtonItem)
                        {
                            DevExpress.XtraBars.BarButtonItem itmA = item as DevExpress.XtraBars.BarButtonItem;


                            if (itmA.Links.Count > 0)
                            {
                                collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }

                            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;
                            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                            key.ItemName = itmA.Name;
                            key.Namespace = form.GetType().Namespace;
                            if (Enterprise.Controls.Globals.AccessPermissions == null)
                                Enterprise.Controls.Globals.AccessPermissions = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetAll(new Session());

                            accessPermission = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                            // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmA.Name, form.GetType().Namespace, out access))
                            if (accessPermission != null)
                            {
                                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                key2.ItemName = itmA.Name;
                                key2.Namespace = form.GetType().Namespace;
                                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmA.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                if (ctrl != null)
                                {

                                    if (ctrl.Enabled != null)
                                        itmA.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                    if (ctrl.Visible != null)
                                    {
                                        if (Convert.ToBoolean(ctrl.Visible))
                                            itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                        else
                                        {
                                            itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                            AppendToItemsMenu(itmA.Caption + "-" + itmA.GetType().ToString(), itmA.Name);
                                            hiddenItems.Add(item);
                                        }
                                    }
                                }
                                else
                                {
                                    // bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                    if (!Enterprise.Controls.Globals.IsConfigure)
                                    {
                                        bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                        if (!isAllowed)
                                        {
                                            itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                            itm.Enabled = false;
                                        }
                                        else
                                        {
                                            itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            if (pageGroup != null)
                                                pageGroup.Visible = true;

                                        }
                                    }
                                    else
                                    {
                                        bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                        Font font = itmA.Font;
                                        if (!isAllowed)
                                            itmA.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                    }

                                }
                            }
                        }

                        if (item is DevExpress.XtraBars.BarToggleSwitchItem)
                        {
                            DevExpress.XtraBars.BarToggleSwitchItem itmB = item as DevExpress.XtraBars.BarToggleSwitchItem;
                            if (itmB.Links.Count > 0)
                            {
                                collection = itmB.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }

                            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;
                            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                            key.ItemName = itmB.Name;
                            key.Namespace = form.GetType().Namespace;
                            accessPermission = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                            // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmB.Name, form.GetType().Namespace, out access))
                            if (accessPermission != null)
                            {
                                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                key2.ItemName = itmB.Name;
                                key2.Namespace = form.GetType().Namespace;
                                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmB.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                if (ctrl != null)
                                {
                                    if (ctrl.Enabled != null)
                                        itmB.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                    if (ctrl.Visible != null)
                                    {
                                        if (Convert.ToBoolean(ctrl.Visible))
                                            itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                        else
                                        {
                                            itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                            AppendToItemsMenu(itmB.Caption + "-" + itmB.GetType().ToString(), itmB.Name);
                                            hiddenItems.Add(item);
                                        }
                                    }
                                }
                                else
                                {
                                    bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                    if (!Enterprise.Controls.Globals.IsConfigure)
                                    {
                                        if (!isAllowed)
                                            itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                        else
                                        {
                                            itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            if (pageGroup != null)
                                                pageGroup.Visible = true;
                                        }
                                    }
                                    else
                                    {
                                        Font font = itmB.Font;
                                        if (!isAllowed)
                                            itmB.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                    }

                                }
                            }
                        }

                        if (item is DevExpress.XtraBars.BarEditItem)
                        {
                            DevExpress.XtraBars.BarEditItem itmC = item as DevExpress.XtraBars.BarEditItem;
                            if (itmC.Links.Count > 0)
                            {
                                collection = itmC.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }

                            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;
                            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                            key.ItemName = itmC.Name;
                            key.Namespace = form.GetType().Namespace;
                            try
                            {
                                accessPermission = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;
                            }
                            catch (Exception ex)
                            {

                                Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmC.Name, form.GetType().Namespace, out accessPermission);
                            }

                            if (accessPermission != null)
                            {
                                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                key2.ItemName = itmC.Name;
                                key2.Namespace = form.GetType().Namespace;
                                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                // var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmC.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                if (ctrl != null)
                                {
                                    if (ctrl.Enabled != null)
                                        itmC.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                    if (ctrl.Visible != null)
                                    {
                                        if (Convert.ToBoolean(ctrl.Visible))
                                            itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                        else
                                        {
                                            itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                            AppendToItemsMenu(itmC.Caption + "-" + itmC.GetType().ToString(), itmC.Name);
                                            hiddenItems.Add(item);
                                        }
                                    }
                                }
                                else
                                {
                                    bool isAllowed = accessPermission.HasAccess(Globals.LoggedPersonnel);
                                    if (!Enterprise.Controls.Globals.IsConfigure)
                                    {
                                        if (!isAllowed)
                                            itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                        else
                                        {
                                            itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            if (pageGroup != null)
                                                pageGroup.Visible = true;

                                        }
                                    }
                                    else
                                    {
                                        Font font = itmC.Font;
                                        if (!isAllowed)
                                            itmC.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                    }

                                }
                            }
                        }

                        if (item is DevExpress.XtraBars.BarButtonGroup)
                        {
                            DevExpress.XtraBars.BarButtonGroup itmD = item as DevExpress.XtraBars.BarButtonGroup;
                            if (itmD.Links.Count > 0)
                            {
                                collection = itmD.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }

                            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                            key.ItemName = itmD.Name;
                            key.Namespace = form.GetType().Namespace;
                            access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                            // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmD.Name, form.GetType().Namespace, out access))
                            if (access != null)
                            {
                                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                key2.ItemName = itmD.Name;
                                key2.Namespace = form.GetType().Namespace;
                                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmD.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                if (ctrl != null)
                                {
                                    if (ctrl.Enabled != null)
                                        itmD.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                    if (ctrl.Visible != null)
                                    {
                                        if (Convert.ToBoolean(ctrl.Visible))
                                            itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                        else
                                        {
                                            itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                            AppendToItemsMenu(itmD.Caption + "-" + itmD.GetType().ToString(), itmD.Name);
                                            hiddenItems.Add(item);
                                        }
                                    }
                                }
                                else
                                {
                                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                    if (!Enterprise.Controls.Globals.IsConfigure)
                                    {
                                        if (!isAllowed)
                                            itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                        else
                                        {
                                            itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                            if (pageGroup != null)
                                                pageGroup.Visible = true;
                                        }
                                    }
                                    else
                                    {
                                        Font font = itmD.Font;
                                        if (!isAllowed)
                                            itmD.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                    }

                                }
                            }
                        }
                        #endregion



                        //if (pageGroup != null)
                        //  if (pageGroup.IsAllBarItemsHidden())
                        //        pageGroup.Visible = false;

                    }
                    

                }
            }

        }


        public class menuObject
        {
            public RibbonPageGroup pageGroup
            {
                get;
                set;
            }
            public List<object> menuItemList
            {
                get;
                set;
            }

        }

        private static bool IsPageGroupExist(this List<menuObject> pageGroups, RibbonPageGroup pg)
        {
            bool retVal = false;
            foreach (menuObject itm in pageGroups)
            {
                if (itm.pageGroup.Equals(pg))
                {
                    retVal = true;
                    break;
                }
            }
            return retVal;
        }
        public static void LoadMenuItems(this Form form) //, DevExpress.Xpo.Session session )
        {
            //  if (session == null)
            Session session = new Session();
            List<menuObject> pageGroups = new List<menuObject>();
            foreach (Control control in form.Controls)
            {
                if (control is DevExpress.XtraBars.Ribbon.RibbonControl)
                {
                    CurrentRibbon = control as DevExpress.XtraBars.Ribbon.RibbonControl;
                    #region "ribbon Page"
                    foreach (DevExpress.XtraBars.Ribbon.RibbonPageCategory item in CurrentRibbon.PageCategories)
                    {

                        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;


                        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                        key.ItemName = item.Name;
                        key.Namespace = form.GetType().Namespace;

                        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(item.Name, form.GetType().Namespace, out access, session: session))
                        if (access != null)
                        {
                            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                            key2.ItemName = item.Name;
                            key2.Namespace = form.GetType().Namespace;
                            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                            // var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(item.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                            if (ctrl != null)
                            {
                                if (ctrl.Enabled != null)
                                { }
                                //   item.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                if (ctrl.Visible != null)
                                {
                                    item.Visible = Convert.ToBoolean(ctrl.Visible);
                                    if (!item.Visible)
                                    {
                                        AppendToItemsMenu(item.Text + "-" + item.GetType().ToString(), item.Name);
                                        hiddenItems.Add(item);
                                    }
                                }
                            }
                            else
                            {
                                if (!Enterprise.Controls.Globals.IsConfigure)
                                {
                                    if (!access.HasAccess(Globals.LoggedPersonnel))
                                        item.Visible = false;
                                    else
                                        item.Visible = true;
                                }
                            }
                        }

                        foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)
                        {
                            access = null;
                            if (page is DevExpress.XtraBars.Ribbon.RibbonPage)
                            {
                                key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                                key.ItemName = item.Name;
                                key.Namespace = form.GetType().Namespace;

                                access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                                //if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(page.Name, form.GetType().Namespace, out access, session: session))
                                if (access != null)
                                {
                                    var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                    key2.ItemName = page.Name;
                                    key2.Namespace = form.GetType().Namespace;
                                    key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                    var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                    //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                    if (ctrl != null)
                                    {
                                        if (ctrl.Enabled != null)
                                        {
                                            bool isEnabled = HasAccess(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

                                            foreach (RibbonPageGroup Group in page.Groups)
                                            {
                                                Group.Enabled = isEnabled;
                                            }
                                        }
                                        //  itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                        if (ctrl.Visible != null)
                                        {
                                            page.Visible = Convert.ToBoolean(ctrl.Visible);
                                            if (!page.Visible)
                                            {
                                                AppendToItemsMenu(page.Text + "-" + page.GetType().ToString(), page.Name);
                                                hiddenItems.Add(item);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!access.HasAccess(Globals.LoggedPersonnel))
                                            page.Visible = false;
                                        else
                                            page.Visible = true;
                                    }
                                }
                            }

                        }

                        break;
                    }

                    //foreach (RibbonPage item in CurrentRibbon.Pages)
                    //{
                    //    if (item is DevExpress.XtraBars.Ribbon.RibbonPage)
                    //    {
                    //        DevExpress.XtraBars.Ribbon.RibbonPage itm = item as DevExpress.XtraBars.Ribbon.RibbonPage;
                    //        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                    //        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //        key.ItemName = itm.Name;
                    //        key.Namespace = form.GetType().Namespace;

                    //        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                    //        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, form.GetType().Namespace, out access, session: session))
                    //        if (access != null)
                    //        {
                    //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //            key2.ItemName = itm.Name;
                    //            key2.Namespace = form.GetType().Namespace;
                    //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;


                    //            //var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //            if (ctrl != null)
                    //            {
                    //                if (ctrl.Enabled != null)
                    //                {
                    //                }
                    //                if (ctrl.Visible != null)
                    //                {
                    //                    itm.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                    if (!itm.Visible)
                    //                    {
                    //                        AppendToItemsMenu(itm.Text + "-" + itm.GetType().ToString(), itm.Name);
                    //                        hiddenItems.Add(item);
                    //                    }
                    //                }
                    //                //    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                //if (!isAllowed)
                    //                //{
                    //                //    itm.Visible = false;
                    //                //    AppendToItemsMenu(itm.Text, itm.Name);
                    //                //    hiddenItems.Add(item);
                    //                //}
                    //                //else
                    //                //    itm.Visible = true;
                    //            }
                    //            else
                    //            {
                    //                if (!Enterprise.Controls.Globals.IsConfigure)
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                    if (!isAllowed)
                    //                    {
                    //                        itm.Visible = false;
                    //                        AppendToItemsMenu(itm.Text + "-" + itm.GetType().ToString(), itm.Name);
                    //                        hiddenItems.Add(item);
                    //                    }
                    //                    else
                    //                        itm.Visible = true;
                    //                }
                    //                else
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                    Font font = itm.Appearance.Font;
                    //                    if (!isAllowed)
                    //                    {
                    //                        itm.Appearance.Font = new Font(font, FontStyle.Strikeout);
                    //                        // itm.Visible = false;
                    //                    }
                    //                    else
                    //                        itm.Visible = true;
                    //                }
                    //            }
                    //        }
                    //    }

                    //    foreach (RibbonPageGroup itmGrp in item.Groups)
                    //    {
                    //        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                    //        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                    //        key.ItemName = itmGrp.Name;
                    //        key.Namespace = form.GetType().Namespace;

                    //        access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                    //        // if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmGrp.Name, form.GetType().Namespace, out access, session: session))
                    //        if (access != null)
                    //        {
                    //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                    //            key2.ItemName = itmGrp.Name;
                    //            key2.Namespace = form.GetType().Namespace;
                    //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                    //            // var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmGrp.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                    //            if (ctrl != null)
                    //            {
                    //                if (ctrl.Enabled != null)
                    //                    itmGrp.Enabled = Convert.ToBoolean(ctrl.Enabled);
                    //                if (ctrl.Visible != null)
                    //                {
                    //                    itmGrp.Visible = Convert.ToBoolean(ctrl.Visible);
                    //                    if (!itmGrp.Visible)
                    //                    {
                    //                        AppendToItemsMenu(itmGrp.Text + "-" + itmGrp.GetType().ToString(), itmGrp.Name);
                    //                        hiddenItems.Add(itmGrp);
                    //                    }
                    //                }
                    //            }
                    //            else
                    //            {
                    //                //bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                    //                if (!Enterprise.Controls.Globals.IsConfigure)
                    //                {
                    //                    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);

                    //                    if (!isAllowed)
                    //                        itmGrp.Visible = false;
                    //                    else
                    //                        itmGrp.Visible = true;
                    //                }
                    //                else
                    //                {

                    //                    //Font font = itmGrp..Appearance.Font;
                    //                    //if (!isAllowed)
                    //                    //    itmGrp.Appearance.Font = new Font(font, FontStyle.Strikeout));

                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    #endregion "ribbon Page"



                    foreach (var item in CurrentRibbon.Items)
                    {

                        DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
                        DevExpress.XtraBars.Ribbon.RibbonPageGroup pageGroup = null;
                        DevExpress.XtraBars.BarItem itm = item as DevExpress.XtraBars.BarItem;
                        if (itm != null)
                        {
                            if (itm.Links.Count > 0)
                            {
                                collection = itm.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;

                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }


                        }

                        if (item is DevExpress.XtraBars.BarItem)
                        {
                            DevExpress.XtraBars.BarItem itmA = item as DevExpress.XtraBars.BarItem;

                            if (itmA.Links.Count > 0)
                            {
                                collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }


                        }

                        #region skipped, Commented
                        if (item is DevExpress.XtraBars.BarButtonItem)
                        {
                            DevExpress.XtraBars.BarButtonItem itmA = item as DevExpress.XtraBars.BarButtonItem;


                            if (itmA.Links.Count > 0)
                            {
                                collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }

                        }

                        if (item is DevExpress.XtraBars.BarToggleSwitchItem)
                        {
                            DevExpress.XtraBars.BarToggleSwitchItem itmB = item as DevExpress.XtraBars.BarToggleSwitchItem;
                            if (itmB.Links.Count > 0)
                            {
                                collection = itmB.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }




                        }

                        if (item is DevExpress.XtraBars.BarEditItem)
                        {
                            DevExpress.XtraBars.BarEditItem itmC = item as DevExpress.XtraBars.BarEditItem;
                            if (itmC.Links.Count > 0)
                            {
                                collection = itmC.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }



                        }

                        if (item is DevExpress.XtraBars.BarButtonGroup)
                        {
                            DevExpress.XtraBars.BarButtonGroup itmD = item as DevExpress.XtraBars.BarButtonGroup;
                            if (itmD.Links.Count > 0)
                            {
                                collection = itmD.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                                if (collection != null)
                                    pageGroup = collection.PageGroup;
                            }



                        }
                        #endregion



                        if (pageGroup != null)
                        {
                            XPCollection menuItems = CustomMenuItem.GetByPageGroupName(pageGroup.Name);
                            if (menuItems.Count > 0)
                            {
                                if (!pageGroups.IsPageGroupExist(pageGroup))
                                {
                                    var menu = new menuObject();
                                    menu.pageGroup = pageGroup;
                                    menu.menuItemList = new List<object>();

                                    foreach (CustomMenuItem menuItem in menuItems)
                                    {
                                        BarButtonItem itemNewButtonA = new BarButtonItem();
                                        itemNewButtonA.Caption = menuItem.Caption;
                                        itemNewButtonA.Name = menuItem.CompositeKeyField.MenuItemName;

                                        menuItem.Tag += "," + Convert.ToInt16(menuItem.IsLoadDataOnOpen);

                                        itemNewButtonA.Tag = Convert.ToString(menuItem.Tag).Split(',');
                                        itemNewButtonA.ItemClick += CustomBarItem_ItemClick;
                                        //pageGroup.ItemLinks.Add(itemNewButtonA);
                                        menu.menuItemList.Add(itemNewButtonA);
                                    }

                                    pageGroups.Add(menu);
                                }
                            }

                        }

                    }


                }
            }

            foreach (menuObject ribbonItem in pageGroups)
            {
                foreach (object obj in ribbonItem.menuItemList)
                    ribbonItem.pageGroup.ItemLinks.Add(obj as BarButtonItem);

            }
            pageGroups = null;

        }

        public static void GetColumnPermission(this McGridView mcGridView)
        {
            foreach (McGridColumn itm in mcGridView.Columns)
            {
                bool hasColumnAccess = HasColumnAccess(itm.FieldName, mcGridView.SourceViewName, Enterprise.Controls.Globals.LoggedPersonnel);

                if (!Enterprise.Controls.Globals.IsConfigure)
                {
                    itm.Visible = Convert.ToBoolean(hasColumnAccess);
                }
            }

        }

        public static void Run1(ref Form form)
        {
            string nm = form.GetType().Namespace;

            Session session = new Session();
            var dt = DateTime.Now;
            Stopwatch sw = Stopwatch.StartNew();
            // Parallel.ForEach(CurrentRibbon.PageCategories, (DevExpress.XtraBars.Ribbon.RibbonPageCategory item)
            //        =>
            foreach (DevExpress.XtraBars.Ribbon.RibbonPageCategory item in CurrentRibbon.PageCategories)
            {
                Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                key.ItemName = item.Name;
                key.Namespace = nm;

                // access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(item.Name, nm, out access, session: session))
                    if (access != null)
                    {
                        var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                        key2.ItemName = item.Name;
                        key2.Namespace = nm;
                        key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                        //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                        var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(item.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                        if (ctrl != null)
                        {
                            if (ctrl.Enabled != null)
                            { }
                            //   item.Enabled = Convert.ToBoolean(ctrl.Enabled);
                            if (ctrl.Visible != null)
                            {
                                lock (item)
                                {
                                    item.Visible = Convert.ToBoolean(ctrl.Visible);
                                }
                                if (!item.Visible)
                                {
                                    AppendToItemsMenu(item.Text + "-" + item.GetType().ToString(), item.Name);
                                    hiddenItems.Add(item);
                                }
                            }
                        }
                        else
                        {
                            if (!Enterprise.Controls.Globals.IsConfigure)
                            {
                                lock (item)
                                {
                                    if (!access.HasAccess(Globals.LoggedPersonnel))
                                        item.Visible = false;
                                    else
                                        item.Visible = true;
                                }
                            }
                        }
                    }

                //string nm = form.GetType().Namespace;

                ///  foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)
                // foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)

                Parallel.ForEach(item.Pages, (DevExpress.XtraBars.Ribbon.RibbonPage page) =>
                {
                    access = null;
                    if (page is DevExpress.XtraBars.Ribbon.RibbonPage)
                    {
                        lock (page)
                        {
                            key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                            key.ItemName = item.Name;
                            key.Namespace = nm;

                            //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                            if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(page.Name, nm, out access, session: session))
                                if (access != null)
                                {
                                    var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                    key2.ItemName = page.Name;
                                    key2.Namespace = nm;
                                    key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                    // var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                    var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(page.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                    if (ctrl != null)
                                    {
                                        if (ctrl.Enabled != null)
                                        {
                                            bool isEnabled = HasAccess(page.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

                                            foreach (RibbonPageGroup Group in page.Groups)
                                            {

                                                Group.Enabled = isEnabled;
                                            }


                                        }
                                        //  itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                        if (ctrl.Visible != null)
                                        {
                                            page.Visible = Convert.ToBoolean(ctrl.Visible);
                                            if (!page.Visible)
                                            {
                                                AppendToItemsMenu(page.Text + "-" + page.GetType().ToString(), page.Name);
                                                hiddenItems.Add(item);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!access.HasAccess(Globals.LoggedPersonnel))
                                            page.Visible = false;
                                        else
                                            page.Visible = true;
                                    }
                                }
                        }
                    }
                });
            }

            var el = sw.ElapsedMilliseconds;
            sw.Stop();
        }

        public static void Run2(ref Form form)
        {
            string nm = form.GetType().Namespace;

            Session session = null;// new Session();

            var dt = DateTime.Now;

            Stopwatch sw = Stopwatch.StartNew();
            //foreach (RibbonPage item in CurrentRibbon.Pages)
            Parallel.ForEach(CurrentRibbon.Pages, (RibbonPage item)
  =>
             {
                 if (item is DevExpress.XtraBars.Ribbon.RibbonPage)
                 {
                     DevExpress.XtraBars.Ribbon.RibbonPage itm = item as DevExpress.XtraBars.Ribbon.RibbonPage;
                     Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                     var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                     key.ItemName = itm.Name;
                     key.Namespace = nm;

                     //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                     if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, nm, out access, session: session))
                         if (access != null)
                         {
                             var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                             key2.ItemName = itm.Name;
                             key2.Namespace = nm;
                             key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                             //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;


                             var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                             if (ctrl != null)
                             {


                                 if (ctrl.Enabled != null)
                                 {
                                 }
                                 if (ctrl.Visible != null)
                                 {
                                     itm.Visible = Convert.ToBoolean(ctrl.Visible);
                                     if (!itm.Visible)
                                     {
                                         AppendToItemsMenu(itm.Text + "-" + itm.GetType().ToString(), itm.Name);
                                         hiddenItems.Add(item);
                                     }
                                 }
                                 //    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                 //if (!isAllowed)
                                 //{
                                 //    itm.Visible = false;
                                 //    AppendToItemsMenu(itm.Text, itm.Name);
                                 //    hiddenItems.Add(item);
                                 //}
                                 //else
                                 //    itm.Visible = true;
                             }
                             else
                             {
                                 if (!Enterprise.Controls.Globals.IsConfigure)
                                 {
                                     bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     if (!isAllowed)
                                     {
                                         itm.Visible = false;
                                         AppendToItemsMenu(itm.Text, itm.Name);
                                         hiddenItems.Add(item);
                                     }
                                     else
                                         itm.Visible = true;
                                 }
                                 else
                                 {
                                     bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     Font font = itm.Appearance.Font;
                                     if (!isAllowed)
                                     {
                                         itm.Appearance.Font = new Font(font, FontStyle.Strikeout);
                                         // itm.Visible = false;
                                     }
                                     else
                                         itm.Visible = true;
                                 }
                             }
                         }
                 }

                 Parallel.ForEach(item.Groups, (RibbonPageGroup itmGrp) =>
                 {
                     Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                     var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                     key.ItemName = itmGrp.Name;
                     key.Namespace = nm;

                     ///access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                     if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmGrp.Name, nm, out access, session: session))
                         if (access != null)
                         {
                             var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                             key2.ItemName = itmGrp.Name;
                             key2.Namespace = nm;
                             key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                             //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                             var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmGrp.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                             if (ctrl != null)
                             {
                                 if (ctrl.Enabled != null)
                                     itmGrp.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                 if (ctrl.Visible != null)
                                 {
                                     itmGrp.Visible = Convert.ToBoolean(ctrl.Visible);
                                     if (!itmGrp.Visible)
                                     {
                                         AppendToItemsMenu(itmGrp.Text, itmGrp.Name);
                                         hiddenItems.Add(itmGrp);
                                     }
                                 }
                             }
                             else
                             {
                                 //bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                 if (!Enterprise.Controls.Globals.IsConfigure)
                                 {
                                     bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);

                                     if (!isAllowed)
                                         itmGrp.Visible = false;
                                     else
                                         itmGrp.Visible = true;
                                 }
                                 else
                                 {

                                     //Font font = itmGrp..Appearance.Font;
                                     //if (!isAllowed)
                                     //    itmGrp.Appearance.Font = new Font(font, FontStyle.Strikeout));

                                 }
                             }
                         }
                 });
             });
            var el = sw.ElapsedMilliseconds;
            sw.Stop();


        }

        public static void Run3(ref Form form)
        {
            string nm = form.GetType().Namespace;

            Session session = null;// new Session();

            var dt = DateTime.Now;

            Stopwatch sw = Stopwatch.StartNew();

            //foreach (var item in CurrentRibbon.Items)
            Parallel.ForEach(CurrentRibbon.Items, (item) =>
                 {
                     DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
                     DevExpress.XtraBars.Ribbon.RibbonPageGroup pageGroup = null;
                     DevExpress.XtraBars.BarItem itm = item as DevExpress.XtraBars.BarItem;

                     if (itm != null)
                     {

                         if (itm.Links.Count > 0)
                         {
                             collection = itm.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                             if (collection != null)
                                 pageGroup = collection.PageGroup;
                         }


                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itm.Name;
                         key.Namespace = nm;

                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, nm, out access, session: session))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itm.Name;
                                 key2.Namespace = nm;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 if (Convert.ToBoolean(access.IsHidden))
                                 {
                                     itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                     AppendToItemsMenu(itm.Caption, itm.Name);
                                     hiddenItems.Add(item);
                                 }
                                 //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;
                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         if (Convert.ToBoolean(ctrl.Visible))
                                         {
                                             if (Convert.ToBoolean(access.IsHidden))
                                             {
                                                 //hiddenItems.Remove(item);

                                                 itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                             }

                                         }
                                         else
                                         {
                                             if (Enterprise.Controls.Globals.IsConfigure)
                                             {
                                                 itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always; // Never;
                                                 AppendToItemsMenu(itm.Caption, itm.Name);
                                                 //hiddenItems.Add(item);
                                             }
                                             else
                                             {
                                                 itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                                 if (!Convert.ToBoolean(access.IsHidden))
                                                 {
                                                     AppendToItemsMenu(itm.Caption, itm.Name);
                                                     hiddenItems.Add(item);
                                                 }
                                             }
                                         }
                                     }
                                     else
                                     {
                                         if (!Enterprise.Controls.Globals.IsConfigure)
                                         {
                                             bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                             if (!isAllowed && Globals.IsDoNotHideNotAllowedItems)
                                             {
                                                 itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                 itm.Enabled = false;
                                             }
                                             else
                                             {
                                                 if (access.IsHidden)
                                                     itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                             }
                                         }
                                         else
                                         {
                                             bool isAllowed = true;
                                             Font font = itm.Font;
                                             if (!isAllowed && !Enterprise.Controls.Globals.IsConfigure)
                                                 itm.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                             else
                                                 itm.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                                         }

                                     }
                                 }
                                 else
                                 {
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         if (!isAllowed && Globals.IsDoNotHideNotAllowedItems)
                                         {
                                             itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                             itm.Enabled = false;
                                         }
                                         else
                                         {
                                             if ((bool)access.IsHidden)
                                                 itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                         }
                                     }
                                     else
                                     {
                                         bool isAllowed = true;
                                         Font font = itm.Font;
                                         if (!isAllowed && !Enterprise.Controls.Globals.IsConfigure)
                                             itm.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                         else
                                             itm.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                                     }
                                 }
                             }
                     }

                     if (item is DevExpress.XtraBars.BarItem)
                     {
                         DevExpress.XtraBars.BarItem itmA = item as DevExpress.XtraBars.BarItem;

                         if (itmA.Links.Count > 0)
                         {
                             collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                             if (collection != null)
                                 pageGroup = collection.PageGroup;
                         }

                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itmA.Name;
                         key.Namespace = nm;
                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmA.Name, nm, out access, session: session))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itmA.Name;
                                 key2.Namespace = nm;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 // var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmA.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itmA.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         if (Convert.ToBoolean(ctrl.Visible))
                                             itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                         else
                                         {
                                             if (!Enterprise.Controls.Globals.IsConfigure)
                                             {
                                                 itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                                 AppendToItemsMenu(itm.Caption, itm.Name);
                                                 hiddenItems.Add(item);
                                             }
                                             else
                                             {
                                                 itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                 AppendToItemsMenu(itmA.Caption, itmA.Name);
                                                 // hiddenItems.Add(item);
                                             }
                                         }
                                     }
                                 }
                                 else
                                 {
                                     // bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         if (!isAllowed && Globals.IsDoNotHideNotAllowedItems)
                                         {
                                             itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                             itm.Enabled = false;
                                         }
                                         else
                                         {
                                             if (access.IsHidden)
                                                 itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                         }
                                     }
                                     else
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         Font font = itmA.Font;
                                         if (!isAllowed)
                                             itmA.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                     }

                                 }
                             }
                     }

                     #region hiddenCode
                     //if (item is DevExpress.XtraBars.BarToggleSwitchItem)
                     //{
                     //    DevExpress.XtraBars.BarToggleSwitchItem itmB = item as DevExpress.XtraBars.BarToggleSwitchItem;
                     //    if (itmB.Links.Count > 0)
                     //    {
                     //        collection = itmB.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                     //        if (collection != null)
                     //            pageGroup = collection.PageGroup;
                     //    }

                     //    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                     //    var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                     //    key.ItemName = itmB.Name;
                     //    key.Namespace = nm;

                     //    //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                     //    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmB.Name, nm, out access, session: session))
                     //        if (access != null)
                     //        {
                     //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                     //            key2.ItemName = itmB.Name;
                     //            key2.Namespace = nm;
                     //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                     //            //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                     //            var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmB.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                     //            if (ctrl != null)
                     //            {
                     //                if (ctrl.Enabled != null)
                     //                    itmB.Enabled = Convert.ToBoolean(ctrl.Enabled);
                     //                if (ctrl.Visible != null)
                     //                {
                     //                    if (Convert.ToBoolean(ctrl.Visible))
                     //                        itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                     //                    else
                     //                    {
                     //                        itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                     //                        AppendToItemsMenu(itmB.Caption, itmB.Name);
                     //                        hiddenItems.Add(item);
                     //                    }
                     //                }
                     //            }
                     //            else
                     //            {
                     //                bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                     //                if (!Enterprise.Controls.Globals.IsConfigure)
                     //                {
                     //                    if (!isAllowed)
                     //                        itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                     //                    else
                     //                        itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                     //                }
                     //                else
                     //                {
                     //                    Font font = itmB.Font;
                     //                    if (!isAllowed)
                     //                        itmB.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                     //                }

                     //            }
                     //        }
                     //}

                     //if (item is DevExpress.XtraBars.BarEditItem)
                     //{
                     //    DevExpress.XtraBars.BarEditItem itmC = item as DevExpress.XtraBars.BarEditItem;
                     //    if (itmC.Links.Count > 0)
                     //    {
                     //        collection = itmC.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                     //        if (collection != null)
                     //            pageGroup = collection.PageGroup;
                     //    }

                     //    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                     //    var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                     //    key.ItemName = itmC.Name;
                     //    key.Namespace = nm;


                     //   // access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                     //    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmC.Name, nm, out access, session: session))
                     //        if (access != null)
                     //        {
                     //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                     //            key2.ItemName = itmC.Name;
                     //            key2.Namespace = nm;
                     //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                     //            ///var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                     //            var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmC.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                     //            if (ctrl != null)
                     //            {
                     //                if (ctrl.Enabled != null)
                     //                    itmC.Enabled = Convert.ToBoolean(ctrl.Enabled);
                     //                if (ctrl.Visible != null)
                     //                {
                     //                    if (Convert.ToBoolean(ctrl.Visible))
                     //                        itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                     //                    else
                     //                    {
                     //                        itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                     //                        AppendToItemsMenu(itmC.Caption, itmC.Name);
                     //                        hiddenItems.Add(item);
                     //                    }
                     //                }
                     //            }
                     //            else
                     //            {
                     //                bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                     //                if (!Enterprise.Controls.Globals.IsConfigure)
                     //                {
                     //                    if (!isAllowed)
                     //                        itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                     //                    else
                     //                        itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                     //                }
                     //                else
                     //                {
                     //                    Font font = itmC.Font;
                     //                    if (!isAllowed)
                     //                        itmC.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                     //                }

                     //            }
                     //        }
                     //}

                     //if (item is DevExpress.XtraBars.BarButtonGroup)
                     //{
                     //    DevExpress.XtraBars.BarButtonGroup itmD = item as DevExpress.XtraBars.BarButtonGroup;
                     //    if (itmD.Links.Count > 0)
                     //    {
                     //        collection = itmD.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                     //        if (collection != null)
                     //            pageGroup = collection.PageGroup;
                     //    }

                     //    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                     //    var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                     //    key.ItemName = itmD.Name;
                     //    key.Namespace = nm;

                     //    //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                     //    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmD.Name, nm, out access, session: session))
                     //        if (access != null)
                     //        {
                     //            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                     //            key2.ItemName = itmD.Name;
                     //            key2.Namespace = nm;
                     //            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                     //            // var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                     //            var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmD.Name, nm, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                     //            if (ctrl != null)
                     //            {
                     //                if (ctrl.Enabled != null)
                     //                    itmD.Enabled = Convert.ToBoolean(ctrl.Enabled);
                     //                if (ctrl.Visible != null)
                     //                {
                     //                    if (Convert.ToBoolean(ctrl.Visible))
                     //                        itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                     //                    else
                     //                    {
                     //                        itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                     //                        AppendToItemsMenu(itmD.Caption, itmD.Name);
                     //                        hiddenItems.Add(item);
                     //                    }
                     //                }
                     //            }
                     //            else
                     //            {
                     //                bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                     //                if (!Enterprise.Controls.Globals.IsConfigure)
                     //                {
                     //                    if (!isAllowed)
                     //                        itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                     //                    else
                     //                        itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                     //                }
                     //                else
                     //                {
                     //                    Font font = itmD.Font;
                     //                    if (!isAllowed)
                     //                        itmD.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                     //                }

                     //            }
                     //        }
                     //}
                     #endregion
                 });



            var el = sw.ElapsedMilliseconds;
            sw.Stop();

        }
        public async static Task GetPermissionAsync(this Form form, int PersonnelId, DevExpress.Xpo.Session session = null)
        {

            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }


            foreach (Control control in form.Controls)
            {
                if (control is DevExpress.XtraBars.Ribbon.RibbonControl)
                {
                    CurrentRibbon = control as DevExpress.XtraBars.Ribbon.RibbonControl;
                    //   CurrentRibbon.Visible = false;
                    break;
                }
            }
            #region "run"
            /*
            await Task.Run(() =>
             {
                 foreach (DevExpress.XtraBars.Ribbon.RibbonPageCategory item in CurrentRibbon.PageCategories)
                 {

                     Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;


                     var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                     key.ItemName = item.Name;
                     key.Namespace = form.GetType().Namespace;

                     //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                     if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(item.Name, form.GetType().Namespace, out access, session: session))
                         if (access != null)
                         {
                             var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                             key2.ItemName = item.Name;
                             key2.Namespace = form.GetType().Namespace;
                             key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                             //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                             var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(item.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                             if (ctrl != null)
                             {
                                 if (ctrl.Enabled != null)
                                 { }
                                 //   item.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                 if (ctrl.Visible != null)
                                 {
                                     item.Visible = Convert.ToBoolean(ctrl.Visible);
                                     if (!item.Visible)
                                     {
                                         AppendToItemsMenu(item.Text, item.Name);
                                         hiddenItems.Add(item);
                                     }
                                 }
                             }
                             else
                             {
                                 if (!Enterprise.Controls.Globals.IsConfigure)
                                 {
                                     if (!access.HasAccess(Globals.LoggedPersonnel))
                                         item.Visible = false;
                                     else
                                         item.Visible = true;
                                 }
                             }
                         }

                     foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)
                     {
                         access = null;
                         if (page is DevExpress.XtraBars.Ribbon.RibbonPage)
                         {
                             key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                             key.ItemName = item.Name;
                             key.Namespace = form.GetType().Namespace;

                             //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                             if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(page.Name, form.GetType().Namespace, out access, session: session))
                                 if (access != null)
                                 {
                                     var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                     key2.ItemName = page.Name;
                                     key2.Namespace = form.GetType().Namespace;
                                     key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                     //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                     var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                     if (ctrl != null)
                                     {
                                         if (ctrl.Enabled != null)
                                         {
                                             bool isEnabled = HasAccess(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

                                             foreach (RibbonPageGroup Group in page.Groups)
                                             {
                                                 Group.Enabled = isEnabled;
                                             }
                                         }
                                         //  itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                         if (ctrl.Visible != null)
                                         {
                                             page.Visible = Convert.ToBoolean(ctrl.Visible);
                                             if (!page.Visible)
                                             {
                                                 AppendToItemsMenu(page.Text, page.Name);
                                                 hiddenItems.Add(item);
                                             }
                                         }
                                     }
                                     else
                                     {
                                         if (!access.HasAccess(Globals.LoggedPersonnel))
                                             page.Visible = false;
                                         else
                                             page.Visible = true;
                                     }
                                 }
                         }

                     }


                 }
             }
             );
            await Task.Run(() =>
             {
                 foreach (RibbonPage item in CurrentRibbon.Pages)
                 {
                     if (item is DevExpress.XtraBars.Ribbon.RibbonPage)
                     {
                         DevExpress.XtraBars.Ribbon.RibbonPage itm = item as DevExpress.XtraBars.Ribbon.RibbonPage;
                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itm.Name;
                         key.Namespace = form.GetType().Namespace;

                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, form.GetType().Namespace, out access, session: session))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itm.Name;
                                 key2.Namespace = form.GetType().Namespace;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 //    var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;


                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                 if (ctrl != null)
                                 {


                                     if (ctrl.Enabled != null)
                                     {
                                     }
                                     if (ctrl.Visible != null)
                                     {
                                         itm.Visible = Convert.ToBoolean(ctrl.Visible);
                                         if (!itm.Visible)
                                         {
                                             AppendToItemsMenu(itm.Text, itm.Name);
                                             hiddenItems.Add(item);
                                         }
                                     }
                                     //    bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     //if (!isAllowed)
                                     //{
                                     //    itm.Visible = false;
                                     //    AppendToItemsMenu(itm.Text, itm.Name);
                                     //    hiddenItems.Add(item);
                                     //}
                                     //else
                                     //    itm.Visible = true;
                                 }
                                 else
                                 {
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         if (!isAllowed)
                                         {
                                             itm.Visible = false;
                                             AppendToItemsMenu(itm.Text, itm.Name);
                                             hiddenItems.Add(item);
                                         }
                                         else
                                             itm.Visible = true;
                                     }
                                     else
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         Font font = itm.Appearance.Font;
                                         if (!isAllowed)
                                         {
                                             itm.Appearance.Font = new Font(font, FontStyle.Strikeout);
                                             // itm.Visible = false;
                                         }
                                         else
                                             itm.Visible = true;
                                     }
                                 }
                             }
                     }

                     foreach (RibbonPageGroup itmGrp in item.Groups)
                     {
                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itmGrp.Name;
                         key.Namespace = form.GetType().Namespace;

                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmGrp.Name, form.GetType().Namespace, out access, session: session))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itmGrp.Name;
                                 key2.Namespace = form.GetType().Namespace;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 //    var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmGrp.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itmGrp.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         itmGrp.Visible = Convert.ToBoolean(ctrl.Visible);
                                         if (!itmGrp.Visible)
                                         {
                                             AppendToItemsMenu(itmGrp.Text, itmGrp.Name);
                                             hiddenItems.Add(itmGrp);
                                         }
                                     }
                                 }
                                 else
                                 {
                                     //bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);

                                         if (!isAllowed)
                                             itmGrp.Visible = false;
                                         else
                                             itmGrp.Visible = true;
                                     }
                                     else
                                     {

                                         //Font font = itmGrp..Appearance.Font;
                                         //if (!isAllowed)
                                         //    itmGrp.Appearance.Font = new Font(font, FontStyle.Strikeout));

                                     }
                                 }
                             }
                     }
                 }
             }
                                 );
            await Task.Run(() =>
             {
                 foreach (var item in CurrentRibbon.Items)
                 {
                     DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
                     DevExpress.XtraBars.Ribbon.RibbonPageGroup pageGroup = null;
                     DevExpress.XtraBars.BarItem itm = item as DevExpress.XtraBars.BarItem;

                     if (itm != null)
                     {

                         if (itm.Links.Count > 0)
                         {
                             collection = itm.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                             if (collection != null)
                                 pageGroup = collection.PageGroup;
                         }


                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itm.Name;
                         key.Namespace = form.GetType().Namespace;

                         //    access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, form.GetType().Namespace, out access, session: session))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itm.Name;
                                 key2.Namespace = form.GetType().Namespace;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 //      var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;
                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         if (Convert.ToBoolean(ctrl.Visible))
                                             itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                         else
                                         {
                                             itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                             AppendToItemsMenu(itm.Caption, itm.Name);
                                             hiddenItems.Add(item);
                                         }
                                     }
                                 }
                                 else
                                 {
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         if (!isAllowed)
                                         {
                                             itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                             itm.Enabled = false;
                                         }
                                         else
                                             itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                     }
                                     else
                                     {
                                         bool isAllowed = true;
                                         Font font = itm.Font;
                                         if (!isAllowed && !Enterprise.Controls.Globals.IsConfigure)
                                             itm.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                         else
                                             itm.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                                     }
                                 }
                             }
                     }

                     if (item is DevExpress.XtraBars.BarButtonItem)
                     {
                         DevExpress.XtraBars.BarButtonItem itmA = item as DevExpress.XtraBars.BarButtonItem;


                         if (itmA.Links.Count > 0)
                         {
                             collection = itmA.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                             if (collection != null)
                                 pageGroup = collection.PageGroup;
                         }

                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itmA.Name;
                         key.Namespace = form.GetType().Namespace;
                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmA.Name, form.GetType().Namespace, out access))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itmA.Name;
                                 key2.Namespace = form.GetType().Namespace;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 // var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmA.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itmA.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         if (Convert.ToBoolean(ctrl.Visible))
                                             itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                         else
                                         {
                                             itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                             AppendToItemsMenu(itmA.Caption, itmA.Name);
                                             hiddenItems.Add(item);
                                         }
                                     }
                                 }
                                 else
                                 {
                                     // bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         if (!isAllowed)
                                         {
                                             itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                             itm.Enabled = false;
                                         }
                                         else
                                             itmA.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                     }
                                     else
                                     {
                                         bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                         Font font = itmA.Font;
                                         if (!isAllowed)
                                             itmA.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                     }

                                 }
                             }
                     }

                     if (item is DevExpress.XtraBars.BarToggleSwitchItem)
                     {
                         DevExpress.XtraBars.BarToggleSwitchItem itmB = item as DevExpress.XtraBars.BarToggleSwitchItem;
                         if (itmB.Links.Count > 0)
                         {
                             collection = itmB.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                             if (collection != null)
                                 pageGroup = collection.PageGroup;
                         }

                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itmB.Name;
                         key.Namespace = form.GetType().Namespace;

                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmB.Name, form.GetType().Namespace, out access))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itmB.Name;
                                 key2.Namespace = form.GetType().Namespace;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmB.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itmB.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         if (Convert.ToBoolean(ctrl.Visible))
                                             itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                         else
                                         {
                                             itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                             AppendToItemsMenu(itmB.Caption, itmB.Name);
                                             hiddenItems.Add(item);
                                         }
                                     }
                                 }
                                 else
                                 {
                                     bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         if (!isAllowed)
                                             itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                         else
                                             itmB.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                     }
                                     else
                                     {
                                         Font font = itmB.Font;
                                         if (!isAllowed)
                                             itmB.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                     }

                                 }
                             }
                     }

                     if (item is DevExpress.XtraBars.BarEditItem)
                     {
                         DevExpress.XtraBars.BarEditItem itmC = item as DevExpress.XtraBars.BarEditItem;
                         if (itmC.Links.Count > 0)
                         {
                             collection = itmC.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                             if (collection != null)
                                 pageGroup = collection.PageGroup;
                         }

                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itmC.Name;
                         key.Namespace = form.GetType().Namespace;

                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;


                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmC.Name, form.GetType().Namespace, out access))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itmC.Name;
                                 key2.Namespace = form.GetType().Namespace;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 //var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmC.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itmC.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         if (Convert.ToBoolean(ctrl.Visible))
                                             itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                         else
                                         {
                                             itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                             AppendToItemsMenu(itmC.Caption, itmC.Name);
                                             hiddenItems.Add(item);
                                         }
                                     }
                                 }
                                 else
                                 {
                                     bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         if (!isAllowed)
                                             itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                         else
                                             itmC.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                     }
                                     else
                                     {
                                         Font font = itmC.Font;
                                         if (!isAllowed)
                                             itmC.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                     }

                                 }
                             }
                     }

                     if (item is DevExpress.XtraBars.BarButtonGroup)
                     {
                         DevExpress.XtraBars.BarButtonGroup itmD = item as DevExpress.XtraBars.BarButtonGroup;
                         if (itmD.Links.Count > 0)
                         {
                             collection = itmD.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                             if (collection != null)
                                 pageGroup = collection.PageGroup;
                         }

                         Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                         var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
                         key.ItemName = itmD.Name;
                         key.Namespace = form.GetType().Namespace;

                         //access = Enterprise.Controls.Globals.AccessPermissions.Lookup(key) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermission;

                         if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmD.Name, form.GetType().Namespace, out access))
                             if (access != null)
                             {
                                 var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                 key2.ItemName = itmD.Name;
                                 key2.Namespace = form.GetType().Namespace;
                                 key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                 //    var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                                 var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmD.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                                 if (ctrl != null)
                                 {
                                     if (ctrl.Enabled != null)
                                         itmD.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                     if (ctrl.Visible != null)
                                     {
                                         if (Convert.ToBoolean(ctrl.Visible))
                                             itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                         else
                                         {
                                             itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                             AppendToItemsMenu(itmD.Caption, itmD.Name);
                                             hiddenItems.Add(item);
                                         }
                                     }
                                 }
                                 else
                                 {
                                     bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                                     if (!Enterprise.Controls.Globals.IsConfigure)
                                     {
                                         if (!isAllowed)
                                             itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                         else
                                             itmD.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                     }
                                     else
                                     {
                                         Font font = itmD.Font;
                                         if (!isAllowed)
                                             itmD.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                     }

                                 }
                             }
                     }

                 }
             }
                       );
            */
            #endregion


            //Task tsk1=  Task.Factory.StartNew(Run1(ref form));

            //var tsk2 =  Task.Run(() => Run2(ref form));
            //var tsk3 =  Task.Run(() => Run3(ref form));

            //  _ = Task.Factory.StartNew(() => Run1(ref form));
            //  _ = Task.Factory.StartNew(() => Run2(ref form));
            _ = Task.Factory.StartNew(() => Run3(ref form));

            Task.WaitAll();
            // CurrentRibbon.Visible = true;

        }

        public static void RefreshRibbonItems(DevExpress.Xpo.Session session = null)
        {
            var typ = CurrentNamespace;

            foreach (var item in CurrentRibbon.Items)
            {
                DevExpress.XtraBars.BarItem itm = item as DevExpress.XtraBars.BarItem;

                if (itm != null)
                {

                    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, typ, out access, session: session))
                    {
                        var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, typ, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                        if (ctrl != null)
                        {
                            if (ctrl.Enabled != null)
                                itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                            if (ctrl.Visible != null)
                            {
                                if (Convert.ToBoolean(ctrl.Visible))
                                    itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                else
                                {
                                    itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                    AppendToItemsMenu(itm.Caption, itm.Name);
                                    hiddenItems.Add(item);
                                }
                            }
                        }
                        else
                        {
                            bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                            if (!Enterprise.Controls.Globals.IsConfigure)
                            {
                                if (!isAllowed)
                                    itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                                else
                                    itm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                            }
                            else
                            {
                                Font font = itm.Font;
                                if (!isAllowed)
                                    itm.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                else
                                    itm.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                            }
                        }
                    }
                }

            }


            foreach (RibbonPage item in CurrentRibbon.Pages)
            {
                if (item is DevExpress.XtraBars.Ribbon.RibbonPage)
                {
                    DevExpress.XtraBars.Ribbon.RibbonPage itm = item as DevExpress.XtraBars.Ribbon.RibbonPage;
                    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itm.Name, typ, out access, session: session))
                    {
                        var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itm.Name, typ, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, session: session);
                        if (ctrl != null)
                        {
                            if (ctrl.Enabled != null)
                            { }
                            if (ctrl.Visible != null)
                            {
                                itm.Visible = Convert.ToBoolean(ctrl.Visible);
                                if (!itm.Visible)
                                {
                                    AppendToItemsMenu(itm.Text, itm.Name);
                                    hiddenItems.Add(item);
                                }
                            }
                        }
                        else
                        {
                            bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                            if (!Enterprise.Controls.Globals.IsConfigure)
                            {
                                if (!isAllowed)
                                {
                                    itm.Visible = false;
                                    AppendToItemsMenu(itm.Text, itm.Name);
                                    hiddenItems.Add(item);
                                }
                                else
                                    itm.Visible = true;
                            }
                            else
                            {
                                Font font = itm.Appearance.Font;
                                if (!isAllowed)
                                    itm.Appearance.Font = new Font(font, FontStyle.Strikeout);
                                else
                                    itm.Appearance.Font = new Font(font, FontStyle.Italic);


                            }
                        }
                    }
                }

                foreach (RibbonPageGroup itmGrp in item.Groups)
                {
                    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
                    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(itmGrp.Name, typ, out access))
                    {

                        var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(itmGrp.Name, typ, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                        if (ctrl != null)
                        {
                            if (ctrl.Enabled != null)
                                itmGrp.Enabled = Convert.ToBoolean(ctrl.Enabled);
                            if (ctrl.Visible != null)
                            {
                                itmGrp.Visible = Convert.ToBoolean(ctrl.Visible);
                                if (!itmGrp.Visible)
                                {
                                    AppendToItemsMenu(itmGrp.Text, itmGrp.Name);
                                    hiddenItems.Add(itmGrp);
                                }
                            }
                        }
                        else
                        {
                            bool isAllowed = access.HasAccess(Globals.LoggedPersonnel);
                            if (!Enterprise.Controls.Globals.IsConfigure)
                            {
                                if (!isAllowed)
                                    itmGrp.Visible = false;
                                else
                                    itmGrp.Visible = true;
                            }
                            else
                            {
                                //Font font = itmGrp..Appearance.Font;
                                //if (!isAllowed)
                                //    itmGrp.Appearance.Font = new Font(font, FontStyle.Strikeout));

                            }
                        }
                    }
                }
            }


            foreach (DevExpress.XtraBars.Ribbon.RibbonPageCategory item in CurrentRibbon.PageCategories)
            {

                Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

                if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(item.Name, typ, out access))
                {

                    var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(item.Name, typ, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                    if (ctrl != null)
                    {
                        if (ctrl.Enabled != null)
                        { }
                        //   item.Enabled = Convert.ToBoolean(ctrl.Enabled);
                        if (ctrl.Visible != null)
                        {
                            item.Visible = Convert.ToBoolean(ctrl.Visible);
                            if (!item.Visible)
                            {
                                AppendToItemsMenu(item.Text, item.Name);
                                hiddenItems.Add(item);
                            }
                        }
                    }
                    else
                    {
                        if (!access.HasAccess(Globals.LoggedPersonnel))
                            item.Visible = false;
                        else
                            item.Visible = true;
                    }
                }

                foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)
                {
                    access = null;
                    if (page is DevExpress.XtraBars.Ribbon.RibbonPage)
                    {
                        if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(page.Name, typ, out access))
                        {

                            var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(page.Name, typ, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
                            if (ctrl != null)
                            {
                                if (ctrl.Enabled != null)
                                {
                                    bool isEnabled = HasAccess(page.Name, typ, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

                                    foreach (RibbonPageGroup Group in page.Groups)
                                    {
                                        Group.Enabled = isEnabled;
                                    }
                                }
                                //  itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
                                if (ctrl.Visible != null)
                                {
                                    page.Visible = Convert.ToBoolean(ctrl.Visible);
                                    if (!page.Visible)
                                    {
                                        AppendToItemsMenu(page.Text, page.Name);
                                        hiddenItems.Add(item);
                                    }
                                }
                            }
                            else
                            {
                                if (!access.HasAccess(Globals.LoggedPersonnel))
                                    page.Visible = false;
                                else
                                    page.Visible = true;
                            }
                        }
                    }

                }

                break;
            }



        }
        public static void SetRibbonItem(string ItemName, bool isAllowed)
        {

            foreach (var item in CurrentRibbon.Items)
            {
                DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
                DevExpress.XtraBars.BarItem barItem = item as DevExpress.XtraBars.BarItem;
                if (barItem != null)
                {
                    if (barItem.Name == ItemName)
                    {
                        Font font = barItem.Font;
                        if (!isAllowed)
                        {
                            barItem.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                        }
                        else
                        {
                            barItem.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                        }
                        break;

                    }

                }

            }
            foreach (RibbonPage itemPage in CurrentRibbon.Pages)
            {
                if (itemPage.Name == ItemName)
                {
                    Font font = itemPage.Appearance.Font;
                    if (!isAllowed)
                        itemPage.Appearance.Font = new Font(font, FontStyle.Strikeout);
                    else
                        itemPage.Appearance.Font = new Font(font, FontStyle.Italic);

                    foreach (RibbonPageGroup itmGrp in itemPage.Groups)
                    {
                        //font = itmGrp.Appearance.Font;
                        //if (!isAllowed)
                        //    itmGrp.Appearance.Font = new Font(font, FontStyle.Strikeout);
                        //else
                        //    itmGrp.Appearance.Font = new Font(font, FontStyle.Italic);

                    }
                    break;

                }

            }

            /*

            //foreach (DevExpress.XtraBars.Ribbon.RibbonPageCategory item in CurrentRibbon.PageCategories)
            //{

            //    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

            //    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(item.Name, form.GetType().Namespace, out access))
            //    {

            //        var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(item.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
            //        if (ctrl != null)
            //        {
            //            if (ctrl.Enabled != null)
            //            { }
            //            //   item.Enabled = Convert.ToBoolean(ctrl.Enabled);
            //            if (ctrl.Visible != null)
            //            {
            //                item.Visible = Convert.ToBoolean(ctrl.Visible);
            //                if (!item.Visible)
            //                {
            //                    AppendToItemsMenu(item.Text, item.Name);
            //                    hiddenItems.Add(item);
            //                }
            //            }
            //        }
            //        else
            //        {
            //            if (!access.HasAccess(Globals.LoggedPersonnel))
            //                item.Visible = false;
            //            else
            //                item.Visible = true;
            //        }
            //    }

            //    foreach (DevExpress.XtraBars.Ribbon.RibbonPage page in item.Pages)
            //    {
            //        access = null;
            //        if (page is DevExpress.XtraBars.Ribbon.RibbonPage)
            //        {
            //            if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(page.Name, form.GetType().Namespace, out access))
            //            {

            //                var ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
            //                if (ctrl != null)
            //                {
            //                    if (ctrl.Enabled != null)
            //                    {
            //                        bool isEnabled = HasAccess(page.Name, form.GetType().Namespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

            //                        foreach (RibbonPageGroup Group in page.Groups)
            //                        {
            //                            Group.Enabled = isEnabled;
            //                        }
            //                    }
            //                    //  itm.Enabled = Convert.ToBoolean(ctrl.Enabled);
            //                    if (ctrl.Visible != null)
            //                    {
            //                        page.Visible = Convert.ToBoolean(ctrl.Visible);
            //                        if (!page.Visible)
            //                        {
            //                            AppendToItemsMenu(page.Text, page.Name);
            //                            hiddenItems.Add(item);
            //                        }
            //                    }
            //                }
            //                else
            //                {
            //                    if (!access.HasAccess(Globals.LoggedPersonnel))
            //                        page.Visible = false;
            //                    else
            //                        page.Visible = true;
            //                }
            //            }
            //        }

            //    }

            //    break;
            //}
            */
        }

        public static void SetRibbonItemPermission(string ItemName, bool isAllowed, int? personnelId = null, int? accessRoleId = null)
        {

            foreach (var item in CurrentRibbon.Items)
            {
                DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
                DevExpress.XtraBars.Ribbon.RibbonPageGroup pageGroup = null;
                DevExpress.XtraBars.BarItem barItem = item as DevExpress.XtraBars.BarItem;
                if (barItem != null)
                {
                    if (barItem.Links.Count > 0)
                    {
                        collection = barItem.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
                        if (collection != null)
                        {
                            pageGroup = collection.PageGroup;
                            {
                                if (pageGroup.Name == ItemName)
                                {
                                    var typ = CurrentNamespace;
                                    //bool isAllowed = HasAccess(barItem.Name, typ, Convert.ToInt32(personnelId));
                                    if (personnelId != null)
                                        SetPermission(barItem.Name, typ, barItem.Caption, Convert.ToInt32(personnelId), IsVisible: true, IsEnabled: isAllowed);
                                    if (accessRoleId != null)
                                        SetPermission(accessRoleId: Convert.ToInt32(accessRoleId), barItem.Name, typ, caption: barItem.Caption, IsVisible: true, IsEnabled: isAllowed);


                                    if (!isAllowed)
                                    {
                                        Font font = barItem.Font;
                                        barItem.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                                    }
                                    else
                                    {
                                        Font font = barItem.Font;
                                        barItem.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }

        public static bool HasAccess(string controlName, string getType, int PersonnelId)
        {
            bool RetValue = false;

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName, CurrentNamespace, out access));

            // IsExist = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName,CurrentNamespace);
            if (!IsExist)
            {
                RetValue = false;
                //contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption);
            }
            if (contrl != null || IsExist)
            {
                Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(controlName, CurrentNamespace, PersonnelId);
                if (ctrl == null)
                {
                    //ctrl = Types.Generated.XPO.Enterprise.AccessPermissionDetail.Append(controlName, CurrentNamespace, PersonnelId);
                    //if (IsVisible != null)
                    //{
                    //    ctrl.Visible = IsVisible;
                    //    if (!(bool)IsVisible)
                    //    {
                    //        AppendTotemsMenu(caption, controlName);
                    //    }
                    //}
                }
                else
                {

                    if (Convert.ToBoolean(ctrl.Enabled))
                    {
                        RetValue = true;
                    }
                }
            }
            return RetValue;
        }


        public static bool HasColumnAccess(string controlName, string getType, int PersonnelId)
        {
            bool RetValue = false;

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(getType + "." + controlName, CurrentNamespace, out access));

            if (!IsExist)
            {
                RetValue = true;
                //contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption);
            }
            if (IsExist)
            {
                Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(getType + "." + controlName, CurrentNamespace, PersonnelId);
                if (ctrl == null)
                {
                    //if (!access.IsAllowed(Personnel.GetByPersonnelId(PersonnelId).AccessRoleId))
                    //    RetValue = false;
                    //else
                    //    RetValue = true;
                }
                else
                {
                    if (Convert.ToBoolean(ctrl.Visible))
                    {
                        RetValue = true;
                    }
                    //else
                    //{
                    //    if (!access.IsAllowed(Personnel.GetByPersonnelId(PersonnelId).AccessRoleId))
                    //        RetValue = false;
                    //    else
                    //        RetValue = true;
                    //}

                }
            }
            return RetValue;
        }


        public static bool HasColumnAccess(string controlName, string getType, Personnel personnel)
        {
            bool RetValue = false;

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(getType + "." + controlName, CurrentNamespace, out access));

            if (!IsExist)
            {
                RetValue = true;
                //contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption);
            }
            if (IsExist)
            {
                Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(getType + "." + controlName, CurrentNamespace, personnel.PersonnelId);
                if (ctrl == null)
                {
                    if (!access.IsAllowed(personnel.AccessRoleId))
                        RetValue = false;
                    else
                        RetValue = true;
                }
                else
                {
                    if (Convert.ToBoolean(ctrl.Visible))
                    {
                        RetValue = true;
                    }
                    else
                    {
                        if (!access.IsAllowed(personnel.AccessRoleId))
                            RetValue = false;
                        else
                            RetValue = true;
                    }

                }
            }
            return RetValue;
        }


        public static bool HasAccess(string accessRoleId, string controlName, string getType, Enterprise.Types.GeneratedTypes.XPO.Personnel personnel = null)
        {
            bool RetValue = false;

            // Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName, CurrentNamespace, out access));

            // IsExist = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName,CurrentNamespace);
            if (!IsExist)
            {
                RetValue = false;
               // contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption);
            }
            else
                RetValue = access.IsAllowed(accessRoleId);

            return RetValue;
        }


        public static bool HasColumnAccess(string accessRoleId, string controlName, string getType, Enterprise.Types.GeneratedTypes.XPO.Personnel personnel = null)
        {
            bool RetValue = false;

            // Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(getType + "." + controlName, CurrentNamespace, out access));

            // IsExist = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName,CurrentNamespace);
            if (!IsExist)
            {
                RetValue = false;
                //contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption);
            }
            else
                RetValue = access.IsAllowed(accessRoleId);

            return RetValue;
        }

        public static void SetPermission(int accessRoleId, string controlName, string getType, string caption, bool? IsVisible = null, bool? IsEnabled = null)
        {

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName, CurrentNamespace, out access));

            // IsExist = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName,CurrentNamespace);
            if (!IsExist)
            {
                access = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption, accessRoleId);
            }
            if (access != null && IsExist)
            {
                access.Update(accessRoleId);
                // Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(controlName, CurrentNamespace, PersonnelId);
                //if (ctrl == null)
                //{
                //    ctrl = Types.Generated.XPO.Enterprise.AccessPermissionDetail.Append(controlName, CurrentNamespace, PersonnelId, IsEnabled: IsEnabled, IsVisible: IsVisible);
                //    if (IsVisible != null)
                //    {
                //        ctrl.Visible = IsVisible;
                //        if (!(bool)IsVisible)
                //        {
                //            AppendToItemsMenu(caption, controlName);
                //        }
                //    }
                //}
                //else
                //{
                //    if (IsVisible != null)
                //    {
                //        ctrl.Visible = IsVisible;
                //        if (!(bool)IsVisible)
                //        {
                //            AppendToItemsMenu(caption, controlName);
                //        }
                //    }
                //    if (IsEnabled != null)
                //        ctrl.Enabled = IsEnabled;
                //    ctrl.Save();
                //}


            }

            ProgramUsers = Enterprise.Types.GeneratedTypes.XPO.Personnel.GetProgramUsers();

        }


        public static void SetPermission(this Form form, string controlName, string getType, string caption, int PersonnelId, bool? IsVisible = null, bool? IsEnabled = null)
        {

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName, form.GetType().Namespace, out access));
            if (!IsExist)
            {
                contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, form.GetType().Namespace, getType, caption);
            }
            if (contrl != null || IsExist)
            {

                Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(controlName, form.GetType().Namespace, PersonnelId);
                if (ctrl == null)
                {
                    ctrl = Types.Generated.XPO.Enterprise.AccessPermissionDetail.Append(controlName, form.GetType().Namespace, PersonnelId, IsEnabled: IsEnabled, IsVisible: IsVisible);
                }
                else
                {
                    if (IsVisible != null)
                        ctrl.Visible = IsVisible;
                    if (IsEnabled != null)
                        ctrl.Enabled = IsEnabled;
                    ctrl.Save();
                }


            }

            ProgramUsers = Enterprise.Types.GeneratedTypes.XPO.Personnel.GetProgramUsers();

        }

        public static void SetPermission(string controlName, string getType, string caption, int PersonnelId, bool? IsVisible = null, bool? IsEnabled = null)
        {
            Session session = new Session();

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName, CurrentNamespace, out access));

            // IsExist = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName,CurrentNamespace);
            if (!IsExist)
            {
                contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption, IsHidden: IsVisible, session: session);
            }
            if (contrl != null || IsExist)
            {
                if (access != null)
                {
                    if (IsVisible != null)
                        access.IsHidden = !(bool)IsVisible;
                    else
                        access.IsHidden = true;
                    access.Save();
                    access.Reload();
                }

                Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(controlName, CurrentNamespace, PersonnelId, session: session);

                if (ctrl == null)
                {
                    ctrl = Types.Generated.XPO.Enterprise.AccessPermissionDetail.Append(controlName, CurrentNamespace, PersonnelId, IsEnabled: IsEnabled, IsVisible: IsVisible, session: session);
                    if (IsVisible != null)
                    {
                        ctrl.Visible = IsVisible;
                        if (!(bool)IsVisible)
                        {
                            AppendToItemsMenu(caption, controlName);
                        }
                    }
                }
                else
                {
                    if (IsVisible != null)
                    {
                        ctrl.Visible = IsVisible;
                        if (!(bool)IsVisible)
                        {
                            AppendToItemsMenu(caption, controlName);
                        }
                    }
                    if (IsEnabled != null)
                        ctrl.Enabled = IsEnabled;
                    ctrl.Save();
                    ctrl.Reload();
                }


            }

            ProgramUsers = Enterprise.Types.GeneratedTypes.XPO.Personnel.GetProgramUsers();

        }


        public static void SetColumnPermission(string controlName, string getType, string caption, int PersonnelId, bool? IsVisible = null, bool? IsEnabled = null)
        {
            Session session = new Session();

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(getType + "." + controlName, CurrentNamespace, out access));

            // IsExist = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName,CurrentNamespace);
            if (!IsExist)
            {
                contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(getType + "." + controlName, CurrentNamespace, getType, caption, session: session);
            }
            if (contrl != null || IsExist)
            {
                Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(getType + "." + controlName, CurrentNamespace, PersonnelId, session: session);

                if (ctrl == null)
                {
                    ctrl = Types.Generated.XPO.Enterprise.AccessPermissionDetail.Append(getType + "." + controlName, CurrentNamespace, id: PersonnelId, IsEnabled: IsEnabled, IsVisible: IsVisible, session: session);
                    if (IsVisible != null)
                    {
                        ctrl.Visible = IsVisible;
                        if (!(bool)IsVisible)
                        {
                            AppendToItemsMenu(caption, controlName);
                        }
                    }
                }
                else
                {
                    if (IsVisible != null)
                    {
                        ctrl.Visible = IsVisible;
                        if (!(bool)IsVisible)
                        {
                            AppendToItemsMenu(caption, controlName);
                        }
                    }
                    if (IsEnabled != null)
                        ctrl.Enabled = IsEnabled;
                    ctrl.Save();
                }


            }

            ProgramUsers = Enterprise.Types.GeneratedTypes.XPO.Personnel.GetProgramUsers();

        }


        public static void SetColumnPermission(int accessRoleId, string controlName, string getType, string caption, bool? IsVisible = null, bool? IsEnabled = null)
        {

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission contrl = null;
            bool IsExist = false;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;
            IsExist = (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(getType + "." + controlName, CurrentNamespace, out access));

            // IsExist = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(controlName,CurrentNamespace);
            if (!IsExist)
            {
                access = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(getType + "." + controlName, CurrentNamespace, getType, caption, accessRoleId);
            }
            if (access != null && IsExist)
            {
                access.Update(accessRoleId);
                // Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail ctrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetByNameAndPersonnelId(controlName, CurrentNamespace, PersonnelId);
                //if (ctrl == null)
                //{
                //    ctrl = Types.Generated.XPO.Enterprise.AccessPermissionDetail.Append(controlName, CurrentNamespace, PersonnelId, IsEnabled: IsEnabled, IsVisible: IsVisible);
                //    if (IsVisible != null)
                //    {
                //        ctrl.Visible = IsVisible;
                //        if (!(bool)IsVisible)
                //        {
                //            AppendToItemsMenu(caption, controlName);
                //        }
                //    }
                //}
                //else
                //{
                //    if (IsVisible != null)
                //    {
                //        ctrl.Visible = IsVisible;
                //        if (!(bool)IsVisible)
                //        {
                //            AppendToItemsMenu(caption, controlName);
                //        }
                //    }
                //    if (IsEnabled != null)
                //        ctrl.Enabled = IsEnabled;
                //    ctrl.Save();
                //}


            }

            ProgramUsers = Enterprise.Types.GeneratedTypes.XPO.Personnel.GetProgramUsers();

        }


        public static void InitProgressBarControl(this DevExpress.XtraEditors.ProgressBarControl progressBarControl2, int maxCount, int minimum = 0, int increment = 1, bool IsRightToLeft = false, bool IsFlowAnimationEnables = false)
        {
            if (progressBarControl2 == null)
                progressBarControl2 = new ProgressBarControl();


            progressBarControl2.Visible = true;
            progressBarControl2.Reset();
            progressBarControl2.Position = 0;
            progressBarControl2.PerformLayout();
            progressBarControl2.Properties.Step = increment;
            progressBarControl2.Properties.PercentView = true;
            progressBarControl2.Properties.Maximum = maxCount;
            progressBarControl2.Properties.Minimum = minimum;
            if (IsRightToLeft)
                progressBarControl2.RightToLeft = RightToLeft.Yes;
            else
                progressBarControl2.RightToLeft = RightToLeft.No;
            progressBarControl2.Properties.FlowAnimationEnabled = true;
           // progressBarControl2.BackColor = McREAD.Utilities.CFunctions.GetRandomPastelColor();
        }

        public static void InitProgressBarControl(this DevExpress.XtraEditors.ProgressBarControl progressBarControl2, ProgressBarEventArgs e)
        {
            progressBarControl2.Visible = true;
            progressBarControl2.Reset();
            progressBarControl2.Position = 0;
            progressBarControl2.PerformLayout();
            progressBarControl2.Properties.Step = e.Increment;
            progressBarControl2.Properties.PercentView = true;
            progressBarControl2.Properties.Maximum = e.MaximumCount;
            progressBarControl2.Properties.Minimum = e.MinimumCount;
            progressBarControl2.EditValue = 0;
            progressBarControl2.Invalidate();

            progressBarControl2.BackColor = McREAD.Utilities.CFunctions.GetRandomPastelColor();

            if (e.IsRightToLeft)
                progressBarControl2.RightToLeft = RightToLeft.Yes;
            else
                progressBarControl2.RightToLeft = RightToLeft.No;

            progressBarControl2.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            progressBarControl2.Properties.FlowAnimationEnabled = e.IsFlowAnimationEnabled;

        }
        public static void UpdateProgressBarControl(this DevExpress.XtraEditors.ProgressBarControl progressBarControl2)
        {
            progressBarControl2.PerformStep();
            progressBarControl2.Update();
        }

        public static void CloseProgressBarControl(this DevExpress.XtraEditors.ProgressBarControl progressBarControl2)
        {
            progressBarControl2.Visible = false;
        }


        public static void SetDefaultOptions(this RibbonControl ribnctrl, XtraForm form, ref DevExpress.XtraBars.BarManager bm)
        {
            InitializeContextMenu(ribnctrl, ref bm);//   SetDefaultOptions(grid, true);
                                                    // McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form, View);
                                                    //  McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form, gridView);
            CurrentNamespace = form.GetType().Namespace;
        }
        public static void SetDefaultOptions2(this RibbonControl ribnctrl, XtraForm form, ref DevExpress.XtraBars.BarManager bm)
        {
            InitializeContextMenu(ribnctrl, ref bm);//   SetDefaultOptions(grid, true);
                                                    // McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form, View);
                                                    //  McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form, gridView);

            CurrentNamespace = form.GetType().Namespace;
        }
        public static void SetLayoutControlDefaultOptions(this DevExpress.XtraLayout.LayoutControl layoutControl)
        {
            layoutControl.OptionsCustomizationForm.ShowPropertyGrid = true;
            layoutControl.OptionsSerialization.RestoreAppearanceItemCaption = true;
            layoutControl.OptionsSerialization.RestoreLayoutItemEnabled = true;
            layoutControl.OptionsSerialization.StoreAppearance = DevExpress.Utils.DefaultBoolean.True;
            layoutControl.OptionsSerialization.StoreEnabledState = DevExpress.Utils.DefaultBoolean.True;
            layoutControl.OptionsSerialization.StorePrintOptions = DevExpress.Utils.DefaultBoolean.True;
            layoutControl.OptionsSerialization.StoreSpaceOptions = DevExpress.Utils.DefaultBoolean.True;
            layoutControl.OptionsSerialization.StoreText = DevExpress.Utils.DefaultBoolean.True;

            foreach (var ctrl in layoutControl.Items)
                if (ctrl is LayoutControlGroup)
                    foreach (var ctl in ((LayoutControlGroup)ctrl).Items)
                        if (ctl is LayoutControlItem)
                            if (((LayoutControlItem)ctl).Control is LayoutControl)
                                ((((LayoutControlItem)ctl).Control as LayoutControl)).SetLayoutControlDefaultOptions();

        }

        public static void InitializeContextMenu(RibbonControl grid, ref DevExpress.XtraBars.BarManager bm)
        {
            InitButtonMenu(ref bm);
            InitItemsMenu(ref bm);

            ProgramUsers = Enterprise.Types.GeneratedTypes.XPO.Personnel.GetProgramUsers();
            ProgramRoles = Enterprise.Types.Generated.XPO.Enterprise.AccessRole.GetProgramRoles();

            InitUsersMenu(ref bm);
            InitRolesMenu(ref bm);

            grid.MouseDown += grid_ContextMenu_MouseDown;

        }



        private static void grid_ContextMenu_MouseDown(object sender, MouseEventArgs e)
                                                                                                                                                                                                                                                                                                                                      {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                var ribbonButtonCtrl = sender as RibbonControl;
                if (ribbonButtonCtrl != null)
                {
                    CurrentHitInfo = (sender as RibbonControl).CalcHitInfo(new Point(e.X, e.Y));
                    // ribbonButtonCtrl.ApplicationCaption = hitInfo.HitTest.ToString();
                    //var view = grid.Ri as GridView;
                    //if (view == null) return;
                    if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Inventory)))
                        if (e.Button == MouseButtons.Right)
                        {
                            ShowContextMenu(ribbonButtonCtrl, CurrentHitInfo);
                        }


                }

                //var grid = sender as RibbonControl;
                //if (grid != null)
                //{
                //    //var view = grid.Ri as GridView;
                //    //if (view == null) return;
                //    if (e.Button == MouseButtons.Right)
                //    {
                //        ShowContextMenu(grid, grid.CalcHitInfo(new Point(e.X, e.Y)));
                //    }
                //}
            }
        }
        public static PopupMenu menu = null;
        public static PopupMenu itemsMenu = null;
        public static PopupMenu usersMenu = null;
        public static PopupMenu rolesMenu = null;
        public static PopupMenu reportsMenu = null;
        public static DevExpress.XtraBars.BarManager barManager = null;
        public static DevExpress.Xpo.XPCollection ProgramUsers = null;
        public static DevExpress.Xpo.XPCollection ProgramRoles = null;
        public static void InitButtonMenu(ref DevExpress.XtraBars.BarManager barManager1)
        {
            menu = new DevExpress.XtraBars.PopupMenu();
            menu.Manager = barManager1;
            // barManager1.Images = imageCollection1;
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                BarButtonItem itemHide = new BarButtonItem(barManager1, "Hide", 0);
                itemHide.Name = "HideItem";
                itemHide.ItemClick += itemHide_ItemClick;
                menu.AddItem(itemHide);
                BarButtonItem itemToggle = new BarButtonItem(barManager1, "Toggle", 1);
                itemToggle.Name = "ToggleItem";
                itemToggle.ItemClick += itemToggle_ItemClick;
                menu.AddItem(itemToggle);

                BarButtonItem itemsHidden = new BarButtonItem(barManager1, "Show Hidden Item");
                itemsHidden.Name = "ShowHidden";
                itemsHidden.ItemClick += itemsHidden_ItemClick;
                menu.AddItem(itemsHidden);
                //itemsHidden.Links[0].BeginGroup = true;



            }

            if (Enterprise.Controls.Globals.LoggedPersonnel != null)
            {
                if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)) || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Supervisor)))
                {
                    BarButtonItem itemGrantAccess = new BarButtonItem(barManager1, "Grant Access", 1);
                    itemGrantAccess.Name = "GrantAccessItem";
                    itemGrantAccess.ItemClick += itemGrantAccess_ItemClick;
                    BarButtonItem itemGrantRoleAccess = new BarButtonItem(barManager1, "Grant Role Access", 1);
                    itemGrantRoleAccess.Name = "GrantAccessRoleItem";
                    itemGrantRoleAccess.ItemClick += itemGrantRoleAccess_ItemClick;
                    BarButtonItem itemNewButton = new BarButtonItem(barManager1, "Insert Button");
                    itemNewButton.Name = "NewButton";
                    itemNewButton.ItemClick += itemNewButton_ItemClick;
                    //menu.AddItem(itemNewButton);


                    menu.AddItems(new BarItem[] { itemGrantAccess, itemNewButton, itemGrantRoleAccess });
                    // Create a separator before the Refresh item. 
                    // Process item clicks. 
                    // barManager1.ItemClick += BarManager1_ItemClick;
                    // Associate the popup menu with the form.
                    // barManager1.SetPopupContextMenu(this, menu);
                }
            }
        }

        private static void itemNewButton_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (CurrentHitInfo != null)
            {
                if (CurrentHitInfo.PageGroup != null && CurrentHitInfo.InPageGroup)
                {
                    string pageGroupName = CurrentHitInfo.PageGroup.Name;
                    RibbonPageGroup ribbonPageGroup = CurrentHitInfo.PageGroup;


                    Enterprise.Controls.Dialogs.xdlgMenuItem xdlg = new Dialogs.xdlgMenuItem();
                    if (xdlg.ShowDialog() == DialogResult.OK)
                    {
                        var key = new CustomMenuItem.CompositeKeyFieldStruct();
                        key.PageGroupName = pageGroupName;
                        key.MenuItemName = xdlg.textEditButtonName.EditValue.ToString().Trim();
                        var menuItem = CustomMenuItem.GetByKey(key);
                        if (menuItem == null)
                        {
                            string Caption = "";
                            menuItem = new CustomMenuItem();
                            menuItem.Caption = xdlg.textEditCaption.EditValue.ToString();
                            menuItem.CompositeKeyField = key;

                            string tag = "";
                            tag = xdlg.mcSearchLookUpEditFunctionName.EditValue.ToString();
                            if (xdlg.textEditTitle.EditValue != null)
                                tag += "," + xdlg.textEditTitle.EditValue.ToString();

                            if (xdlg.mcSearchLookUpEditViewName.EditValue != null)
                                tag += "," + xdlg.mcSearchLookUpEditViewName.EditValue.ToString();
                            //rmHelper.InputBox("Enter MenuItem Definitions", "Tag Definition", ref tag);
                            if (tag != string.Empty)
                            {
                                // menuItem = new CustomMenuItem();
                                menuItem.Tag = tag;
                                menuItem.Save();
                                menuItem.Reload();
                            }


                            //   var typ = CurrentHitInfo.PageGroup.GetType().ToString();
                            //  var nm = this.GetType().Namespace;
                            BarButtonItem itemNewButtonA = new BarButtonItem();
                            itemNewButtonA.Caption = menuItem.Caption;
                            itemNewButtonA.Name = menuItem.CompositeKeyField.MenuItemName;
                            itemNewButtonA.Tag = menuItem.Tag.Split(',');
                            itemNewButtonA.ItemClick += CustomBarItem_ItemClick;
                            ribbonPageGroup.ItemLinks.Add(itemNewButtonA);
                        }

                    }
                }

                //string menuItemName ="" ;
                //FormHelper.InputBox("Enter Item Menu Name", "Item Menu Name", ref menuItemName);
                //if (menuItemName != string.Empty)
                //          {


                //   }
                //                    ribbonPageGroup1.ItemLinks.AddRange(new BarItem[] { itemPrint });
                //                  this.SetPermission(CurrentHitInfo.PageGroup.Name, typ, CurrentHitInfo.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

                //
                //   CurrentHitInfo.PageGroup.Visible = false;

                // }
            }
        }

        public static List<Thread> Threads = new List<Thread>();

        public static void CustomBarItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            // BarButtonItem item = (BarButtonItem)sender;

            string[] p_parameter = (string[])e.Item.Tag;
            if (p_parameter.Length > 0)
            {
                if (p_parameter[0].ToString().Contains("."))
                {
                    Type type = Type.GetType(p_parameter[0].ToString()); //target type

                    if (type != null)//  Enterprise.Controls.Forms.xfrmDataBrowser xfrm;
                    {
                        bool isLoaded = false;
                        string threadName = string.Empty;
                        //if (this.HasChildren)
                        foreach (Form frm in Application.OpenForms)
                        {
                            string nm = frm.GetType().Name;
                            if (frm.GetType().Name.Equals(type.Name))
                            {

                                foreach (Thread thread in Enterprise.Controls.Helpers.FormHelper.Threads)
                                {
                                    if (thread.Name.Equals(e.Item.Name))
                                    {
                                        thread.IsBackground = false;
                                        isLoaded = true;
                                    }
                                }

                                frm.Invoke(new Action(delegate
                                {
                                    frm.Tag = p_parameter;
                                    frm.Activate();

                                }));
                            }

                        }
                        if (!isLoaded)
                        {
                            //DocumentType docType = DocumentType.GetByDocCode(Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode);
                            //if (docType == null)
                            //{
                            //    MessageBox.Show("Document Code for Check Voucher Not Set");
                            //    return;
                            //}
                            threadName = e.Item.Name;
                            Thread thread = new Thread(x =>
                            {
                                var xfrm = (Form)Activator.CreateInstance(type); // an instance of target type
                                                                                 // x.Name = e.Item.Name;
                                xfrm.Tag = p_parameter;
                                if (xfrm is xtraForm)
                                    if (!((xtraForm)xfrm).IsUseSkin)
                                    {
                                        // ((xtraForm)xfrm).SkinName = Enterprise.Controls.Helpers.FormHelper.GetSkin(e.Item.Name).ToString();
                                        //  ((xtraForm)xfrm).defaultLookAndFeel1.LookAndFeel.SkinName = ((xtraForm)xfrm).SkinName;
                                        // //  xfrm.lookAndFeel = DefaultLookAndFeel.LookAndFeel;
                                    }
                                xfrm.Refresh();
                                xfrm.Focus();
                                xfrm.ShowDialog();
                            });

                            thread.SetApartmentState(ApartmentState.STA);
                            thread.Name = threadName;
                            //  Program.threads.Add(thread);

                            thread.Start();

                        }
                    }
                }
            }
        }


        public static void itemGrantAccess_ItemClick(object sender, ItemClickEventArgs e)
        {
            BarManager bm = sender as BarManager;

            if (CurrentHitInfo != null)
            {
                if (CurrentHitInfo.Item != null)
                {
                    GetProgramUsers(CurrentHitInfo.Item.Item.Name, CurrentNamespace, CurrentHitInfo.Item);
                }
                if (CurrentHitInfo.Page != null)
                {
                    GetProgramUsers(CurrentHitInfo.Page.Name, CurrentNamespace, CurrentHitInfo.Page);
                }
                if (CurrentHitInfo.PageGroup != null && CurrentHitInfo.HitTest == RibbonHitTest.PageGroupCaption)
                {
                    GetProgramUsers(CurrentHitInfo.PageGroup.Name, CurrentNamespace, CurrentHitInfo.PageGroup);
                }
            }
            // if (usersMenu.Manager == null)
            usersMenu.Manager = bm; // barManager;
            usersMenu.ShowPopup(Control.MousePosition);
        }


        public static void itemGrantRoleAccess_ItemClick(object sender, ItemClickEventArgs e)
        {
            BarManager bm = sender as BarManager;
            if (CurrentHitInfo != null)
            {
                if (CurrentHitInfo.Item != null)
                    if (CurrentHitInfo.Item.Item != null)
                    {
                        GetProgramRoles(CurrentHitInfo.Item.Item.Name, CurrentNamespace, CurrentHitInfo.Item);

                    }
                if (CurrentHitInfo.Page != null)
                {

                    GetProgramRoles(CurrentHitInfo.Page.Name, CurrentNamespace, CurrentHitInfo.Page);

                }
                if (CurrentHitInfo.PageGroup != null && CurrentHitInfo.HitTest == RibbonHitTest.PageGroupCaption)
                {

                    GetProgramRoles(CurrentHitInfo.PageGroup.Name, CurrentNamespace, CurrentHitInfo.PageGroup);
                }
            }
            //rolesMenu.ShowPopup(Control.MousePosition);
            // rolesMenu.bar
            rolesMenu.ShowPopup(bm, Control.MousePosition);
        }

        public static void InitItemsMenu(ref DevExpress.XtraBars.BarManager barManager1)
        {
            itemsMenu = new DevExpress.XtraBars.PopupMenu();
            barManager = barManager1;
            itemsMenu.Manager = barManager1;
        }
        public static void InitUsersMenu(ref DevExpress.XtraBars.BarManager barManager1)
        {
            usersMenu = new DevExpress.XtraBars.PopupMenu();
            barManager = barManager1;
            usersMenu.Manager = barManager1;

            //  GetProgramUsers();
        }
        public static void InitUsersMenu()
        {
            usersMenu = new DevExpress.XtraBars.PopupMenu();
            if (barManager != null)
                usersMenu.Manager = barManager;

            //  GetProgramUsers();
        }
        public static void InitRolesMenu(ref DevExpress.XtraBars.BarManager barManager1)
        {
            rolesMenu = new DevExpress.XtraBars.PopupMenu();
            barManager = barManager1;
            rolesMenu.Manager = barManager1;

            // GetProgramRoles();
        }
        public static void InitRolesMenu()
        {
            rolesMenu = new DevExpress.XtraBars.PopupMenu();
            if (barManager == null)
                rolesMenu.Manager = barManager;

            // GetProgramRoles();
        }

        public static void InitReportsMenu()
        {
            reportsMenu = new DevExpress.XtraBars.PopupMenu();
            if (barManager == null)
                reportsMenu.Manager = barManager;

            // GetProgramRoles();
        }

        public static void AppendToItemsMenu(string caption, string itemName)
        {
            if (caption != null)
            {
                BarButtonItem itemShow = new BarButtonItem(barManager, caption + "-" + itemName);
                itemShow.Name = itemName;
                itemShow.ItemClick += itemShow_ItemClick;
                bool hasDuplicate = false;

                for (int i = 0; i < itemsMenu.ItemLinks.Count; i++)
                {
                    var itm = itemsMenu.ItemLinks[i];

                    if (itm is BarItemLink)
                        if (itemsMenu.ItemLinks[i].Item.Name == itemName)
                        {
                            hasDuplicate = true;
                            break;
                        }

                }
                //foreach (var itm in itemsMenu.ItemLinks)
                //{
                //    BarItemLink bi = itm as BarItemLink;
                //    itemsMenu.
                //    //if (bi.Name == itemName )

                //}
                if (!hasDuplicate)
                    itemsMenu.AddItems(new BarItem[] { itemShow });
            }
            else
            {

            }
        }
        public static void AppendToUsersMenu(string Caption, string itemName, bool HasAccess, object barItem)
        {
            if (Caption != null)
            {
                BarButtonItem userGrant = new BarButtonItem(barManager, Caption);
                userGrant.Name = itemName;
                userGrant.ButtonStyle = BarButtonStyle.Check;
                userGrant.Tag = barItem;
                if (HasAccess)
                    userGrant.Toggle();
                userGrant.ItemClick += userGrant_ItemClick;
                usersMenu.AddItems(new BarItem[] { userGrant });
            }
            else
            {

            }
        }
        public static void AppendToRolesMenu(string Caption, string itemName, bool HasAccess, object barItem)
        {
            if (Caption != null)
            {
                BarButtonItem roleGrant = new BarButtonItem(barManager, Caption);
                roleGrant.Name = itemName;
                roleGrant.ButtonStyle = BarButtonStyle.Check;
                roleGrant.Tag = barItem;
                if (HasAccess)
                    roleGrant.Toggle();
                roleGrant.ItemClick += roleGrant_ItemClick;
                rolesMenu.AddItems(new BarItem[] { roleGrant });
            }
            else
            {

            }
        }

        public static void AppendToReportsMenu(string Caption, string itemName, bool HasAccess, object barItem)
        {
            if (Caption != null)
            {
                BarButtonItem reportItem = new BarButtonItem(barManager, Caption);
                reportItem.Name = itemName;
                reportItem.ButtonStyle = BarButtonStyle.Check;
                reportItem.Tag = barItem;
                if (HasAccess)
                    reportItem.Toggle();
                reportItem.ItemClick += reportItem_ItemClick;
                reportsMenu.AddItems(new BarItem[] { reportItem });
            }
            else
            {

            }
        }

        public static void reportItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e != null)
            {
                if (e.Link != null)
                {
                    if (e.Link is BarButtonItemLink)
                    {
                        BarButtonItemLink item = e.Link as BarButtonItemLink;

                        if (item.Item.Tag != null)
                        {
                            if (item.Item.Tag is BarItemLink)
                            {
                                BarItemLink itm = item.Item.Tag as BarItemLink;
                                var typ = CurrentNamespace;
                                bool hasAccess = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Item.Name, typ);
                                //SetPermission(accessRoleId: Convert.ToInt32(e.Link.Item.Name), itm.Item.Name, typ, itm.Caption, IsVisible: true, IsEnabled: !hasAccess);
                                //if (Enterprise.Controls.Globals.IsConfigure)
                                //{
                                //    bool isAllowed = false;
                                //    if (Controls.Globals.LoggedPersonnel.AccessRoleId != null)
                                //        isAllowed = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Item.Name, typ);
                                //    SetRibbonItem(itm.Item.Name, isAllowed);
                                //}
                            }

                        }
                        // MessageBox.Show(item.Item.Name);
                    }


                }

            }

        }

        public static void userGrant_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e != null)
            {
                if (e.Link != null)
                {
                    if (e.Link is BarButtonItemLink)
                    {
                        BarButtonItemLink item = e.Link as BarButtonItemLink;

                        // item.Item.Visibility = BarItemVisibility.Never;


                        // var nm = this.GetType().Namespace;
                        if (item.Item.Tag != null)
                        {

                            if (item.Item.Tag is BarItemLink)
                            {
                                BarItemLink itm = item.Item.Tag as BarItemLink;
                                var typ = CurrentNamespace;
                                bool hasAccess = HasAccess(itm.Item.Name, typ, Convert.ToInt32(e.Link.Item.Name));
                                SetPermission(itm.Item.Name, typ, itm.Caption, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);
                                if (Enterprise.Controls.Globals.IsConfigure)
                                {
                                    bool isAllowed = false;
                                    isAllowed = HasAccess(itm.Item.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));
                                    SetRibbonItem(itm.Item.Name, isAllowed);
                                }
                            }
                            //if (item.Item.Tag is BarToggleSwitchItemLink)
                            //{
                            //    BarToggleSwitchItemLink itm = item.Item.Tag as BarToggleSwitchItemLink;
                            //    var typ = CurrentNamespace;
                            //    bool hasAccess = HasAccess(itm.Item.Name, typ, Convert.ToInt32(e.Link.Item.Name));
                            //    SetPermission(itm.Item.Name, typ, itm.Caption, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);

                            //}
                            if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPage)
                            {
                                DevExpress.XtraBars.Ribbon.RibbonPage itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPage;
                                var typ = CurrentNamespace;

                                bool hasAccess = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));

                                SetPermission(itm.Name, typ, itm.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: !hasAccess, IsEnabled: !hasAccess);

                                foreach (RibbonPageGroup pGrp in itm.Groups)
                                {
                                    SetPermission(pGrp.Name, typ, pGrp.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);
                                    SetRibbonItemPermission(pGrp.Name, !hasAccess, personnelId: Convert.ToInt32(e.Link.Item.Name));
                                }

                                if (Enterprise.Controls.Globals.IsConfigure)
                                {
                                    bool isAllowed = false;

                                    // isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
                                    isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));

                                    SetRibbonItem(itm.Name, isAllowed);
                                }

                            }
                            if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPageGroup)
                            {
                                DevExpress.XtraBars.Ribbon.RibbonPageGroup itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPageGroup;

                                var typ = CurrentNamespace;
                                bool hasAccess = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));

                                SetPermission(itm.Name, typ, itm.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: !hasAccess, IsEnabled: !hasAccess);
                                SetRibbonItemPermission(itm.Name, !hasAccess, personnelId: Convert.ToInt32(e.Link.Item.Name));
                            }
                        }
                        // MessageBox.Show(item.Item.Name);
                    }


                }
                if (e.Item != null)
                {
                    //var typ = e.Page.GetType().ToString();
                    //// var nm = this.GetType().Namespace;
                    //SetPermission(e.Page.Name, typ, e.Page.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);
                    //e.Page.Visible = false;
                }
                //if (e.PageGroup != null && e.HitTest == RibbonHitTest.PageGroupCaption)
                //{
                //    var typ = e.PageGroup.GetType().ToString();
                //    // var nm = this.GetType().Namespace;
                //    SetPermission(e.PageGroup.Name, typ, e.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

                //    e.PageGroup.Visible = false;
                //}
            }
        }

        public static void roleGrant_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e != null)
            {
                if (e.Link != null)
                {
                    if (e.Link is BarButtonItemLink)
                    {
                        BarButtonItemLink item = e.Link as BarButtonItemLink;

                        if (item.Item.Tag != null)
                        {
                            if (item.Item.Tag is BarItemLink)
                            {
                                BarItemLink itm = item.Item.Tag as BarItemLink;
                                var typ = CurrentNamespace;
                                bool hasAccess = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Item.Name, typ);
                                SetPermission(accessRoleId: Convert.ToInt32(e.Link.Item.Name), itm.Item.Name, typ, itm.Caption, IsVisible: true, IsEnabled: !hasAccess);
                                if (Enterprise.Controls.Globals.IsConfigure)
                                {
                                    bool isAllowed = false;
                                    if (Controls.Globals.LoggedPersonnel.AccessRoleId != null)
                                        isAllowed = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Item.Name, typ);
                                    SetRibbonItem(itm.Item.Name, isAllowed);
                                }
                            }

                            if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPage)
                            {
                                DevExpress.XtraBars.Ribbon.RibbonPage itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPage;

                                var typ = CurrentNamespace;

                                bool hasAccess = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Name, typ);

                                SetPermission(Convert.ToInt32(e.Link.Item.Name), itm.Name, typ, caption: itm.Text, IsVisible: !hasAccess, IsEnabled: !hasAccess);
                                //foreach (RibbonPageGroup pGrp in itm.Groups)
                                //{
                                //    //SetPermission(pGrp.Name, typ, pGrp.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);
                                //    SetPermission(Convert.ToInt32(e.Link.Item.Name), itm.Name, typ, itm.Text, IsVisible: !hasAccess, IsEnabled: !hasAccess);
                                //    SetRibbonItemPermission(pGrp.Name, !hasAccess, accessRoleId: Convert.ToInt32(e.Link.Item.Name));
                                //}

                                if (Enterprise.Controls.Globals.IsConfigure)
                                {
                                    bool isAllowed = false;

                                    // isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
                                    isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));

                                    SetRibbonItem(itm.Name, isAllowed);

                                }

                            }
                            if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPageGroup)
                            {
                                DevExpress.XtraBars.Ribbon.RibbonPageGroup itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPageGroup;
                                var typ = CurrentNamespace;
                                //bool hasAccess = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
                                bool hasAccess = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Name, typ);

                                SetPermission(Convert.ToInt32(e.Link.Item.Name), itm.Name, typ, caption: itm.Text, IsVisible: !hasAccess, IsEnabled: !hasAccess);
                                SetRibbonItemPermission(itm.Name, !hasAccess, accessRoleId: Convert.ToInt32(e.Link.Item.Name));

                                if (Enterprise.Controls.Globals.IsConfigure)
                                {
                                    bool isAllowed = false;

                                    // isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
                                    isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));

                                    SetRibbonItem(itm.Name, isAllowed);

                                }

                            }
                        }
                        // MessageBox.Show(item.Item.Name);
                    }


                }
                if (e.Item != null)
                {
                    //var typ = e.Page.GetType().ToString();
                    //// var nm = this.GetType().Namespace;
                    //SetPermission(e.Page.Name, typ, e.Page.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);
                    //e.Page.Visible = false;
                }
                //if (e.PageGroup != null && e.HitTest == RibbonHitTest.PageGroupCaption)
                //{
                //    var typ = e.PageGroup.GetType().ToString();
                //    // var nm = this.GetType().Namespace;
                //    SetPermission(e.PageGroup.Name, typ, e.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

                //    e.PageGroup.Visible = false;
                //}
            }
        }

        public static RibbonHitInfo CurrentHitInfo = null;
        public static RibbonControl CurrentRibbon = null;
        public static string CurrentNamespace = null;
        public static System.Collections.ArrayList hiddenItems = new System.Collections.ArrayList();

        public static void itemHide_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (CurrentHitInfo != null)
            {
                if (CurrentHitInfo.Item != null)
                {
                    if (CurrentHitInfo.Item is BarButtonItemLink)
                    {
                        BarButtonItemLink item = CurrentHitInfo.Item as BarButtonItemLink;

                        item.Item.Visibility = BarItemVisibility.Never;
                        hiddenItems.Add(item);
                        var typ = CurrentNamespace;
                        // var nm = this.GetType().Namespace;
                        SetPermission(item.Item.Name, typ, item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

                        // MessageBox.Show(item.Item.Name);
                    }
                    if (CurrentHitInfo.Item is BarToggleSwitchItemLink)
                    {
                        BarToggleSwitchItemLink item = CurrentHitInfo.Item as BarToggleSwitchItemLink;

                        item.Item.Visibility = BarItemVisibility.Never;
                        hiddenItems.Add(item);
                        var typ = CurrentNamespace;
                        // var nm = this.GetType().Namespace;
                        SetPermission(item.Item.Name, typ, item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

                        // MessageBox.Show(item.Item.Name);
                    }
                    if (CurrentHitInfo.Item is BarEditItemLink)
                    {
                        BarEditItemLink item = CurrentHitInfo.Item as BarEditItemLink;

                        item.Item.Visibility = BarItemVisibility.Never;
                        hiddenItems.Add(item);
                        var typ = CurrentNamespace;
                        // var nm = this.GetType().Namespace;
                        SetPermission(item.Item.Name, typ, item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

                        // MessageBox.Show(item.Item.Name);
                    }
                }
                if (CurrentHitInfo.Page != null)
                {
                    var typ = CurrentNamespace;
                    // var nm = this.GetType().Namespace;
                    SetPermission(CurrentHitInfo.Page.Name, typ, CurrentHitInfo.Page.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);
                    CurrentHitInfo.Page.Visible = false;
                }
                if (CurrentHitInfo.PageGroup != null && CurrentHitInfo.HitTest == RibbonHitTest.PageGroupCaption)
                {
                    var typ = CurrentHitInfo.PageGroup.GetType().ToString();
                    // var nm = this.GetType().Namespace;
                    SetPermission(CurrentHitInfo.PageGroup.Name, typ, CurrentHitInfo.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

                    CurrentHitInfo.PageGroup.Visible = false;
                }
            }
        }
        public static void itemToggle_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (CurrentHitInfo != null)
            {
                if (CurrentHitInfo.Item is BarButtonItemLink)
                {
                    BarButtonItemLink item = CurrentHitInfo.Item as BarButtonItemLink;
                    item.Item.Enabled = !item.Item.Enabled;
                    // var typ = item.Item.GetType().ToString();

                    SetPermission(item.Item.Name, CurrentNamespace, item.Item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: item.Item.Enabled);

                }
                if (CurrentHitInfo.Item is BarToggleSwitchItemLink)
                {
                    BarToggleSwitchItemLink item = CurrentHitInfo.Item as BarToggleSwitchItemLink;
                    item.Item.Enabled = !item.Item.Enabled;
                    // var typ = item.Item.GetType().ToString();

                    SetPermission(item.Item.Name, CurrentNamespace, item.Item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: item.Item.Enabled);

                }
                if (CurrentHitInfo.Page != null)
                {
                    //var typ = CurrentHitInfo.Page.GetType().ToString();
                    Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access = null;
                    bool isEnabled;
                    // var nm = this.GetType().Namespace;
                    // SetPermission(CurrentHitInfo.Page.Name, typ, CurrentHitInfo.Page.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: item.Item.Enabled);
                    if (Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.IsExists(CurrentHitInfo.Page.Name, CurrentNamespace, out access))
                    {
                        isEnabled = HasAccess(CurrentHitInfo.Page.Name, CurrentNamespace, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);

                    }
                    else
                        isEnabled = true;
                    foreach (RibbonPageGroup Group in CurrentHitInfo.Page.Groups)
                    {

                        Group.Enabled = !isEnabled;
                    }
                    SetPermission(CurrentHitInfo.Page.Name, CurrentNamespace, CurrentHitInfo.Page.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: !isEnabled);

                }
                if (CurrentHitInfo.PageGroup != null && CurrentHitInfo.HitTest == RibbonHitTest.PageGroupCaption)
                {

                    CurrentHitInfo.PageGroup.Enabled = !CurrentHitInfo.PageGroup.Enabled;
                    //  var typ = CurrentHitInfo.PageGroup.GetType().ToString();
                    // var nm = this.GetType().Namespace;
                    SetPermission(CurrentHitInfo.PageGroup.Name, CurrentNamespace, CurrentHitInfo.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: CurrentHitInfo.PageGroup.Enabled);

                }
                if (CurrentHitInfo.PageGroup != null && CurrentHitInfo.HitTest == RibbonHitTest.PageGroup)
                {
                    CurrentHitInfo.PageGroup.Enabled = !CurrentHitInfo.PageGroup.Enabled;
                    //  var typ = CurrentHitInfo.PageGroup.GetType().ToString();
                    // var nm = this.GetType().Namespace;
                    SetPermission(CurrentHitInfo.PageGroup.Name, CurrentNamespace, CurrentHitInfo.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: CurrentHitInfo.PageGroup.Enabled);
                }
            }

        }

        public static void itemShow_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.Item != null)
            {
                BarItemLink item = e.Link as BarItemLink;

                if (item != null)
                {
                    // BarButtonItemLink item = e.Link as BarButtonItemLink;
                    //item.Item.Visibility = BarItemVisibility.Always;
                    var typ = CurrentNamespace;

                    SetPermission(item.Item.Name, typ, item.Item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: true);
                    itemsMenu.RemoveLink(item);
                    RefreshRibbonItems();
                }

            }

        }

        public static void itemsHidden_ItemClick(object sender, ItemClickEventArgs e)
        {
            itemsMenu.ShowPopup(Control.MousePosition);

        }

        private static void ShowContextMenu(RibbonControl view, RibbonHitInfo hitInfo)
        {
            //CurrentHitInfo = hitInfo;
            //      if (hitInfo.HitTest is DevExpress.XtraBars.Ribbon.ViewInfo.RibbonHitTest.Item)
            if (hitInfo.HitTest == RibbonHitTest.PageHeaderCategory)
            {
                if (hitInfo.Page != null)
                {
                    menu.ShowPopup(Control.MousePosition);
                }
            }
            if (hitInfo.HitTest == RibbonHitTest.PageHeader)
            {
                if (hitInfo.Page != null)
                {
                    menu.ShowPopup(Control.MousePosition);
                }
            }
            if (hitInfo.HitTest == RibbonHitTest.PageGroupCaption)
            {
                if (hitInfo.PageGroup != null)
                {
                    menu.ShowPopup(Control.MousePosition);
                }
            }
            if (hitInfo.HitTest == RibbonHitTest.Item)
            {
                if (hitInfo.InItem)
                    if (hitInfo.Item != null)
                    {
                        menu.ShowPopup(Control.MousePosition);
                    }
            }
            if (hitInfo.HitTest == RibbonHitTest.ItemDrop)
            {
                if (hitInfo.InItem)
                    if (hitInfo.Item != null)
                    {
                        menu.ShowPopup(Control.MousePosition);
                    }
            }
            //if (hitInfo.HitTest is DevExpress.XtraBars.Ribbon.ViewInfo.RibbonHitTest.Item)
            //{
            //    DevExpress.XtraBars.PopupMenu menu = new DevExpress.XtraBars.PopupMenu();
            //    menu.Manager = barManager1;
            //    barManager1.Images = imageCollection1;
            //    BarButtonItem itemCopy = new BarButtonItem(barManager1, "Copy", 0);
            //    BarButtonItem itemPaste = new BarButtonItem(barManager1, "Paste", 1);
            //    BarButtonItem itemRefresh = new BarButtonItem(barManager1, "Refresh", 2);
            //    menu.AddItems(new BarItem[] { itemCopy, itemPaste, itemRefresh });
            //    // Create a separator before the Refresh item. 
            //    itemRefresh.Links[0].BeginGroup = true;
            //    // Process item clicks. 
            //    barManager1.ItemClick += BarManager1_ItemClick;
            //    // Associate the popup menu with the form. 
            //    barManager1.SetPopupContextMenu(this, menu);
            //}
        }

        public static DialogResult InputBox(string title, string promptText, ref string value)
        {
            XtraForm form = new XtraForm();
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            TextBox textBox = new TextBox();
            Button buttonOk = new Button();
            Button buttonCancel = new Button();

            form.Text = title;
            label.Text = promptText;
            textBox.Text = value;

            buttonOk.Text = "OK";
            buttonCancel.Text = "Cancel";
            buttonOk.DialogResult = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;

            label.SetBounds(9, 20, 372, 13);
            textBox.SetBounds(12, 36, 372, 20);
            buttonOk.SetBounds(228, 72, 75, 23);
            buttonCancel.SetBounds(309, 72, 75, 23);

            label.AutoSize = true;
            textBox.Anchor = textBox.Anchor | AnchorStyles.Right;
            buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            form.ClientSize = new Size(396, 107);
            form.Controls.AddRange(new Control[] { label, textBox, buttonOk, buttonCancel });
            form.ClientSize = new Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.AcceptButton = buttonOk;
            form.CancelButton = buttonCancel;
            form.ResumeLayout();

            DialogResult dialogResult = form.ShowDialog();
            value = textBox.Text;
            return dialogResult;
        }

        public static void SetCustomizationMenu(ref BarManager barManager0, ref DevExpress.XtraBars.Ribbon.RibbonCustomizationMenuEventArgs e)
        {
            BarButtonItem itemHide;
            BarButtonItem itemNewButton;
            BarButtonItem itemToggle;
            BarButtonItem itemsShowHidden;

            //Enterprise.Controls.Helpers.FormHelper.CurrentHitInfo =this.ribbonControl0.CalcHitInfo(new Point(e.X, e.Y));

            e.CustomizationMenu.ClearLinks();
            e.CustomizationMenu.InitializeMenu();

            if (Enterprise.Controls.Globals.IsConfigure)
            {
                var menu = new DevExpress.XtraBars.PopupMenu();

                //  itemHide.Links[0].BeginGroup = true;

                itemNewButton = new BarButtonItem(barManager0, "Insert New Button");
                itemNewButton.Name = "InsertNewButtom";
                itemNewButton.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemNewButton_ItemClick;
                menu.AddItem(itemNewButton);

                BarButtonItem itemDeleteButton = new BarButtonItem(barManager0, "Delete Button");
                itemDeleteButton.Name = "DeleteButtom";
                itemDeleteButton.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemDeleteButton_ItemClick;
                menu.AddItem(itemDeleteButton);

                //itemDeleteButton.Links[0].BeginGroup = true;
                itemHide = new BarButtonItem(barManager0, "Hide Item", 0);
                itemHide.Name = "HideItem";
                itemHide.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemHide_ItemClick;
                menu.AddItem(itemHide);

                itemToggle = new BarButtonItem(barManager0, "Toggle", 1);
                itemToggle.Name = "ToggleItem";
                itemToggle.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemToggle_ItemClick;
                menu.AddItem(itemToggle);

                itemsShowHidden = new BarButtonItem(barManager0, "Shown Hidden Item");
                itemsShowHidden.Name = "ShowHidden";
                itemsShowHidden.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemsHidden_ItemClick;
                menu.AddItem(itemsShowHidden);
                //itemsShowHidden.Links[0].BeginGroup = true;
                e.CustomizationMenu.AddItem(itemNewButton);
                e.CustomizationMenu.AddItem(itemDeleteButton);

                e.CustomizationMenu.AddItem(itemHide);
                e.CustomizationMenu.AddItem(itemToggle);
                e.CustomizationMenu.AddItem(itemsShowHidden);
            }

            if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)) || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Supervisor)))
            {
                BarButtonItem itemGrantAccess = new BarButtonItem(barManager0, "Grant Access", 1);
                itemGrantAccess.Name = "GrantAccessItem";
                itemGrantAccess.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemGrantAccess_ItemClick;
                BarButtonItem itemGrantRoleAccess = new BarButtonItem(barManager0, "Grant Role Access", 1);
                itemGrantRoleAccess.Name = "GrantAccessRoleItem";
                itemGrantRoleAccess.ItemClick += Enterprise.Controls.Helpers.FormHelper.itemGrantRoleAccess_ItemClick;
                e.CustomizationMenu.AddItem(itemGrantAccess);
                e.CustomizationMenu.AddItem(itemGrantRoleAccess);
            }
        }

        private static void itemDeleteButton_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (CurrentHitInfo != null)
            {
                if (CurrentHitInfo.Item is BarButtonItemLink)
                {
                    BarButtonItemLink item = CurrentHitInfo.Item as BarButtonItemLink;
                    // item.Item.Enabled = !item.Item.Enabled;
                    // var typ = item.Item.GetType().ToString();
                    CustomMenuItem menuItem = CustomMenuItem.GetByMenuItemName(item.Item.Name);
                    if (menuItem != null)
                    {
                        if (MessageBox.Show("About to  delete menu Item " + item.Item.Caption, "Delete Button", MessageBoxButtons.OKCancel) == DialogResult.OK)
                        {
                            menuItem.Delete();
                            menuItem.Session.PurgeDeletedObjects();
                            if (CurrentHitInfo.PageGroup != null && CurrentHitInfo.InPageGroup)
                            {
                                string pageGroupName = CurrentHitInfo.PageGroup.Name;
                                RibbonPageGroup ribbonPageGroup = CurrentHitInfo.PageGroup;
                                ribbonPageGroup.ItemLinks.Remove(item);
                            }
                        }
                    }
                    // key.PageGroupName =
                    // SetPermission(item.Item.Name, CurrentNamespace, item.Item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: item.Item.Enabled);

                }
                if (CurrentHitInfo.Item is BarToggleSwitchItemLink)
                {
                    BarToggleSwitchItemLink item = CurrentHitInfo.Item as BarToggleSwitchItemLink;
                    item.Item.Enabled = !item.Item.Enabled;
                    // var typ = item.Item.GetType().ToString();

                    SetPermission(item.Item.Name, CurrentNamespace, item.Item.Caption, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsEnabled: item.Item.Enabled);

                }
            }

        }

        public static bool IsTransactionInProgress(this Session session)
        {
            bool retval = false;

            if (session == null)
                session = new Session();
            var returnData = session.ExecuteSproc("GetActiveReadWriteTransactionInProgress");
            if (((SelectedData)returnData).ResultSet.Length > 0)
                retval = true;
            return retval;
        }

        public static void SaveLayoutToXML(this Enterprise.Controls.DerivedClasses.McLayoutControl layoutControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsSaveToCommon = false)
        {

            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath = ""; // Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string targetDir = "";

            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout";

            string filepath2 = targetDir + "\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
                filepath2 = targetDir + "\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout";

                filepath = targetDir + "\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
            }
            else
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout";

                filepath = targetDir + "\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
            }



            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            // if (File.Exists(filepath) && !IsRestoreDefault)
            layoutControl.SaveLayoutExToXml(filepath);
            //layoutControl.SaveLayoutToXml(filepath);
            // else
            //    layoutControl.SaveLayoutToXml(filepath);
        }

        public static void RestoreLayoutFromXML(this DerivedClasses.McLayoutControl layoutControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            if (frm == null)
                frm = "";
            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepathCommon = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + $"\\McREAD\\{Application.ProductName}\\xml\\layout\\{frm}{layoutControl.Name.ToString()}.xml";

            string filepathAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + $"\\McREAD\\{Application.ProductName}\\xml\\layout\\{frm}{layoutControl.Name.ToString()}.xml";

            if (HomeFolder != string.Empty)
            {
                filepathCommon = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + $"\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\layout\\{frm.ToString()}{layoutControl.Name.ToString()}.xml";
                filepathAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + $"\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\layout\\{frm.ToString()}{layoutControl.Name.ToString()}.xml";
            }
            try
            {
                bool IsRestored = true;
                bool IsFileExist = File.Exists(filepathAppData);
                bool IsFileCommonExist = File.Exists(filepathCommon);

                if (IsFileExist && !IsRestoreDefault && !IsRestoreFromCommon)
                {
                    if (!layoutControl.RestoreLayoutExFromXml(filepathAppData))
                    {
                        IsRestored = false;
                        //layoutControl.RestoreLayoutFromXml(filepath2);
                    }
                }
                if (IsFileCommonExist && !IsRestoreDefault && IsRestoreFromCommon)
                {
                    if (!layoutControl.RestoreLayoutExFromXml(filepathCommon))
                    {
                        IsRestored = false;
                        //layoutControl.RestoreLayoutFromXml(filepath2);
                    }
                }
                if (IsRestoreDefault)
                {
                    if (File.Exists(filepathCommon))
                        layoutControl.RestoreLayoutFromXml(filepathCommon);
                }
            }
            catch (Exception err)
            {
                throw err;
            }

        }

        public static bool HasGridControl(this Control baseControl, out object controlType)
        {
            bool retValue = false;
            controlType = null;

            foreach (Control control in baseControl.Controls)
            {
                controlType = control;

                if (control is McGridControl)
                {
                    retValue = true;
                    break;
                }
                if (control is DevExpress.XtraPivotGrid.PivotGridControl)
                {
                    retValue = true;
                    break;
                }
                if (control is DevExpress.XtraVerticalGrid.VGridControl)
                {
                    retValue = true;
                    break;
                }

                //if (control is DevExpress.XtraCharts.UI.ChartBarController)
                //{
                //    retValue = true;
                //    break;
                //}


                retValue = control.HasGridControl(out controlType);
                if (retValue)
                    break;
            }

            return retValue;
        }


        public static string SaveLayout(this Control baseControl, string name = null, bool isSaveToCommon = false, string viewName = null, string folderPath = null)
        {
            string retValue = string.Empty;

            //  foreach (Control control in baseControl.Controls)
            //{
            if (baseControl is McGridControl)
            {
                var view = ((McGridControl)baseControl).FocusedView;
                if (view is McGridView)
                {
                    retValue = ((McGridView)view).SaveLayout(IsSaveToCommon: isSaveToCommon, name: name, viewName: viewName, folderPath: folderPath);
                }

                //  break;
            }
            else if (baseControl is McPivotGridControl)
            {

                retValue = ((McPivotGridControl)baseControl).SaveLayoutToXML(name: name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: isSaveToCommon, FolderPath: folderPath);
                // break;
            }
            else if (baseControl is McVGridControl)
            {
                retValue = ((McVGridControl)baseControl).SaveLayoutToXML(name: name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: isSaveToCommon, FolderPath: folderPath);


                //  break;
            }
            else if (baseControl is McSchedulerControl)
            {
                retValue = ((McSchedulerControl)baseControl).SaveLayoutToXML(name: name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: isSaveToCommon, FolderPath: folderPath);


                //  break;
            }
            else if (baseControl is McControl)
            {
              
                ((McControl)baseControl).SaveLayout(name: name, IsSaveToCommon: isSaveToCommon);


                //  break;
            }
            else
            {
              //  if (baseControl is xfrmBaseForm)
              //      retValue = ((xfrmBaseForm)baseControl).SaveLayout(name: name, isSaveToCommon: isSaveToCommon, folderPath: folderPath);
                


            }
            //if (control is DevExpress.XtraCharts.UI.ChartBarController)
            //{
            //    retValue = true;
            //    break;
            //}


            //  retValue = control.SaveLayout();
            //  if (retValue != null)
            //      break;
            //  }

            return retValue;
        }


        public static void RestoreLayout(this Control baseControl, string name = null, bool IsRestoreFromCommon = false, string viewName = null, string folderPath = null)
        {
            string retValue = "";

            try
            {
                foreach (Control control in baseControl.Controls)
                {
                    if (control is McGridControl)
                    {
                        var view = ((McGridControl)control).FocusedView;
                        if (view is McGridView)
                        {
                            ((McGridView)view).RestoreLayout(IsRestoreFromCommon: IsRestoreFromCommon, parentName: name, viewName: viewName);
                        }
                        // retValue = true;
                        break;
                    }
                    if (control is McPivotGridControl)
                    {
                        ((McPivotGridControl)control).RestoreLayoutFromXML(IsRestoreFromCommon: IsRestoreFromCommon, name: name);
                        break;
                    }
                    if (control is DevExpress.XtraVerticalGrid.VGridControl)
                    {
                        //retValue = true;
                        break;
                    }
                    if (control is McLayoutControl)
                    {
                        ((McLayoutControl)control).RestoreLayoutFromXML(IsRestoreFromCommon: IsRestoreFromCommon, frm: name);

                        break;
                    }
                    if (control is McSchedulerControl)
                    {
                        ((McSchedulerControl)control).RestoreLayoutFromXML(IsRestoreFromCommon: IsRestoreFromCommon, name: name, viewName: viewName);

                        break;
                    }
                    //
                    //if (control is DevExpress.XtraCharts.UI.ChartBarController)
                    //{
                    //    retValue = true;
                    //    break;
                    //}


                    control.RestoreLayout();

                }
            }
            catch (Exception err)
            {
                throw err;
            }

            return;
        }

        public static void ResizeControls(this Control.ControlCollection controls, float widthRatio, float heightRatio, float scaleFactor)
        {
            foreach (Control ctrl in controls)
            {
                // Resize the control itself
                int newWidth = (int)(ctrl.Width * widthRatio);
                int newHeight = (int)(ctrl.Height * heightRatio);

                // Check and enforce minimum and maximum size limits
                if (newWidth < ctrl.MinimumSize.Width)
                    newWidth = ctrl.MinimumSize.Width;
                else if (newWidth > ctrl.MaximumSize.Width)
                    newWidth = ctrl.MaximumSize.Width;

                if (newHeight < ctrl.MinimumSize.Height)
                    newHeight = ctrl.MinimumSize.Height;
                else if (newHeight > ctrl.MaximumSize.Height)
                    newHeight = ctrl.MaximumSize.Height;

                ctrl.Width = newWidth;
                ctrl.Height = newHeight;

                // Adjust the font size proportionally to the scale factor
                float newFontSize = ctrl.Font.Size * scaleFactor;

                // Enforce minimum and maximum font size if desired
                if (newFontSize < 8) newFontSize = 8; // Minimum font size
                if (newFontSize > 24) newFontSize = 24; // Maximum font size

                ctrl.Font = new Font(ctrl.Font.FontFamily, newFontSize, ctrl.Font.Style);

                // Recursively apply the same logic to child controls
                if (ctrl.HasChildren)
                {
                    ctrl.Controls.ResizeControls(widthRatio, heightRatio, scaleFactor);
                }
            }
        }

        public static void ResizeControl(this Control control, float scaleFactor)
        {
            // Calculate the new size of the control
            int newWidth = (int)(control.Width * scaleFactor);
            int newHeight = (int)(control.Height * scaleFactor);

            // Optionally, enforce minimum and maximum size limits
            if (newWidth < control.MinimumSize.Width)
                newWidth = control.MinimumSize.Width;
            else if (newWidth > control.MaximumSize.Width)
                newWidth = control.MaximumSize.Width;

            if (newHeight < control.MinimumSize.Height)
                newHeight = control.MinimumSize.Height;
            else if (newHeight > control.MaximumSize.Height)
                newHeight = control.MaximumSize.Height;

            // Apply the new size to the control
            control.Width = newWidth;
            control.Height = newHeight;
        }




    }

}
