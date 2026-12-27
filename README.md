# Markdownlint Addin for Cake

This addin for the Cake Build Automation System allows you to run [markdownlint] using [markdownlint-cli].

[![License](http://img.shields.io/:license-mit-blue.svg)](https://github.com/cake-contrib/Cake.Markdownlint/blob/master/LICENSE)

## Information

| | Stable | Pre-release |
|:--:|:--:|:--:|
|GitHub Release|-|[![GitHub release](https://img.shields.io/github/release/cake-contrib/Cake.Markdownlint.svg)](https://github.com/cake-contrib/Cake.Markdownlint/releases/latest)|
|NuGet|[![NuGet](https://img.shields.io/nuget/v/Cake.Markdownlint.svg)](https://www.nuget.org/packages/Cake.Markdownlint)|[![NuGet](https://img.shields.io/nuget/vpre/Cake.Markdownlint.svg)](https://www.nuget.org/packages/Cake.Markdownlint)|

## Build Status

| | Develop | Master |
|:--:|:--:|:--:|
|AppVeyor Windows|[![Build status](https://ci.appveyor.com/api/projects/status/jf4fxxjmgci60arq/branch/develop?svg=true)](https://ci.appveyor.com/project/cakecontrib/cake-markdownlint/branch/develop)|[![Build status](https://ci.appveyor.com/api/projects/status/jf4fxxjmgci60arq/branch/master?svg=true)](https://ci.appveyor.com/project/cakecontrib/cake-markdownlint/branch/master)|
|Azure DevOps Windows|[![Build Status](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_apis/build/status/cake-contrib.Cake.Markdownlint?branchName=develop&jobName=Windows)](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_build/latest?definitionId=25&branchName=develop)|[![Build Status](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_apis/build/status/cake-contrib.Cake.Markdownlint?branchName=master&jobName=Windows)](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_build/latest?definitionId=25&branchName=master)|
|Azure DevOps macOS|[![Build Status](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_apis/build/status/cake-contrib.Cake.Markdownlint?branchName=develop&jobName=macOS)](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_build/latest?definitionId=25&branchName=develop)|[![Build Status](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_apis/build/status/cake-contrib.Cake.Markdownlint?branchName=master&jobName=macOS)](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_build/latest?definitionId=25&branchName=master)|
|Azure DevOps Ubuntu|[![Build Status](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_apis/build/status/cake-contrib.Cake.Markdownlint?branchName=develop&jobName=Ubuntu)](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_build/latest?definitionId=25&branchName=develop)|[![Build Status](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_apis/build/status/cake-contrib.Cake.Markdownlint?branchName=master&jobName=Ubuntu)](https://dev.azure.com/cake-contrib/Cake.Markdownlint/_build/latest?definitionId=25&branchName=master)|

## Code Coverage

[![Coverage Status](https://coveralls.io/repos/github/cake-contrib/Cake.Markdownlint/badge.svg?branch=develop)](https://coveralls.io/github/cake-contrib/Cake.Markdownlint?branch=develop)

## Quick Links

- [Documentation](https://cake-contrib.github.io/Cake.Markdownlint)

## Ignoring files and directories

Add one entry to `Ignore` for each file, directory, or glob to exclude.
Each entry is passed to markdownlint-cli as a separate quoted `-i` argument.

```csharp
var settings = MarkdownlintNodeJsRunnerSettings.ForDirectory("./docs");
settings.Ignore.Add("docs/generated pages");
settings.Ignore.Add("**/vendor/**/*.md");
RunMarkdownlintNodeJs(settings);
```

## Discussion

For questions and to discuss ideas & feature requests, use the [GitHub discussions on the Cake GitHub repository](https://github.com/cake-build/cake/discussions), under the [Extension Q&A](https://github.com/cake-build/cake/discussions/categories/extension-q-a) category.

[![Join in the discussion on the Cake repository](https://img.shields.io/badge/GitHub-Discussions-green?logo=github)](https://github.com/cake-build/cake/discussions)

## Contributing

Contributions are welcome. See [Contribution Guidelines](CONTRIBUTING.md).

[markdownlint]: https://github.com/DavidAnson/markdownlint
[markdownlint-cli]: https://github.com/igorshubovych/markdownlint-cli