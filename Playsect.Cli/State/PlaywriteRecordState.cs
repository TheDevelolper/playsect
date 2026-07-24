using Playsect.Cli.State.Management;

using Spectre.Console;
using Spectre.Console.Rendering;

using System.Resources;

public record PlaywriteRecordState(ResourceManager resources) : StateModel(new PlaywriteRecordStateViewModel(resources));

public record PlaywriteRecordStateViewModel(ResourceManager Resources) : StateViewModel(Resources)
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