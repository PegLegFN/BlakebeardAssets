/* Copyright 2026 Tara "Dino" Cassatt
 * 
 * This file is part of BanjoBotAssets.
 * 
 * BanjoBotAssets is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * BanjoBotAssets is distributed in the hope that it will be useful, but
 * WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with BanjoBotAssets.  If not, see <http://www.gnu.org/licenses/>.
 */


using BanjoBotAssets;
using BanjoBotAssets.Exporters;
using BanjoBotAssets.Reporters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;

#if !RELEASE
//Console.WriteLine("type \"skip\" to skip resource extraction");
//if (Console.ReadLine() != "skip")
#endif
{
    await Host.CreateDefaultBuilder(args)
#if DEBUG
    .UseEnvironment("Development")
#endif
    .UseContentRoot(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new InvalidOperationException("Null content root"))
    .ConfigureLogging(logging =>
    {
        logging
            .ClearProviders()
            .AddSimpleConsole(console => console.SingleLine = true);
    })
    .ConfigureServices(services =>
    {
        services
            .AddBanjoServices();

        //services.AddSingleton<IExportStageReporter, ExampleStageReporter>();
        //services.AddSingleton<IExportProgressReporter, ExampleProgressReporter>();
    })
    .RunConsoleAsync(o => o.SuppressStatusMessages = true);
}


string pegLegDestination = Path.GetFullPath("PegLegAssets", Environment.CurrentDirectory);
#if !RELEASE
Console.WriteLine("type \"skip\" to skip pegleg post processing");
pegLegDestination = @"C:\Users\Tomatech\Repositories\TomatechGames\Godot Projects\PegLegResourcePackager\PegLegResources\GameAssets";
if (Console.ReadLine() != "skip")
#endif
{
    //TODO: migrate functionality of post processor to a custom IAssetOutput implementation
    if (!Directory.Exists(pegLegDestination))
    {
        if (pegLegDestination.StartsWith(@"C:\Users\Tomatech", StringComparison.OrdinalIgnoreCase))
            return Environment.ExitCode;
        else
            Directory.CreateDirectory(pegLegDestination);
    }
    PegLegPostProcessor.PostProcessBanjoAssets(Environment.CurrentDirectory, pegLegDestination, PegLegPostProcessor.ImageMode.Move);
}


return Environment.ExitCode;

class ExampleStageReporter : IExportStageReporter
{
    public void Report(ExportStage stage)
    {
        Console.WriteLine($"Reporting Stage: {stage}");
    }
}

class ExampleProgressReporter : IExportProgressReporter
{
    public void Report(ExportProgress progress)
    {
        if (progress.ExportType is not null)
            Console.WriteLine($"Reporting Progress for {progress.ExportType}: {progress.CompletedSteps}/{progress.TotalSteps}");
    }
}