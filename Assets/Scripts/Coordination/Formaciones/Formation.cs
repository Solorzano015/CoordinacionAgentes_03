using UnityEngine;

namespace IA26Online.Coordination.Formations
{
    // Campos y comportamiento común a los tres patrones (separación mínima,
    // total de slots y centro/ancla), tal como se repite en tus pseudocódigos
    // de CirclePattern y LinePattern.
    public abstract class Formation : FormationPattern
    {
        protected float separacionMinima;
        protected int totalSlots;
        protected Vector2 centro;

        protected Formation(float separacionMinima)
        {
            this.separacionMinima = separacionMinima;
        }

        public void SetSlotCount(int total)
        {
            totalSlots = total;
        }

        public Vector2 GetAnchorPoint()
        {
            return centro;
        }

        public void SetAnchorPoint(Vector2 posicion)
        {
            centro = posicion;
        }

        public abstract Vector2 GetSlotTransform(int indice);
        public abstract Vector2 GetDriftOffset(SlotAssignment slot);
        public abstract bool SupportsSlots(int total);
    }
}