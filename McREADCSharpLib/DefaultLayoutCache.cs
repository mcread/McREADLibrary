using DevExpress.Utils.Serializing;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraLayout;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace McREAD.Utilities
{
    public static class DefaultLayoutCache
    {
        private static readonly Dictionary<string, byte[]> _layouts =  new Dictionary<string, byte[]>();

        public static void Save(string key, Action<Stream> saveAction)
        {
            if (key == string.Empty)
                return;
            if (_layouts.ContainsKey(key))
                return;

            using (var ms = new MemoryStream())
            {
                saveAction(ms);
                _layouts[key] = ms.ToArray();   // store as byte[]
            }
        }
        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(Point pt);

        public static Control GetControlUnderMouse()
        {
            Point screenPoint = Cursor.Position;
            IntPtr hWnd = WindowFromPoint(screenPoint);
            return Control.FromHandle(hWnd);
        }
        public static void Restore(string key, Action<Stream> loadAction)
        {
            if (key == string.Empty)
                return;
            if (!_layouts.TryGetValue(key, out var data))
                return;

            using (var ms = new MemoryStream())
            {
                ms.Write(data, 0, data.Length);
                ms.Position = 0;
                loadAction(ms);
            }
        }


        public static void SaveDefaultLayout<TControl>(this TControl control, string key) where TControl : ISupportXtraSerializer
        {
            DefaultLayoutCache.Save( key, stream => control.SaveLayoutToStream(stream));
        }
        public static void RestoreDefaultLayout<TControl>(this TControl control, string key) where TControl : ISupportXtraSerializer
        {
            DefaultLayoutCache.Restore(key, stream => control.RestoreLayoutFromStream(stream));
        }

        public static void SaveAllDefaultLayouts(this Control control, string strKey)
        {         
            SaveChildDefaultLayout(parentKey: strKey, parent: control);
        }

        public static void RestoreAllDefaultLayouts(this Control control, string strKey) 
        {        

            RestoreChildDefaultLayout(parentKey: strKey, parent: control);

        }

        public static void SaveChildDefaultLayout(string parentKey, Control parent)
        {
            string regKey = parentKey;

            foreach (Control child in parent.Controls)
            {
                string childKey = "";
                if (child.Name != string.Empty)
                    regKey = parentKey + "_" + child.Name;

                if (child is ISupportXtraSerializer)
                {
                    //childKey = regKey + "_" + child.Name;
                    (child as ISupportXtraSerializer).SaveDefaultLayout(regKey);
                }

                if (child is UserControl)
                { }
                else
                    SaveChildDefaultLayout(regKey, child);
            }
        }

        public static void RestoreChildDefaultLayout(string parentKey, Control parent)
        {
            string regKey = parentKey;

            foreach (Control child in parent.Controls)
            {
                string childKey = "";
                if (child.Name != string.Empty)
                    regKey = parentKey + "_" + child.Name;

                if (child is ISupportXtraSerializer)
                {
                    //childKey = regKey + "_" + child.Name;
                    (child as ISupportXtraSerializer).RestoreDefaultLayout(regKey);
                }

                if (child is UserControl)
                { }
                else
                    RestoreChildDefaultLayout(regKey, child);
            }
        }


    }
}
