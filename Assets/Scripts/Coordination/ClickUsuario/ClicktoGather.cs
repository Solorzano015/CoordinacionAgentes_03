using IA26Online.Coordination.Formations;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClickToGather : MonoBehaviour
{
    [SerializeField] private List<AgentController> agentes = new List<AgentController>();
    [SerializeField] private float umbralProximidad = 3f;

    private Blackboard blackboard;

    private void Start()
    {
        blackboard = FindFirstObjectByType<Blackboard>();
    }

    private void Update()
    {
        if (blackboard == null || Mouse.current == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        // Se evalúa la proximidad de los agentes a la posición seleccionada

        Vector2 posicionPantalla = Mouse.current.position.ReadValue();
        Vector2 puntoClick = Camera.main.ScreenToWorldPoint(posicionPantalla);

        bool AnyNear = false;
        foreach (AgentController agent in agentes)
        {
            if (Vector2.Distance(agent.GetRigidbody().position, puntoClick) <= umbralProximidad)
            {
                AnyNear = true;
                break;
            }
        }

        if (!AnyNear)
            return;

        // Si algún agente está dentro del umbral, la posición se publica en la pizarra
        blackboard.SetData(BlackboardKeys.DESTINO_COMUN, puntoClick);
        blackboard.SetData(BlackboardKeys.FORMACION_ROTA, true);
    }
}