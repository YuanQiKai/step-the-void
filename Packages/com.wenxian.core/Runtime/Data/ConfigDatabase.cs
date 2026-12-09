using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using WenXian.Core.Narrative;

namespace WenXian.Core.Data
{
    public class ConfigValidationResult
    {
        public List<string> Errors { get; } = new List<string>();
        public bool IsValid { get { return Errors.Count == 0; } }
    }

    public class ConfigDatabase
    {
        public Dictionary<int, RarityConfig> Rarities { get; } = new Dictionary<int, RarityConfig>();
        public Dictionary<string, WeaponConfig> Weapons { get; } = new Dictionary<string, WeaponConfig>();
        public Dictionary<EquipSlot, ArmorSlotConfig> ArmorSlots { get; } = new Dictionary<EquipSlot, ArmorSlotConfig>();
        public Dictionary<string, AffixPoolConfig> AffixPools { get; } = new Dictionary<string, AffixPoolConfig>();
        public Dictionary<string, EquipmentSetConfig> Sets { get; } = new Dictionary<string, EquipmentSetConfig>();
        public Dictionary<string, AncientTreasureConfig> Treasures { get; } = new Dictionary<string, AncientTreasureConfig>();
        public Dictionary<string, SkillConfig> Skills { get; } = new Dictionary<string, SkillConfig>();
        public Dictionary<string, MaterialConfig> Materials { get; } = new Dictionary<string, MaterialConfig>();
        public Dictionary<string, ContainerConfig> Containers { get; } = new Dictionary<string, ContainerConfig>();
        public Dictionary<string, MonsterConfig> Monsters { get; } = new Dictionary<string, MonsterConfig>();
        public Dictionary<string, DialogueGraph> Dialogues { get; } = new Dictionary<string, DialogueGraph>();
        public Dictionary<string, NpcTemplateConfig> Npcs { get; } = new Dictionary<string, NpcTemplateConfig>();

        public static ConfigDatabase LoadFromDirectory(string baseDir)
        {
            if (string.IsNullOrWhiteSpace(baseDir))
            {
                throw new ArgumentException("Base data directory cannot be null or empty.", nameof(baseDir));
            }

            if (!Directory.Exists(baseDir))
            {
                throw new DirectoryNotFoundException("Base data directory not found: " + baseDir);
            }

            var db = new ConfigDatabase();

            LoadList<RarityConfig>(baseDir, "rarities.json", item => db.Rarities[item.Tier] = item);
            LoadList<WeaponConfig>(baseDir, "weapons.json", item => db.Weapons[item.Id] = item);
            LoadList<ArmorSlotConfig>(baseDir, "armor_slots.json", item => db.ArmorSlots[item.Slot] = item);
            LoadList<AffixPoolConfig>(baseDir, "affix_pools.json", item => db.AffixPools[item.PoolId] = item);
            LoadList<EquipmentSetConfig>(baseDir, "sets.json", item => db.Sets[item.SetId] = item);
            LoadList<AncientTreasureConfig>(baseDir, "treasures.json", item => db.Treasures[item.Id] = item);
            LoadList<SkillConfig>(baseDir, "skills.json", item => db.Skills[item.Id] = item);
            LoadList<MaterialConfig>(baseDir, "materials.json", item => db.Materials[item.Id] = item);
            LoadList<ContainerConfig>(baseDir, "containers.json", item => db.Containers[item.Id] = item);
            LoadList<MonsterConfig>(baseDir, "monsters.json", item => db.Monsters[item.Id] = item);
            LoadList<DialogueGraph>(baseDir, "dialogues.json", item => db.Dialogues[item.GraphId] = item);
            LoadList<NpcTemplateConfig>(baseDir, "npcs.json", item => db.Npcs[item.NpcId] = item);

            return db;
        }

        private static void LoadList<T>(string baseDir, string fileName, Action<T> register)
        {
            string fullPath = Path.Combine(baseDir, fileName);
            if (!File.Exists(fullPath))
            {
                return;
            }

            string json = File.ReadAllText(fullPath);
            var list = JsonConvert.DeserializeObject<List<T>>(json);
            if (list == null)
            {
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                register(list[i]);
            }
        }

