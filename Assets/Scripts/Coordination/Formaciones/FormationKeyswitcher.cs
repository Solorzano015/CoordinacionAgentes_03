using IA26Online.Coordination.Formations;
using UnityEngine;
using UnityEngine.InputSystem;

public class FormationKeySwitcher : MonoBehaviour
{
    [SerializeField] private FormationManager formationManager;

    [Header("Separaciones de cada patrón")]
    [SerializeField] public float CircleSpace = 1.5f;
    [SerializeField] public float LineSpace = 1.5f;
    [SerializeField] public float WedgeXSpace = 1.2f;
    [SerializeField] public float WedgeYSpace = 1.2f;

    private FormationPattern circle;
    private FormationPattern line;
    private FormationPattern wedge;

    private void Awake()
    {
        // Se crean una sola vez; cambiar de formación solo cambia CUÁL usa el manager
        circle = new CirclePattern(CircleSpace);
        line = new LinePattern(LineSpace);
        wedge = new WedgePattern(WedgeXSpace, WedgeYSpace);
        formationManager.SetPattern(circle);
    }

    private void Update()
    {

        if (Keyboard.current == null)
            return;


        if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
        {

            formationManager.SetPattern(circle);
            Debug.Log("haciendo circulo");

        }
            

        if (Keyboard.current[Key.Digit2].wasPressedThisFrame)
        {

            formationManager.SetPattern(line);
            Debug.Log("haciendo linea");

        }

        if (Keyboard.current[Key.Digit3].wasPressedThisFrame)
        {
            formationManager.SetPattern(wedge);
            Debug.Log("haciendo flecha");

        }

    }
}