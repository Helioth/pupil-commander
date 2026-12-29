# Pupil Commander

Pupil Commander is a Windows program for the original **MyBrute** game by Motion Twin (mybrute.com, labrute.fr, elbruto.es and meinbrutalo.de). It created pupils for your brutes, trained them every day, and predicted what any brute would become at any level.

Sioc and niall0s wrote it between 2011 and 2013. The last version of that time was 1.2.11. Version 1.3.0 is the same program with its source code reorganised, some bugs fixed, and .NET Framework 4.8 in place of 2.0. Version 1.3.1 corrects older mistakes that 1.3.0 had kept.

## What still works

Motion Twin has closed the game: mybrute.com now only says that its web games are no longer available. The parts of the program that talked to the game therefore have nobody to talk to.

| Still works, without the game | Needs the servers of the game |
| --- | --- |
| Search engine: find brutes among your pupils or among the 999,999 brutes of the game | Creating pupils |
| Offline predictor: points, weapons, specialities and pets of a brute at any level | Training pupils |
| Scatter plot of the brutes found | Checking the levels of the opponents |
| Database manager: view, import, export and erase pupils | Brute manager: information, tournaments, passwords |
| Statistics about the stored IP addresses | Finding the ID of a brute from its name |

The source code of the second column is complete and is kept as a record of how the game worked.

## Getting started

1. Download `PupilCommander-1.3.1.zip` from the [latest release](https://github.com/Helioth/pupil-commander/releases/latest).
2. Extract the whole folder somewhere you may write, for example in your documents. The program creates its database beside itself.
3. Start `PupilCommander.exe`. It needs Windows with .NET Framework 4.8, which Windows 10 (since May 2019) and Windows 11 already have.

The program is not signed, so Windows may show a warning at the first start. You can also [build it yourself](Documentation/Building.md).

To see it at work without the game, open **Tool > Offline predictor**, type a number between 1 and 999999 in the field *ID* and change the target level.

## Documentation

| Document | For |
| --- | --- |
| [User guide](Documentation/User-Guide.md) | Using every window of the program |
| [FAQ](Documentation/FAQ.md) | Short answers to the usual questions |
| [Game mechanics](Documentation/Game-Mechanics.md) | Experience, IDs, graphic codes, opponents, IP addresses |
| [Architecture](Documentation/Architecture.md) | Finding your way in the source code |
| [Database](Documentation/Database.md) | Tables, settings, import and export files |
| [Building](Documentation/Building.md) | Compiling the program |
| [Changelog](Documentation/Changelog.md) | What changed since version 1.2.11 |
| [Credits and third-party components](Documentation/Credits.md) | Who made what, and under which licence |
| [Original user manual](Documentation/PupilCommanderUserManual.doc) (Word, 86 pages, 2012) | The complete manual of that time, with pictures of every window |
| [Original release topic](Documentation/ForumotionReleaseTopic.txt) | The announcement made on the MyBrute forum |

## Licence

Pupil Commander is free software under the [GNU General Public License, version 3](LICENSE). Some components have their own terms: see [Credits and third-party components](Documentation/Credits.md).

MyBrute, LaBrute, ElBruto and MeinBrutalo belong to Motion Twin. Pupil Commander is not a product of Motion Twin.
