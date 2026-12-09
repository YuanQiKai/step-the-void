using System;

namespace WenXian.Core.Data
{
    public enum ElementType
    {
        None = 0,
        Metal = 1,
        Wood = 2,
        Earth = 3,
        Water = 4,
        Fire = 5,
        Ice = 6,
        Thunder = 7,
        Wind = 8
    }

    public enum RealmMajor
    {
        QiCondensation = 1,
        Foundation = 2,
        GoldenCore = 3,
        NascentSoul = 4,
        DeityTransformation = 5
    }

    public enum SpiritRootGrade
    {
        Mixed = 0,
        True = 1,
        Heavenly = 2,
        Mutant = 3
    }

    public enum RarityTier
    {
        Flawed = 1,
        Low = 2,
        Mid = 3,
        High = 4,
        Spirit = 5,
        Supreme = 6,
        AncientTreasure = 7,
        Artifact = 8
    }

    public enum EquipSlot
    {
        None = 0,
        MainHand = 1,
        OffHand = 2,
        Chest = 3,
        Legs = 4,
        Head = 5,
        Shoulders = 6,
        Waist = 7,
        Feet = 8,
        Hands = 9,
        Wrists = 10,
        Cloak = 11,
        Pendant = 12,
        Ring1 = 13,
        Ring2 = 14,
        NatalArtifact = 15,
        Mount = 16
    }

    public enum WeaponCategory
    {
        None = 0,
        Longsword = 1,
        HeavyBlade = 2,
        SpiritFan = 3,
        WhiskStaff = 4,
        Spear = 5
    }

    public enum ContainerKind
    {
        None = 0,
        Bag = 1,
        Ring = 2
    }

    public enum SkillKind
    {
        PassiveControlObject = 0,
        PhysicalActive = 1,
        SpellActive = 2,
        CostSecretEscape = 3,
        CostSecretBurst = 4,
        CostSecretInterrupt = 5,
        BarrierFieldP1 = 6
    }

    public enum StatusEffectType
    {
        Burn = 0,
        Poison = 1,
        Chill = 2,
        Freeze = 3,
        Gale = 4,
        ArmorBreak = 5,
        SpiritShield = 6,
        Stun = 7,
        SealMeridian = 8,
        Weakness = 9,
        Inspire = 10
    }

    public enum StatType
    {
        MaxHp = 0,
        MaxHpPct = 1,
        MaxMp = 2,
        PhysAttack = 3,
        PhysDamagePct = 4,
        SpellAttack = 5,
        FlatBonusSpellDmg = 6,
        Defense = 7,
        DefensePct = 8,
        ArmorPenPct = 9,
        FlatArmorPen = 10,
        AttackSpeedPct = 11,
        CritRate = 12,
        CritDamage = 13,
        DivineSense = 14,
        EscapeSpeed = 15,
        EscapeSpeedPct = 16,
        ControlRangeBonusPct = 17,
        FireDamagePct = 18,
        WoodDamagePct = 19,
        MetalDamagePct = 20,
        WaterDamagePct = 21,
        EarthDamagePct = 22,
        IceDamagePct = 23,
        ThunderDamagePct = 24,
        WindDamagePct = 25,
        AllElementDamagePct = 26,
        MpOnHit = 27,
        InterceptDamageBonusPct = 28,
        BreakFreeBonusPct = 29,
        Luck = 30
    }

    public enum NpcTier
    {
        CoreStory = 0,
        Ecosystem = 1
    }

    public static class ElementRules
    {
        public static float GetElementCounterMultiplier(ElementType attackElement, ElementType targetElement)
        {
            if (attackElement == ElementType.None || targetElement == ElementType.None)
            {
                return 1.0f;
            }

            if (Counters(attackElement, targetElement))
            {
                return 1.20f;
            }

            if (Counters(targetElement, attackElement))
            {
                return 0.85f;
            }

            return 1.0f;
        }

        public static bool Counters(ElementType a, ElementType b)
        {
            return (a == ElementType.Metal && b == ElementType.Wood)
                || (a == ElementType.Wood && b == ElementType.Earth)
                || (a == ElementType.Earth && b == ElementType.Water)
                || (a == ElementType.Water && b == ElementType.Fire)
                || (a == ElementType.Fire && b == ElementType.Metal);
        }

        public static float GetSpiritRootAffinityMultiplier(SpiritRootGrade grade, ElementType skillElement, ElementType actorRootElement)
        {
            if (skillElement == ElementType.None || actorRootElement == ElementType.None || skillElement != actorRootElement)
            {
                return 1.0f;
            }

            switch (grade)
            {
                case SpiritRootGrade.Heavenly:
                case SpiritRootGrade.Mutant:
                    return 1.25f;
                case SpiritRootGrade.True:
                    return 1.10f;
                default:
                    return 1.0f;
            }
        }

        public static float GetDefenseConstantK(RealmMajor major)
        {
            switch (major)
            {
                case RealmMajor.QiCondensation: return 120f;
                case RealmMajor.Foundation: return 320f;
                case RealmMajor.GoldenCore: return 800f;
                case RealmMajor.NascentSoul: return 1800f;
                case RealmMajor.DeityTransformation: return 4000f;
                default: return 120f;
            }
        }
    }
}
