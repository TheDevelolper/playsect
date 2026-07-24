using System.Resources;

namespace Playsect.Cli.State.Management;

public class StateMachine
{
    public SystemState CurrentState { get; set; } = SystemState.Welcome;
    private readonly Dictionary<SystemState, StateModel> _stateMachineDictionary = new();

    public StateMachine(ResourceManager resources)
    {
        // Setup state machine here.
        _stateMachineDictionary.Add(SystemState.Welcome, new WelcomeState(resources));
    }

    /// <summary>
    /// Gets the system state model for the specified state. 
    /// If no state is provided the current state is used by default. 
    /// </summary>
    /// <param name="state">The system state to retrieve</param>
    /// <returns>A state model with view model content</returns>
    public StateModel GetStateModel(SystemState? state = null)
    {
        return _stateMachineDictionary[state ?? CurrentState];
    }
}
