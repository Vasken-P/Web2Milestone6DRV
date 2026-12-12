# Home Calendar (WPF)

> A Windows desktop calendar for adding, organizing and filtering your events by category and month.

## Who it's for

Anyone who wants a simple offline calendar: you keep your events in a local file, sort them into categories, and see exactly what's coming up in a given month or category.

## Background

This was the term project for **Application Development 1** at John Abbott College. The goal was to turn a provided calendar API (the `HomeCalendar` library) into a complete WPF application across several milestones, planned as user stories with acceptance criteria and story points (see `Milestone7Stories`).

Development was rocky, and both of my teammates left the course early. I ([@Vasken-P](https://github.com/Vasken-P)) carried the project to the end and delivered most of the submission criteria, on a slightly reduced scope.

## Features

- Open an existing calendar file or create a new one, and reopen the last file you used
- Add and remove categories (with category types)
- Add and remove events with a start time, duration, category and details
- View events in a table, filtered by **category**, **month**, or both
- A warning about unsaved changes before the app closes

## Architecture

The app follows **Model-View-Presenter**:

| Project | Role |
|---|---|
| `MileStone6/` | WPF views (`MainWindow`, `AddEvent`, `AddCategory`, `CalendarData`) |
| `PresenterLibrary/` | `Presenter` (all application logic) and `ViewInterface` |
| `TestThePresenter/` | Tests that drive the presenter through a fake `TestView` and a test database |
| `Installer/` | Windows packaging project |

Because the presenter only talks to `ViewInterface`, the logic can be tested without opening any windows. A GitHub Actions workflow (`.github/workflows/dotnet-desktop.yml`) builds the solution.

## Built with

C# · .NET 8 · WPF · SQLite · GitHub Actions

## How to run

1. On Windows, open `MileStone6.sln` in Visual Studio with the **.NET desktop development** workload installed.
2. Set `MileStone6` as the startup project and press **F5**.

## Known issues

The project is nearly finished but still has some bugs. Its scope was reduced after the team shrank from three people to one.
