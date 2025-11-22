using System.Collections.Generic;
using UnityEngine;
using EvolutionSim.Simulation;
using EvolutionSim.UI;

namespace EvolutionSim.Managers
{
    /// <summary>
    /// Holds the list of active tribes and provides utilities to populate and notify UI layers.
    /// </summary>
    public class TribeManager : MonoBehaviour
    {
        [Tooltip("Optional UI controller to refresh when tribe data changes.")]
        public TribeListUI tribeListUI;

        public List<Tribe> ActiveTribes { get; private set; } = new List<Tribe>();

        private void Awake()
        {
            InitializeDefaultTribes();
        }

        /// <summary>
        /// Prepares the three starting tribes with their initial stats and map coordinates.
        /// </summary>
        private void InitializeDefaultTribes()
        {
            ActiveTribes = new List<Tribe>
            {
                new Tribe
                {
                    TribeName = "Omu",
                    Population = 32,
                    Intelligence = 0.8f,
                    Aggressiveness = 0.3f,
                    CulturalFocus = 0.6f,
                    TechLevel = 0.1f,
                    BirthRatePerYear = 0.025f,
                    DeathRatePerYear = 0.012f,
                    WorldPosition = new Vector2(38f, -2f) // East Africa
                },
                new Tribe
                {
                    TribeName = "Naru",
                    Population = 18,
                    Intelligence = 0.45f,
                    Aggressiveness = 0.75f,
                    CulturalFocus = 0.4f,
                    TechLevel = 0.05f,
                    BirthRatePerYear = 0.03f,
                    DeathRatePerYear = 0.015f,
                    WorldPosition = new Vector2(12f, 28f) // North Africa
                },
                new Tribe
                {
                    TribeName = "Sira",
                    Population = 27,
                    Intelligence = 0.78f,
                    Aggressiveness = 0.35f,
                    CulturalFocus = 0.7f,
                    TechLevel = 0.08f,
                    BirthRatePerYear = 0.02f,
                    DeathRatePerYear = 0.013f,
                    WorldPosition = new Vector2(25f, -22f) // South Africa
                }
            };

            NotifyDataChanged();
        }

        /// <summary>
        /// Notifies UI elements that tribe data has changed.
        /// </summary>
        public void NotifyDataChanged()
        {
            if (tribeListUI != null)
            {
                tribeListUI.DisplayTribes(ActiveTribes);
            }
        }
    }
}
