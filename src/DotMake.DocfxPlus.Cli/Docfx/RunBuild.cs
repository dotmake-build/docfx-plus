using System.IO;
using System.Threading;
using Docfx;

namespace DotMake.DocfxPlus.Cli.Docfx;

internal static class RunBuild
{
    internal static void Exec(object config, BuildOptions options, string configDirectory, ref string outputDirectory, CancellationToken cancellationToken)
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
