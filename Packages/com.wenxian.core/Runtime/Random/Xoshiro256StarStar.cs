using System;
using Newtonsoft.Json;

namespace WenXian.Core.Random
{
    public class Xoshiro256StarStarState
    {
        [JsonProperty("s0")] public ulong S0 { get; set; }
        [JsonProperty("s1")] public ulong S1 { get; set; }
        [JsonProperty("s2")] public ulong S2 { get; set; }
        [JsonProperty("s3")] public ulong S3 { get; set; }
    }

    public sealed class Xoshiro256StarStar
    {
        private ulong _s0;
        private ulong _s1;
        private ulong _s2;
        private ulong _s3;

        public Xoshiro256StarStar(ulong seed)
        {
            ulong z = seed;
            _s0 = SplitMix64(ref z);
            _s1 = SplitMix64(ref z);
            _s2 = SplitMix64(ref z);
            _s3 = SplitMix64(ref z);
            EnsureNonZero();
        }

        public Xoshiro256StarStar(Xoshiro256StarStarState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            _s0 = state.S0;
            _s1 = state.S1;
            _s2 = state.S2;
            _s3 = state.S3;
            EnsureNonZero();
        }

        private void EnsureNonZero()
        {
            if (_s0 == 0UL && _s1 == 0UL && _s2 == 0UL && _s3 == 0UL)
            {
                _s0 = 0x9E3779B97F4A7C15UL;
            }
        }

        public static ulong SplitMix64(ref ulong state)
        {
            ulong z = (state += 0x9E3779B97F4A7C15UL);
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        public static ulong HashCombine(ulong a, ulong b)
        {
            ulong state = a ^ (b + 0x9E3779B97F4A7C15UL + (a << 6) + (a >> 2));
            return SplitMix64(ref state);
        }

        public static ulong HashString(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return 0xCBF29CE484222325UL;
            }

            // FNV-1a 64-bit deterministic across runtimes and OS
            ulong hash = 0xCBF29CE484222325UL;
            for (int i = 0; i < input.Length; i++)
            {
                hash ^= input[i];
                hash *= 0x100000001B3UL;
            }

            return hash;
        }

        private static ulong RotateLeft(ulong x, int k)
        {
            return (x << k) | (x >> (64 - k));
        }

        public ulong NextUInt64()
        {
            ulong result = RotateLeft(_s1 * 5UL, 7) * 9UL;
            ulong t = _s1 << 17;

            _s2 ^= _s0;
            _s3 ^= _s1;
            _s1 ^= _s2;
            _s0 ^= _s3;

            _s2 ^= t;
            _s3 = RotateLeft(_s3, 45);

            return result;
        }

        public double NextDouble()
        {
            // Upper 53 bits to [0, 1)
            return (NextUInt64() >> 11) * (1.0 / 9007199254740992.0);
        }

        public float NextFloat()
        {
            return (float)NextDouble();
        }

        public float NextRange(float minInclusive, float maxInclusive)
        {
            if (maxInclusive <= minInclusive)
            {
                return minInclusive;
            }

            return minInclusive + (float)(NextDouble() * (maxInclusive - minInclusive));
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                return minInclusive;
            }

            ulong span = (ulong)(long)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextUInt64() % span);
        }

        public bool NextChance(float probability)
        {
            if (probability <= 0f) return false;
            if (probability >= 1f) return true;
            return NextDouble() < probability;
        }

        public Xoshiro256StarStarState ExportState()
        {
            return new Xoshiro256StarStarState
            {
                S0 = _s0,
                S1 = _s1,
                S2 = _s2,
                S3 = _s3
            };
        }
    }
}
