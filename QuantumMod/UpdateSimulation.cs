using System.Collections.Generic;
using HarmonyLib;
using Il2CppQuantum;
using Il2CppQuantum.Core;
using AfuSandbox.Custom;

namespace AfuSandbox;

public partial class Sandbox
{
    internal static HashSet<QuantumMod> QuantumMods = [];

    public override void OnLateInitializeMelon()
    {
        CustomManager.AddStorageComponent<FoamBlob>(FoamBlob.SIZE);
        
        CustomManager.Build();

        foreach (var mod in RegisteredMelons)
            if (mod is QuantumMod qMod)
                QuantumMods.Add(qMod);
    }

    [HarmonyPatch(typeof(FrameContext), nameof(FrameContext.OnFrameSimulationBegin))]
    private partial class Simulation
    {
        internal static AllEntityRefs All = new();

        public static void Postfix(FrameBase f)
        {
            if (f.TryCast<Frame>() is not Frame frame) return;

            All.eRefs.Clear();
            f.GetAllEntityRefs(All.eRefs);

            foreach (var mod in QuantumMods)
                mod.Simulate(frame, All);
        }
    }
}

public class AllEntityRefs {
    public Il2CppSystem.Collections.Generic.List<EntityRef> eRefs = new();

    public Il2CppSystem.Collections.Generic.List<EntityRef> Iter() => eRefs;
}
