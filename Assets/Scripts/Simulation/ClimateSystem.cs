using System;
using System.Collections.Generic;
using UnityEngine;

namespace EvolutionSim.Simulation
{
    /// <summary>
    /// Handles global temperature, biome lookup by region and transient climate events.
    /// It adjusts tribe birth/death rates per tick without permanently altering base values.
    /// </summary>
    public class ClimateSystem : MonoBehaviour
    {
        public enum Biome
        {
            Desert,
            Jungle,
            Tundra,
            Forest,
            Grassland
        }

        public enum ClimateEventType
        {
            Drought,
            HeavyRain,
            LocalGlaciation
        }

        [Serializable]
        public struct RegionBiome
        {
            public string regionName;
            public Vector2 center;
            public float radius;
            public Biome biome;
        }

        [Serializable]
        public class ActiveEvent
        {
            public ClimateEventType eventType;
            public Vector2 center;
            public float radius;
            public float yearsRemaining;
        }

        [Header("Global Climate")]
        [Tooltip("Average global temperature in Celsius.")]
        public float globalTemperature = 15f;

        [Header("Biomes by Region")]
        public List<RegionBiome> regionBiomes = new List<RegionBiome>
        {
            new RegionBiome { regionName = "Sahara", center = new Vector2(15f, 20f), radius = 20f, biome = Biome.Desert },
            new RegionBiome { regionName = "Congo", center = new Vector2(20f, 0f), radius = 15f, biome = Biome.Jungle },
            new RegionBiome { regionName = "Sahel", center = new Vector2(10f, 10f), radius = 12f, biome = Biome.Grassland },
            new RegionBiome { regionName = "Kalahari", center = new Vector2(25f, -20f), radius = 12f, biome = Biome.Desert },
            new RegionBiome { regionName = "Ethiopian Highlands", center = new Vector2(38f, 8f), radius = 8f, biome = Biome.Forest },
            new RegionBiome { regionName = "Drakensberg", center = new Vector2(30f, -30f), radius = 10f, biome = Biome.Forest }
        };

        [Header("Active Climate Events")]
        public List<ActiveEvent> activeEvents = new List<ActiveEvent>();

        private readonly Dictionary<Tribe, (float birth, float death)> _baseRates = new Dictionary<Tribe, (float birth, float death)>();

        /// <summary>
        /// Call this each tick to apply biome + event modifiers to the provided tribe.
        /// Restores base birth/death rates before applying new modifiers to avoid accumulation.
        /// </summary>
        public void ApplyClimateEffects(Tribe tribe)
        {
            if (tribe == null) return;

            if (!_baseRates.ContainsKey(tribe))
            {
                _baseRates[tribe] = (tribe.BirthRatePerYear, tribe.DeathRatePerYear);
            }

            // Reset to base before applying modifiers
            (float baseBirth, float baseDeath) = _baseRates[tribe];
            tribe.BirthRatePerYear = baseBirth;
            tribe.DeathRatePerYear = baseDeath;

            Biome biome = GetBiomeForPosition(tribe.WorldPosition);
            ApplyBiomeModifiers(tribe, biome);
            ApplyEventModifiers(tribe);
        }

        public Biome GetBiomeForPosition(Vector2 position)
        {
            RegionBiome? closest = null;
            float closestDistance = float.MaxValue;

            foreach (var region in regionBiomes)
            {
                float distance = Vector2.Distance(position, region.center);
                if (distance <= region.radius && distance < closestDistance)
                {
                    closest = region;
                    closestDistance = distance;
                }
            }

            return closest.HasValue ? closest.Value.biome : Biome.Grassland;
        }

        public string GetDominantBiomeName()
        {
            if (regionBiomes == null || regionBiomes.Count == 0)
            {
                return Biome.Grassland.ToString();
            }

            var counts = new Dictionary<Biome, int>();
            foreach (var region in regionBiomes)
            {
                if (!counts.ContainsKey(region.biome))
                {
                    counts[region.biome] = 0;
                }
                counts[region.biome]++;
            }

            Biome dominant = Biome.Grassland;
            int max = -1;
            foreach (var pair in counts)
            {
                if (pair.Value > max)
                {
                    dominant = pair.Key;
                    max = pair.Value;
                }
            }

            return dominant.ToString();
        }

        public void TriggerEvent(ClimateEventType eventType, Vector2 center, float radius, float durationYears)
        {
            activeEvents.Add(new ActiveEvent
            {
                eventType = eventType,
                center = center,
                radius = radius,
                yearsRemaining = durationYears
            });
        }

        public void AdvanceEvents(float years)
        {
            for (int i = activeEvents.Count - 1; i >= 0; i--)
            {
                activeEvents[i].yearsRemaining -= years;
                if (activeEvents[i].yearsRemaining <= 0f)
                {
                    activeEvents.RemoveAt(i);
                }
            }
        }

        private void ApplyBiomeModifiers(Tribe tribe, Biome biome)
        {
            switch (biome)
            {
                case Biome.Desert:
                    tribe.BirthRatePerYear *= 0.9f;
                    tribe.DeathRatePerYear *= 1.15f;
                    break;
                case Biome.Jungle:
                    tribe.BirthRatePerYear *= 1.05f;
                    tribe.DeathRatePerYear *= 1.05f;
                    break;
                case Biome.Tundra:
                    tribe.BirthRatePerYear *= 0.85f;
                    tribe.DeathRatePerYear *= 1.2f;
                    break;
                case Biome.Forest:
                    tribe.BirthRatePerYear *= 1.0f;
                    tribe.DeathRatePerYear *= 0.95f;
                    break;
                case Biome.Grassland:
                    tribe.BirthRatePerYear *= 1.02f;
                    break;
            }
        }

        private void ApplyEventModifiers(Tribe tribe)
        {
            foreach (var climateEvent in activeEvents)
            {
                float distance = Vector2.Distance(tribe.WorldPosition, climateEvent.center);
                if (distance > climateEvent.radius) continue;

                switch (climateEvent.eventType)
                {
                    case ClimateEventType.Drought:
                        tribe.BirthRatePerYear *= 0.7f;
                        tribe.DeathRatePerYear *= 1.25f;
                        break;
                    case ClimateEventType.HeavyRain:
                        tribe.BirthRatePerYear *= 1.1f;
                        tribe.DeathRatePerYear *= 0.95f;
                        break;
                    case ClimateEventType.LocalGlaciation:
                        tribe.BirthRatePerYear *= 0.8f;
                        tribe.DeathRatePerYear *= 1.35f;
                        break;
                }
            }
        }
    }
}
