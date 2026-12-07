using System.Runtime.InteropServices;
using Il2CppQuantum;
using Il2CppQuantum.Core;

namespace AfuSandbox.Custom;

public interface IComponent
{
    public IComponent SetID(int id);
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct ComponentHolder()
{
    public ulong Identifier = ulong.MaxValue;
    public fixed ulong eRefbyID[1408 / 16];
}


public static partial class CustomManager
{
    public unsafe static bool TryFindComponent(this FrameBase f, int fakeId, int customId, EntityRef parent, out EntityRef eRef, out void* value)
    {
        var eRefs = new Il2CppSystem.Collections.Generic.List<EntityRef>();
        f.GetAllEntityRefs(eRefs);

        foreach (var r in eRefs)
            if (f.Has(r, fakeId))
            {
                void* p = f.GetPointer(r, fakeId);
                ComponentHolder* id = (ComponentHolder*)p;

                // if (id->CustomId == customId && id->Parent == parent)
                {
                    eRef = r;
                    value = p;
                    return true;
                }
            }
        
        eRef = default;
        value = default;
        return false;
    }

    private unsafe static void WriteID(void* parent, int customId, EntityRef child)
    {
        ((ComponentHolder*)parent)->eRefbyID[customId] = child.Raw;
    }

    public unsafe static EntityRef GetOrCreateRef(this FrameBase f, EntityRef eRef, int customId)
    {
        if (!f.Has(eRef, LargestStorageComponent))
        {
            var p = new ComponentHolder();
            f.Set(eRef, LargestStorageComponent, &p);
        }

        ComponentHolder* compHolder = (ComponentHolder*)f.GetPointer(eRef, LargestStorageComponent);

        EntityRef child = new() {
            Raw = compHolder->eRefbyID[customId],
        };

        if (child.Raw == default)
        {
            child = f.Create();
            compHolder->eRefbyID[customId] = child.Raw;
        }

        return child;
    }

    public unsafe static EntityRef CreateRef(this FrameBase f, EntityRef eRef, int customId)
    {
        if (!f.Has(eRef, LargestStorageComponent))
        {
            var p = new ComponentHolder();
            f.Set(eRef, LargestStorageComponent, &p);
        }

        ComponentHolder* compHolder = (ComponentHolder*)f.GetPointer(eRef, LargestStorageComponent);

        EntityRef child = f.Create();
        compHolder->eRefbyID[customId] = child.Raw;

        return child;
    }

    public unsafe static bool TryGetRef(this FrameBase f, EntityRef eRef, int customId, out EntityRef realEntity)
    {
        realEntity = default;
        if (!f.Has(eRef, LargestStorageComponent)) return false;
        ComponentHolder* compHolder = (ComponentHolder*)f.GetPointer(eRef, LargestStorageComponent);

        if (compHolder->Identifier != ulong.MaxValue) return false;

        EntityRef child = new() {
            Raw = compHolder->eRefbyID[customId],
        };

        if (child.Raw == default) return false;

        realEntity = child;
        return true;
    }


    public unsafe static SetResult CustomSet<T>(this FrameBase f, EntityRef eRef, T value) where T : struct, IComponent
    {
        CustomComponent cC = GetCustomComponent<T>();

        T v = (T)value.SetID(cC.CustomComponentID);

        return f.Set(f.CreateRef(eRef, cC.CustomComponentID), cC.StorageComponentID, &v);
    }

    public unsafe static T CustomGet<T>(this FrameBase f, EntityRef eRef) where T : struct, IComponent
    {
        CustomComponent cC = GetCustomComponent<T>();

        return *(T*)f.GetPointer(f.GetOrCreateRef(eRef, cC.CustomComponentID), cC.StorageComponentID);
    }

    public unsafe static bool CustomTryGet<T>(this FrameBase f, EntityRef eRef, out T value) where T : struct, IComponent
    {
        CustomComponent cC = GetCustomComponent<T>();
        value = default;

        if (!f.TryGetRef(eRef, cC.CustomComponentID, out var realEntity)
         || !f.Has(realEntity, cC.StorageComponentID)
        )   return false;
        
        value = *(T*)f.GetPointer(realEntity, cC.StorageComponentID);
        return true;
    }


    public unsafe static T* CustomGetPointer<T>(this FrameBase f, EntityRef eRef) where T : struct, IComponent
    {
        CustomComponent cC = GetCustomComponent<T>();

        return (T*)f.GetPointer(f.GetOrCreateRef(eRef, cC.CustomComponentID), cC.StorageComponentID);
    }

    public unsafe static bool CustomTryGetPointer<T>(this FrameBase f, EntityRef eRef, out T* value) where T : struct, IComponent
    {
        CustomComponent cC = GetCustomComponent<T>();
        value = default;

        if (!f.TryGetRef(eRef, cC.CustomComponentID, out var realEntity)
         || !f.Has(realEntity, cC.StorageComponentID)
        )   return false;
        
        value = (T*)f.GetPointer(realEntity, cC.StorageComponentID);
        return true;
    }


    public static void CustomRemove<T>(this FrameBase f, EntityRef eRef) where T : struct, IComponent
    {
        CustomComponent cC = GetCustomComponent<T>();

        if (!f.TryGetRef(eRef, cC.CustomComponentID, out var realEntity)) return;

        f.Destroy(realEntity);
    }
}