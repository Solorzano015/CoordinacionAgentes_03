using UnityEngine;
using IA26Online.Coordination.Formations;

public class FormationMover : MonoBehaviour
{
    [SerializeField] private FormationManager formationManager;
    [SerializeField] private Vector2 direccion = Vector2.right;
    [SerializeField] private float velocidad = 1f;

    private Vector2 posicion;

    private void Update()
    {
        posicion += direccion.normalized * velocidad * Time.deltaTime;
        formationManager.SetAnchorPoint(posicion);
    }
}