using System.IO;
using Docfx.Dotnet;

namespace DotMake.DocfxPlus.Cli.Docfx;

internal static class RunMetadata
{
    internal static void Exec(object config, DotnetApiOptions options, string configDirectory, ref string outputDirectory)
    {
        //Fix: Non-qualified Output argument should be relative to configDirectory
        if (!string.IsNullOrEmpty(outputDirectory)
            && !Path.IsPathFullyQualified(outputDirectory))
        {
            var baseDirectory = Path.GetFullPath(string.IsNullOrEmpty(configDirectory) ? Directory.GetCurrentDirectory() : configDirectory);
            outputDirectory = Path.GetFullPath(outputDirectory, baseDirectory);
        }
    }
}
