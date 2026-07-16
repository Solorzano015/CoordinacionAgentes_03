
//   dice a dónde debe ir el agente slot 
//   detecta y publica obstáculos en el blackboard para el resto de agentes.

using UnityEngine;
namespace IA26Online.Coordination.Formations
{
    public class AgentController : MonoBehaviour
    {
        // REFERENCIAS--------------------------------------------------------------

        private Blackboard blackboard;
        private FormationManager formationManager;
        private Rigidbody2D agentRb;

        // El marcador que persigue el KSeek de este agente (mismo de KObstacleWallAvoidance como seek_target para orientar su raycast).
        [SerializeField] private Rigidbody2D seekTargetMarker;

        // CONFIGURACIÓN------------------------------------------------------------

        [SerializeField] private float radioLlegada = 0.3f;

              
        [SerializeField] private float radioDeteccionObstaculos = 5f; // Radio con el que este agente ve el entorno para avisar a los demas
        [SerializeField] private LayerMask obstacleLayer;

        // Último objetivo de formación recibido del FormationManager este frame
        private Vector2 objetivoFormacion;

     
        // AWAKE / INIT-------------------------------------------------------------

        private void Awake()
        {
            agentRb = GetComponent<Rigidbody2D>();
        }

        // Inyección de dependencias, no acceso estático (mismo criterio que en Blackboard.cs)
        public void Init(Blackboard blackboard, FormationManager formationManager)
        {
            this.blackboard = blackboard;
            this.formationManager = formationManager;
        }

        // llamada por el FormationManager-----------------

        // Solo guarda el dato; quién decide si se usa o no es ActualizarObjetivo()
        public void SetObjetiveFormacion(Vector2 objetivo)
        {
            objetivoFormacion = objetivo;
            SetTargetPosition(objetivo);
        }

        private void SetTargetPosition(Vector2 posicion)
        {
            if (seekTargetMarker != null)
                seekTargetMarker.position = posicion;
            Debug.Log("seteo Target Position");

        }


        // UPDATE------------------------------------------------------------------

        private void Update()
        {
            if (blackboard == null) return;

            DetectarYPublicarObstaculos();
            ActualizarObjetivo();
        }


        // DETECCIÓN DE OBSTÁCULOS (para el resto de agentes, vía pizarra)----------


        private void DetectarYPublicarObstaculos()
        {
            Collider2D[] collidersDetected = Physics2D.OverlapCircleAll(agentRb.position, radioDeteccionObstaculos, obstacleLayer);

            if (collidersDetected.Length == 0) return;

            Vector2[] positions = new Vector2[collidersDetected.Length];
            for (int i = 0; i < collidersDetected.Length; i++)
                positions[i] = collidersDetected[i].transform.position;

            blackboard.SetData(BlackboardKeys.OBSTACULOS, positions);
            Debug.Log("objetivos en tablero");

        }


        // OBJETIVO DEL MARCADOR (formación vs. destino común) ----------------------

        private void ActualizarObjetivo()
        {
            //Formación rota (click del usuario) ---
            if (blackboard.HasData(BlackboardKeys.FORMACION_ROTA) && blackboard.GetData<bool>(BlackboardKeys.FORMACION_ROTA))
            {
                if (blackboard.HasData(BlackboardKeys.DESTINO_COMUN))
                {
                    Vector2 destino = blackboard.GetData<Vector2>(BlackboardKeys.DESTINO_COMUN);
                    MoverMarcadorHacia(destino);

                    if (HaLlegado(destino))
                    {

                        blackboard.SetData(BlackboardKeys.AGENTES_EN_DESTINO, true);
                        Debug.Log("Ha llegado a destino");

                    }
                }
                return;
            }
            

            //Formacion: usa el último slot recibido -------------
            MoverMarcadorHacia(objetivoFormacion);
        }

        private void MoverMarcadorHacia(Vector2 posicion)
        {
            if (seekTargetMarker != null)
                seekTargetMarker.position = posicion;
        }

        
        

        public Rigidbody2D GetRigidbody() => agentRb;

        public bool HaLlegado(Vector2 destino) =>
            Vector2.Distance(agentRb.position, destino) < radioLlegada;
    }





}
