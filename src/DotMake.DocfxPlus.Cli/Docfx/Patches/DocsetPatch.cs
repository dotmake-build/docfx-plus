using System;
using System.Reflection;
using HarmonyLib;
// ReSharper disable InconsistentNaming

namespace DotMake.DocfxPlus.Cli.Docfx.Patches
{
    internal static class DocsetPatch
    {
        public static Type Type = PatchAssemblies.DocfxApp.GetType("Docfx.Docset", true);

        [HarmonyPatch]
        internal static class GetConfig
        {
            public static MethodBase TargetMethod() => AccessTools.Method(Type, nameof(GetConfig));

            internal static void Postfix(ref object __result, string configFile)
            {
                //Console.WriteLine($"{ExecutableInfo.AssemblyInfo.Product}: {nameof(ConvertConfig)} Prefix is run!");
                Docset.GetConfig(__result);
            }
        }
    }
}
