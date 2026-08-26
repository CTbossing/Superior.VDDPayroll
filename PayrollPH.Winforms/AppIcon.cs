using System.Drawing;
using System.Reflection;

namespace PayrollPH.Winforms
{
    /// <summary>
    /// Shared application icon (FelyceLogo) used for window title bars / taskbar.
    /// Loaded once from the embedded app.ico resource.
    /// </summary>
    internal static class AppIcon
    {
        public static Icon? Default { get; } = Load();

        private static Icon? Load()
        {
            try
            {
                using var stream = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("app.ico");
                return stream is null ? null : new Icon(stream);
            }
            catch
            {
                return null;
            }
        }
    }
}
