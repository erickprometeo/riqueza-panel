using System;
using UnityEngine;

namespace EvolutionSim.Simulation
{
    /// <summary>
    /// Represents a single tribe and its core attributes used by the simulation.
    /// This class stays intentionally lightweight so it can be serialized in the inspector
    /// or extended later with more complex behaviors.
    /// </summary>
    [Serializable]
    public class Tribe
    {
        [Header("Identity")]
        public string TribeName;

        [Header("Population & Growth")]
        public int Population;
        public float BirthRatePerYear = 0.02f; // 2% annual birth rate
        public float DeathRatePerYear = 0.015f; // 1.5% annual death rate

        [Header("Traits")]
        [Range(0f, 1f)] public float Intelligence = 0.5f;
        [Range(0f, 1f)] public float Aggressiveness = 0.5f;
        [Range(0f, 1f)] public float CulturalFocus = 0.5f; // Represents spiritual/warrior focus
        [Range(0f, 1f)] public float TechLevel = 0.0f;

        [Header("World Position")]
        public Vector2 WorldPosition; // Simplified 2D map coordinates

        /// <summary>
        /// Advances the tribe one simulation tick based on the years passed.
        /// Adjusts population and technological progress.
        /// </summary>
        public void SimulateTick(float years)
        {
            ApplyPopulationChanges(years);
            AdvanceTechnology(years);
        }

        private void ApplyPopulationChanges(float years)
        {
            // Basic exponential growth/decline based on birth/death rates.
            float births = Population * BirthRatePerYear * years;
            float deaths = Population * DeathRatePerYear * years;
            Population = Mathf.Max(0, Mathf.RoundToInt(Population + births - deaths));
        }

        private void AdvanceTechnology(float years)
        {
            // Tech progress influenced by intelligence; clamp to keep within 0-1 range.
            float techGain = Intelligence * 0.01f * years;
            TechLevel = Mathf.Clamp01(TechLevel + techGain);
        }
    }
}
