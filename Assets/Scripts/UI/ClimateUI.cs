using System.Text;
using UnityEngine;
using UnityEngine.UI;
using EvolutionSim.Simulation;

namespace EvolutionSim.UI
{
    /// <summary>
    /// Displays simple climate information such as global temperature and dominant biome.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class ClimateUI : MonoBehaviour
    {
        [Tooltip("Text UI element that will display climate info.")]
        public Text climateText;

        public void DisplayClimate(ClimateSystem climateSystem)
        {
            if (climateText == null || climateSystem == null) return;

            var builder = new StringBuilder();
            builder.AppendLine("=== Clima ===");
            builder.AppendLine($"Temperatura global: {climateSystem.globalTemperature:0.0}°C");
            builder.AppendLine($"Bioma dominante: {climateSystem.GetDominantBiomeName()}");

            climateText.text = builder.ToString();
        }
    }
}
