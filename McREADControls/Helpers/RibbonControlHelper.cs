using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraReports.Serialization;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking2010.Views.WindowsUI;
using System.Windows.Forms;
using System.Windows.Input;
using DevExpress.Web.Internal;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;
using System.Drawing;
using DevExpress.XtraBars.Ribbon.ViewInfo;
using RibbonControl = DevExpress.XtraBars.Ribbon.RibbonControl;
using DevExpress.Xpo;
using static Enterprise.Controls.Helpers.FormHelper;
using BarItem = DevExpress.XtraBars.BarItem;


namespace Enterprise.Controls.Helpers
{
    public static class RibbonControlHelper
    {
        public static RibbonHitInfo CurrentHitInfo = null;
        public static RibbonControl CurrentRibbon = null;
        public static string CurrentNamespace = null;
        public static System.Collections.ArrayList hiddenItems = new System.Collections.ArrayList();

        public static PopupMenu menu = null;
        public static PopupMenu itemsMenu = null;
        public static PopupMenu usersMenu = null;
        public static PopupMenu rolesMenu = null;
        public static PopupMenu reportsMenu = null;
        public static DevExpress.XtraBars.BarManager barManager = null;
        public static DevExpress.Xpo.XPCollection ProgramUsers = null;
        public static DevExpress.Xpo.XPCollection ProgramRoles = null;



        public static void IteratePageGroup(this RibbonPageGroup ribbonPageGroup, Form form)
        {
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission access;

            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

            key.ItemName = ribbonPageGroup.Name;

            key.Namespace = form.GetType().Namespace;

            access = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);

            if (access != null)
            {
                if (!access.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel))
                {
                    if (Enterprise.Controls.Globals.IsConfigure)
                    {
                        //pageGroup.Visible = true;
                        //pageGroup.ItemsLayout.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
                    }
                    else
                    {
                        //pageGroup.Visible = true;
                        //pageGroup.Enabled = false;
                    }
                }
                else
                {
                    //pageGroup.Visible = true;
                }
            }

