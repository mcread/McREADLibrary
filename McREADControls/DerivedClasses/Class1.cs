using DevExpress.Utils;
using DevExpress.Utils.Serializing;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.DerivedClasses
{
    public class McLayoutControlItem : LayoutControlItem
    {
        public override string TypeName { get { return "McLayoutControlItem"; } }
        string linkCore;

        public McLayoutControlItem()
        { }

        public override Control Control
        {
            get { return base.Control; }
            set
            {
                base.Control = value;
                if (Control != null)
                    SetControlAppearance();
            }
        }
        private void SetControlAppearance()
        {
            Control.BackColor = _controlAppearance.BackColor;
            Control.ForeColor = _controlAppearance.ForeColor;
            Control.Font = _controlAppearance.Font;
        }
        AppearanceObject _controlAppearance = new AppearanceObject();
        [XtraSerializableProperty(XtraSerializationVisibility.Content)]
        public AppearanceObject controlAppearance
        {
            get
            {
                if (Owner.IsDeserializing)
                    return _controlAppearance;
                else
                    return (Control as LabelControl).Appearance;
            }
            set { SetControlAppearance(); }
        }
    }


    // The custom 'fixed' item.
    public class McFixedLabelItem : LayoutControlItem, IFixedLayoutControlItem
    {
        // Must return the name of the item's type
        public override string TypeName { get { return "MyFixedLabelItem"; } }
        string linkCore;
        Control controlCore = null;

        public string Link
        {
            get { return linkCore; }
            set
            {
                if (Link == value) return;
                this.linkCore = value;
                OnLinkChanged();
            }
        }
        void label_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //...
        }
        public override string Text
        {
            get { return Link; }
            set { Link = value; }
        }
        // This method is called when the Link property is changed.
        // It assigns the new link to the embedded LinkLabel control.
        protected void OnLinkChanged()
        {
            controlCore.Text = Link;
        }

        // Initialize the item.
        void IFixedLayoutControlItem.OnInitialize()
        {
            this.linkCore = "www.devexpress.com";
            OnLinkChanged();
            TextVisible = false;
        }
        // Create and return the item's control.
        Control IFixedLayoutControlItem.OnCreateControl()
        {
            this.controlCore = new LinkLabel();
            ((LinkLabel)controlCore).LinkClicked += label_LinkClicked;
            return controlCore;
        }
        // Destroy the item's control.
        void IFixedLayoutControlItem.OnDestroy()
        {
            if (controlCore != null)
            {
                ((LinkLabel)controlCore).LinkClicked -= label_LinkClicked;
                controlCore.Dispose();
                controlCore = null;
            }
        }
        string IFixedLayoutControlItem.CustomizationName { get { return "DevExpress Link"; } }
        Image IFixedLayoutControlItem.CustomizationImage { get { return null; } }
        bool IFixedLayoutControlItem.AllowChangeTextLocation { get { return false; } }
        bool IFixedLayoutControlItem.AllowChangeTextVisibility { get { return false; } }
        bool IFixedLayoutControlItem.AllowClipText { get { return false; } }
        ILayoutControl IFixedLayoutControlItem.Owner { get { return base.Owner; } set { base.Owner = value; } }
    }

    // Specifies which properties to display in the Property Grid
    public class McFixedLabelPropertiesWrapper : BasePropertyGridObjectWrapper
    {
        protected McFixedLabelItem Label { get { return WrappedObject as McFixedLabelItem; } }
        [Description("The link's text")]
        public string Link { get { return Label.Link; } set { Label.Link = value; } }
        public override BasePropertyGridObjectWrapper Clone()
        {
            return new McFixedLabelPropertiesWrapper();
        }
    }
}
