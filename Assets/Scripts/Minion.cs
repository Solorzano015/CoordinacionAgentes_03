using IA26Online.Decision.BehaviorTree;
using IA26Online.Decision.BehaviorTree.Samples;
using UnityEngine;

public class Minion : MonoBehaviour
{

    private Task root;

    //aqui se pone como se mueve velocidad, vida etc

    private void Awake()
    {
        root = new Selectors(new Task[] 
        { 
            new DebugAction("Hola"), // este es un hijo del root que es selector 

            new DebugAction("adios") //segundo hijo, no se modtyrara porque el primer hijo es true 

        });//esto no se hace preguntar COMO
    }

    private void Update()
    {
        root.Run();
    }

}
