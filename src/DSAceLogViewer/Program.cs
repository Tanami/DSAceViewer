using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DSAceLogViewer;

internal static class Program
{
    private const uint LoadLibrarySearchUserDirs = 0x00000400;
    private const uint LoadLibrarySearchSystem32 = 0x00000800;

    [STAThread]
    public static int Main()
    {
        // Keep the EXE directory and working directory out of implicit DLL searches.
        if (!SetDefaultDllDirectories(LoadLibrarySearchSystem32 | LoadLibrarySearchUserDirs))
        {
            MessageBoxW(IntPtr.Zero, "Could not configure safe DLL loading.", "DSAce Log Viewer", 0x10);
            return 1;
        }

        return RunViewer();
    }

    // Set the DLL search policy before the JIT touches any WPF types.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunViewer()
    {
        var app = new App();
        app.InitializeComponent();
        return app.Run();
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetDefaultDllDirectories(uint directoryFlags);

    [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int MessageBoxW(IntPtr window, string text, string caption, uint type);
}
