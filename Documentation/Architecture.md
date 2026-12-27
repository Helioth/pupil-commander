# Architecture

Pupil Commander is a Windows Forms program in Visual Basic, for .NET Framework 4.8. The source code is in [`src/PupilCommander`](../src/PupilCommander).

## Folders

| Folder | Content | Knows about |
| --- | --- | --- |
| `Core` | Rules of the game and texts: names, keys, experience, pages of the game. No file, no network, no window. | nothing else |
| `Data` | Database, settings, import and export files | `Core` |
| `Network` | Requests to the servers of the game and to ordinary web pages | `Core` |
| `Work` | Creation, training, downloads and forecasts, on background threads | `Core`, `Data`, `Network` |
| `Forms` | The windows | everything |
| `My Project` | Files of the Visual Basic project: application settings and list of the pictures | |
| `Resources` | Pictures | |

## Where to look

| To understand | Read |
| --- | --- |
| The start of the program | `ApplicationEvents.vb`, then `MainForm_Load` in `Forms/MainForm.vb` |
| The creation of pupils | `Work/PupilCreator.vb` |
| A training | `Work/TrainingSession.vb` |
| What the program reads in a page of the game | `Core/CellPage.vb` and `Core/Tournament.vb` |
| The requests to the game | `Network/GameHttp.vb` |
| The keys of the game | `Core/SecurityKeys.vb` |
| The search among the brutes | `Work/BruteForecast.vb` and `Work/SearchCriteria.vb` |
| The tables of the database | `Data/DatabaseSchema.vb` and [Database](Database.md) |

## Shared data

`ProgramData.Current` holds what the whole program shares: the database, the settings of the three configuration windows and the list of opponents. `MainForm_Load` creates it. A window changes the settings only when the user saves.

`Database` runs every SQL request. The values always travel as parameters, never inside the text of the request. A lock allows one writing at a time, so any thread may call it.

## Background work

The creation and the training run on their own threads. They never touch a window: they call the interface `IWorkView`, which `MainForm` implements by passing each call to the thread of the window.

| Class | Role |
| --- | --- |
| `WorkControl` | Carries the requests to stop and to pause |
| `ParallelWork` | Shares a list of items between several threads |
| `PupilCreator` | Repeats: change the IP address, create the pupils, train them |
| `PupilTrainer` | Allows one training at a time |
| `TrainingSession` | One training: checks the servers, chooses the opponents, logs each pupil in and runs its fights |

A thread is never killed. The work looks at `WorkControl.MustStop` between two steps. After **STOP**, the training waits at most 3 seconds for the requests under way, then saves what was done.

## Network

`GameHttp` never raises an exception for a network error: it returns an empty response. An empty response from a server that worked before means an IP ban, which `TrainingSession` checks on the first page of the server.

Every brute had its own host name. To avoid one name lookup per brute, `ServerProxies` finds the address of each server once and uses it as a proxy.

The game is closed, so this part cannot be tried any more. During the rewriting, it was compared with version 1.2.11 on a small local server that imitates the pages the program reads: both sent the same requests, apart from the changes listed in the [changelog](Changelog.md).

## Forecasts

`Labrute.Inventory.dll` computes the future of the brutes. `BruteForecast` hides its details:

- it needs tables of an exact size, filled by position,
- it works in shared variables, so only one calculation runs at a time,
- it was compiled for eight threads,
- it had no way to stop; `StoppableCalculation` adds one.

## Behaviours kept on purpose

These look like mistakes. They were already in version 1.2.11 and are kept, so that the program gives the same results.

| Behaviour | Where |
| --- | --- |
| The upper limit of a random number is never drawn. The names therefore always start with a consonant, the largest number never appears, and the last ticked graphic code is never used unless it is alone. | `RandomNumbers`, `NameGenerator`, `GraphicCode` |
| Empty syllables are part of the lists of the name generator. | `NameGenerator` |
| The character `^` is accepted in names. | `BruteName` |
| A pupil whose name is longer than 16 characters is stored under the part before its first hyphen: `sioc-laorkeofeauv` becomes `sioc`. The usual settings of the name generator can produce such names. | `BruteName`, `PupilStore` |
| The digest exchanges two of its values at the end of each block. The game did the same. | `SecurityKeys` |
| Six opponents are chosen up to level 2, but the opponents window asks for three from level 1. | `OpponentStore`, `OpponentsPage` |
| The report on the IP addresses does not count the first network, and counts one used address too few. | `IpStore` |
| In the predictor, the levels wrap around at 9999. | `OfflinePredictorForm` |
| In the *About* window, the drag of the balls uses the horizontal speed for both directions, and the nearest cubes are drawn first. | `BouncingBalls`, `SpinningCubes` |
| "Finished creation of the unique pupil" appears even if the master could not be read. | `PupilCreator` |
