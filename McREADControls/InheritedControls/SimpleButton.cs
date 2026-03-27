using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using DevExpress.LookAndFeel;
using System.Text;
using DevExpress.Xpo;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls
{
    public partial class SimpleButton : DevExpress.XtraEditors.SimpleButton
    {
        public SimpleButton()
        {
            InitializeComponent();
        }


        public ButtonAssignment ButtonAssignment
        { get; set; }   
        public decimal Amount
        {
            get;
            set;
        }

        public int? AccountId
        {
            get;
            set;
        }


        public int? PartnerAccountId
        {
            get;
            set;
        }

        public bool IsPartnerAccountSelected
        {
            get;
            set;
        }
           

        public bool IsCredit
        {
            get;
            set;
        }

        public ChartOfAccount Account
        {
            get;
            set;
        }

        int? homePageId;
        private int? _StockInventoryId;
        public int? StockInventoryId
        {
            get
            {
                return _StockInventoryId;
            }
            set
            {
                _StockInventoryId = value;

            }
        }

        public string SerialNumbers
        {
            get;
            set;
        }
        public decimal Quantity
        {
            get;
            set;
        }

        public decimal? UnitPrice
        {
            get;
            set;
        }
  public decimal? UnitCost
        {
            get;
            set;
        }

        public decimal? AverageUnitCost
        {
            get;
            set;
        }

        public decimal? FreightUnitCost
        {
            get;
            set;
        }
        public StockInventory StockInventory
        {
            get;
            set;
        }

        public Stock Stock
        {
            get;
            set;
        }

        public bool IsTakeOUT
        {
            get;
            set;
        }

        public bool IsBackButton
        {
            get;
            set;
        }

        public bool IsOther
        {
            get;
            set;
        }

        public bool IsPageGroup
        {
            get;
            set;
        }

        public int? PageId
        {
            get;
            set;
        }

        public int? StockClassId
        {
            get;
            set;
        }

        public int? StockCategoryId
        {
            get;
            set;
        }
        
        public int? DestinationPageId
        {
            get { return homePageId; }
            set
            {
                homePageId = value;
            }
        }
        

        public void SaveButtonDefs(string instanceName, int pageId)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(pageId));
            if (this.StockInventoryId > 0)
            {
                StockInventory = StockInventory.GetByInventoryId((int)this.StockInventoryId);
                Stock stock = Stock.GetByStockId((int)StockInventory.StockId);
                this.Text = stock.ShortDescription;
                if (stock.Photo != null)
                    this.BackgroundImage = McREAD.Utilities.CFunctions.ConvertToImage(stock.Photo);

                if (btn == null)
                {
                    btn = new ButtonAssignment();
                    btn.CompoundKey1.ButtonName = this.Name;
                    btn.CompoundKey1.InstanceName = instanceName;
                    btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    btn.CompoundKey1.PageId = Convert.ToInt32(pageId);
                }

                btn.StockInventoryId = StockInventory.StockInventoryId;
                btn.StockId = stock.StockId;
                //btn.PageId = this.PageId;
                btn.ShortDescription = stock.ShortDescription;
                if (stock.Photo != null)
                    btn.Image = stock.Photo;
                if (MessageBox.Show("About to Save", "Save Button Definition", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    btn.Save();
                    Globals.ButtonAssignmentsRefresh();
                }
            }

            if (this.AccountId > 0)
            {
                Account = ChartOfAccount.GetByAccountId((int)this.AccountId);
                this.Text = Account.AccountName;


                //ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(pageId));

                if (btn == null)
                {
                    btn = new ButtonAssignment();
                    btn.CompoundKey1.ButtonName = this.Name;
                    btn.CompoundKey1.InstanceName = instanceName;
                    btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    btn.CompoundKey1.PageId = Convert.ToInt32(pageId);
                }

                btn.AccountId = Account.AccountId;
                btn.AccountName = Account.AccountName;
                if (MessageBox.Show("About to Save", "Save Button Definition", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    btn.Save();

                    Globals.ButtonAssignmentsRefresh();

                }
            }

            if (this.IsPageGroup)
            {
                if (btn == null)
                {
                    btn = new ButtonAssignment();
                    btn.CompoundKey1.ButtonName = this.Name;
                    btn.CompoundKey1.InstanceName = instanceName;
                    btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    btn.CompoundKey1.PageId = Convert.ToInt32(pageId);
                }
                btn.IsPageGroup = this.IsPageGroup;
                btn.DestinationPageId = this.DestinationPageId;
                btn.ShortDescription = this.Text;

                btn.Session.BeginTransaction();
                btn.Save();
                btn.Session.CommitTransaction();

                btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName("account00", instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.DestinationPageId));

                if (btn == null)
                {
                    btn = new ButtonAssignment();
                    btn.CompoundKey1.ButtonName = "account00";
                    btn.CompoundKey1.InstanceName = instanceName;
                    btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    btn.CompoundKey1.PageId = Convert.ToInt32(this.DestinationPageId);
                }
                btn.IsPageGroup = this.IsPageGroup;
                btn.DestinationPageId = pageId;// this.DestinationPageId;
                btn.ShortDescription = "Back";// this.Text;

                btn.Session.BeginTransaction();
                btn.Save();
                btn.Session.CommitTransaction();

            }
        }


        public void CopyButtonDefs(string instanceName, int branchId, int pageId)
        {
         
                ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, branchId, Convert.ToInt32(pageId));
                if (this.StockInventoryId > 0)
                {
                    StockInventory = StockInventory.GetByInventoryId((int)this.StockInventoryId);
                    Stock stock = Stock.GetByStockId((int)StockInventory.StockId);
                    this.Text = stock.ShortDescription;
                    if (stock.Photo != null)
                        this.BackgroundImage = McREAD.Utilities.CFunctions.ConvertToImage(stock.Photo);

                    if (btn == null)
                    {
                        btn = new ButtonAssignment();
                        btn.CompoundKey1.ButtonName = this.Name;
                        btn.CompoundKey1.InstanceName = instanceName;
                        btn.CompoundKey1.BranchId = branchId;
                        btn.CompoundKey1.PageId = Convert.ToInt32(pageId);
                    }

                    btn.StockInventoryId = StockInventory.StockInventoryId;
                    btn.StockId = stock.StockId;
                    //btn.PageId = this.PageId;
                    btn.ShortDescription = stock.ShortDescription;
                    if (stock.Photo != null)
                        btn.Image = stock.Photo;
                    if (MessageBox.Show("About to Save", "Save Button Definition", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        btn.Save();
                        Globals.ButtonAssignmentsRefresh();
                    }
                }

                if (this.AccountId > 0)
                {
                    Account = ChartOfAccount.GetByAccountId((int)this.AccountId);
                    this.Text = Account.AccountName;


                    //ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(pageId));

                    if (btn == null)
                    {
                        btn = new ButtonAssignment();
                        btn.CompoundKey1.ButtonName = this.Name;
                        btn.CompoundKey1.InstanceName = instanceName;
                        btn.CompoundKey1.BranchId = branchId;
                        btn.CompoundKey1.PageId = Convert.ToInt32(pageId);
                    }

                    btn.AccountId = Account.AccountId;
                    btn.AccountName = Account.AccountName;

                    btn.Save();

                    //  Globals.ButtonAssignmentsRefresh();

                    // }
                }

                if (this.IsPageGroup)
                {
                    if (btn == null)
                    {
                        btn = new ButtonAssignment();
                        btn.CompoundKey1.ButtonName = this.Name;
                        btn.CompoundKey1.InstanceName = instanceName;
                        btn.CompoundKey1.BranchId = branchId;
                        btn.CompoundKey1.PageId = Convert.ToInt32(pageId);
                    }
                    btn.IsPageGroup = this.IsPageGroup;
                    btn.DestinationPageId = this.DestinationPageId;
                    btn.ShortDescription = this.Text;

                    btn.Session.BeginTransaction();
                    btn.Save();
                    btn.Session.CommitTransaction();

                }
           // }
        }


        public void SaveButtonDefs(int pageId, int stockClassId, string className, string instanceName)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.PageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                btn.CompoundKey1.PageId = Convert.ToInt32(this.PageId);

            }

            btn.ClassName = className;
            btn.StockClassId = stockClassId;
            btn.StockInventoryId = null;
            //btn.PageId = pageId;
            btn.Save();
            Globals.ButtonAssignmentsRefresh();

        }

        public void SetAsOtherStocks(string instanceName, int pageId)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(pageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.PageId = pageId;
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }
            btn.StockInventoryId = 0;
            btn.ShortDescription = "Other Stock";
            btn.AccountId = null;
            btn.Save();
        }
        public void SetAsOtherAccount(string instanceName)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.PageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                btn.CompoundKey1.PageId = Convert.ToInt32(this.PageId);

            }

            btn.StockInventoryId = null;
            btn.AccountName = "Other Account";
            btn.AccountId = 0;
            btn.Save();
        }
        public void LoadButtonDefs(string instanceName, int pageId = 0)
        {
            //ButtonAssignment ButtonAssignment = null;
            //  int? lastPageId = Convert.ToInt32(LastPageId);
            ButtonAssignment = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(pageId));
            if (ButtonAssignment != null)
            {
                // if (btn.PageId > lastPageId)
                //  lastPageId = btn.PageId;

                this.PageId = ButtonAssignment.CompoundKey1.PageId;
                this.DestinationPageId = ButtonAssignment.DestinationPageId;
                this.Text = ButtonAssignment.ShortDescription;
                this.IsPageGroup = ButtonAssignment.IsPageGroup;
                if (ButtonAssignment.IsPageGroup)
                    this.AccountId = null;
                if (ButtonAssignment.StockInventoryId > 0)
                {
                    this.Text = ButtonAssignment.ShortDescription;
                    this.StockInventoryId = ButtonAssignment.StockInventoryId;
                    Stock stock = Stock.GetByStockId(Convert.ToInt32(ButtonAssignment.StockId));
                    if (stock != null)
                    {
                        this.StockInventory = StockInventory.GetByInventoryId((int)this.StockInventoryId);
                        if (this.StockInventory != null)
                            if (this.StockInventory.WarehouseId != Globals.DefaultBranch.WarehouseId)
                            {
                                XPCollection invList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId((int)ButtonAssignment.StockId, (int)Globals.DefaultBranch.WarehouseId, (int)stock.PackageId);
                                if (invList.Count == 1)
                                {
                                    this.StockInventory = invList[0] as StockInventory;
                                    this.StockInventoryId = this.StockInventory.StockInventoryId;
                                }
                                else
                                {
                                    this.StockInventoryId = 0;
                                    this.AccountId = null;
                                    this.Text = "Vacant";
                                }
                            }
                        this.ToolTip = stock.Description;
                    }

                    stock = null;
                    //if (btn.Image != null)
                    //    this.BackgroundImage = McREAD.Utilities.CFunctions.ConvertToImage(btn.Image);
                    //if (btn.HotKey != 0)
                    //    this.HotKey = btn.HotKey;
                }
                if (ButtonAssignment.StockInventoryId == 0 && ButtonAssignment.AccountId == null)
                {
                    this.Text = ButtonAssignment.ShortDescription;
                    this.StockInventoryId = 0;
                    this.AccountId = null;
                }
                if (ButtonAssignment.StockInventoryId == null && ButtonAssignment.AccountId == 0)
                {
                    this.Text = ButtonAssignment.AccountName;
                    this.StockInventoryId = null;
                    this.AccountId = 0;
                }
                if (ButtonAssignment.AccountId > 0)
                {
                    this.Account = ChartOfAccount.GetByAccountId(Convert.ToInt32(ButtonAssignment.AccountId));
                    if (this.Account != null)
                    {
                        this.AccountId = this.Account.AccountId;
                        this.Text = this.Account.AccountName;

                        if (ButtonAssignment.PartnerAccountId != null)
                        {
                            this.PartnerAccountId = ButtonAssignment.PartnerAccountId;
                        }
                        else
                        {
                            this.IsPartnerAccountSelected = false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Account #" + this.AccountId.ToString() + " Does Not Exist")
;
                    }
                }
                if (ButtonAssignment.ButtonForeColor != null)
                {
                    // this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = false;
                    //this.Appearance.BackColor2 = Color.FromArgb((int)btn.ButtonForeColor2);
                    this.Appearance.ForeColor = Color.FromArgb((int)ButtonAssignment.ButtonForeColor);
                    this.Appearance.Options.UseForeColor = true;
                    // this.BackColor = this.ButtonForeColor;
                }
                else
                {
                    // this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = true;
                    //this.Appearance.BackColor2 = Color.FromArgb((int)btn.ButtonForeColor2);
                    // this.Appearance.BackColor = Color.FromArgb((int)btn.ButtonForeColor);
                    this.Appearance.Options.UseForeColor = false;
                    // this.BackColor = this.ButtonForeColor;
                }

                if (ButtonAssignment.ButtonColor != null)
                {
                    // this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = false;
                    //this.Appearance.BackColor2 = Color.FromArgb((int)btn.ButtonColor2);
                    this.Appearance.BackColor = Color.FromArgb((int)ButtonAssignment.ButtonColor);
                    this.Appearance.Options.UseBackColor = true;
                    // this.BackColor = this.ButtonColor;
                }
                else
                {
                    // this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = true;
                    //this.Appearance.BackColor2 = Color.FromArgb((int)btn.ButtonColor2);
                    // this.Appearance.BackColor = Color.FromArgb((int)btn.ButtonColor);
                    this.Appearance.Options.UseBackColor = false;
                    this.BackColor = this.ButtonColor;
                }
                if (ButtonAssignment.ButtonColor2 != null)
                {
                    // this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = false;
                    this.Appearance.BackColor2 = Color.FromArgb((int)ButtonAssignment.ButtonColor2);
                    //this.Appearance.BackColor = Color.FromArgb((int)btn.ButtonColor);
                    this.Appearance.Options.UseBackColor = true;
                    // this.BackColor = this.ButtonColor;
                }


                if (ButtonAssignment.StockClassId != null)
                {
                    if (ButtonAssignment.StockClassId > 0)
                    {
                        this.IsPageGroup = true;
                        this.Text = ButtonAssignment.ClassName;
                        this.PageId = ButtonAssignment.CompoundKey1.PageId;
                        //this.IsBackButton = true;
                        this.StockClassId = ButtonAssignment.StockClassId;
                    }
                }
                else if (ButtonAssignment.StockCategoryId != null)
                    if (ButtonAssignment.StockCategoryId > 0)
                    {
                        this.IsPageGroup = true;
                        this.Text = ButtonAssignment.CategoryName;
                        this.PageId = ButtonAssignment.CompoundKey1.PageId;
                        //this.IsBackButton = true;
                        this.StockCategoryId = ButtonAssignment.StockCategoryId;
                    }
                if (!string.IsNullOrEmpty(ButtonAssignment.FontAsString))
                {
                    // Font font1 = new Font("Arial", 12, FontStyle.Italic);
                    TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
                    // Saving Font object as a string
                    this.Appearance.Font = (Font)converter.ConvertFromString(ButtonAssignment.FontAsString);
                    //// btn.FontAsString = converter.ConvertToString(font);
                    //float currentHeaderSize = font.Size;
                    //float currentRowSize = font.Size;
                    //float currentFocusedRowSize = font.Size;

                    //Font headerFont = font;
                    ////Font rowFont = font;
                    ////Font focusedFont = font;

                    //this.Appearance.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

                }


            }
            else
            {
                this.StockInventoryId = null;
                this.AccountId = null;
                this.Visible = false;
                this.Text = "n/a";
                this.ButtonClear();
                // this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                this.LookAndFeel.UseDefaultLookAndFeel = true;
                //this.Appearance.BackColor2 = Color.FromArgb((int)btn.ButtonColor2);
                // this.Appearance.BackColor = Color.FromArgb((int)btn.ButtonColor);
                this.Appearance.Options.UseBackColor = false;
                this.BackColor = this.ButtonColor;

            }
            if (!Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)AccessRoleAllowed)))
                this.ContextMenuStrip.Enabled = false;

        }

        public AccessRoles AccessRoleAllowed
        {
            get;
            set;
        }
        public bool IsAlreadyAssigned
        {
            get;
            set;
        }



        public void LoadButtonDefs(int? page)
        {
           // ButtonAssignment ButtonAssignment = null;

            ButtonAssignment = Globals.ButtonAssignments.Lookup(this.Name) as ButtonAssignment;
            if (ButtonAssignment != null)
            {
                this.PageId = ButtonAssignment.CompoundKey1.PageId;

                if (ButtonAssignment.StockInventoryId > 0)
                {
                    this.Text = ButtonAssignment.ShortDescription;
                    this.StockInventoryId = ButtonAssignment.StockInventoryId;
                    Stock stock = Stock.GetByStockId(Convert.ToInt32(ButtonAssignment.StockId));
                    if (stock != null)
                    {
                        this.StockInventory = StockInventory.GetByInventoryId((int)this.StockInventoryId);
                        if (this.StockInventory.WarehouseId != Globals.DefaultBranch.WarehouseId)
                        {
                            XPCollection invList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId((int)ButtonAssignment.StockId, (int)Globals.DefaultBranch.WarehouseId, (int)stock.PackageId);
                            if (invList.Count == 1)
                            {
                                this.StockInventory = invList[0] as StockInventory;
                                this.StockInventoryId = this.StockInventory.StockInventoryId;
                            }
                            else
                            {
                                this.StockInventoryId = 0;
                                this.AccountId = null;
                                this.Text = "Vacant";
                            }
                        }
                        this.ToolTip = stock.Description;
                    }

                    stock = null;
                    //if (btn.Image != null)
                    //    this.BackgroundImage = McREAD.Utilities.CFunctions.ConvertToImage(btn.Image);
                    //if (btn.HotKey != 0)
                    //    this.HotKey = btn.HotKey;
                }
                if (ButtonAssignment.StockInventoryId == 0 && ButtonAssignment.AccountId == null)
                {
                    this.Text = ButtonAssignment.ShortDescription;
                    this.StockInventoryId = 0;
                    this.AccountId = null;
                }
                if (ButtonAssignment.StockInventoryId == null && ButtonAssignment.AccountId == 0)
                {
                    this.Text = ButtonAssignment.AccountName;
                    this.StockInventoryId = null;
                    this.AccountId = null;
                }
                if (ButtonAssignment.AccountId > 0)
                {
                    this.Account = ChartOfAccount.GetByAccountId(Convert.ToInt32(ButtonAssignment.AccountId));
                    this.AccountId = this.Account.AccountId;
                    this.Text = this.Account.AccountName;
                }

                if (ButtonAssignment.ButtonForeColor != null)
                {
                    this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = false;
                    //this.Appearance.BackColor2 = Color.FromArgb((int)btn.ButtonForeColor2);
                    this.Appearance.BackColor = Color.FromArgb((int)ButtonAssignment.ButtonForeColor);
                    this.Appearance.Options.UseForeColor = true;
                    // this.BackColor = this.ButtonForeColor;
                }

                if (ButtonAssignment.ButtonColor != null)
                {
                    this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = false;
                    //this.Appearance.BackColor2 = Color.FromArgb((int)btn.ButtonColor2);
                    this.Appearance.BackColor = Color.FromArgb((int)ButtonAssignment.ButtonColor);
                    this.Appearance.Options.UseBackColor = true;
                    // this.BackColor = this.ButtonColor;
                }
                if (ButtonAssignment.ButtonColor2 != null)
                {
                    //  this.LookAndFeel.Style = LookAndFeelStyle.Style3D;
                    this.LookAndFeel.UseDefaultLookAndFeel = false;
                    this.Appearance.BackColor2 = Color.FromArgb((int)ButtonAssignment.ButtonColor2);
                    //this.Appearance.BackColor = Color.FromArgb((int)btn.ButtonColor);
                    this.Appearance.Options.UseBackColor = true;
                    // this.BackColor = this.ButtonColor;
                }
                if (!string.IsNullOrEmpty(ButtonAssignment.FontAsString))
                {
                    // Font font1 = new Font("Arial", 12, FontStyle.Italic);
                    TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
                    // Saving Font object as a string
                    Font font = (Font)converter.ConvertFromString(ButtonAssignment.FontAsString);
                    // btn.FontAsString = converter.ConvertToString(font);
                    // float currentHeaderSize = font.Size;
                    // float currentRowSize = font.Size;
                    // float currentFocusedRowSize = font.Size;

                    // Font headerFont = font;
                    //Font rowFont = font;
                    //Font focusedFont = font;

                    this.Appearance.Font = font; // new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

                }
            }
            else
            {
                this.StockInventoryId = null;
                this.AccountId = null;
            }
            if (Globals.LoggedPersonnel.PersonnelType == 'E')
                this.ContextMenuStrip.Enabled = false;

        }

        public void LoadButtonDefsFromStockInventoryId(int stockInventoryId)
        {
            this.StockInventory = StockInventory.GetByInventoryId(stockInventoryId);
            this.Stock = Stock.GetByStockId(Convert.ToInt32(this.StockInventory.StockId));
            this.Text = this.Stock.ShortDescription;
            this.StockInventoryId = this.StockInventory.StockInventoryId;
            //Stock stock = Stock.GetByStockId(Convert.ToInt32(btn.StockId));
            if (this.Stock != null)
            {
                // this.StockInventory = StockInventory.GetByInventoryId((int)this.StockInventoryId);
                if (this.StockInventory.WarehouseId != Globals.DefaultBranch.WarehouseId)
                {
                    XPCollection invList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId((int)this.StockInventory.StockId, (int)Globals.DefaultBranch.WarehouseId, (int)this.Stock.PackageId);
                    if (invList.Count == 1)
                    {
                        this.StockInventory = invList[0] as StockInventory;
                        this.StockInventoryId = this.StockInventory.StockInventoryId;
                    }
                    else
                    {
                        this.StockInventoryId = 0;
                        this.AccountId = null;
                        this.Text = "Vacant";
                    }
                }
                this.ToolTip = this.Stock.Description;
            }


            //stock = null;

        }

        public void ClearAssignment(string instanceName, int pageId = 0, bool IsAllButtons = false)
        {
            if (pageId == 0)
                pageId = Convert.ToInt32(this.PageId);
            if (IsAllButtons)
            {

                XPCollection btns = ButtonAssignment.GetByPageId(pageId, instanceName, (int)Enterprise.Controls.Globals.DefaultBranch.BranchId);
               if (btns!=null)
                if (btns.Count > 0)
                {
                        //int[] btnA =new int[btns.Count];
                        //for (int i = 0; i <btns.Count; i++)
                        //{
                        //    btnA[i]=((ButtonAssignment)btns[i]).CompoundKey1.
                        //}
                        foreach (ButtonAssignment btna in btns)
                        {
                            //ButtonAssignment bt = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(pageId));

                           // if (btna.IsPageGroup && btna.DestinationPageId > 0)
                           //     this.ClearAssignment(instanceName, (int)btna.DestinationPageId, IsAllButtons: true);
                          //  btna.Delete();
                            //btna.Session.PurgeDeletedObjects();

                        }
                }

            }
            else
            {
                if (MessageBox.Show("About to Clear Assignment", "Clear Button Definition", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(pageId));
                    if (btn != null)
                    {
                        if (btn.IsPageGroup)
                        {
                            this.ClearAssignment(instanceName, (int)btn.DestinationPageId, IsAllButtons: true);
                        }
                        btn.Delete();
                        btn.Session.PurgeDeletedObjects();
                        btn = null;
                        this.ButtonClear();

                    }
                }
            }
        }
        public Keys HotKey
        {
            get;
            set;
        }

        public Color ButtonColor
        {
            get;
            set;
        }
        public bool IsIgnoreCost { get; set; }
      
        public void SetButtonBackColor(Color bcolor ,string instanceName)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.PageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.PageId = Convert.ToInt32(this.PageId);
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Appearance.BackColor = bcolor;
            this.Appearance.Options.UseBackColor = true;
            btn.ButtonColor = bcolor.ToArgb();
            btn.Save();

        }

        public void SetButtonBackColor2(Color bcolor, string instanceName)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.PageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.PageId = Convert.ToInt32(this.PageId);
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }

            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Appearance.BackColor2 = bcolor;
            this.Appearance.Options.UseBackColor = true;

            btn.ButtonColor2 = bcolor.ToArgb();
            btn.Save();

        }

        public void ButtonClear()
        {
            this.StockInventoryId = 0;
            this.Text ="";
            this.StockInventory = null;
            this.Quantity = 0;
            this.AccountId = null;
            this.Account = null;
            this.ToolTip = this.Name;
            this.Amount = 0;
            this.IsAlreadyAssigned = false;
            this.StockClassId = null;
            this.IsBackButton = false;
            this.IsPageGroup = false;
            
            this.Visible = true;
            this.Enabled = true;
            this.ButtonAssignment = null;   
            this.PartnerAccountId = null;
        }
        public void ChangeFont(string InstanceName)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            this.SetFont(fontDlg.Font, InstanceName, fontDlg.Color);
        }
        public void SetFont(Font font, string instanceName, Color fColor)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.PageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.PageId = Convert.ToInt32(this.PageId);
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }

            if (btn != null)
            {
                // Font font1 = new Font("Arial", 12, FontStyle.Italic);
                TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
                // Saving Font object as a string
               // Font font = (Font)converter.ConvertFromString(fontString);
                btn.FontAsString = converter.ConvertToString(font);
                btn.ButtonForeColor = fColor.ToArgb();

                btn.Save();

            }

            float currentHeaderSize = font.Size;
    
            Font headerFont = font;
            Font rowFont = font;
            Font focusedFont = font;

            this.Appearance.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
            this.Appearance.ForeColor = fColor;
            this.Appearance.Options.UseForeColor = true;

   
        }
        public void FontGrowOrShrink(string instanceName, bool IsGrow = true)
        {
            float currentHeaderSize = this.Appearance.Font.Size;
            //float currentRowSize = simpleButton1.Appearance.Row.Font.Size;
            //float currentFocusedRowSize = simpleButton1.Appearance.FocusedRow.Font.Size;

            if (IsGrow)
            {
                //  currentRowSize += 1.0F;
                currentHeaderSize += 1.0F;
                //currentFocusedRowSize += 1.0F;
            }
            else
            {
                //currentRowSize -= 1.0F;
                currentHeaderSize -= 1.0F;
                //currentFocusedRowSize -= 1.0F;
            }

            Font headerFont = this.Appearance.Font;


            this.Appearance.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.PageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.PageId = Convert.ToInt32(this.PageId);
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }
            TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
            // Saving Font object as a string
            // Font font = (Font)converter.ConvertFromString(fontString);
            btn.FontAsString = converter.ConvertToString(this.Appearance.Font);
            btn.Save();


        }


        public void ChangeCaption(string caption, string instanceName)
        {
            ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(this.Name.ToString(), instanceName, Enterprise.Controls.Globals.DefaultBranch.BranchId, Convert.ToInt32(this.PageId));
            if (btn == null)
            {
                btn = new ButtonAssignment();
                btn.CompoundKey1.ButtonName = this.Name;
                btn.CompoundKey1.InstanceName = instanceName;
                btn.CompoundKey1.PageId = Convert.ToInt32(this.PageId);
                btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }

            if (btn != null)
            {
                // Font font1 = new Font("Arial", 12, FontStyle.Italic);
                // TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
                // Saving Font object as a string
                // Font font = (Font)converter.ConvertFromString(fontString);
                btn.ShortDescription = caption;
                //  btn.FontAsString = converter.ConvertToString(font);
                btn.Save();
            }
        }
    }
    //public void FontGrowOrShrink(this Enterprise.Controls.SimpleButton simpleButton1, GridHitInfo hitInfo, bool IsGrow = true)
    //{
    //    if (simpleButton1 is Enterprise.Controls.SimpleButton)
    //    {
    //        float currentHeaderSize = simpleButton1.Appearance.Font.Size;
    //        //float currentRowSize = simpleButton1.Appearance.Row.Font.Size;
    //        //float currentFocusedRowSize = simpleButton1.Appearance.FocusedRow.Font.Size;
    //        //float currentGroupRowSize = simpleButton1.Appearance.GroupRow.Font.Size;


    //        if (IsGrow)
    //        {
    //            //currentRowSize += 1.0F;
    //            currentHeaderSize += 1.0F;
    //            //currentFocusedRowSize += 1.0F;
    //            //currentGroupRowSize += 1.0F;
    //        }
    //        else
    //        {
    //            //currentRowSize -= 1.0F;
    //            currentHeaderSize -= 1.0F;
    //            //currentFocusedRowSize -= 1.0F;
    //            //currentGroupRowSize -= 1.0F;
    //        }

    //        Font headerFont = simpleButton1.Appearance.Font;
    //        //Font rowFont = simpleButton1.Appearance.Row.Font;
    //        //Font focusedRowFont = simpleButton1.Appearance.FocusedRow.Font;
    //        //Font GroupRowFont = simpleButton1.Appearance.GroupRow.Font;

    //        if (hitInfo.InColumnPanel)
    //            simpleButton1.Appearance.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
    //        //if (hitInfo.InRowCell || hitInfo.InRow)
    //        //{
    //        //    simpleButton1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
    //        //    simpleButton1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
    //        //}
    //        //if (hitInfo.InGroupRow)
    //        //    simpleButton1.AppearancePrint.GroupRow.Font = new Font(GroupRowFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

    //    }


    }

