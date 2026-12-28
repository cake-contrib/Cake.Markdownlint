#load nuget:?package=Cake.Recipe&version=3.1.1

Environment.SetVariableNames();

BuildParameters.SetParameters(
    context: Context,
    buildSystem: BuildSystem,
    sourceDirectoryPath: "./src",
    title: "Cake.Markdownlint",
    repositoryOwner: "cake-contrib",
    repositoryName: "Cake.Markdownlint",
    appVeyorAccountName: "cakecontrib",
    shouldUseTargetFrameworkPath: false, // All targets use .NET SDK reference packs.
    shouldRunCoveralls: false, // Disabled because it's currently failing
    shouldPostToGitter: false); // Disabled because it's currently failing

BuildParameters.PrintParameters(Context);

// Use the .NET 6 build of GitVersion on agents with OpenSSL 3.
ToolSettings.SetToolPreprocessorDirectives(
    gitVersionGlobalTool: "#tool dotnet:?package=GitVersion.Tool&version=5.12.0");

ToolSettings.SetToolSettings(
    context: Context,
    testCoverageFilter: "+[*]* -[xunit.*]* -[Cake.Core]* -[Cake.Testing]* -[*.Tests]* -[Shouldly]* -[DiffEngine]* -[EmptyFiles]*",
    testCoverageExcludeByAttribute: "*.ExcludeFromCodeCoverage*",
    testCoverageExcludeByFile: "*/*Designer.cs;*/*.g.cs;*/*.g.i.cs");

Build.RunDotNetCore();
