using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Generator.Extensions;
using Il2CppPhoton.Deterministic;
using Il2CppQuantum;
using Il2CppQuantum.Physics3D;
using Il2CppQuantum_Core;
using Il2CppSystem.Net;
using Il2CppView_Humanoid;
using JPInstaller.Custom;

namespace AfuSandbox;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct Toolgun() : JPInstaller.Custom.IComponent
{
    internal int CustomId;

    public RadialMenuSelector selectedPrototype = default;

    public const int FIRE_RATE = 20;
    public int fireCooldown = 0;

    public JPInstaller.Custom.IComponent SetID(int id)
    {
        CustomId = id;
        return this;
    }


    public static unsafe void OnHeld(Frame f, Player holder, EntityRef holderHumanoid, EntityRef equipment)
    {
        Input* input = f.GetPlayerInput(holder.playerRef);
        var toolgun = f.CustomGetPointer<Toolgun>(equipment);
        bool disablePrimary = false;

        if (input->weaponSecondary.WasPressed)
            f.CustomSet(holderHumanoid, new RadialMenuSelector());
        
        if (input->weaponSecondary.IsDown)
        {
            disablePrimary = true;
            RadialMenuSelector.Simulate(f, holder, input);
        }

        if (input->weaponSecondary.WasReleased && f.CustomTryGet<RadialMenuSelector>(holderHumanoid, out var selector))
        {
            if (!selector.WasCancelledEarly())
                toolgun->selectedPrototype = selector;
            
            Sandbox.RemoveRadialMenu(f, holderHumanoid);
        }

        
        if (disablePrimary) return;


        if (toolgun->fireCooldown > 0 && !input->trigger.IsDown)
            toolgun->fireCooldown = 1;
        
        if (toolgun->fireCooldown > 0)
        {
            input->trigger._frameUp = 1;
            input->trigger._frameDown = 0;
        }
            
        // Primary Fire

        if (input->trigger.IsDown)
        {
            if (toolgun->fireCooldown == 0)
            {
                input->trigger._frameUp = 1;
                input->trigger._frameDown = 0;

                // Spawn selected prototype

                var cameraPos = holder.cameraGoalState.CameraPos;
                var toolgunPos = f.Get<Transform3D>(equipment);

                FPVector3 aimDir = holder.cameraState.AimDir() * FP._100;
                FPVector3 spawnPosition = cameraPos + aimDir;

                toolgun->fireCooldown = FIRE_RATE;

                if (Raycasts.StaticTerrainLineCast(f, cameraPos, spawnPosition, out Hit3D hit))
                    spawnPosition = hit.Point + hit.Normal * FP._0_33;

                toolgun->SpawnPrototype(f, spawnPosition);

                // Shoot animation

                Humanoid_View view = UnityEngine.GameObject.Find(holderHumanoid.ToString()).GetComponent<Humanoid_View>();
                view.holdWeaponParams.weaponAnimationType = Humanoid_View.HoldWeaponParams.WeaponAnimationType.SmallGun;

                view.AddAnimation(new GunAnimation(view));

                view.gunAnimation.eqID = EquipmentID.Revolver;
                view.gunAnimation.Shoot(FPMathUtils.ToUnityVector3(-aimDir), 0.1f, 0.0f, 0.1f);

                // Shot Particle

                UnityEngine.Vector3 aimDirection = FPMathUtils.ToUnityVector3(-aimDir).normalized;
                UnityEngine.Vector3 toolgunPosition = FPMathUtils.ToUnityVector3(toolgunPos.Position);
                UnityEngine.Vector3 hitPosition = FPMathUtils.ToUnityVector3(hit.Point != FPVector3.Zero ? hit.Point : spawnPosition);
                UnityEngine.Vector3 hitNormal = hit.Normal != FPVector3.Zero ? FPMathUtils.ToUnityVector3(hit.Normal) : aimDirection;

                ToolgunShotGfx.Create(
                    toolgunPosition,
                    hitPosition
                );

                ToolgunShockwaveGfx.Create(
                    hitPosition + hitNormal * 0.03f,
                    hitNormal,
                    0.8f
                );

                // Sound effect

                Sounds.PlaySound(0, 4, 1.0f, 1.0f, FPMathUtils.ToUnityVector3(f.Get<Transform3D>(holderHumanoid).Position));
                Sounds.PlaySound(0, 4, 0.3f, 2.0f, FPMathUtils.ToUnityVector3(f.Get<Transform3D>(holderHumanoid).Position));
            }
        }

        toolgun->fireCooldown = Math.Max(toolgun->fireCooldown - 1, 0);
    }

    public static void OnDropped(Frame _0, EntityRef _1)
    {
        Sandbox .Log.Msg($"Toolgun dropped");
    }

    public static void OnPickup(Frame _0, EntityRef _1, EntityRef _2)
    {
        Sandbox .Log.Msg($"Toolgun picked up");
    }

    public readonly void SpawnPrototype(Frame f, FPVector3 position)
        => selectedPrototype.IndexMenu(SpawnMenu.Init(f)).Spawn(f, position);


    public static EntityRef Create(Frame f, FPVector3 position)
    {
        var eRef = f.Create(f.EquipmentConfig().revolver);

        ((Toolgun*)f.GetPointer<Equipment>(eRef))->CustomId = 1000;
        f.Remove<Gun>(eRef);
        f.CustomSet(eRef, new Toolgun());
        f.GetPointer<Transform3D>(eRef)->Position = position;

        return eRef;
    }
}