// CLAUDE: VsConnection.cs
// Locates a running VS instance by enumerating the Windows Running Object Table (ROT).
// COM objects in the ROT are identified by display names like "!VisualStudio.DTE.18.0:12345".
// The returned DTE2 object is a live COM proxy — do not cache it across disconnects.
// All access to the returned DTE2 must happen on an STA thread (see VsDebugger.cs).

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using EnvDTE;
using EnvDTE80;
using SydneyDebugMcp.Config;

namespace SydneyDebugMcp.EnvDte;

/// <summary>
/// Locates a running Visual Studio instance that has the Sydney solution loaded
/// by enumerating the Windows Running Object Table (ROT).
/// </summary>
internal static class VsConnection
{
    /// <summary>
    /// Returns the DTE2 object for the VS instance that has the Sydney solution open.
    /// Throws if no matching instance is found.
    /// </summary>
    public static DTE2 FindSydneyInstance()
    {
        var instances = GetAllVsInstances();

        if (instances.Count == 0)
            throw new InvalidOperationException(
                "No running Visual Studio instances found. Open Sydney in Visual Studio first.");

        var match = instances.FirstOrDefault(dte =>
            dte.Solution?.FullName?.Contains(SydneyConfig.SolutionFileName, StringComparison.OrdinalIgnoreCase)
            ?? false);

        if (match is not null)
            return match;

        if (instances.Count == 1)
        {
            Console.Error.WriteLine("[VsConnection] Warning: VS instance found but Sydney solution not " +
                                    "detected. Using it anyway.");
            return instances[0];
        }

        throw new InvalidOperationException(
            $"Multiple VS instances found but none has '{SydneyConfig.SolutionFileName}' loaded.");
    }

    /// <summary>Enumerates all running VS DTE objects from the ROT.</summary>
    public static List<DTE2> GetAllVsInstances()
    {
        var result = new List<DTE2>();
        IRunningObjectTable? rot = null;
        IEnumMoniker? enumMoniker = null;

        try
        {
            GetRunningObjectTable(0, out rot);
            rot.EnumRunning(out enumMoniker);

            var moniker = new IMoniker[1];
            var fetched = new IntPtr();

            while (enumMoniker.Next(1, moniker, fetched) == 0)
            {
                IBindCtx? ctx = null;
                try
                {
                    CreateBindCtx(0, out ctx);
                    moniker[0].GetDisplayName(ctx, null, out string displayName);

                    if (!displayName.StartsWith("!VisualStudio.DTE.", StringComparison.Ordinal))
                        continue;

                    rot.GetObject(moniker[0], out object obj);
                    if (obj is DTE2 dte)
                        result.Add(dte);
                }
                catch { /* skip unreadable entries */ }
                finally
                {
                    if (ctx is not null) Marshal.ReleaseComObject(ctx);
                }
            }
        }
        finally
        {
            if (enumMoniker is not null) Marshal.ReleaseComObject(enumMoniker);
            if (rot is not null)        Marshal.ReleaseComObject(rot);
        }

        return result;
    }

    [DllImport("ole32.dll")]
    private static extern int GetRunningObjectTable(uint reserved, out IRunningObjectTable pprot);

    [DllImport("ole32.dll")]
    private static extern int CreateBindCtx(uint reserved, out IBindCtx ppbc);
}
