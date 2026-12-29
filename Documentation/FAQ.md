# FAQ

These answers are for version 1.3.1. The program also has its own FAQ (**MyBrute Help > Pupil Commander FAQ**) and the [original manual](PupilCommanderUserManual.doc) has a longer one. Both were written while the game was open, and are kept as they were.

## Today

**Can I still create or train pupils?**
No. Motion Twin closed the servers of the game. The buttons are still there, but the log only reports errors.

**What can I still do?**
Search among all the brutes of the game, see the future of any brute, and view, import and export an old database of pupils. See the [README](../README.md#what-still-works).

**Can I open my old database?**
Yes. Put your `PupilCommander.s3db` beside the program. A database of an older version gets the missing columns when it is opened. Keep a copy first.

**Does the program need a server of its own?**
No. The manual says that some calculations came from a server. In version 1.2.11 they were already part of the program.

**Why does it not run on Linux or macOS?**
It uses Windows Forms and .NET Framework 4.8. It starts under Wine with Wine Mono, which is how versions 1.3.0 and 1.3.1 were tested, but some buttons appear without their text there.

## The program

**Which files does it need?**
Everything in the folder of the downloaded ZIP file, including the folders `x86` and `x64`. The program adds its database and an empty IP resetter at the first start.

**Why can I not open two copies?**
On purpose: it prevented the mass creation of pupils.

**The window disappeared.**
It was minimised. Click on its icon near the clock.

**What are the options of the command line?**
`-create` creates pupils and `-fights` trains them as soon as the program starts.

**Can I use other windows while pupils are being created or trained?**
Yes.

## Database

**What is the format of an import file?**
One pupil per line: `name;id;master;server;password`. Only the name, the server and the password matter. See [the details](Database.md#import-and-export-files).

**I do not know the IDs of my pupils.**
Leave them empty. The training read them in the game. Without the game, the search engine and the predictor cannot do anything for a pupil without its ID.

**Why are the levels not imported?**
The training read the real level of each pupil, so an imported pupil starts at level -1, which means unknown. To keep the levels, change them in the database with an SQLite program.

**Why do some of my pupils have a name without its end?**
Before version 1.3.1, a pupil with a name longer than 16 characters was stored under the part before its first hyphen: `sioc-laorkeofeauv` became `sioc`. The program cannot guess the missing part. If you have an older file with the whole names, erase the pupils with a cut name, then import that file: the names are now kept whole.

**Are my passwords safe?**
No. They are plain text in the database and in the exported files.

**How do I forget the IP addresses?**
Open the database in an SQLite program and run `DELETE FROM ips`.

## Search engine and predictor

**Why does the first search take so long?**
Every level must be computed from the previous one, for every brute. The next searches at the same level are immediate.

**Can I choose the future of my brute?**
No. The game drew its ID at random when the brute was created, and the ID decides everything. See [IDs](Game-Mechanics.md#ids).

**Why do two brutes have the same ID?**
There are only 999,999 of them. Two brutes with the same ID are clones: they receive the same things at the same levels.

## Pupils and training (history)

**What is an XP pupil?**
A pupil that gives experience to its master. See [pupils and IP addresses](Game-Mechanics.md#pupils-and-ip-addresses).

**Why did I need to change my IP address?**
An address could give experience only twice on each server, and only once for each master.

**Why is the shortest delay 5 seconds?**
To limit the number of pupils created, and the load on the servers.

**What are BE and TM?**
A *Brutal Error* was a failure of a game server. The *Technical Maintenance* happened every night at about 4:00, Central European Time.

**What was an IP ban?**
After about 1,000 pages in a day, a server stopped answering an address until the next maintenance.

**Why did some pupils not fight?**
Usually for one of these reasons: their server was not ticked, they had been trained a few hours before, there was no opponent at their level, or their password was wrong.

**What about pupils from Brutal Combo?**
The [original manual](PupilCommanderUserManual.doc) explains how to export them, in its FAQ.
