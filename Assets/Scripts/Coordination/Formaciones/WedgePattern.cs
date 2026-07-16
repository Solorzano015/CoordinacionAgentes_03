using UnityEngine;

namespace IA26Online.Coordination.Formations
{
    // Patrón de formación en cuña (V) escalable
    // El slot 0 es la punta delantera; el resto se distribuyen en dos alas simétricas hacia atrás
    public class WedgePattern : Formation
    {
        private readonly float separacionMinimaX;
        private readonly float separacionMinimaY;

        public WedgePattern(float separacionMinimaX, float separacionMinimaY) : base(separacionMinimaX)
        {
            this.separacionMinimaX = separacionMinimaX;
            this.separacionMinimaY = separacionMinimaY;
        }

        public override Vector2 GetSlotTransform(int indice)
        {
            // Slot 0  > punta de la cuña (frente, centro)
            // Slot 1  > ala izquierda, fila 1
            // Slot 2  > ala derecha,   fila 1
            // Slot 3  > ala izquierda, fila 2
            // Slot 4  > ala derecha,   fila 2  ... y así sucesivamente

            if (indice == 0)
                return Vector2.zero;

            // Para el resto calculamos la fila y el lado
            // fila: cuántos pasos atrás está este slot (1, 2, 3...)
            // Los slots se reparten de dos en dos: pares > izquierda, impares > derecha
            int fila = (indice + 1) / 2;
            bool esIzquierda = indice % 2 != 0;

            // Desplazamiento lateral
            float lateral = fila * separacionMinimaX * (esIzquierda ? -1f : 1f);

            // Desplazamiento hacia atrás (eje Y negativo = detrás de la punta)
            float atras = -fila * separacionMinimaY;

            return new Vector2(lateral, atras);
        }

        public override Vector2 GetDriftOffset(SlotAssignment slot)
        {
            // La punta (slot 0) está en el ancla > no hay deriva
            return Vector2.zero;
        }

        public override bool SupportsSlots(int total)
        {
            // La cuña es escalable sin límite fijo
            return total >= 0;
        }
    }
}