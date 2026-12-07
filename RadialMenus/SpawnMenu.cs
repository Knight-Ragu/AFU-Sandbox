using Il2CppPhoton.Deterministic;
using Il2CppQuantum;
using Il2CppQuantum_Game;

namespace AfuSandbox;

public class SpawnMenu : RadialMenu<Spawnable>
{
    private static SpawnMenu _cachedMenu = null;

    public static SpawnMenu Get(Frame f)
    {
        _cachedMenu ??= Init(f);
        return _cachedMenu;
    }

    public static SpawnMenu Init(Frame f)
        => new SpawnMenu
        {
            // Melee Weapons

            new SpawnMenu {
                Spawnable.FromEquipment(EquipmentID.Bat),
                Spawnable.FromEquipment(EquipmentID.Pipe),
                Spawnable.FromEquipment(EquipmentID.Crowbar),
                Spawnable.FromEquipment(EquipmentID.Machete),
                Spawnable.FromEquipment(EquipmentID.RiotStick),
                Spawnable.FromEquipment(EquipmentID.Katana),
                // Spawnable.FromEquipment(EquipmentID.Axe),
            },
            
            // Ranged Weapons
            
            new SpawnMenu {
                Spawnable.FromEquipment(EquipmentID.Blaster),
                Spawnable.FromEquipment(EquipmentID.SMG),
                Spawnable.FromEquipment(EquipmentID.Revolver),
                Spawnable.FromEquipment(EquipmentID.Shotgun),
                Spawnable.FromEquipment(EquipmentID.Kalashnikov),
                Spawnable.FromEquipment(EquipmentID.PlasmaPistol),
                Spawnable.FromEquipment(EquipmentID.Minigun),
            },

            // Special Weapons

            new SpawnMenu {
                Spawnable.FromEquipment(EquipmentID.Chain),
                Spawnable.FromEquipment(EquipmentID.TrafficSign),
                Spawnable.FromEquipment(EquipmentID.Chainsaw),
                Spawnable.FromEquipment(EquipmentID.Sledgehammer),
                Spawnable.FromEquipment(EquipmentID.Laser_Melee),
            },

            // Throwables

            new SpawnMenu {
                Spawnable.FromEquipment(EquipmentID.Molotov),
                Spawnable.FromEquipment(EquipmentID.CherryBomb),
                Spawnable.FromEquipment(EquipmentID.FragGrenade),
                Spawnable.FromEquipment(EquipmentID.Shuriken),
                Spawnable.FromEquipment(EquipmentID.Brick),
                Spawnable.FromEquipment(EquipmentID.Flashbang),
                Spawnable.FromEquipment(EquipmentID.Caltrops),
                Spawnable.FromEquipment(EquipmentID.EMPgrenade),
                Spawnable.FromEquipment(EquipmentID.Jerrycan),
                // Spawnable.FromEquipment(EquipmentID.FoamBomb),
            },

            // Special

            new SpawnMenu {
                Spawnable.FromEquipment(EquipmentID.RiotShield),
                // Spawnable.FromEquipment(EquipmentID.BODY_ARMOR_DUMMY),
                Spawnable.FromPickup(PickupType.Armor),
                Spawnable.FromPickup(PickupType.Health),
                Spawnable.FromPickup(PickupType.Repair),
                Spawnable.FromPickup(PickupType.Boost),
                Spawnable.FromPickup(PickupType.Money),
                Spawnable.FromPickup(PickupType.Ammo),
            },

            // Props

            new SpawnMenu {
                Spawnable.FromEntityPrototypeAssetRef(f.Context.ResourceManager.GetAsset(f.GameConfig().humanoidConfig.Id).Cast<HumanoidConfig>().prototype),
                Spawnable.FromEntityPrototypeAssetRef(f.Context.ResourceManager.GetAsset(f.GameConfig().cars.Id).Cast<EntityPrototypeCollection>().prototypes[0]),
                Spawnable.FromEntityPrototypeAssetRef(f.Context.ResourceManager.GetAsset(f.GameConfig().trucks.Id).Cast<EntityPrototypeCollection>().prototypes[0]),
                Spawnable.FromEntityPrototypeAssetRef(f.Context.ResourceManager.GetAsset(f.GameConfig().hoverBikeConfig.Id).Cast<HoverBikeConfig>().prototype_medium),
                Spawnable.FromEntityPrototypeAssetRef(f.Context.ResourceManager.GetAsset(f.GameConfig().hoverBikeConfig.Id).Cast<HoverBikeConfig>().prototype_light),
                Spawnable.FromEntityPrototypeAssetRef(f.Context.ResourceManager.GetAsset(f.GameConfig().hoverBikeConfig.Id).Cast<HoverBikeConfig>().prototype_heavy),
                Spawnable.FromEntityPrototypeAssetRef(f.Context.ResourceManager.GetAsset(f.GameConfig().hoverBikeConfig.Id).Cast<HoverBikeConfig>().prototype_booster),
                Spawnable.FromEntityPrototypeAssetRef(f.GameConfig().policeHelicopter),
                Spawnable.FromEntityPrototypeAssetRef(f.GameConfig().airPlane),
            }
        };
}

public struct Spawnable
{
    public SpawnableType Type;

    public PickupType PickupType;
    public EquipmentID EquipmentID;

    public EntityPrototype Prototype;

    public AssetRef<EntityPrototype> AssetRef;

    public static Spawnable FromEquipment(EquipmentID eqID)
        => new() {
            Type = SpawnableType.Pickup,
            PickupType = PickupType.Equipment,
            EquipmentID = eqID,
        };

    public static Spawnable FromPickup(PickupType pickType)
        => new() {
            Type = SpawnableType.Pickup,
            PickupType = pickType,
        };
    
    public static Spawnable FromEntityPrototype(EntityPrototype entityPrototype)
        => new() {
            Type = SpawnableType.EntityPrototype,
            Prototype = entityPrototype,
        };

    public static Spawnable FromEntityPrototypeAssetRef(AssetRef<EntityPrototype> assetRef)
        => new() {
            Type = SpawnableType.AssetRef,
            AssetRef = assetRef,
        };
    
    public readonly unsafe EntityRef Spawn(Frame f, FPVector3 position)
    {
        EntityRef entity = EntityRef.None;

        switch (this.Type)
        {
            case SpawnableType.Pickup:
                PickupSpawnSystem.SpawnPickup(f, this.PickupType, this.EquipmentID, 0, position, true);
            break;

            case SpawnableType.EntityPrototype:
                entity = f.Create(this.Prototype);
                f.Set(entity, Transform3D.Create(position));
            break;

            case SpawnableType.AssetRef:
                entity = f.Create(this.AssetRef);
                f.Set(entity, Transform3D.Create(position));
            break;
        }

        return entity;
            
        // f.GetPointer<Equipment>(pickup)->enterPickupModeTimer = 100;
    }

    public readonly string SpawnableName(Frame f)
    {
        string name = this.Type switch
        {
            SpawnableType.Pickup => this.PickupType == PickupType.Equipment
                ? this.EquipmentID.ToString()
                : this.PickupType.ToString(),

            SpawnableType.EntityPrototype => this.Prototype.name,

            SpawnableType.AssetRef => f.Context.ResourceManager.GetAsset(this.AssetRef.Id).Cast<EntityPrototype>().name,
            
            _ => "",
        };

        return name.Replace("ActiveEntityPrototype", null).Replace("EntityPrototype", null);
    }

    public enum SpawnableType
    {
        Pickup,
        EntityPrototype,
        AssetRef,
    }
}