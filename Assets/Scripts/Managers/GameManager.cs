using System.Collections.Generic;
using UnityEngine;
using EvolutionSim.Simulation;
using EvolutionSim.UI;

namespace EvolutionSim.Managers
{
    /// <summary>
    /// Controls simulation time flow and triggers tribe updates each tick.
    /// Attach to a GameObject in the scene (e.g., "GameManager").
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Time Settings")]
        [Tooltip("Years that pass per simulation tick.")]
        public float yearsPerTick = 1f;

        [Tooltip("Seconds between simulation ticks in real time.")]
        public float secondsPerTick = 1f;

        [Tooltip("Reference to TribeManager that holds active tribes.")]
        public TribeManager tribeManager;

        [Tooltip("Optional climate controller to apply biome/event effects each tick.")]
        public ClimateSystem climateSystem;

        [Tooltip("Optional UI controller to show climate info.")]
        public ClimateUI climateUI;

        public enum SimulationSpeed { Paused, Normal, Fast }
        [SerializeField] private SimulationSpeed speed = SimulationSpeed.Normal;

        private float tickTimer;

        private void Update()
        {
            if (speed == SimulationSpeed.Paused || tribeManager == null) return;

            tickTimer += Time.deltaTime;
            float speedMultiplier = speed == SimulationSpeed.Fast ? 4f : 1f;

            if (tickTimer >= secondsPerTick / speedMultiplier)
            {
                tickTimer = 0f;
                RunTick();
            }
        }

        private void RunTick()
        {
            List<Tribe> tribes = tribeManager.ActiveTribes;
            float years = yearsPerTick;

            if (climateSystem != null)
            {
                climateSystem.AdvanceEvents(years);
            }

            foreach (var tribe in tribes)
            {
                if (climateSystem != null)
                {
                    climateSystem.ApplyClimateEffects(tribe);
                }

                tribe.SimulateTick(years);
            }

            tribeManager.NotifyDataChanged();

            if (climateUI != null && climateSystem != null)
            {
                climateUI.DisplayClimate(climateSystem);
            }
        }

        public void SetSpeedPaused() => speed = SimulationSpeed.Paused;
        public void SetSpeedNormal() => speed = SimulationSpeed.Normal;
        public void SetSpeedFast() => speed = SimulationSpeed.Fast;
    }
}
