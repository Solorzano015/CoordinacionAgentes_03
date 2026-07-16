using System.Collections.Generic;
using UnityEngine;
using IA26Online.Coordination.Formations;

// Script base para las 3 escenas: registra a todos los agentes en el
// FormationManager y les inyecta la referencia a la Blackboard (persistente
// entre escenas) y al propio FormationManager. No es un Singleton: cada
// escena tiene su propio AgentManager con su propia lista de agentes.
public class AgentManager : MonoBehaviour
{
    [SerializeField] private List<AgentController> agentes = new List<AgentController>();
    [SerializeField] private FormationManager formationManager;

    private void Start()
    {
        // La Blackboard ya existe (viene de DontDestroyOnLoad desde la primera
        // escena cargada); aquí solo se localiza, nunca se crea otra
        Blackboard pizarra = FindFirstObjectByType<Blackboard>();

        if (pizarra == null)
        {
            Debug.LogError("AgentManager: no se encontró ninguna Blackboard en la partida.");
            return;
        }

        foreach (AgentController agente in agentes)
        {
            agente.Init(pizarra, formationManager);
            formationManager.AddAgent(agente);
        }
    }
}