            // Iterate through the ItemLinks to get the bar items
            foreach (BarItemLink itemLink in ribbonPageGroup.ItemLinks)
            {
                DevExpress.XtraBars.BarItem item = itemLink.Item;

            }

        }

        public static void GetPermission2(this DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl, Form form, ref BarManager barManager)
        {

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission pageAccess=null;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission pageGroupAccess=null;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission itemAccess=null;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail personalAccess = null;

            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct pageAccessKey;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct pageGroupAccessKey;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct itemAccessKey;
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct personalAccessKey;


            bool hasPageAccess = false;
            bool hasPageGroupAccess = false;
            bool hasItemAccess = false;

            // Iterate through all pages in the RibbonControl
            foreach (RibbonPage page in ribbonControl.Pages)
            {
                bool IsPageVisible = false;

                pageAccessKey = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

                pageAccessKey.ItemName = page.Name;

                pageAccessKey.Namespace = form.GetType().Namespace;

                pageAccess = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(pageAccessKey);

                if (pageAccess != null)
                    hasPageAccess = pageAccess.HasAccess(Globals.LoggedPersonnel) || Enterprise.Controls.Globals.IsConfigure;
              
                page.Visible = hasPageAccess;


                // Iterate through all groups in the RibbonPage
                foreach (RibbonPageGroup pageGroup in page.Groups)
                {
                    hasPageGroupAccess = false;

                    bool IsPageGroupVisible = false;

                    bool IsGroupVisible = false;

                    pageGroup.Visible = hasPageAccess;

                    if (!hasPageAccess)
                    {

                        pageGroupAccessKey = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

                        pageGroupAccessKey.ItemName = pageGroup.Name;

                        pageGroupAccessKey.Namespace = form.GetType().Namespace;

                        pageGroupAccess = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(pageGroupAccessKey);
                    
                        if (pageGroupAccess != null)
                        {
                            hasPageGroupAccess = pageGroupAccess.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel) || Enterprise.Controls.Globals.IsConfigure;

                            pageGroup.Visible = hasPageGroupAccess;
                        }
                    }

                    //iterate to each item Links
                    foreach (BarItemLink itemLink in pageGroup.ItemLinks)
                    {

                        itemLink.Item.Visibility = BarItemVisibility.Always;
                        itemLink.Item.Enabled = false;
                       

                        if (hasPageGroupAccess)
                        {
                           itemLink.Item.Enabled = true;
                            //foreach (BarItemLink barItem in itemLink.Item.Links..Distinct.ItemLinks)
                            //{
                            //    barItem.Item.Visibility = BarItemVisibility.Always;
                            //    barItem.Item.Enabled = true;
                            //}
                        }
                        else
                        {
                            itemLink.Item.Enabled = false;

                            itemAccessKey = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

                            itemAccessKey.ItemName = itemLink.Item.Name;

                            itemAccessKey.Namespace = form.GetType().Namespace;

                            itemAccess = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(itemAccessKey);

                            if (itemAccess != null)
                            {
                                hasItemAccess = itemAccess.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel) || Enterprise.Controls.Globals.IsConfigure;

                                if (!hasItemAccess)
                                {
                                    personalAccessKey = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                                    personalAccessKey.ItemName = itemLink.Item.Name;
                                    personalAccessKey.Namespace = form.GetType().Namespace;
                                    personalAccessKey.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                    personalAccess = Enterprise.Controls.Globals.PermissionDetails.Lookup(personalAccessKey) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;



                                    //if item is defined
                                    if (personalAccess != null)
                                    {
                                        hasItemAccess = true;

                                        if (personalAccess.Enabled != null)
                                            itemLink.Item.Enabled = Convert.ToBoolean(personalAccess.Enabled);

                                        if (personalAccess.Visible != null)
                                        {
                                            if (Convert.ToBoolean(personalAccess.Visible))
                                            {
                                                itemLink.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                //  if (pageGroup != null)
                                                //      pageGroup.Visible = true;
                                            }
                                            else
                                            {
                                                if (!Enterprise.Controls.Globals.IsConfigure)
                                                {
                                                    itemLink.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                    AppendToItemsMenu(itemLink.Item.Caption + "-" + itemLink.Item.GetType().ToString(), itemLink.Item.Name);
                                                    hiddenItems.Add(itemLink.Item);
                                                }

                                                //if isConfiguration
                                                else
                                                {
                                                    itemLink.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                    itemLink.Item.Enabled = false;
                                                    AppendToItemsMenu(itemLink.Item.Caption + "-" + itemLink.Item.GetType().ToString(), itemLink.Item.Name);
                                                    hiddenItems.Add(itemLink.Item);
                                                }
                                            }
                                        }

                                        if (itemLink.Item.Enabled)
                                        {
                                            pageGroup.Visible = true;
                                            page.Visible = true;
                                        }


                                    }

                                    //if item not defined
                                    else
                                    {
                                        if (pageGroupAccess != null)
                                        {
                                            //bool hasPageGroupAccess = pageGroupAccess.HasAccess(Globals.LoggedPersonnel);
                                            if (!Enterprise.Controls.Globals.IsConfigure)
                                            {
                                                if (!hasPageGroupAccess)
                                                {
                                                    itemLink.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                    itemLink.Item.Enabled = false;
                                                }
                                                else
                                                {
                                                    itemLink.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                                    if (pageGroup != null)
                                                        pageGroup.Visible = true;
                                                }
                                            }
                                            else
                                            {
                                                Font font = itemLink.Item.Font;
                                                if (!hasPageGroupAccess)
                                                    itemLink.Item.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                            }
                                        }

                                    }

                                }

                                if (hasItemAccess)
                                {
                                    itemLink.Item.Visibility = BarItemVisibility.Always;

                                    IsPageGroupVisible = true;
                                }
                                else
                                {
                                    itemLink.Item.Visibility = BarItemVisibility.Always;
                                    itemLink.Item.Enabled = false;
                                }

                            }
                            else
                            {
                                if (Enterprise.Controls.Globals.IsConfigure)
                                {
                                    itemLink.Item.Enabled = true;
                                    Font font = itemLink.Item.Font;
                                    itemLink.Item.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));

                                }
                            }
                        }

                        pageGroup.Visible = IsPageGroupVisible || Enterprise.Controls.Globals.IsConfigure;

                        IsPageVisible = pageGroup.Visible;

                    }



                    //    if (hasPageGroupAccess)
                    //    {
                    //        hasPageAccess = true;
                    //        pageGroup.Visible = hasPageGroupAccess;
                    //    }

                }

                if (IsPageVisible || Enterprise.Controls.Globals.IsConfigure)
                    page.Visible = true;
               
            }
        }

        //public static void AppendToItemsMenu(this RibbonControl ribbonControl, ref BarManager barManager, string caption, string itemName)
        //{
        //    if (itemsMenu== null)
        //    {
        //        InitializeContextMenu(ribbonControl, ref barManager);
        //    }
        //    if (caption != null)
        //    {
        //        BarButtonItem itemShow = new BarButtonItem(barManager, caption + "-" + itemName);
        //        itemShow.Name = itemName;
        //        itemShow.ItemClick += itemShow_ItemClick;
        //        bool hasDuplicate = false;

        //        for (int i = 0; i < itemsMenu.ItemLinks.Count; i++)
        //        {
        //            var itm = itemsMenu.ItemLinks[i];

        //            if (itm is BarItemLink)
        //                if (itemsMenu.ItemLinks[i].Item.Name == itemName)
        //                {
        //                    hasDuplicate = true;
        //                    break;
        //                }

        //        }
        //        //foreach (var itm in itemsMenu.ItemLinks)
        //        //{
        //        //    BarItemLink bi = itm as BarItemLink;
        //        //    itemsMenu.
        //        //    //if (bi.Name == itemName )

        //        //}
        //        if (!hasDuplicate)
        //            itemsMenu.AddItems(new DevExpress.XtraBars.BarItem[] { itemShow });
        //    }
        //    else
        //    {

        //    }
        //}

        ////public void AppendToUsersMenu(string Caption, string itemName, bool HasAccess, object barItem)
        ////{
        ////    if (Caption != null)
        ////    {
        ////        BarButtonItem userGrant = new BarButtonItem(barManager, Caption);
        ////        userGrant.Name = itemName;
        ////        userGrant.ButtonStyle = BarButtonStyle.Check;
        ////        userGrant.Tag = barItem;
        ////        if (HasAccess)
        ////            userGrant.Toggle();
        ////        userGrant.ItemClick += userGrant_ItemClick;
        ////        usersMenu.AddItems(new BarItem[]{ userGrant });
        ////    }
        ////    else
        ////    {

        ////    }
        ////}
        ////public static void AppendToRolesMenu(string Caption, string itemName, bool HasAccess, object barItem)
        ////{
        ////    if (Caption != null)
        ////    {
        ////        BarButtonItem roleGrant = new BarButtonItem(barManager, Caption);
        ////        roleGrant.Name = itemName;
        ////        roleGrant.ButtonStyle = BarButtonStyle.Check;
        ////        roleGrant.Tag = barItem;
        ////        if (HasAccess)
        ////            roleGrant.Toggle();
        ////        roleGrant.ItemClick += roleGrant_ItemClick;
        ////        rolesMenu.AddItems(new DevExpress.XtraBars.BarItem[] { roleGrant });
        ////    }
        ////    else
        ////    {

        ////    }
        ////}
        //private static void userGrant_ItemClick(object sender, ItemClickEventArgs e)
        //{
        //    if (e != null)
        //    {
        //        if (e.Link != null)
        //        {
        //            if (e.Link is BarButtonItemLink)
        //            {
        //                BarButtonItemLink item = e.Link as BarButtonItemLink;

        //                // item.Item.Visibility = BarItemVisibility.Never;


        //                // var nm = this.GetType().Namespace;
        //                if (item.Item.Tag != null)
        //                {

        //                    if (item.Item.Tag is BarItemLink)
        //                    {
        //                        BarItemLink itm = item.Item.Tag as BarItemLink;
        //                        var typ = CurrentNamespace;
        //                        bool hasAccess = HasAccess(itm.Item.Name, typ, Convert.ToInt32(e.Link.Item.Name));
        //                        SetPermission(itm.Item.Name, typ, itm.Caption, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);
        //                        if (Enterprise.Controls.Globals.IsConfigure)
        //                        {
        //                            bool isAllowed = false;
        //                            isAllowed = HasAccess(itm.Item.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));
        //                            SetRibbonItem(itm.Item.Name, isAllowed);
        //                        }
        //                    }
        //                    //if (item.Item.Tag is BarToggleSwitchItemLink)
        //                    //{
        //                    //    BarToggleSwitchItemLink itm = item.Item.Tag as BarToggleSwitchItemLink;
        //                    //    var typ = CurrentNamespace;
        //                    //    bool hasAccess = HasAccess(itm.Item.Name, typ, Convert.ToInt32(e.Link.Item.Name));
        //                    //    SetPermission(itm.Item.Name, typ, itm.Caption, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);

        //                    //}
        //                    if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPage)
        //                    {
        //                        DevExpress.XtraBars.Ribbon.RibbonPage itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPage;
        //                        var typ = CurrentNamespace;

        //                        bool hasAccess = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));

        //                        SetPermission(itm.Name, typ, itm.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: !hasAccess, IsEnabled: !hasAccess);

        //                        foreach (RibbonPageGroup pGrp in itm.Groups)
        //                        {
        //                            SetPermission(pGrp.Name, typ, pGrp.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);
        //                            SetRibbonItemPermission(pGrp.Name, !hasAccess, personnelId: Convert.ToInt32(e.Link.Item.Name));
        //                        }

        //                        if (Enterprise.Controls.Globals.IsConfigure)
        //                        {
        //                            bool isAllowed = false;

        //                            // isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
        //                            isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));

        //                            SetRibbonItem(itm.Name, isAllowed);
        //                        }

        //                    }
        //                    if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPageGroup)
        //                    {
        //                        DevExpress.XtraBars.Ribbon.RibbonPageGroup itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPageGroup;

        //                        var typ = CurrentNamespace;
        //                        bool hasAccess = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));

        //                        SetPermission(itm.Name, typ, itm.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: !hasAccess, IsEnabled: !hasAccess);
        //                        SetRibbonItemPermission(itm.Name, !hasAccess, personnelId: Convert.ToInt32(e.Link.Item.Name));
        //                    }
        //                }
        //                // MessageBox.Show(item.Item.Name);
        //            }


        //        }
        //        if (e.Item != null)
        //        {
        //            //var typ = e.Page.GetType().ToString();
        //            //// var nm = this.GetType().Namespace;
        //            //SetPermission(e.Page.Name, typ, e.Page.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);
        //            //e.Page.Visible = false;
        //        }
        //        //if (e.PageGroup != null && e.HitTest == RibbonHitTest.PageGroupCaption)
        //        //{
        //        //    var typ = e.PageGroup.GetType().ToString();
        //        //    // var nm = this.GetType().Namespace;
        //        //    SetPermission(e.PageGroup.Name, typ, e.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

        //        //    e.PageGroup.Visible = false;
        //        //}
        //    }
        //}

        //private static void roleGrant_ItemClick(object sender, ItemClickEventArgs e)
        //{
        //    if (e != null)
        //    {
        //        if (e.Link != null)
        //        {
        //            if (e.Link is BarButtonItemLink)
        //            {
        //                BarButtonItemLink item = e.Link as BarButtonItemLink;

        //                if (item.Item.Tag != null)
        //                {
        //                    if (item.Item.Tag is BarItemLink)
        //                    {
        //                        BarItemLink itm = item.Item.Tag as BarItemLink;
        //                        var typ = CurrentNamespace;
        //                        bool hasAccess = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Item.Name, typ);
        //                        SetPermission(accessRoleId: Convert.ToInt32(e.Link.Item.Name), itm.Item.Name, typ, itm.Caption, IsVisible: true, IsEnabled: !hasAccess);
        //                        if (Enterprise.Controls.Globals.IsConfigure)
        //                        {
        //                            bool isAllowed = false;
        //                            if (Controls.Globals.LoggedPersonnel.AccessRoleId != null)
        //                                isAllowed = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Item.Name, typ);
        //                            SetRibbonItem(itm.Item.Name, isAllowed);
        //                        }
        //                    }

        //                    if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPage)
        //                    {
        //                        DevExpress.XtraBars.Ribbon.RibbonPage itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPage;

        //                        var typ = CurrentNamespace;

        //                        bool hasAccess = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Name, typ);

        //                        SetPermission(Convert.ToInt32(e.Link.Item.Name), itm.Name, typ, caption: itm.Text, IsVisible: !hasAccess, IsEnabled: !hasAccess);
        //                        //foreach (RibbonPageGroup pGrp in itm.Groups)
        //                        //{
        //                        //    //SetPermission(pGrp.Name, typ, pGrp.Text, Convert.ToInt32(e.Link.Item.Name), IsVisible: true, IsEnabled: !hasAccess);
        //                        //    SetPermission(Convert.ToInt32(e.Link.Item.Name), itm.Name, typ, itm.Text, IsVisible: !hasAccess, IsEnabled: !hasAccess);
        //                        //    SetRibbonItemPermission(pGrp.Name, !hasAccess, accessRoleId: Convert.ToInt32(e.Link.Item.Name));
        //                        //}

        //                        if (Enterprise.Controls.Globals.IsConfigure)
        //                        {
        //                            bool isAllowed = false;

        //                            // isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
        //                            isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));

        //                            SetRibbonItem(itm.Name, isAllowed);

        //                        }

        //                    }
        //                    if (item.Item.Tag is DevExpress.XtraBars.Ribbon.RibbonPageGroup)
        //                    {
        //                        DevExpress.XtraBars.Ribbon.RibbonPageGroup itm = item.Item.Tag as DevExpress.XtraBars.Ribbon.RibbonPageGroup;
        //                        var typ = CurrentNamespace;
        //                        //bool hasAccess = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
        //                        bool hasAccess = HasAccess(Convert.ToInt32(e.Link.Item.Name).ToString(), itm.Name, typ);

        //                        SetPermission(Convert.ToInt32(e.Link.Item.Name), itm.Name, typ, caption: itm.Text, IsVisible: !hasAccess, IsEnabled: !hasAccess);
        //                        SetRibbonItemPermission(itm.Name, !hasAccess, accessRoleId: Convert.ToInt32(e.Link.Item.Name));

        //                        if (Enterprise.Controls.Globals.IsConfigure)
        //                        {
        //                            bool isAllowed = false;

        //                            // isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(e.Link.Item.Name));
        //                            isAllowed = HasAccess(itm.Name, typ, Convert.ToInt32(Controls.Globals.LoggedPersonnel.PersonnelId));

        //                            SetRibbonItem(itm.Name, isAllowed);

        //                        }

        //                    }
        //                }
        //                // MessageBox.Show(item.Item.Name);
        //            }


        //        }
        //        if (e.Item != null)
        //        {
        //            //var typ = e.Page.GetType().ToString();
        //            //// var nm = this.GetType().Namespace;
        //            //SetPermission(e.Page.Name, typ, e.Page.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);
        //            //e.Page.Visible = false;
        //        }
        //        //if (e.PageGroup != null && e.HitTest == RibbonHitTest.PageGroupCaption)
        //        //{
        //        //    var typ = e.PageGroup.GetType().ToString();
        //        //    // var nm = this.GetType().Namespace;
        //        //    SetPermission(e.PageGroup.Name, typ, e.PageGroup.Text, Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, IsVisible: false);

        //        //    e.PageGroup.Visible = false;
        //        //}
        //    }
        //}


        //public static void SetRibbonItemPermission(string ItemName, bool isAllowed, int? personnelId = null, int? accessRoleId = null)
        //{

        //    foreach (var item in CurrentRibbon.Items)
        //    {
        //        DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection collection = null;
        //        DevExpress.XtraBars.Ribbon.RibbonPageGroup pageGroup = null;
        //        DevExpress.XtraBars.BarItem barItem = item as DevExpress.XtraBars.BarItem;
        //        if (barItem != null)
        //        {
        //            if (barItem.Links.Count > 0)
        //            {
        //                collection = barItem.Links[0].Links as DevExpress.XtraBars.Ribbon.RibbonPageGroupItemLinkCollection;
        //                if (collection != null)
        //                {
        //                    pageGroup = collection.PageGroup;
        //                    {
        //                        if (pageGroup.Name == ItemName)
        //                        {
        //                            var typ = CurrentNamespace;
        //                            //bool isAllowed = HasAccess(barItem.Name, typ, Convert.ToInt32(personnelId));
        //                            if (personnelId != null)
        //                                SetPermission(barItem.Name, typ, barItem.Caption, Convert.ToInt32(personnelId), IsVisible: true, IsEnabled: isAllowed);
        //                            if (accessRoleId != null)
        //                                SetPermission(accessRoleId: Convert.ToInt32(accessRoleId), barItem.Name, typ, caption: barItem.Caption, IsVisible: true, IsEnabled: isAllowed);


        //                            if (!isAllowed)
        //                            {
        //                                Font font = barItem.Font;
        //                                barItem.ItemAppearance.SetFont(new Font(font, FontStyle.Strikeout));
        //                            }
        //                            else
        //                            {
        //                                Font font = barItem.Font;
        //                                barItem.ItemAppearance.SetFont(new Font(font, FontStyle.Italic));
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //    }
        //}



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
                    ctrl = Types.Generated.XPO.Enterprise.AccessPermissionDetail.Append(controlName, CurrentNamespace, PersonnelId);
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
                //contrl = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.Append(controlName, CurrentNamespace, getType, caption);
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
        /*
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



}

public class RibbonControlIterator
{
    public static void IterateRibbonControl(RibbonControl ribbonControl, string nameSpace)
    {
        if (ribbonControl == null) return;

        foreach (RibbonPage page in ribbonControl.Pages)
        {


            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;

            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

            key.ItemName = page.Name;

            key.Namespace = nameSpace;

            accessPermission = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);



            if (accessPermission != null)
            {
                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                key2.ItemName = page.Name;
                key2.Namespace = nameSpace;
                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                if (ctrl != null)
                {
                    ProcessRibbonPage(page, nameSpace);
                }

            }


        }

        // Second pass: Ensure parent containers are visible if any child is visible
        foreach (RibbonPage page in ribbonControl.Pages)
        {
            UpdateParentVisibility(page);
        }


    }

    private static bool ProcessRibbonPage(RibbonPage page, string nameSpace)
    {
      
        bool hasAllowed = false;
        foreach (RibbonPageGroup group in page.Groups)
        {        
            Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;

            var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

            key.ItemName = page.Name;

            key.Namespace = nameSpace;

            accessPermission = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);

            if (accessPermission != null)
            {
                var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
                key2.ItemName = page.Name;
                key2.Namespace = nameSpace;
                key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

                if (ctrl != null)
                {
                  hasAllowed =   ProcessRibbonPageGroup(group, nameSpace);
                }            

            }
        }

        if (!Enterprise.Controls.Globals.IsConfigure)
        {
            page.Visible = hasAllowed; //|| accessPermission.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel);
        }
        else
        {
            page.Visible = true;
        }
        return hasAllowed;
    }

    private static bool ProcessRibbonPageGroup(RibbonPageGroup group, string nameSpace)
    {
        bool RetValue = false;
        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;

        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();

        key.ItemName = group.Name;

        key.Namespace = nameSpace;

        accessPermission = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);

        if (accessPermission != null)
        {
            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
            key2.ItemName = group.Name;
            key2.Namespace = nameSpace;
            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

            if (ctrl != null)
            {
              //  group.Visible = accessPermission.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel);
                if (ctrl.Enabled != null)
                    group.Enabled = Convert.ToBoolean(ctrl.Enabled);
                if (ctrl.Visible != null)
                    group.Visible = Convert.ToBoolean(ctrl.Visible); 
            }
        }

        foreach (BarItemLink link in group.ItemLinks)
        {
           RetValue = RetValue ? true :  ProcessBarItemLink(link, nameSpace);
        }

        return RetValue;
    }

    private static bool ProcessBarItemLink(BarItemLink link, string nameSpace)
    {
        bool RetValue = false;
        if (link.Item == null) return false;

        if (link.Item is BarSubItem subItem)
        {
            RetValue =  ProcessBarSubItem(subItem, nameSpace);
        }
        else if (link.Item is BarItem barItem)
        {
            RetValue = RetValue ? true : ProcessBarItem(barItem, nameSpace);
        }

        return RetValue;
    }

    private static bool ProcessBarSubItem(BarSubItem subItem, string nameSpace)
    {
        bool RetValue = false;
        foreach (BarItemLink subLink in subItem.ItemLinks)
        {
            RetValue = RetValue ? true : ProcessBarItemLink(subLink, nameSpace);
        }
        return RetValue;
    }

    private static bool ProcessBarItem(BarItem barItem, string nameSpace)
    {
        bool RetValue = false;

        Enterprise.Types.Generated.XPO.Enterprise.AccessPermission accessPermission;
        var key = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.CompositeKeyFieldStruct();
        key.ItemName = barItem.Name;
        key.Namespace = nameSpace;
        accessPermission = Enterprise.Types.Generated.XPO.Enterprise.AccessPermission.GetByKey(key);
        if (accessPermission != null)
        {
            var key2 = new Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail.CompositeKeyFieldStruct();
            key2.ItemName = barItem.Name;
            key2.Namespace = nameSpace;
            key2.PersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
            var ctrl = Enterprise.Controls.Globals.PermissionDetails.Lookup(key2) as Enterprise.Types.Generated.XPO.Enterprise.AccessPermissionDetail;

            if (ctrl != null)
            {
                if (ctrl.Enabled != null)
                    barItem.Enabled = Convert.ToBoolean(ctrl.Enabled);

                if (ctrl.Visible != null)
                {
                    if (Convert.ToBoolean(ctrl.Visible))
                    {
                        barItem.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                        //  if (pageGroup != null)
                        //      pageGroup.Visible = true;
                    }
                    else
                    {
                        if (!Enterprise.Controls.Globals.IsConfigure)
                        {
                            barItem.Enabled = accessPermission.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel);
                            if (barItem.Enabled)
                            {
                                barItem.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                AppendToItemsMenu(barItem.Caption + "-" + barItem.GetType().ToString(), barItem.Name);
                                hiddenItems.Add(barItem);
                            }
                            barItem.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                            //if (pageGroup != null)
                            //    pageGroup.Visible = false;
                        }
                        else
                        {
                            barItem.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                            barItem.Enabled = accessPermission.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel);
                            AppendToItemsMenu(barItem.Caption + "-" + barItem.GetType().ToString(), barItem.Name);
                            // hiddenItems.Add(item);
                        }
                    }
                }
            }
            else
            {
                if (!Enterprise.Controls.Globals.IsConfigure)
                {
                    barItem.Enabled = accessPermission.HasAccess(Enterprise.Controls.Globals.LoggedPersonnel);
                    if (!barItem.Enabled)
                    {
                        barItem.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                        AppendToItemsMenu(barItem.Caption + "-" + barItem.GetType().ToString(), barItem.Name);
                        hiddenItems.Add(barItem);
                    }
                    //if (pageGroup != null)
                    //    pageGroup.Visible = false;
                }
                else
                {
                    barItem.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    barItem.Enabled = true;
                    AppendToItemsMenu(barItem.Caption + "-" + barItem.GetType().ToString(), barItem.Name);
                    // hiddenItems.Add(item);
                }
            }

         

        }
        if (barItem.Visibility == DevExpress.XtraBars.BarItemVisibility.Always && barItem.Enabled)
        {
            RetValue = true;
        }
        return RetValue;
    }


    private static bool IsItemOrAnyChildVisible(BarItem item)
    {
        if (item.Visibility == BarItemVisibility.Always)
            return true;

        if (item is BarSubItem subItem)
        {
            foreach (BarItemLink subLink in subItem.ItemLinks)
            {
                if (IsItemOrAnyChildVisible(subLink.Item))
                    return true;
            }
        }

        return false;
    }

    private static void UpdateSubItemVisibility(BarItem item)
    {
        if (item is BarSubItem subItem)
        {
            // Check if any child item is visible
            bool hasVisibleChild = false;

            foreach (BarItemLink subLink in subItem.ItemLinks)
            {
                if (IsItemOrAnyChildVisible(subLink.Item))
                {
                    hasVisibleChild = true;
                    break;
                }
            }

            // Set subitem visibility based on child items
            subItem.Visibility = hasVisibleChild ?
                BarItemVisibility.Always : BarItemVisibility.Never;

            // Recursively update visibility for nested subitems
            foreach (BarItemLink subLink in subItem.ItemLinks)
            {
                UpdateSubItemVisibility(subLink.Item);
            }
        }
    }

    private static void UpdateParentVisibility(RibbonPage page)
    {
        foreach (RibbonPageGroup group in page.Groups)
        {
            // Check if any item in the group is visible
            bool hasVisibleItem = false;

            foreach (BarItemLink link in group.ItemLinks)
            {
                if (IsItemOrAnyChildVisible(link.Item))
                {
                    hasVisibleItem = true;
                    break;
                }
            }

            // Set group visibility based on child items
            group.Visible = hasVisibleItem;

            // Process BarSubItems in this group
            foreach (BarItemLink link in group.ItemLinks)
            {
                UpdateSubItemVisibility(link.Item);
            }
        }
    }


}

