using System.Resources;

using Spectre.Console.Rendering;

namespace Playsect.Cli.State.Management;

public abstract record StateModel(StateViewModel ViewModel)
{
    public IRenderable Content => ViewModel.BuildLayout();
}

public abstract record StateViewModel(
    ResourceManager Resources)
{
    public abstract IRenderable BuildLayout();
}

public enum SystemState
{
    Welcome,
    DefineStartScript,
    RecordTestScript
}