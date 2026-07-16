
using IA26Online.Coordination;
using System; // reutiliza la clase Action ya existente del proyecto (FSM del jefe)

// Sin namespace propio, igual que tu Blackboard.cs actual, para que no necesites
// añadir ningún "using" adicional al referenciarlo.
public abstract class Expert
{
    public abstract float GetInsistence(Blackboard pizarra);
    public abstract Action[] Run(Blackboard pizarra);
}

