// Copyright (c) hippieZhou. All rights reserved.

using System.Diagnostics;

namespace WoodenFishApp.Helpers;

public static partial class ProcessInfoHelper
{
    private static readonly FileVersionInfo _fileVersionInfo;
    static ProcessInfoHelper()
    {
        _fileVersionInfo = Process.GetCurrentProcess().MainModule.FileVersionInfo;
    }

    /// <summary>
    /// Returns the version string.
    /// </summary>
    public static string Version => GetVersion()?.ToString();

    /// <summary>
    /// Returns the version string prefixed with 'v'.
    /// </summary>
    public static string VersionWithPrefix => $"v{Version}";

    /// <summary>
    /// Retrieves the product name. If not available, it returns 'Unknown Product'.
    /// </summary>
    public static string ProductName => _fileVersionInfo?.ProductName ?? "Unknown Product";

    /// <summary>
    /// Combines the product name and version into a single string. The version includes a prefix.
    /// </summary>
    public static string ProductNameAndVersion => $"{ProductName} {VersionWithPrefix}";

    /// <summary>
    /// Returns the company name of the publisher. If not available, it defaults to 'Unknown Publisher'.
    /// </summary>
    public static string Publisher => _fileVersionInfo?.CompanyName ?? "Unknown Publisher";

    public static Version GetVersion()
    {
        return new Version(_fileVersionInfo.FileMajorPart, _fileVersionInfo.FileMinorPart, _fileVersionInfo.FileBuildPart, _fileVersionInfo.FilePrivatePart);
    }
}
