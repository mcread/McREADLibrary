using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils.Svg;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgIcons : McREAD.Utilities.xfrmBaseForm
    {

        private ListView listViewIcons;
        private ImageList imageList;
        public Icon SelectedIcon { get; private set; }

        public xdlgIcons()
        {
            InitializeComponent();
            // Initialize components
            this.Text = "Choose an Icon";
            this.Size = new Size(400, 300);

            listViewIcons = new ListView
            {
                View = View.LargeIcon,
                Dock = DockStyle.Fill,
                MultiSelect = false
            };

            imageList = new ImageList { ImageSize = new Size(32, 32) };
            listViewIcons.LargeImageList = imageList;

            // Add event for icon selection
            listViewIcons.ItemActivate += ListViewIcons_ItemActivate;

            this.panelControl0.Controls.Add(listViewIcons);
            LoadSystemIcons();
        }

        private void LoadSystemIcons()
        {
            // Add some standard system icons to the ImageList and ListView
            List<(string Name, Icon Icon)> icons = new List<(string, Icon)>
        {
            ("Application", SystemIcons.Application),
            ("Error", SystemIcons.Error),
            ("Warning", SystemIcons.Warning),
            ("Information", SystemIcons.Information),
            ("Question", SystemIcons.Question),
            ("Shield", SystemIcons.Shield)
        };

            for (int i = 0; i < icons.Count; i++)
            {
                imageList.Images.Add(icons[i].Icon);
                listViewIcons.Items.Add(new ListViewItem(icons[i].Name, i));
            }
        }

        private void ListViewIcons_ItemActivate(object sender, EventArgs e)
        {
            if (listViewIcons.SelectedItems.Count > 0)
            {
                int index = listViewIcons.SelectedItems[0].ImageIndex;
               var SelectedImage = imageList.Images[index] ;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void xdlgIcons_OnAcceptActivatedEvent(object sender, EventArgs e)
        {

        }
    }
}
