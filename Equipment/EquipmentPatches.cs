using System;
using HarmonyLib;
using Il2CppQuantum;
using Il2CppUI_Localization;
using Il2CppView_Access;
using Microsoft.VisualBasic;

namespace AfuSandbox;

////////////////////////////////////////////////////////////////////
// Workarounds and fixes to make custom Equipment work
////////////////////////////////////////////////////////////////////



// Make IsWeapon recognize our custom equipment, fixes most weapon functionality

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.IsWeapon))]
class EquipmentExtensions_IsWeapon_Patch
{
    static bool Prefix(ref bool __result, EquipmentID eqID)
    {
        __result = false;

        if ((int)eqID >= 0 && (int)eqID < 100)
            __result = true;

        if (
            CustomEquipment.TryGetEquipmentData(eqID, out var data)
         && data.Class == EquipmentClass.Weapon
        )
            __result = true;

        return false;
    }
}

// Make IsSecondary recognize our custom equipment, fixes most secondary (throwables) functionality

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.IsSecondary))]
class EquipmentExtensions_IsSecondary_Patch
{
    static bool Prefix(ref bool __result, EquipmentID eqID)
    {
        __result = false;

        if ((int)eqID >= 100 && (int)eqID < 120)
            __result = true;

        if (
            CustomEquipment.TryGetEquipmentData(eqID, out var data)
         && data.Class == EquipmentClass.Secondary
        )
            __result = true;

        return false;
    }
}

// Make IsMisc recognize our custom equipment, fixes most misc (special) functionality

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.IsMisc))]
class EquipmentExtensions_IsMisc_Patch
{
    static bool Prefix(ref bool __result, EquipmentID eqID)
    {
        __result = false;

        if ((int)eqID >= 120 && (int)eqID < CustomEquipment.ZERO_ID)
            __result = true;

        if (
            CustomEquipment.TryGetEquipmentData(eqID, out var data)
         && data.Class == EquipmentClass.Misc
        )
            __result = true;

        return false;
    }
}



// Make TryGetWeapon recognize our custom equipment

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.TryGetWeapon))]
class EquipmentExtensions_TryGetWeapon_Patch
{
    static unsafe void Postfix(ref bool __result, Frame f, EntityRef humanoidEntity, ref EntityRef weaponEntity)
    {
        if (!__result)
            foreach (var entity in Sandbox._eRefs.Iter())
                if (
                    f.Has<HeldByHumanoid>(entity)
                 && f.Get<HeldByHumanoid>(entity).humanoidEntity == humanoidEntity
                 && EquipmentExtensions.IsWeapon(f.Get<Equipment>(entity).eqID)
                ) {
                    weaponEntity = entity;
                    __result = true;
                    return;
                }
    }
}

// Make TryGetSecondary recognize our custom equipment

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.TryGetSecondary))]
class EquipmentExtensions_TryGetSecondary_Patch
{
    static unsafe void Postfix(ref bool __result, Frame f, EntityRef humanoidEntity, ref EntityRef secondaryEntity)
    {
        if (!__result)
            foreach (var entity in Sandbox._eRefs.Iter())
                if (
                    f.Has<HeldByHumanoid>(entity)
                 && f.Get<HeldByHumanoid>(entity).humanoidEntity == humanoidEntity
                 && EquipmentExtensions.IsSecondary(f.Get<Equipment>(entity).eqID)
                ) {
                    secondaryEntity = entity;
                    __result = true;
                    return;
                }
    }
}

// Make TryGetMisc recognize our custom equipment

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.TryGetMisc))]
class EquipmentExtensions_TryGetMisc_Patch
{
    static unsafe void Postfix(ref bool __result, Frame f, EntityRef humanoidEntity, ref EntityRef miscEntity)
    {
        if (!__result)
            foreach (var entity in Sandbox._eRefs.Iter())
                if (
                    f.Has<HeldByHumanoid>(entity)
                 && f.Get<HeldByHumanoid>(entity).humanoidEntity == humanoidEntity
                 && EquipmentExtensions.IsMisc(f.Get<Equipment>(entity).eqID)
                ) {
                    miscEntity = entity;
                    __result = true;
                    return;
                }
    }
}



// Make GetWeapon recognize our custom equipment

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.GetWeapon))]
class EquipmentExtensions_GetWeapon_Patch
{
    static unsafe bool Prefix(ref EntityRef __result, Frame f, EntityRef humanoidEntity)
    {
        foreach (var entity in Sandbox._eRefs.Iter())
            if (
                f.Has<HeldByHumanoid>(entity)
                && f.Get<HeldByHumanoid>(entity).humanoidEntity == humanoidEntity
                && EquipmentExtensions.IsWeapon(f.Get<Equipment>(entity).eqID)
            ) {
                __result = entity;
                return false;
            }

        return false;
    }
}

// Make GetSecondary recognize our custom equipment

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.GetSecondary))]
class EquipmentExtensions_GetSecondary_Patch
{
    static unsafe bool Prefix(ref EntityRef __result, Frame f, EntityRef humanoidEntity)
    {
        foreach (var entity in Sandbox._eRefs.Iter())
            if (
                f.Has<HeldByHumanoid>(entity)
                && f.Get<HeldByHumanoid>(entity).humanoidEntity == humanoidEntity
                && EquipmentExtensions.IsSecondary(f.Get<Equipment>(entity).eqID)
            ) {
                __result = entity;
                return false;
            }

        return false;
    }
}

