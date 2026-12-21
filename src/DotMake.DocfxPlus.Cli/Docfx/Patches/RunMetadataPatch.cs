using System;
using System.Reflection;
using Docfx.Dotnet;
using HarmonyLib;

namespace DotMake.DocfxPlus.Cli.Docfx.Patches;

internal static class RunMetadataPatch
{
    public static Type Type = PatchAssemblies.DocfxApp.GetType("Docfx.RunMetadata", true);

    [HarmonyPatch]
    internal static class Exec
    {
        public static MethodBase TargetMethod() => AccessTools.Method(Type, nameof(Exec));

        internal static bool Prefix(object config, DotnetApiOptions options, string configDirectory, ref string outputDirectory)
        {
            //Console.WriteLine($"{ExecutableInfo.AssemblyInfo.Product}: {nameof(ConvertConfig)} Prefix is run!");
            RunMetadata.Exec(config, options, configDirectory, ref outputDirectory);
            return true; //also run original method
        }
    }
}
