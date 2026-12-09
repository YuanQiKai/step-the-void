using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace WenXian.Core.Data
{
    public class RarityConfig
    {
        [JsonProperty("tier")] public int Tier { get; set; }
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("colorHex")] public string ColorHex { get; set; }
        [JsonProperty("statMultiplier")] public float StatMultiplier { get; set; }
        [JsonProperty("minRandomAffixes")] public int MinRandomAffixes { get; set; }
        [JsonProperty("maxRandomAffixes")] public int MaxRandomAffixes { get; set; }
        [JsonProperty("maxRerollSlots")] public int MaxRerollSlots { get; set; }
        [JsonProperty("baseDurability")] public int BaseDurability { get; set; }
        [JsonProperty("bagSlotsBonus")] public int BagSlotsBonus { get; set; }
        [JsonProperty("ringSlotsBonus")] public int RingSlotsBonus { get; set; }
        [JsonProperty("enablesSetBonus")] public bool EnablesSetBonus { get; set; }
        [JsonProperty("canBeCrafted")] public bool CanBeCrafted { get; set; }
        [JsonProperty("hasLockedUniqueEffect")] public bool HasLockedUniqueEffect { get; set; }
    }

    public class WeaponConfig
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("category")] [JsonConverter(typeof(StringEnumConverter))] public WeaponCategory Category { get; set; }
        [JsonProperty("isTwoHanded")] public bool IsTwoHanded { get; set; }
        [JsonProperty("requiredRealmTier")] public int RequiredRealmTier { get; set; }
        [JsonProperty("baseDps")] public float BaseDps { get; set; }
        [JsonProperty("baseAttackInterval")] public float BaseAttackInterval { get; set; }
        [JsonProperty("meleeRange")] public float MeleeRange { get; set; }
        [JsonProperty("controlWeight")] public float ControlWeight { get; set; }
        [JsonProperty("basePhysAttack")] public float BasePhysAttack { get; set; }
        [JsonProperty("baseCritRate")] public float BaseCritRate { get; set; }
        [JsonProperty("baseDivineSense")] public float BaseDivineSense { get; set; }
        [JsonProperty("baseArmorPenPct")] public float BaseArmorPenPct { get; set; }
        [JsonProperty("baseEscapeSpeed")] public float BaseEscapeSpeed { get; set; }
        [JsonProperty("affixPoolId")] public string AffixPoolId { get; set; }
    }

    public class ArmorSlotConfig
    {
        [JsonProperty("slot")] [JsonConverter(typeof(StringEnumConverter))] public EquipSlot Slot { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("defenseWeight")] public float DefenseWeight { get; set; }
        [JsonProperty("affixPoolId")] public string AffixPoolId { get; set; }
    }

    public class AffixPoolEntryConfig
    {
        [JsonProperty("affixId")] public string AffixId { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("statType")] [JsonConverter(typeof(StringEnumConverter))] public StatType StatType { get; set; }
        [JsonProperty("isSpellAffix")] public bool IsSpellAffix { get; set; }
        [JsonProperty("minValue")] public float MinValue { get; set; }
        [JsonProperty("maxValue")] public float MaxValue { get; set; }
        [JsonProperty("weight")] public int Weight { get; set; }
    }

    public class AffixPoolConfig
    {
        [JsonProperty("poolId")] public string PoolId { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
        [JsonProperty("entries")] public List<AffixPoolEntryConfig> Entries { get; set; } = new List<AffixPoolEntryConfig>();
    }

    public class StatBonusConfig
    {
        [JsonProperty("statType")] [JsonConverter(typeof(StringEnumConverter))] public StatType StatType { get; set; }
        [JsonProperty("value")] public float Value { get; set; }
    }

    public class EquipmentSetConfig
    {
        [JsonProperty("setId")] public string SetId { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("minRarityTier")] public int MinRarityTier { get; set; }
        [JsonProperty("requiredRealmTier")] public int RequiredRealmTier { get; set; }
        [JsonProperty("twoPieceDescription")] public string TwoPieceDescription { get; set; }
        [JsonProperty("twoPieceBonuses")] public List<StatBonusConfig> TwoPieceBonuses { get; set; } = new List<StatBonusConfig>();
        [JsonProperty("fourPieceEffectId")] public string FourPieceEffectId { get; set; }
        [JsonProperty("fourPieceDescription")] public string FourPieceDescription { get; set; }
    }

    public class AncientTreasureConfig
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("rarityTier")] public int RarityTier { get; set; }
        [JsonProperty("requiredRealmTier")] public int RequiredRealmTier { get; set; }
        [JsonProperty("slot")] [JsonConverter(typeof(StringEnumConverter))] public EquipSlot Slot { get; set; }
        [JsonProperty("isTwoHanded")] public bool IsTwoHanded { get; set; }
        [JsonProperty("weaponCategory")] [JsonConverter(typeof(StringEnumConverter))] public WeaponCategory WeaponCategory { get; set; }
        [JsonProperty("baseDps")] public float BaseDps { get; set; }
        [JsonProperty("baseAttackInterval")] public float BaseAttackInterval { get; set; }
        [JsonProperty("meleeRange")] public float MeleeRange { get; set; }
        [JsonProperty("controlWeight")] public float ControlWeight { get; set; }
        [JsonProperty("basePhysAttack")] public float BasePhysAttack { get; set; }
        [JsonProperty("baseSpellAttack")] public float BaseSpellAttack { get; set; }
        [JsonProperty("baseDivineSense")] public float BaseDivineSense { get; set; }
        [JsonProperty("baseDefense")] public float BaseDefense { get; set; }
        [JsonProperty("uniqueEffectId")] public string UniqueEffectId { get; set; }
        [JsonProperty("uniqueEffectName")] public string UniqueEffectName { get; set; }
        [JsonProperty("uniqueEffectDescription")] public string UniqueEffectDescription { get; set; }
        [JsonProperty("canBeCrafted")] public bool CanBeCrafted { get; set; }
        [JsonProperty("affixPoolId")] public string AffixPoolId { get; set; }
    }

    public class SkillConfig
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("kind")] [JsonConverter(typeof(StringEnumConverter))] public SkillKind Kind { get; set; }
        [JsonProperty("element")] [JsonConverter(typeof(StringEnumConverter))] public ElementType Element { get; set; }
        [JsonProperty("mpCost")] public float MpCost { get; set; }
        [JsonProperty("mpCostPctMax")] public float MpCostPctMax { get; set; }
        [JsonProperty("hpCostPctCurrent")] public float HpCostPctCurrent { get; set; }
        [JsonProperty("staminaCost")] public float StaminaCost { get; set; }
        [JsonProperty("controlShotMpCost")] public float ControlShotMpCost { get; set; }
        [JsonProperty("baseControlBonusRange")] public float BaseControlBonusRange { get; set; }
        [JsonProperty("senseRangeCap")] public float SenseRangeCap { get; set; }
        [JsonProperty("castTime")] public float CastTime { get; set; }
        [JsonProperty("cooldown")] public float Cooldown { get; set; }
        [JsonProperty("range")] public float Range { get; set; }
        [JsonProperty("physScale")] public float PhysScale { get; set; }
        [JsonProperty("spellScale")] public float SpellScale { get; set; }
        [JsonProperty("weaponPowerRatio")] public float WeaponPowerRatio { get; set; }
        [JsonProperty("duration")] public float Duration { get; set; }
        [JsonProperty("escapeSpeedBonusPct")] public float EscapeSpeedBonusPct { get; set; }
        [JsonProperty("failWeaknessDuration")] public float FailWeaknessDuration { get; set; }
        [JsonProperty("attackSpeedBonusPct")] public float AttackSpeedBonusPct { get; set; }
        [JsonProperty("allDamageBonusPct")] public float AllDamageBonusPct { get; set; }
        [JsonProperty("defensePenaltyPct")] public float DefensePenaltyPct { get; set; }
        [JsonProperty("selfBurnMaxHpPctPerSec")] public float SelfBurnMaxHpPctPerSec { get; set; }
        [JsonProperty("divineSenseMaxPenaltyPct")] public float DivineSenseMaxPenaltyPct { get; set; }
        [JsonProperty("lockMinHpOne")] public bool LockMinHpOne { get; set; }
        [JsonProperty("interruptsCast")] public bool InterruptsCast { get; set; }
        [JsonProperty("appliesStatus")] public string AppliesStatus { get; set; }
        [JsonProperty("statusDuration")] public float StatusDuration { get; set; }
        [JsonProperty("secondaryStatus")] public string SecondaryStatus { get; set; }
        [JsonProperty("secondaryStatusDuration")] public float SecondaryStatusDuration { get; set; }
        [JsonProperty("barrierShieldHp")] public float BarrierShieldHp { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
    }

    public class MaterialConfig
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("category")] public string Category { get; set; }
        [JsonProperty("rarityTier")] public int RarityTier { get; set; }
        [JsonProperty("basePriceSpiritStones")] public int BasePriceSpiritStones { get; set; }
        [JsonProperty("repairRatio")] public float RepairRatio { get; set; }
        [JsonProperty("healHp")] public float HealHp { get; set; }
        [JsonProperty("restoreMp")] public float RestoreMp { get; set; }
        [JsonProperty("damage")] public float Damage { get; set; }
        [JsonProperty("element")] [JsonConverter(typeof(StringEnumConverter))] public ElementType Element { get; set; }
        [JsonProperty("cooldownSeconds")] public float CooldownSeconds { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
    }

    public class ContainerConfig
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("containerKind")] [JsonConverter(typeof(StringEnumConverter))] public ContainerKind ContainerKind { get; set; }
        [JsonProperty("rarityTier")] public int RarityTier { get; set; }
        [JsonProperty("slotsBonus")] public int SlotsBonus { get; set; }
        [JsonProperty("bonusDivineSense")] public float BonusDivineSense { get; set; }
        [JsonProperty("noCombatDurabilityLoss")] public bool NoCombatDurabilityLoss { get; set; }
        [JsonProperty("basePriceSpiritStones")] public int BasePriceSpiritStones { get; set; }
    }

    public class MonsterConfig
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("realmMajor")] public int RealmMajor { get; set; }
        [JsonProperty("realmSubLayer")] public int RealmSubLayer { get; set; }
        [JsonProperty("maxHp")] public float MaxHp { get; set; }
        [JsonProperty("maxMp")] public float MaxMp { get; set; }
        [JsonProperty("physAttack")] public float PhysAttack { get; set; }
        [JsonProperty("spellAttack")] public float SpellAttack { get; set; }
        [JsonProperty("defense")] public float Defense { get; set; }
        [JsonProperty("divineSense")] public float DivineSense { get; set; }
        [JsonProperty("escapeSpeed")] public float EscapeSpeed { get; set; }
        [JsonProperty("element")] [JsonConverter(typeof(StringEnumConverter))] public ElementType Element { get; set; }
        [JsonProperty("isTrainingDummy")] public bool IsTrainingDummy { get; set; }
        [JsonProperty("weaponTemplateId")] public string WeaponTemplateId { get; set; }
    }

    public class NpcTemplateConfig
    {
        [JsonProperty("npcId")] public string NpcId { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("tier")] [JsonConverter(typeof(StringEnumConverter))] public NpcTier Tier { get; set; }
        [JsonProperty("isStoryProtected")] public bool IsStoryProtected { get; set; }
        [JsonProperty("sectId")] public string SectId { get; set; }
        [JsonProperty("realmMajor")] public int RealmMajor { get; set; }
        [JsonProperty("realmSubLayer")] public int RealmSubLayer { get; set; }
        [JsonProperty("spiritRootElement")] [JsonConverter(typeof(StringEnumConverter))] public ElementType SpiritRootElement { get; set; }
        [JsonProperty("defaultWeaponTemplateId")] public string DefaultWeaponTemplateId { get; set; }
        [JsonProperty("bio")] public string Bio { get; set; }
    }
}
