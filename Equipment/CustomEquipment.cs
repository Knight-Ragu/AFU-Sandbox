using System;
using System.Collections.Generic;
using Il2CppQuantum;

namespace AfuSandbox;

public class EquipmentData()
{
    public string Name = "CustomEquipment";
    public EquipmentClass Class = EquipmentClass.Weapon;
    
    /// <summary>
    /// The display name for 
    /// Parameter names are: (Frame f, EntityRef equipment, string equipmentName)
    /// </summary>
    public unsafe Func<Frame, string, EntityRef, string> GetPickupName =
        (f, equipmentName, equipment) => $"{equipmentName}";

    /// <summary>
    /// This Action is executed at the start of every physics frame, while the equipment is being held
    /// this is where the meat of the functionality goes.
    /// Parameter names are: (Frame f, Player holder, EntityRef holderHumanoid, EntityRef equipment)
    /// </summary>
    public unsafe Action<Frame, Player, EntityRef, EntityRef> OnHeld =
     (f, holder, holderHumanoid, equipment) => { };

    /// <summary>
    /// This Action is executed when a player drops the equipment by any means.
    /// Parameter names are: (Frame f, EntityRef equipment)
    /// </summary>
    public unsafe Action<Frame, EntityRef> OnDropped =
     (f, equipment) => { };

    /// <summary>
    /// This Action is executed when the player picks up the equipment.
    /// Parameter names are: (Frame f, EntityRef holderHumanoid, EntityRef equipment)
    /// </summary>
    public unsafe Action<Frame, EntityRef, EntityRef> OnPickup =
     (f, holderHumanoid, equipment) => { };
}

public enum EquipmentClass
{
    Weapon,
    Secondary,
    Misc
}

public static class CustomEquipment
{
    internal const int ZERO_ID = 999;
    private readonly static Dictionary<int, EquipmentData> customEquipment = [];


    public static void RegisterEquipment(EquipmentData equipmentData)
    {
        int highestID = ZERO_ID;

        foreach (var keyValuePair in customEquipment)
            if (keyValuePair.Key > highestID)
                highestID = keyValuePair.Key;
        
        customEquipment.Add(highestID + 1, equipmentData);
    }

    public static bool TryGetEquipmentData(EquipmentID eqID, out EquipmentData equipmentData)
    {
        equipmentData = null;
        if (!eqID.IsCustom()) return false;

        return customEquipment.TryGetValue(eqID.AsInt(), out equipmentData);
    }

    public static bool TryGetEquipmentData(int eqID, out EquipmentData equipmentData)
    {
        equipmentData = null;
        if (eqID <= ZERO_ID) return false;

        return customEquipment.TryGetValue(eqID, out equipmentData);
    }

    public static unsafe int AsInt(this EquipmentID eqID)
        => *(int*)&eqID;
    
    public static unsafe bool IsCustom(this EquipmentID eqID)
        => eqID.AsInt() > ZERO_ID;
}
