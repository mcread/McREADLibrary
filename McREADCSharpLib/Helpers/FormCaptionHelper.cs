using DevExpress.XtraBars;
using DevExpress.XtraRichEdit.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace McREAD.Utilities.Helpers
{
    [Serializable]
    public class FormCaptionEntry0
    {
        public string Title { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsDefault { get; set; }
        public string Description { get; set; }
    }

    public class FormCaptionManager0
    {
        private string XML_FILE_NAME = "FormCaptions";
        private List<FormCaptionEntry0> _captions = new List<FormCaptionEntry0>();
        private string _currentCaption;

        public List<FormCaptionEntry0> Captions => _captions;
        public string CurrentCaption => _currentCaption;
        public Form thisForm = null;
        public FormCaptionManager0(Form form)
        {
            thisForm = form;
            LoadFormCaptions();
        }

        public void AddCaption(string title, string description = "")
        {
            var entry = new FormCaptionEntry0
            {
                Title = title,
                DateCreated = DateTime.Now,
                IsDefault = _captions.Count == 0, // First one becomes default
                Description = description
            };

            _captions.Add(entry);
            SaveFormCaptions();
        }

        public void SetCurrentCaption(string title)
        {
            _currentCaption = title;
        }

        public void SetDefaultCaption(string title)
        {
            foreach (var caption in _captions)
            {
                caption.IsDefault = (caption.Title == title);
            }
            SaveFormCaptions();
        }

        public void DeleteCaption(string title)
        {
            var captionToRemove = _captions.FirstOrDefault(c => c.Title == title);
            if (captionToRemove != null)
            {
                _captions.Remove(captionToRemove);

                // If we removed the default, make another one default
                if (captionToRemove.IsDefault && _captions.Count > 0)
                {
                    _captions[0].IsDefault = true;
                }

                SaveFormCaptions();
            }
        }


        public void LoadFormCaptions(string filePath = null)
        {
            this.Captions.Clear();

            XmlDocument xDoc = null;
            if (filePath != null)
            {
                xDoc = McREAD.Utilities.CFunctions.LoadXML(filePath);
            }
            else
            {
                xDoc = McREAD.Utilities.CFunctions.LoadXML(thisForm.Name);
            }
            if (xDoc != null && xDoc.HasChildNodes)
            {
                string currentTitle = "";

                foreach (XmlNode entry in xDoc.DocumentElement.ChildNodes)
                {
                    if (entry.Name == "FormCaption")
                    {
                        var captionEntry = new FormCaptionEntry0
                        {
                            Title = entry.Attributes["Title"]?.InnerText ?? "",
                            DateCreated = DateTime.Parse(entry.Attributes["DateCreated"]?.InnerText ?? DateTime.Now.ToString()),
                            IsDefault = bool.Parse(entry.Attributes["IsDefault"]?.InnerText ?? "false"),
                            Description = entry.Attributes["Description"]?.InnerText ?? ""
                        };

                        this.Captions.Add(captionEntry);
                    }
                    else if (entry.Name == "CurrentSelection")
                    {
                        currentTitle = entry.Attributes["Title"]?.InnerText ?? "";
                    }
                }

                // Set current caption
                if (!string.IsNullOrEmpty(currentTitle))
                {
                    thisForm.Text = currentTitle;
                    this.SetCurrentCaption(currentTitle);
                }
                else if (this.Captions.Count > 0)
                {
                    // Use default if no current selection
                    var defaultCaption = this.Captions.FirstOrDefault(c => c.IsDefault) ?? this.Captions[0];
                    thisForm.Text = defaultCaption.Title;
                    this.SetCurrentCaption(defaultCaption.Title);
                }
            }
        }


        public void SaveFormCaptions()
        {
            XmlDocument doc = new XmlDocument();
            XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            doc.InsertBefore(xmlDeclaration, doc.DocumentElement);

            XmlElement rootEl = doc.CreateElement(string.Empty, "FormCaptions", string.Empty);

            // Save all captions
            foreach (var captionEntry in this.Captions)
            {
                XmlElement captionEl = doc.CreateElement(string.Empty, "FormCaption", string.Empty);
                captionEl.SetAttribute("Title", captionEntry.Title);
                captionEl.SetAttribute("DateCreated", captionEntry.DateCreated.ToString("yyyy-MM-dd HH:mm:ss"));
                captionEl.SetAttribute("IsDefault", captionEntry.IsDefault.ToString());
                captionEl.SetAttribute("Description", captionEntry.Description ?? "");

                rootEl.AppendChild(captionEl);
            }

            // Save current selection
            XmlElement currentEl = doc.CreateElement(string.Empty, "CurrentSelection", string.Empty);
            currentEl.SetAttribute("Title", thisForm.Text);
            rootEl.AppendChild(currentEl);

            doc.AppendChild(rootEl);

            McREAD.Utilities.CFunctions.SaveXML(doc, thisForm.Name);
        }




    }


    [Serializable]
    public class FormCaptionEntry
    {
        public string Title { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsDefault { get; set; }
        public string Description { get; set; }

        // For displaying in DevExpress controls
        public override string ToString()
        {
            return Title;
        }
    }

    public class FormCaptionManager
    {
        private const string XML_FILE_NAME = "FormCaptions";
        private List<FormCaptionEntry0> _captions = new List<FormCaptionEntry0>();
        private string _currentCaption;

        public List<FormCaptionEntry0> Captions => _captions;
        public string CurrentCaption => _currentCaption;

        // For DevExpress data binding
        public BindingList<FormCaptionEntry0> CaptionsBindingList { get; private set; }

        public Form thisForm;
        public FormCaptionManager(Form form)
        {
            thisForm = form;
            CaptionsBindingList = new BindingList<FormCaptionEntry0>();
            LoadCaptions();     
        }

        public void AddCaption(string title, string description = "")
        {
            var entry = new FormCaptionEntry0
            {
                Title = title,
                DateCreated = DateTime.Now,
                IsDefault = _captions.Count == 0,
                Description = description
            };

            _captions.Add(entry);
            CaptionsBindingList.Add(entry);
            SaveCaptions();
        }

        public void SetCurrentCaption(string title)
        {
            _currentCaption = title;
        }

        public void SetDefaultCaption(string title)
        {
            foreach (var caption in _captions)
            {
                caption.IsDefault = (caption.Title == title);
            }

            // Update binding list
            CaptionsBindingList.ResetBindings();
            SaveCaptions();
        }

        public void DeleteCaption(string title)
        {
            var captionToRemove = _captions.FirstOrDefault(c => c.Title == title);
            if (captionToRemove != null)
            {
                _captions.Remove(captionToRemove);
                CaptionsBindingList.Remove(captionToRemove);

                if (captionToRemove.IsDefault && _captions.Count > 0)
                {
                    _captions[0].IsDefault = true;
                    CaptionsBindingList.ResetBindings();
                }

                SaveCaptions();
            }
        }

        public void LoadCaptions()
        {
            this.Captions.Clear();

            XmlDocument xDoc = McREAD.Utilities.CFunctions.LoadXML(thisForm.Name);
            if (xDoc != null && xDoc.HasChildNodes)
            {
                string currentTitle = "";

                foreach (XmlNode entry in xDoc.DocumentElement.ChildNodes)
                {
                    if (entry.Name == "FormCaption")
                    {
                        var captionEntry = new FormCaptionEntry0
                        {
                            Title = entry.Attributes["Title"]?.InnerText ?? "",
                            DateCreated = DateTime.Parse(entry.Attributes["DateCreated"]?.InnerText ?? DateTime.Now.ToString()),
                            IsDefault = bool.Parse(entry.Attributes["IsDefault"]?.InnerText ?? "false"),
                            Description = entry.Attributes["Description"]?.InnerText ?? ""
                        };

                        this.Captions.Add(captionEntry);
                    }
                    else if (entry.Name == "CurrentSelection")
                    {
                        currentTitle = entry.Attributes["Title"]?.InnerText ?? "";
                    }
                }

                // Set current caption
                if (!string.IsNullOrEmpty(currentTitle))
                {
                    thisForm.Text = currentTitle;
                    this.SetCurrentCaption(currentTitle);
                }
                else if (this.Captions.Count > 0)
                {
                    // Use default if no current selection
                    var defaultCaption = this.Captions.FirstOrDefault(c => c.IsDefault) ?? this.Captions[0];
                    thisForm.Text = defaultCaption.Title;
                    this.SetCurrentCaption(defaultCaption.Title);
                }
            }
            CaptionsBindingList.Clear();
            foreach (var caption in _captions)
            {
                CaptionsBindingList.Add(caption);
            }
        }

        private Image GetCaptionImage(FormCaptionEntry caption)
        {
            if (caption.IsDefault)
                return DevExpress.Images.ImageResourceCache.Default.GetImage("images/state/priority-default_16x16.png");
            else if (caption.Title == thisForm.Text)
                return DevExpress.Images.ImageResourceCache.Default.GetImage("images/state/check_16x16.png");
            else
                return DevExpress.Images.ImageResourceCache.Default.GetImage("images/business objects/bo_user_16x16.png");
        }
        private void BtnChangeCaption_ItemClick(object sender, ItemClickEventArgs e)
        {
           // ChangeCaption();
        }

     

        public void SaveCaptions()
        {
            XmlDocument doc = new XmlDocument();
            XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            doc.InsertBefore(xmlDeclaration, doc.DocumentElement);

            XmlElement rootEl = doc.CreateElement(string.Empty, "FormCaptions", string.Empty);

            // Save all captions
            foreach (var captionEntry in this.Captions)
            {
                XmlElement captionEl = doc.CreateElement(string.Empty, "FormCaption", string.Empty);
                captionEl.SetAttribute("Title", captionEntry.Title);
                captionEl.SetAttribute("DateCreated", captionEntry.DateCreated.ToString("yyyy-MM-dd HH:mm:ss"));
                captionEl.SetAttribute("IsDefault", captionEntry.IsDefault.ToString());
                captionEl.SetAttribute("Description", captionEntry.Description ?? "");

                rootEl.AppendChild(captionEl);
            }

            // Save current selection
            XmlElement currentEl = doc.CreateElement(string.Empty, "CurrentSelection", string.Empty);
            currentEl.SetAttribute("Title", thisForm.Text);
            rootEl.AppendChild(currentEl);

            doc.AppendChild(rootEl);

            McREAD.Utilities.CFunctions.SaveXML(doc, thisForm.Name);
        }



    }
}
