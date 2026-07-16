using UnityEngine;

namespace IA26Online.Coordination.Formations
{
    public class LinePattern : Formation
    {
        public LinePattern(float separacionMinima) : base(separacionMinima)
        {
        }

        public override Vector2 GetSlotTransform(int indice)
        {
            // Calcula la posición local del slot centrada respecto al ancla
            // Con 3 agentes y sep=2: slots en X = -2, 0, +2
            // Con 4 agentes y sep=2: slots en X = -3, -1, +1, +3

            if (totalSlots <= 0)
                return Vector2.zero;

            // Centro de la línea
            float centroLinea = (totalSlots - 1) / 2f;

            // Offset del slot respecto al centro en el eje X
            float offset = (indice - centroLinea) * separacionMinima;

            // Posición local del slot (eje X, sin desplazamiento en Y)
            return new Vector2(offset, 0f);
        }

        public override Vector2 GetDriftOffset(SlotAssignment slot)
        {
            // La línea está centrada en el ancla > no hay deriva
            return Vector2.zero;
        }

        public override bool SupportsSlots(int total)
        {
            // La línea es infinitamente escalable
            return total >= 0;
        }
    }
}