using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppQuantum;

namespace AfuSandbox.Custom;

public static partial class CustomManager
{
    public static int LargestStorageComponent { get; internal set; }
    private static readonly List<(Type type, int sizeInBytes)> regCustomComponentsRaw = [];
    private static readonly List<(Type type, int id, int sizeInBytes)> regStorageComponents = [];

    private static readonly Dictionary<Type, CustomComponent> customComponents = [];

    public struct CustomComponent {
        public int CustomComponentID;
        public int StorageComponentID;
    }


    public static bool IsRegistered<T>()
        => customComponents.ContainsKey(typeof(T));

    public static CustomComponent GetCustomComponent<T>()
    {
        var key = typeof(T);

        if (customComponents.ContainsKey(key))
            return customComponents[key];

        throw new Exception("That component has not been registered!");
    }

    public static CustomComponent GetCustomComponent<T>(out Type type)
    {
        var key = typeof(T);
        type = key;

        if (customComponents.ContainsKey(key))
            return customComponents[key];

        throw new Exception("That component has not been registered!");
    }


    internal static void Build()
    {
        customComponents.Clear();
        int customId = 0;

        foreach ((Type type, int sizeInBytes) in regCustomComponentsRaw)
        {
            (int ID, int SIZE) smallestComponent = (int.MaxValue, int.MaxValue);
            int largestComponent = int.MinValue;

            foreach ((var _, int ID, int SIZE) in regStorageComponents)
            {
                if (
                    SIZE > sizeInBytes + 4 &&
                    SIZE < smallestComponent.SIZE
                ) {
                    smallestComponent.ID = ID;
                    smallestComponent.SIZE = SIZE;
                }

                if (SIZE > largestComponent)
                    LargestStorageComponent = ID;
            }

            if (smallestComponent.ID == int.MaxValue)
            {
                Sandbox.Log.Error($"Component type '{type.Name}' is larger than the largest storage component, and cannot be registered");
                continue;
            }
            
            customComponents.Add(type, new CustomComponent { StorageComponentID = smallestComponent.ID, CustomComponentID = customId++ });
            Sandbox.Log.Msg($"Custom component: {type}, {(smallestComponent.ID, customId++)}");
        }
    }


    internal static unsafe bool AddStorageComponent<T>(int sizeInBytes) where T : new()
    {
        var componentType = typeof(T);
        if (!componentType.IsValueType) {
            Sandbox.Log.Error($"Component '{componentType.Name}' is not a value type!");
            return false;
        }

        int componentID = ComponentTypeId.GetComponentIndex(ComponentTypeRef.FromType<T>());
        regStorageComponents.Add((componentType, componentID, sizeInBytes));

        Sandbox.Log.Msg($"Successfully registered storage component! {componentType.Name}, {componentID}");
        return true;
    }

    public static bool RegisterCustomComponent<T>() where T : new()
    {
        var componentType = typeof(T);
        if (!componentType.IsValueType) {
            Sandbox.Log.Error($"Attempted registry of '{componentType.Name}', which is not a struct!");
            return false;
        }

        regCustomComponentsRaw.Add((componentType, Marshal.SizeOf<T>()));

        return true;
    }
}