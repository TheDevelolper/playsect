


using Spectre.Console;
using Spectre.Console.Rendering;

using Microsoft.Extensions.DependencyInjection;

using System.Resources;

using System.Globalization;

CultureInfo.CurrentUICulture = new CultureInfo("fr-FR");

var services = new ServiceCollection();
services.AddSingleton(_ =>
    new ResourceManager(
        "Playsect.Cli.Resources.Strings",
        typeof(Program).Assembly));
services.AddSingleton<StateMachine>();

var provider = services.BuildServiceProvider();

var stateMachine = provider.GetRequiredService<StateMachine>();

await AnsiConsole.Live(stateMachine.GetStateModel().Content)
    .StartAsync(async ctx =>
    {
        var lastWidth = Console.WindowWidth;
        var currentState = stateMachine.GetStateModel();
        while (true)
        {
            lastWidth = Console.WindowWidth;
            ctx.UpdateTarget(currentState.Content);
            ctx.Refresh();

            await Task.Delay(20);
        }
    });

public class StateMachine
{
    public SystemState CurrentState { get; set; } = SystemState.Welcome;
    private readonly Dictionary<SystemState, StateModel> _stateMachineDictionary = new();
    public StateModel GetStateModel(SystemState? state = null)
    {
        return _stateMachineDictionary[state ?? CurrentState];
    }

    public StateMachine(ResourceManager resources)
    {
        _stateMachineDictionary.Add(SystemState.Welcome, new WelcomeState(resources));
    }
}

public enum SystemState
{
    Welcome,
    DefineStartScript,
    RecordTestScript
}

public abstract record StateModel(StateViewModel ViewModel)
{
    public IRenderable Content => ViewModel.BuildLayout();
}

public abstract record StateViewModel(
    ResourceManager Resources)
{
    public abstract IRenderable BuildLayout();
}

public record WelcomeState(ResourceManager resources) : StateModel(new WelcomeStateViewModel(resources));

public record WelcomeStateViewModel(ResourceManager Resources) : StateViewModel(Resources)
{
    public override IRenderable BuildLayout()
    {
        var mainPanelHeading = Resources.GetString("Welcome.MainPanel.Heading") ??
            throw new InvalidOperationException("Missing resource: Welcome.MainPanel.Heading");
        var mainPanelContent = Resources.GetString("Welcome.MainPanel.Content") ??
            throw new InvalidOperationException("Missing resource: Welcome.MainPanel.Content");

        var helpPanelHeading = Resources.GetString("Welcome.HelpPanel.Heading") ??
            throw new InvalidOperationException("Missing resource: Welcome.HelpPanel.Heading");

        var helpPanelContent = Resources.GetString("Welcome.HelpPanel.Content") ??
            throw new InvalidOperationException("Missing resource: Welcome.HelpPanel.Content");

        var layout = new Layout("Root")
        .SplitColumns(
            new Layout("Left"),
            new Layout("Right"));

        layout["Left"].Update(
            new Panel(mainPanelContent).Header(mainPanelHeading).Expand()
                .BorderColor(Color.Green));

        layout["Right"].Update(
            new Panel(helpPanelContent).Header(helpPanelHeading).Expand()
                .BorderColor(Color.Green));

        return layout;
    }
}
