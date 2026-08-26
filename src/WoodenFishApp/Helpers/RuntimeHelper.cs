// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using Microsoft.WindowsAppSDK;
using Serilog;
using System.Runtime.InteropServices;
using System.Text;
using Windows.ApplicationModel;
using Windows.Storage;
using WoodenFishApp.Options;

namespace WoodenFishApp.Helpers;

public static class RuntimeHelper
{
    public static string WinAppSdkRuntimeDetails => $"{WinAppSdkDetails}, {RuntimeInfoAsString}, {FrameworkDescription}";

    private static string WinAppSdkDetails =>  $"Windows App SDK {Release.Major}.{Release.Minor}";
    private static string RuntimeInfoAsString => $"Windows App Runtime {Microsoft.WindowsAppSDK.Runtime.Version.DotQuadString}";
    private static string FrameworkDescription => RuntimeInformation.FrameworkDescription;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, StringBuilder? packageFullName);

    public static bool IsMSIX
    {
        get
        {
            var length = 0;

            return GetCurrentPackageFullName(ref length, null) != 15700L;
        }
    }

    public static string GetVersionDescription()
    {
        Version version;

        if (IsMSIX)
        {
            var packageVersion = Package.Current.Id.Version;

            version = new(packageVersion.Major, packageVersion.Minor, packageVersion.Build, packageVersion.Revision);
        }
        else
        {
            version = ProcessInfoHelper.GetVersion();
        }

        return $"{"AppDisplayName".GetLocalized()} - {version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
    }

    public static string GetAppDirectory()
    {
        string? localFolder;
        if (IsMSIX)
        {
            localFolder = ApplicationData.Current.LocalFolder.Path;
        }
        else
        {

            var publisher = ProcessInfoHelper.Publisher;
            var product = ProcessInfoHelper.ProductNameAndVersion;

            var appData = Microsoft.Windows.Storage.ApplicationData.GetForUnpackaged(publisher, product);
            return appData.LocalPath;
        }

        return localFolder;
    }

    public static string GetLogDirectory()
    {
        var path = Path.Combine(GetAppTemporaryFolder(), "Logger");
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
        return path;
    }

    private static string GetAppTemporaryFolder()
    {
        string? localFolder;
        if (IsMSIX)
        {
            localFolder = ApplicationData.Current.TemporaryFolder.Path;
        }
        else
        {
            var publisher = ProcessInfoHelper.Publisher;
            var product = ProcessInfoHelper.ProductName;

            var appData = Microsoft.Windows.Storage.ApplicationData.GetForUnpackaged(publisher, product);
            return appData.TemporaryPath;
        }

        return localFolder;
    }

    public static long GetLogDirectorySize(string logBaseDir)
    {
        if (!Directory.Exists(logBaseDir))
        {
            return 0;
        }

        try
        {
            var totalSize = Directory.Exists(logBaseDir)
                ? Directory.EnumerateFiles(logBaseDir, "*", SearchOption.AllDirectories).Sum(file => new FileInfo(file).Length)
                : 0;
            return totalSize;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to compute log directory size.");
            return 0;
        }
    }

}
