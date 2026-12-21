using System;
using System.Reflection;
using System.Threading;
using Docfx;
using HarmonyLib;

namespace DotMake.DocfxPlus.Cli.Docfx.Patches;

internal static class RunBuildPatch
{
    public static Type Type = PatchAssemblies.DocfxApp.GetType("Docfx.RunBuild", true);

    [HarmonyPatch]
    internal static class Exec
    {
        public static MethodBase TargetMethod() => AccessTools.Method(Type, nameof(Exec));

        internal static bool Prefix(object config, BuildOptions options, string configDirectory, ref string outputDirectory, CancellationToken cancellationToken)
        {
            //Console.WriteLine($"{ExecutableInfo.AssemblyInfo.Product}: {nameof(ConvertConfig)} Prefix is run!");
            RunBuild.Exec(config, options, configDirectory, ref outputDirectory, cancellationToken);
            return true; //also run original method
        }
    }
}
