using UnityEngine;

namespace IA26Online.Coordination.Formations
{
    // El proyecto trabaja en 2D (Rigidbody2D), así que se usa Vector2 en vez del
    // Vector3 que aparece en el material de la asignatura (pensado para 3D/plano XZ).
    public interface FormationPattern
    {
        // Devuelve el desplazamiento de deriva de la formación respecto al ancla
        Vector2 GetDriftOffset(SlotAssignment slot);

        // Devuelve la posición ancla actual de la formación (el "cero" de referencia)
        Vector2 GetAnchorPoint();

        // Establece el ancla de la formación (posición en el mundo desde la que se calculan los slots)
        void SetAnchorPoint(Vector2 posicion);

        // Devuelve la posición local del slot con ese índice dentro de la formación
        Vector2 GetSlotTransform(int indice);

        // Devuelve true si la formación puede albergar ese número de agentes
        bool SupportsSlots(int total);

        // Notifica al patrón cuántos slots están activos para que pueda recalcular geometría
        void SetSlotCount(int total);
    }
}