// Make GetMisc recognize our custom equipment

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.GetMisc))]
class EquipmentExtensions_GetMisc_Patch
{
    static unsafe bool Prefix(ref EntityRef __result, Frame f, EntityRef humanoidEntity)
    {
        foreach (var entity in Sandbox._eRefs.Iter())
            if (
                f.Has<HeldByHumanoid>(entity)
                && f.Get<HeldByHumanoid>(entity).humanoidEntity == humanoidEntity
                && EquipmentExtensions.IsMisc(f.Get<Equipment>(entity).eqID)
            ) {
                __result = entity;
                return false;
            }

        return false;
    }
}



// Make custom equipmentIDs return custom names

[HarmonyPatch(typeof(DisplayNames), nameof(DisplayNames.GetEquipmentName))]
class DisplayNames_GetEquipmentName_Patch
{
    static unsafe void Postfix(ref string __result, EquipmentID eqID)
    {
        if (CustomEquipment.TryGetEquipmentData(eqID, out var data))
            __result = data.Name;
    }
}

// Add pickup text customization

[HarmonyPatch(typeof(Il2CppHUD.WorldSpaceLabels), nameof(Il2CppHUD.WorldSpaceLabels.GetPickupText))]
class WorldSpaceLabels_GetPickupText_Patch
{
    static unsafe void Postfix(ref string __result, EntityRef entity)
    {
        short* pickup = (short*)Sandbox._f.GetPointer<Pickup>(entity);
        EntityRef equipment = EntityRef.None;

        foreach (var e in Sandbox._eRefs.Iter())
            if (
                Sandbox._f.Has<HeldByPickup>(e)
                && Sandbox._f.Get<HeldByPickup>(e).pickupEntity == entity
            )
                equipment = e;

        if (CustomEquipment.TryGetEquipmentData(pickup[7], out var data))
            __result = data.GetPickupName(Sandbox._f, data.Name, equipment);
    }
}



// Execute OnDropped Action when an equipment is dropped via other means

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.DropEquipment))]
class EquipmentExtensions_DropEquipment_Patch
{
    static unsafe void Postfix(Frame f, EntityRef equipmentEntity)
    {
        if (f.Exists(equipmentEntity) && CustomEquipment.TryGetEquipmentData(f.Get<Equipment>(equipmentEntity).eqID, out var data))
            data.OnDropped(f, equipmentEntity);
    }
}

// This method is run when an equipment is grabbed by ANYTHING, includes Humanoids and Pickups

[HarmonyPatch(typeof(EquipmentExtensions), nameof(EquipmentExtensions.GrabEquipment))]
class EquipmentExtensions_GrabEquipment_Patch
{
    static unsafe void Prefix(Frame f, EntityRef holderEntity, EntityRef equipmentEntity)
    {
        // if (f.Has<Pickup>(holderEntity))
        // {
        //     byte* bytes = (byte*)f.GetPointer<Pickup>(holderEntity);

        //     for (int i = 0; i < Pickup.SIZE; i++)
        //         Sandbox .Log.Msg($"{i}: {Convert.ToString(bytes[i], 2)}");
        // }

        var eqID = f.Get<Equipment>(equipmentEntity).eqID;
        if (!CustomEquipment.TryGetEquipmentData(f.Get<Equipment>(equipmentEntity).eqID, out var data)) return;
        
        if (!f.Has<Humanoid>(holderEntity))
        {
            if (f.Has<Pickup>(holderEntity))
            {
                Pickup* pickup = f.GetPointer<Pickup>(holderEntity);

                pickup->equipmentID = ClassToEqID(data.Class);
                ((short*)pickup)[7] = (short)eqID;
                pickup->pickupType = PickupType.Equipment;
            }
            return;
        }

        // Execute OnPickup Action
        data.OnPickup(f, holderEntity, equipmentEntity);

        // Fix to make the player drop the equipment they're curently holding when picking up a custom one of the same category

        if (EquipmentExtensions.IsWeapon(eqID))
            foreach (var entity in Sandbox._eRefs.Iter())
                if (
                    entity != equipmentEntity
                 && f.Has<HeldByHumanoid>(entity)
                 && f.Get<HeldByHumanoid>(entity).humanoidEntity == holderEntity
                 && EquipmentExtensions.IsWeapon(f.Get<Equipment>(entity).eqID)
                ) {
                    EquipmentExtensions.DropEquipment(f, entity);
                    return;
                }
        
        if (EquipmentExtensions.IsSecondary(eqID))
            foreach (var entity in Sandbox._eRefs.Iter())
                if (
                    entity != equipmentEntity
                 && f.Has<HeldByHumanoid>(entity)
                 && f.Get<HeldByHumanoid>(entity).humanoidEntity == holderEntity
                 && EquipmentExtensions.IsSecondary(f.Get<Equipment>(entity).eqID)
                ) {
                    EquipmentExtensions.DropEquipment(f, entity);
                    return;
                }
        
        if (EquipmentExtensions.IsMisc(eqID))
            foreach (var entity in Sandbox._eRefs.Iter())
                if (
                    entity != equipmentEntity
                 && f.Has<HeldByHumanoid>(entity)
                 && f.Get<HeldByHumanoid>(entity).humanoidEntity == holderEntity
                 && EquipmentExtensions.IsMisc(f.Get<Equipment>(entity).eqID)
                ) {
                    EquipmentExtensions.DropEquipment(f, entity);
                    return;
                }
    }

    internal static EquipmentID ClassToEqID(EquipmentClass color)
        => color switch {
            EquipmentClass.Weapon => EquipmentID.Revolver,
            EquipmentClass.Secondary => EquipmentID.CherryBomb,
            EquipmentClass.Misc => EquipmentID.RiotShield,
            _ => EquipmentID.RiotShield
        }; 
}
