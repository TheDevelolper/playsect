using Microsoft.Extensions.DependencyInjection;

using System.Resources;

using Playsect.Cli.State.Management;



Console.WriteLine("HELLO WORLD");

// Step 1: Make it technically demonstrable - Minimum Demonstrable Product

// 1. Record a playwright test
// TestRecorder recorder = new();
// recorder.RecordTest();



// 2. Find last bad commit

// 3. Find first good commit

// 4. Start Automated Bisect

// 5. Report Result


// Step 2: Make it Good enough - Minimum Viable Product


// Step 3: Make it better - Minimum Loveable Product




// using Spectre.Console;

// var services = new ServiceCollection();

// services.AddSingleton(_ =>
//     new ResourceManager(
//         "Playsect.Cli.Resources.Strings",
//         typeof(Program).Assembly));
// services.AddSingleton<StateMachine>();

// var provider = services.BuildServiceProvider();

// var stateMachine = provider.GetRequiredService<StateMachine>();





// await AnsiConsole.Live(stateMachine.GetStateModel().Content)
//     .StartAsync(async ctx =>
//     {
//         var lastWidth = Console.WindowWidth;
//         var currentState = stateMachine.GetStateModel();
//         while (true)
//         {
//             lastWidth = Console.WindowWidth;
//             ctx.UpdateTarget(currentState.Content);
//             ctx.Refresh();
//             await Task.Delay(20);
//         }
//     });
