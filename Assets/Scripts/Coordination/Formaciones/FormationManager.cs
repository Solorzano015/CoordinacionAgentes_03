using System.Collections.Generic;
using UnityEngine;

namespace IA26Online.Coordination.Formations
{

    //calcula donde deberia estar el agente 
    public class FormationManager : MonoBehaviour
    {
        [SerializeField] private Vector2 anchorPoint;

        private List<SlotAssignment> slots = new List<SlotAssignment>();
        private FormationPattern pattern;
        private Vector2 ajusteDeFormacion;

        
        // CONFIGURACIÓN DEL PATRÓN ACTIVO-------------------------------------


        // Llamado, por ejemplo, al pulsar 1/2/3 en la Escena 1 para cambiar de formación
        public void SetPattern(FormationPattern newPattern)
        {
            pattern = newPattern;
            pattern.SetAnchorPoint(anchorPoint);
            UpdateSlotAssignments();
        }

        public void SetAnchorPoint(Vector2 position)
        {
            anchorPoint = position;
            if (pattern != null)
                pattern.SetAnchorPoint(position);
        }

        
        // ALTA / BAJA DE AGENTES---------------------------------------------

        public bool AddAgent(AgentController agente)// crear un slotassigment y agente 
        {
            if (pattern != null && !pattern.SupportsSlots(slots.Count + 1))
                return false;

            

            SlotAssignment slot = new SlotAssignment();
            slot.agente = agente;
            slots.Add(slot);
            Debug.Log(agente.name + "  InstanceID = " + agente.GetInstanceID());

            UpdateSlotAssignments(); // agrega a lista formation manager
            return true;
        }

        public bool RemoveAgent(AgentController agente)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].agente == agente)
                {
                    slots.RemoveAt(i);
                    UpdateSlotAssignments();
                    return true;
                }
            }
            return false;
        }

        
        // REASIGNACIÓN DE ÍNDICES--------------------------------------------

        // Siempre que la formación varíe la cantidad de slots disponibles, se deben actualizar todos los índices
        private void UpdateSlotAssignments()
        {
            for (int i = 0; i < slots.Count; i++)
                slots[i].indice = i;

            if (pattern == null)
                return;

            //recalcular su geometria en funcion del nuevo total 
            pattern.SetSlotCount(slots.Count);

            ajusteDeFormacion = slots.Count > 0  ? pattern.GetDriftOffset(slots[0])  : Vector2.zero;
        }

        // MOVIMIENTO DE LA FORMACIÓN-----------------------------------------

        private void Update()
        {
            if (pattern == null)
                return;

            //4.iii: con 0 o 1 agente no se considera una formación activa
            if (slots.Count < 2)
                return;

            foreach (SlotAssignment slot in slots)
            {
                Vector2 transformacionEnPatron = pattern.GetSlotTransform(slot.indice);
                Vector2 localizacion = transformacionEnPatron + pattern.GetAnchorPoint() - ajusteDeFormacion;

                slot.agente.SetObjetiveFormacion(localizacion);
                Debug.Log("Agente " + slot.indice + " -> " + localizacion);
            }
        }
    }
}