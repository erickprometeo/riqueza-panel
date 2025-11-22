using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using EvolutionSim.Simulation;

namespace EvolutionSim.UI
{
    /// <summary>
    /// Renders a simple text-based list of tribes and their stats.
    /// Attach this script to a UI Text element and assign the target Text reference.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class TribeListUI : MonoBehaviour
    {
        [Tooltip("Text UI element that will display tribe stats.")]
        public Text tribeInfoText;

        public void DisplayTribes(IReadOnlyList<Tribe> tribes)
        {
            if (tribeInfoText == null) return;

            var builder = new StringBuilder();
            builder.AppendLine("=== Tribus Actuales ===");

            foreach (var tribe in tribes)
            {
                builder.AppendLine($"Nombre: {tribe.TribeName}");
                builder.AppendLine($"Población: {tribe.Population}");
                builder.AppendLine($"Inteligencia: {tribe.Intelligence:P0}");
                builder.AppendLine($"Agresividad: {tribe.Aggressiveness:P0}");
                builder.AppendLine($"Cultura (espiritual/guerrera): {tribe.CulturalFocus:P0}");
                builder.AppendLine($"Nivel Tecnológico: {tribe.TechLevel:P0}");
                builder.AppendLine($"Posición: {tribe.WorldPosition}");
                builder.AppendLine("");
            }

            tribeInfoText.text = builder.ToString();
        }
    }
}
