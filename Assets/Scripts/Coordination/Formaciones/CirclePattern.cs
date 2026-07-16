using UnityEngine;

namespace IA26Online.Coordination.Formations
{
    public class CirclePattern : Formation
    {
        public CirclePattern(float separacionMinima) : base(separacionMinima)
        {
        }

        public override Vector2 GetSlotTransform(int indice)
        {
            // Distribuye los slots equitativamente sobre una circunferencia
            // El radio se ajusta para que la cuerda entre agentes adyacentes sea >= separacionMinima

            if (totalSlots <= 0)
                return Vector2.zero;

            if (totalSlots == 1)
                return Vector2.zero; // un único agente se queda en el centro

            // Radio mínimo para que quepan todos los agentes con la separación deseada
            // Cuerda = 2 * r * sin(PI / n)  >  r = separacion / (2 * sin(PI / n))
            float radio = separacionMinima / (2f * Mathf.Sin(Mathf.PI / totalSlots));

            // Ángulo de este slot dentro del círculo (en radianes)
            // Empezamos desde el frente (eje Y positivo en 2D) y repartimos equitativamente
            float angulo = indice * (2f * Mathf.PI / totalSlots);

            // Posición local sobre la circunferencia (plano XY)
            float x = radio * Mathf.Sin(angulo);
            float y = radio * Mathf.Cos(angulo);

            return new Vector2(x, y);
        }

        public override Vector2 GetDriftOffset(SlotAssignment slot)
        {
            // El círculo está centrado en el ancla > no hay deriva
            return Vector2.zero;
        }

        public override bool SupportsSlots(int total)
        {
            // El círculo es escalable sin límite fijo
            return total >= 0;
        }
    }
}