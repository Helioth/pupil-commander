# User guide

This guide describes version 1.3.1. The [original manual](PupilCommanderUserManual.doc) covers the same windows in more detail and with pictures; it was written for version 1.2.10 and earlier.

The game is closed. The sections marked **(game)** describe functions that need its servers and that no longer give any result.

- [Starting the program](#starting-the-program)
- [Main window](#main-window)
- [Names and graphics](#names-and-graphics)
- [Fights and opponents (game)](#fights-and-opponents-game)
- [Creating pupils (game)](#creating-pupils-game)
- [Database manager](#database-manager)
- [Search engine](#search-engine)
- [Offline predictor](#offline-predictor)
- [Brute manager (game)](#brute-manager-game)
- [Stored IP stats](#stored-ip-stats)
- [Problems at startup](#problems-at-startup)

## Starting the program

Put the program and the files delivered with it in a folder where you may write. The first start creates two files there:

- `PupilCommander.s3db`, the database: your pupils, their passwords and all the settings. It takes the name of the program, so renaming `PupilCommander.exe` makes it use another database.
- `PupilCommander-IPResetter.bat`, an empty batch file for the change of IP address.

Only one copy of the program runs at a time. A database made by an older version is updated when it is opened.

Two options start the work at once: `PupilCommander.exe -create` creates pupils and `PupilCommander.exe -fights` trains them.

Passwords are stored as plain text in the database. Do not give this file to anyone.

## Main window

**Configuration** lists up to eight masters, two for each server (COM, FR, ES and DE). For each one, enter its name and the password that its pupils will receive, and tick *Enabled?* to create pupils for it. The orange icon beside a name opens the brute manager with this master.

| Field | Meaning |
| --- | --- |
| Delay for the router reconnect | Seconds to wait after the start of the IP resetter. The minimum is 5. |
| IP getter URL | A web page that shows your IP address. The icon on the right tests it. The address must start with `http://`. |
| IP resetter file | The batch file that changes your IP address. It must be in the folder of the program. |

**SAVE THE CONFIGURATION** writes these fields in the database. If you forget, the program asks before it creates pupils or closes.

**Actions** has three buttons:

- **CREATE** starts the creation of pupils.
- **FIGHTS** starts the training. The same button then pauses it and resumes it.
- **STOP** ends both. The requests already sent get a few seconds to finish.

A button is green while its work is running and blue during a pause. *Do fights while creating* trains all the pupils after each round of creation.

**Current database statistics** counts the pupils by server and by master. **Output log** shows the last 1,000 messages, the most recent one first.

Minimising the window hides it: only the icon near the clock remains. Click on it to bring the window back.

## Names and graphics

This window decides the names and the look of the new pupils. Open it from the head icon of the main window. The example of a random name works without the game.

**Names.** The parts below can be combined, in this order:

1. *Prefix*: at most 5 characters.
2. *Totally random sequence*: a number of characters taken among letters and digits, digits only or letters only.
3. *Pronounceable name*: a number of syllables between the two limits, both included. Half of these names start with a consonant, the others with a vowel.
4. *Number at the end*: a number between the two limits, both included, with at most 9 digits.

The whole name has at most 16 characters. When your choices need more, the program keeps the prefix and the number, and shortens the rest: shorter syllables first, then fewer of them.

**Graphics.** Choose one of these:

- *Use random graphics*.
- *Use the same graphic for all pupils*: one [graphic code](Game-Mechanics.md#graphic-codes). The program could also read the code of an existing brute.
- *Randomly select graphics among an editable list*: one of the ticked codes of the list. If none is ticked, the look is random.

## Fights and opponents (game)

Open this window from the sword icon of the main window. The settings are on five tabs.

| Tab | Setting |
| --- | --- |
| Selected pupils | Servers to train on; highest levels first; order of the servers |
| Speed | Number of threads (pupils trained at the same time); skip a server after an IP ban; skip the pupils trained less than a number of hours ago |
| Database cleanup | Erase from the database the pupils that no longer exist, after a confirmation |
| Exception handling | End the training when no pupil is finished for 15 seconds |
| Scheduler | One or two parts of the day during which no pupil is created |

A pause of the scheduler must start and end on the same day. For a pause over midnight, use both intervals, for example 22:00 to 23:59 and 0:00 to 6:00.

**Opponents.** The left side is a text with one `SERVER;name` per line. You do not have to sort it. The lines that start with `#` are titles. **CHECK YOUR OPPONENTS** read the level of each one, sorted the list and showed on the right what was missing. A new database already contains 641 opponents.

See [how opponents were chosen](Game-Mechanics.md#opponents).

## Creating pupils (game)

After **CREATE**, the program repeated these steps until **STOP**:

1. Wait if the scheduler forbids the creation at this time of the day.
2. Start the IP resetter, wait for the delay, then wait for the connection to come back.
3. Read the new IP address. If it did not change, start again.
4. Create a pupil for each enabled master, unless the address was already used up for it.
5. Train all the pupils, if *Do fights while creating* is ticked.

Only the pupils that gave experience to their master received a password and were stored. The others were left without a password, and the game erased them after some days.

*Create a unique custom brute* asked for the name, the server, the master and the password of a single pupil. It did not change the IP address.

## Database manager

**Current database statistics**, on the right, counts the pupils by server or by level, then by master. The arrow changes the order.

**Selection of data.** *ALL DATA* takes every pupil. *BY SERVER*, *BY MASTER* and *BY LEVEL* can be combined: press the button, then choose one or more rows in its list. A green button is active. Above 50,000 pupils, the program asks whether to show them all.

**Actions on selected data**

- **EXPORT TO PLAIN TEXT** writes `PupilCommander.EXPORT.TXT` beside the database.
- **ERASE FROM DATABASE** erases the pupils of the selection after a confirmation. It cannot be undone.

**Import data.** The folder icon reads a [text file](Database.md#import-and-export-files) with one pupil per line. The whole file is checked first: if one line is wrong, nothing is imported and the message gives its number. Pupils that are already in the database are not added a second time.

The green plus adds one pupil, after checking with the server that it exists **(game)**. The red minus erases one pupil.

## Search engine

**Tool > Search Engine** finds the brutes that will have what you want at a given level. It searches the pupils of your database, or all the 999,999 brutes of the game with the box at the top.

1. Enter the target level.
2. Choose the conditions. A brute must fulfil all of them.
3. Press **Start search**.

| Condition | How |
| --- | --- |
| Weapons | Tick the ones the brute must have. |
| Specialities and pets | One click: the brute must have it. Two clicks: the brute must not have it (crossed out). Three clicks: no condition. |
| Dogs | The three dogs stand for one, two and three dogs. Crossing out the third one asks for fewer than three dogs. |
| Points and numbers | Type a number. An empty field does not count. |
| Condition list | *>= more than...* keeps the brutes that have at least the numbers you typed. *< less than...* keeps the ones that have less. It only applies to the numbers. |

The first search at a level computes every brute, which takes time with the whole game or at a high level. The next searches at the same level are immediate. **Refine search** searches only among the brutes already found.

The list shows at most 999 brutes. Up to 20 results, it is coloured at once; above, press the colour icon:

- a blue name opens the brute in the offline predictor,
- the best value of each column is green and the worst one is red,
- an ID in italics belongs to several brutes of the list.

The chart icon draws all the brutes of the database, or of the game, as dots: strength, agility and speed together from left to right, pets and specialities together from bottom to top. Click on a dot to see its brutes, at most 30.

**Example.** Tick the box at the top, then enter level 100, *Agility* 100 and *# pets* 3. Three brutes of the whole game fulfil these conditions: 58990, 73066 and 726623.

## Offline predictor

**Tool > Offline predictor** shows the points, the weapons, the specialities and the pets of one brute at any level up to 9998. Enter its ID, between 1 and 999999, then change the level with the arrows, with the buttons 100, 200, 400 and 600, or by typing it.

The ID could also be read from the name and the server of a brute **(game)**.

The predictor and the search engine share the same calculation. While one is computing, the other one asks you to wait.

## Brute manager (game)

**Tool > Brute Manager** gathered everything about one brute: ID, graphic code, level, experience, rank, master, clan, victories and pupils.

It also showed the tournament of the day hour by hour, from 5h to 21h. A green hour was a victory, a red one a defeat and a yellow one a fight still to come. A click on an hour opened the fight. A click on a level or on a name opened the opponent in the offline predictor.

Four buttons acted on the brute: test its password, change it (4 to 20 characters), register the brute for the next tournament, and add it to the database.

## Stored IP stats

**Tool > Stored IP stats** describes the IP addresses that created pupils, and estimates how many more your provider could give. See [the formula](Game-Mechanics.md#estimate-of-the-ip-pool).

## Problems at startup

| Problem | What to do |
| --- | --- |
| "Application already running" | Another copy is open, perhaps hidden near the clock. |
| The program cannot create its database | Move it to a folder where you may write. Do not start it from inside a ZIP file. |
| A message about .NET | Install .NET Framework 4.8. |
| A message about `SQLite.Interop.dll` | Keep the folders `x86` and `x64` beside the program. |
| "database disk image is malformed" | The database is damaged. See [Repairing a database](Database.md#repairing-a-database). |
