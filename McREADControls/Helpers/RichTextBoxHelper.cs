using System.IO;
using DevExpress.XtraRichEdit;


namespace Enterprise.Controls.Helpers
{
	public class RichTextBoxHelper
	{
        public static string GetHtmlDocument(RichEditControl richTextBox)
        {
            string results;
            using (var memStream = new MemoryStream())
            {
                richTextBox.SaveDocument(memStream, DocumentFormat.Html);
                memStream.Position = 0;
                var sr = new StreamReader(memStream);
                results = sr.ReadToEnd();
            }

            return results;
        }

        public static void LoadHtmlDocument(string html, RichEditControl richTextBox)
        {
            using (var ms = new MemoryStream())
            {
                var sw = new StreamWriter(ms);
                sw.WriteLine(html);
                // The string is currently stored in the 
                // StreamWriters buffer. Flushing the stream will 
                // force the string into the MemoryStream.
                sw.Flush();
                ms.Position = 0;

                richTextBox.LoadDocument(ms, DocumentFormat.Html);
            }
        }
    }
}
