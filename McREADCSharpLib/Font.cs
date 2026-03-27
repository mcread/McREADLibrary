using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities
{
    public partial class CFunctions
    {
        public static void GetFontLarger(object sender, ref Font e)
        {
            float currentFontSize = e.Size;

            currentFontSize += 1.0F;

            Font newFont = e as Font;

            e = new Font(newFont.Name, currentFontSize, newFont.Style, newFont.Unit);
        }

        public static void GetFontSmaller(object sender, ref Font e)
        {
            float currentFontSize = e.Size;

            currentFontSize -= 1.0F;

            Font newFont = e as Font;

            e = new Font(newFont.Name, currentFontSize, newFont.Style, newFont.Unit);
        }

        public static System.Drawing.Color GetRandomPastelColor()
        {
            int min = 150; // Minimum color component value to keep it pastel
            int max = 256; // Maximum color component value

            // Generate random values for R, G, and B components
            int r = new Random().Next(min, max);
            int g = new Random().Next(min, max);
            int b = new Random().Next(min, max);

            // Ensure the components are close to each other to keep the color pastel
            int diff1 = Math.Abs(r - g);
            int diff2 = Math.Abs(g - b);
            int diff3 = Math.Abs(b - r);
            int diffMax = Math.Max(diff1, Math.Max(diff2, diff3));

            // Adjust the color components to be closer to each other
            if (diffMax > 30)
            {
                if (diffMax == diff1)
                {
                    r = (r + g) / 2;
                }
                else if (diffMax == diff2)
                {
                    g = (g + b) / 2;
                }
                else if (diffMax == diff3)
                {
                    b = (b + r) / 2;
                }
            }

            return System.Drawing.Color.FromArgb(r, g, b);
        }
    }
}
