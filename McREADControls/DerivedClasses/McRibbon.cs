using DevExpress.Xpo;
using DevExpress.XtraBars.Ribbon;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Enterprise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Enterprise.Controls.Helpers.FormHelper;
using System.Windows.Forms;
using DevExpress.XtraBars;
using System.Threading;
using McREAD.Utilities;

namespace Enterprise.Controls.DerivedClasses
{
    partial  class McRibbonForm : RibbonForm
    {
        public void InitForm()
        {

            if (Enterprise.Controls.Globals.LoggedPersonnel.AccessRoleId.Contains(Convert.ToInt32(Enterprise.Controls.AccessRole.Admin).ToString()))
            {
                if (!McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.FullControl))
                    McREAD.Utilities.CFunctions.SetFolderPermission(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.FullControl); ;

            }
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                if (!McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.FullControl))
                    McREAD.Utilities.CFunctions.SetFolderPermission(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.FullControl); ;

                // this.ribbonPageHousing.Visible = true;
            }

            Enterprise.Controls.Globals.AccessPermissions = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetAll(Enterprise.Controls.Globals.DataSessions.SessionCloud);
            Enterprise.Controls.Globals.PermissionDetails = Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.GetAll(Enterprise.Controls.Globals.DataSessions.SessionCloud);


            this.GetPermission(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
            this.SetBackground();

        }

        public void LoadMenuItems(Form form) //, DevExpress.Xpo.Session session )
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
                                if (IsPageGroupExist(pageGroups, pageGroup))
                                {
                                    continue;
                                }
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
                                    itemNewButtonA.ItemClick += CustomMenuBarItem_ItemClick;
                                    //pageGroup.ItemLinks.Add(itemNewButtonA);
                                    menu.menuItemList.Add(itemNewButtonA);
                                }

                                pageGroups.Add(menu);
                            }
                        }

                    }


                }
            }

            foreach (menuObject ribbonItem in pageGroups)
            {
                foreach (object obj in ribbonItem.menuItemList)
                {
                    //if (obj is BarItem)
                        //((BarItem)obj).Glyph
                    ribbonItem.pageGroup.ItemLinks.Add(obj as BarButtonItem);
                }

            }
            pageGroups = null;

        }

        private bool IsPageGroupExist(List<menuObject> pageGroups, RibbonPageGroup pg)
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

        private static void CustomMenuBarItem_ItemClick(object sender, ItemClickEventArgs e)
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

                    else
                    {
                        Enterprise.Controls.Helpers.FormHelper.CustomBarItem_ItemClick(sender, e);
                    }



                }
            }
        }



    }
}
