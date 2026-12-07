using Il2CppQuantum;
using MelonLoader;

namespace AfuSandbox;

public abstract class QuantumMod : MelonMod
{
    public virtual void Simulate(Frame f, AllEntityRefs eRefs)
    { }

    public unsafe virtual void WriteConfig(void* configPointer)
    { }
}
