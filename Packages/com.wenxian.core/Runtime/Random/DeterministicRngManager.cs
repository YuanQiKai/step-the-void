using System;

namespace WenXian.Core.Random
{
    public sealed class DeterministicRngManager
    {
        private const ulong WorldInitSalt = 0x574F524C44494E49UL; // "WORLDINI"
        private const ulong RuntimeSalt = 0x52554E54494D4553UL;   // "RUNTIMES"
        private const ulong BattleSalt = 0x424154544C455354UL;    // "BATTLEST"
        private const ulong RerollSalt = 0x5245524F4C4C4146UL;    // "REROLLAF"

        public ulong WorldSeed { get; }

        /// <summary>
        /// Strictly isolated stream used ONLY for initial 6:4 world generation.
        /// Never consume from this stream during gameplay, battle, or rerolling.
        /// </summary>
        public Xoshiro256StarStar WorldInitStream { get; }

        /// <summary>
        /// Mutable runtime stream for live gameplay events (loot, combat, daily world ticks).
        /// </summary>
        public Xoshiro256StarStar RuntimeStream { get; }

        public DeterministicRngManager(ulong worldSeed, Xoshiro256StarStarState savedRuntimeState = null)
        {
            WorldSeed = worldSeed;
            WorldInitStream = new Xoshiro256StarStar(Xoshiro256StarStar.HashCombine(worldSeed, WorldInitSalt));
            RuntimeStream = savedRuntimeState != null
                ? new Xoshiro256StarStar(savedRuntimeState)
                : new Xoshiro256StarStar(Xoshiro256StarStar.HashCombine(worldSeed, RuntimeSalt));
        }

        public Xoshiro256StarStar CreateFreshWorldInitStream()
        {
            return new Xoshiro256StarStar(Xoshiro256StarStar.HashCombine(WorldSeed, WorldInitSalt));
        }

        public Xoshiro256StarStar CreateBattleStream(ulong battleSeed)
        {
            return new Xoshiro256StarStar(Xoshiro256StarStar.HashCombine(battleSeed, BattleSalt));
        }

        public static Xoshiro256StarStar CreateRerollOfferStream(ulong worldSeed, string instanceGuid, int rerollCount)
        {
            ulong h1 = Xoshiro256StarStar.HashCombine(worldSeed, RerollSalt);
            ulong h2 = Xoshiro256StarStar.HashCombine(h1, Xoshiro256StarStar.HashString(instanceGuid));
            ulong h3 = Xoshiro256StarStar.HashCombine(h2, (ulong)(uint)rerollCount);
            return new Xoshiro256StarStar(h3);
        }
    }
}
