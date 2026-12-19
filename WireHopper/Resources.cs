using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace WireHopper
{
    /// <summary>
    /// Menu icons, loaded from PNGs embedded as manifest resources.
    /// Replaces the old Resources.resx so icons load on both Windows and macOS.
    /// </summary>
    internal static class Resources
    {
        private static readonly Dictionary<string, Bitmap> Cache = new Dictionary<string, Bitmap>();

        private static Bitmap Load(string name)
        {
            lock (Cache)
            {
                if (Cache.TryGetValue(name, out var cached)) return cached;
                Bitmap bmp = null;
                try
                {
                    using (var stream = typeof(Resources).Assembly.GetManifestResourceStream($"WireHopper.Icons.{name}.png"))
                    {
                        if (stream != null)
                        {
                            // Copy to memory: Bitmap may keep reading the stream lazily.
                            var ms = new MemoryStream();
                            stream.CopyTo(ms);
                            ms.Position = 0;
                            bmp = new Bitmap(ms);
                        }
                    }
                }
                catch
                {
                    bmp = null; // a missing icon should never break the menu
                }
                Cache[name] = bmp;
                return bmp;
            }
        }

        internal static Bitmap AllWires => Load("AllWires");
        internal static Bitmap AutomaticClean => Load("AutomaticClean");
        internal static Bitmap Boolean => Load("Boolean");
        internal static Bitmap Cancel => Load("Cancel");
        internal static Bitmap CleanByLength => Load("CleanByLength");
        internal static Bitmap CleanByParams => Load("CleanByParams");
        internal static Bitmap CleanPreview => Load("CleanPreview");
        internal static Bitmap Color => Load("Color");
        internal static Bitmap CustomLength => Load("CustomLength");
        internal static Bitmap DataSize => Load("DataSize");
        internal static Bitmap Default => Load("Default");
        internal static Bitmap Disconnect => Load("Disconnect");
        internal static Bitmap Faint => Load("Faint");
        internal static Bitmap FilePaths => Load("FilePaths");
        internal static Bitmap Flatten => Load("Flatten");
        internal static Bitmap Geometry => Load("Geometry");
        internal static Bitmap GlobalSettings => Load("GlobalSettings");
        internal static Bitmap Graft => Load("Graft");
        internal static Bitmap Hidden => Load("Hidden");
        internal static Bitmap In => Load("In");
        internal static Bitmap InOut => Load("InOut");
        internal static Bitmap Length => Load("Length");
        internal static Bitmap NamedViews => Load("NamedViews");
        internal static Bitmap Number => Load("Number");
        internal static Bitmap Out => Load("Out");
        internal static Bitmap Remove => Load("Remove");
        internal static Bitmap Reverse => Load("Reverse");
        internal static Bitmap SaveViews => Load("SaveViews");
        internal static Bitmap SelectedWires => Load("SelectedWires");
        internal static Bitmap Simplify => Load("Simplify");
        internal static Bitmap Text => Load("Text");
        internal static Bitmap TraceFlow => Load("TraceFlow");
        internal static Bitmap Tree => Load("Tree");
        internal static Bitmap Undo => Load("Undo");
        internal static Bitmap WireHopper => Load("WireHopper");
    }
}
