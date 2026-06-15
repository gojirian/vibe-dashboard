# GitHub Actions Dashboard

A small Windows desktop app (WPF / .NET 8) that shows every **currently running**
GitHub Actions workflow run (`in_progress` + `queued`) across a list of repos you
choose, grouped by repo and auto-refreshing on an interval. A settings screen lets
you add/remove `owner/repo` entries, change the poll interval, and manage your
GitHub token.

The GitHub Personal Access Token is stored in **Windows Credential Manager** —
never in a config file or in source.

## Features

- Live dashboard of active runs across all tracked repos, grouped by repo, showing
  workflow name, branch · event · run number, who triggered it, and "started Xm ago".
- Auto-refresh on a configurable interval, plus a manual **Refresh** button and a
  "last updated" indicator.
- Click any run to open it on github.com.
- Add/remove repos (`owner/repo`, validated, de-duplicated) and change the poll
  interval — all persisted across restarts.
- Token can be set, updated, or cleared from the settings screen.
- Clear loading / empty / error states and a low-rate-limit warning.

## Requirements

- **Windows** (WPF and Windows Credential Manager are Windows-only).
- **.NET 8 SDK** (`net8.0-windows`).

## Build & run

```powershell
dotnet build
dotnet run --project GithubActionsDashboard
```

On first launch the app routes you to **Settings** to enter a token. Create a token
at <https://github.com/settings/tokens> with either:

- a **fine-grained** PAT with **Actions: Read** + **Metadata: Read**, or
- a **classic** PAT with the **`repo`** scope.

The app only ever reads.

## Where things are stored

- **Token:** Windows Credential Manager, under the target `GithubActionsDashboard:GitHubToken`.
- **Config** (tracked repos + poll interval): `%APPDATA%\GithubActionsDashboard\config.json`.

## Project layout

```
GithubActionsDashboard/
  App.xaml(.cs)            Composition root (DI container) + shared styles
  Configuration/          JSON options, GitHub constants, DI registration
  Dtos/                   Immutable records for GitHub API responses
  Models/                 TrackedRepo, AppConfig, WorkflowRunStatus
  Services/               IGitHubService, IConfigService, ITokenStore (+ impls),
                          the auth DelegatingHandler and typed exception
  ViewModels/             MainViewModel, ConfigViewModel, RunViewModel
  Views/                  MainWindow, ConfigView (XAML + minimal code-behind)
  Converters/             StatusToBrush, StringToVisibility
```

## Design notes

- **MVVM** with `CommunityToolkit.Mvvm` (source-generated `[ObservableProperty]` /
  `[RelayCommand]`). Views are XAML + bindings only.
- **DI** via `Microsoft.Extensions.DependencyInjection`, with the GitHub client
  registered as a typed `HttpClient` (`Microsoft.Extensions.Http`). The token is
  applied per request by a `DelegatingHandler`, so it is never baked in at startup
  and changes take effect immediately.
- **Separation of concerns:** services never reference WPF; view models never
  reference `HttpClient`. GitHub responses deserialize into immutable DTOs and are
  wrapped in view models before binding.
- Active statuses live in one constant (`GitHubConstants.ActiveStatuses`); GitHub's
  `status` filter takes one value per call, so the service queries each and merges,
  de-duping by run id.
