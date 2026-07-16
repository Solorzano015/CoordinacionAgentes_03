using UnityEngine;

namespace IA26Online.Decision.BehaviorTree //facilita compilacion del proyecto, y se compilan los que lo tengan igual. Y no compila todo el unity mas facil 
{

    public abstract class Task : ScriptableObject // ? ara que funcione el     [CreateAssetMenu(fileName = "DebugActions", menuName = "Decision/DecisionTree/Sample/DebugAction")]

    {
        public abstract bool Run();

    }

}