        public ConfigValidationResult Validate()
        {
            var result = new ConfigValidationResult();

            // 1. Verify 8 rarity tiers including AncientTreasure (#2CE5C6)
            for (int tier = 1; tier <= 8; tier++)
            {
                if (!Rarities.TryGetValue(tier, out var rarity))
                {
                    result.Errors.Add("Missing rarity tier: " + tier);
                    continue;
                }

                if (rarity.StatMultiplier <= 0f || rarity.BaseDurability <= 0)
                {
                    result.Errors.Add("Invalid rarity numeric bounds on tier: " + tier);
                }

                if (tier == 7)
                {
                    if (!string.Equals(rarity.ColorHex, "#2CE5C6", StringComparison.OrdinalIgnoreCase))
                    {
                        result.Errors.Add("AncientTreasure tier 7 colorHex must be #2CE5C6.");
                    }

                    if (rarity.CanBeCrafted)
                    {
                        result.Errors.Add("AncientTreasure tier 7 must have canBeCrafted=false.");
                    }
                }
            }

            // 2. Verify armor slot defense weights sum to 1.00
            if (ArmorSlots.Count > 0)
            {
                float weightSum = 0f;
                foreach (var kv in ArmorSlots)
                {
                    weightSum += kv.Value.DefenseWeight;
                    if (!AffixPools.ContainsKey(kv.Value.AffixPoolId))
                    {
                        result.Errors.Add("ArmorSlot " + kv.Key + " references missing affixPoolId: " + kv.Value.AffixPoolId);
                    }
                }

                if (Math.Abs(weightSum - 1.0f) > 0.001f)
                {
                    result.Errors.Add("Armor slot defenseWeight sum must equal 1.0, actual: " + weightSum.ToString("F4"));
                }
            }

            // 3. Verify affix pools
            foreach (var pool in AffixPools.Values)
            {
                if (pool.Entries == null || pool.Entries.Count == 0)
                {
                    result.Errors.Add("AffixPool " + pool.PoolId + " has no entries.");
                    continue;
                }

                foreach (var entry in pool.Entries)
                {
                    if (entry.MinValue > entry.MaxValue)
                    {
                        result.Errors.Add("Affix " + entry.AffixId + " minValue > maxValue.");
                    }

                    if (entry.Weight <= 0)
                    {
                        result.Errors.Add("Affix " + entry.AffixId + " weight must be > 0.");
                    }
                }
            }

            // 4. Verify weapons reference valid affix pool with spell affixes enabled
            foreach (var weapon in Weapons.Values)
            {
                if (weapon.BaseDps <= 0f || weapon.BaseAttackInterval < 0.45f || weapon.MeleeRange <= 0f || weapon.ControlWeight <= 0f)
                {
                    result.Errors.Add("Weapon " + weapon.Id + " has invalid combat stats.");
                }

                if (!AffixPools.TryGetValue(weapon.AffixPoolId, out var pool))
                {
                    result.Errors.Add("Weapon " + weapon.Id + " references missing affixPoolId: " + weapon.AffixPoolId);
                }
                else if (!pool.Entries.Any(e => e.IsSpellAffix))
                {
                    result.Errors.Add("Weapon " + weapon.Id + " affix pool must include spell affixes (body/spell decoupling).");
                }
            }

            // 5. Verify sets
            foreach (var set in Sets.Values)
            {
                if (set.MinRarityTier < (int)RarityTier.Mid)
                {
                    result.Errors.Add("Set " + set.SetId + " minRarityTier must be >= 3 (Green).");
                }

                if (!Rarities.ContainsKey(set.MinRarityTier))
                {
                    result.Errors.Add("Set " + set.SetId + " references missing rarity tier: " + set.MinRarityTier);
                }
            }

            // 6. Verify ancient treasures
            foreach (var treasure in Treasures.Values)
            {
                if (treasure.RarityTier != (int)RarityTier.AncientTreasure)
                {
                    result.Errors.Add("Treasure " + treasure.Id + " must have rarityTier 7.");
                }

                if (treasure.CanBeCrafted)
                {
                    result.Errors.Add("Treasure " + treasure.Id + " must have canBeCrafted=false.");
                }

                if (string.IsNullOrWhiteSpace(treasure.UniqueEffectId))
                {
                    result.Errors.Add("Treasure " + treasure.Id + " must define uniqueEffectId.");
                }

                if (!AffixPools.ContainsKey(treasure.AffixPoolId))
                {
                    result.Errors.Add("Treasure " + treasure.Id + " references missing affixPoolId: " + treasure.AffixPoolId);
                }
            }

            // 7. Verify skills (including mandatory control-object and cost secrets with lockMinHpOne)
            if (!Skills.ContainsKey("skill_lingshi_yuwu"))
            {
                result.Errors.Add("Missing mandatory skill: skill_lingshi_yuwu");
            }

            if (!Skills.TryGetValue("skill_fenmai_jinghong", out var fenmai) || !fenmai.LockMinHpOne)
            {
                result.Errors.Add("skill_fenmai_jinghong must exist and enforce lockMinHpOne=true.");
            }

            if (!Skills.TryGetValue("skill_ranhun_chiyan", out var ranhun) || !ranhun.LockMinHpOne)
            {
                result.Errors.Add("skill_ranhun_chiyan must exist and enforce lockMinHpOne=true.");
            }

            if (!Skills.ContainsKey("skill_lieshi_jinglei"))
            {
                result.Errors.Add("Missing mandatory cost secret: skill_lieshi_jinglei");
            }

            // 8. Verify containers
            foreach (var container in Containers.Values)
            {
                if (!Rarities.ContainsKey(container.RarityTier))
                {
                    result.Errors.Add("Container " + container.Id + " references missing rarityTier: " + container.RarityTier);
                }

                if (!container.NoCombatDurabilityLoss)
                {
                    result.Errors.Add("Container " + container.Id + " must set noCombatDurabilityLoss=true.");
                }

                if (container.SlotsBonus <= 0)
                {
                    result.Errors.Add("Container " + container.Id + " slotsBonus must be > 0.");
                }
            }

            // 9. Verify monsters & NPCs foreign keys
            foreach (var monster in Monsters.Values)
            {
                if (monster.MaxHp <= 0f)
                {
                    result.Errors.Add("Monster " + monster.Id + " maxHp must be > 0.");
                }

                if (!string.IsNullOrEmpty(monster.WeaponTemplateId) && !Weapons.ContainsKey(monster.WeaponTemplateId))
                {
                    result.Errors.Add("Monster " + monster.Id + " references missing weaponTemplateId: " + monster.WeaponTemplateId);
                }
            }

            foreach (var npc in Npcs.Values)
            {
                if (!string.IsNullOrEmpty(npc.DefaultWeaponTemplateId) && !Weapons.ContainsKey(npc.DefaultWeaponTemplateId))
                {
                    result.Errors.Add("NPC " + npc.NpcId + " references missing defaultWeaponTemplateId: " + npc.DefaultWeaponTemplateId);
                }
            }

            // 10. Verify dialogues foreign keys
            foreach (var dlg in Dialogues.Values)
            {
                var nodeIds = new HashSet<string>(dlg.Nodes.Select(n => n.NodeId));
                if (!nodeIds.Contains(dlg.EntryNodeId))
                {
                    result.Errors.Add("Dialogue " + dlg.GraphId + " entryNodeId not found: " + dlg.EntryNodeId);
                }

                foreach (var node in dlg.Nodes)
                {
                    if (!string.IsNullOrEmpty(node.SpeakerNpcId) && !Npcs.ContainsKey(node.SpeakerNpcId))
                    {
                        result.Errors.Add("Dialogue " + dlg.GraphId + " node " + node.NodeId + " references unknown speakerNpcId: " + node.SpeakerNpcId);
                    }

                    if (!string.IsNullOrEmpty(node.FallbackBaseNodeId) && !nodeIds.Contains(node.FallbackBaseNodeId))
                    {
                        result.Errors.Add("Dialogue " + dlg.GraphId + " node " + node.NodeId + " fallbackBaseNodeId not found: " + node.FallbackBaseNodeId);
                    }

                    foreach (var opt in node.Options)
                    {
                        if (!string.IsNullOrEmpty(opt.NextNodeId) && !nodeIds.Contains(opt.NextNodeId))
                        {
                            result.Errors.Add("Dialogue " + dlg.GraphId + " option " + opt.OptionId + " references missing nextNodeId: " + opt.NextNodeId);
                        }
                    }
                }
            }

            return result;
        }
    }
}
