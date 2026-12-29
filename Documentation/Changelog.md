# Changelog

This page describes versions 1.3.0 and 1.3.1. The history of the older versions, back to the first one in August 2011, is in [`VersionHistory.txt`](../src/PupilCommander/VersionHistory.txt). The program shows it in **Tool > Version history**.

## 1.3.1 (29 December 2026)

This version corrects mistakes that version 1.3.0 had kept from version 1.2.11.

**How it was checked.** Each correction was compared with version 1.3.0 under Wine, in the windows and on the local imitation of the game. This version has not been tried on a real Windows computer.

### Names and graphics

- The highest value of a random choice was never drawn. The last ticked graphic code is now used, the number at the end and the number of syllables reach their maximum, and *z* and *9* appear in the random sequences. Random graphics now also give women, detailed clothes, T-shirts and the other shape of shorts.
- Half of the pronounceable names now start with a vowel. Before, this only happened after an empty syllable.
- The name generator could draw an empty syllable, and even invent a name with nothing after the prefix.
- The names invented by the program have at most 16 characters. With the usual settings, about 5 % of them were longer.
- A pupil with a name longer than 16 characters was stored under the part before its first hyphen: `sioc-laorkeofeauv` became `sioc`. A name is no longer cut, neither for a pupil nor for a master or an opponent. The pupils already stored under a cut name are not corrected, because the database does not contain the rest of their name. The [FAQ](FAQ.md#database) says how to get them back from an older file.
- The character `^` was accepted in names. It is now removed. The training corrects the names already stored, as it does for the other characters.
- Removing a character could leave two hyphens or two dots in a row. They now become one.
- The prefix is limited to 5 characters again. Version 1.3.0 had lost this limit.
- The limits of the number at the end have at most 9 digits. A number that was too large became 0.

### Opponents

- When a server had brutes of an unknown level but none at level 0, the opponents window asked for 3 opponents at level 0. It now asks for 6.
- The window and the choice of the opponents now use the same rule, written in one place. The numbers themselves were right: see [Opponents](Game-Mechanics.md#opponents).

### IP addresses

- The report counted one network too few, and one used address too few for each server. The estimates change a little.
- The report showed an infinite ratio when the only stored address was unknown, after the creation of a unique pupil.

### Unique pupil

- "Finished creation of the unique pupil" appeared even if the master could not be read. The log now says that the pupil was not created.

## 1.3.0 (27 December 2026)

The source code was reorganised after the game had closed. The windows, the database and the results stay the same, except for the changes below.

**How it was checked.** The windows, the calculations, the database and the files were compared with version 1.2.11 under Wine. The network part was compared on a local imitation of the game. This version has not been tried on a real Windows computer, nor on the real servers.

### Program

- .NET Framework 4.8 replaces 2.0.
- System.Data.SQLite 1.0.119 replaces 1.0.77. The libraries are now files beside the program instead of being extracted at the first start.
- Microsoft Visual Basic PowerPacks is no longer needed. It only drew rectangles: the bars of points of the offline predictor and the border of the *About* window. The program now draws them itself.

### Bugs fixed: creation and training

- After the creation of a unique pupil, the program believed that a creation was still running.
- The number of threads chosen by the user was ignored when it was lower than the number of processors.
- A network failure right after the login was taken for a missing pupil, which could then be erased.
- When the training ended by itself after 15 seconds, the remaining pupils still fought. The trainings done are now also saved after **STOP**.
- The state of the servers seen by the first training was used again by the next ones.
- An error page of a server was taken for an IP ban.
- The scheduler compared the hours and the minutes separately. It now uses the real times, and the **FIGHTS** button comes back after a pause.
- With an order of servers, the servers were checked again and again. They are now checked once for each new server.
- Error messages were lost when several arrived together.
- The speed was shown as "NaN" at the start of a training.

### Bugs fixed: database and settings

- A name or a password with an apostrophe broke the SQL requests.
- An import with a wrong line stopped in the middle. The whole file is now checked first. Unknown servers are refused, and files with Unix line endings are accepted.
- An import could be started twice.
- Masters appeared several times in the list with the "all" filter.
- A line without the form `SERVER;name` in the list of opponents crashed the window and lost the settings. It is now left out.
- **CHECK YOUR OPPONENTS** forgot the fight settings that were not saved yet.
- The delay and the other number fields could not be typed normally.
- Closing the window of the unique pupil without **OK** left its box ticked.
- Removing all the graphic codes did not count as a change to save.
- *Copy* in the deletion window did not copy the list.

### Bugs fixed: search engine and predictor

- Crossing out the second or the third dog had no effect. It now means fewer than two or three dogs.
- A database with a single pupil was refused.
- An invalid number crashed the search. An empty level gave no message.
- The scatter plot failed when all the brutes had the same number of pets and specialities.
- The search engine and the predictor could mix their calculations. A calculation now also stops when its window closes.
- Clicking on a second brute in the results showed its name with the values of another level.
- The predictor showed the wrong brute when it was opened from the brute manager while the search engine was open.

### Bugs fixed: brute manager

- A rank such as 1,234 could be read as 11,234.
- **ADD BRUTE TO DATABASE** looked available without a name, or for a brute already in the database.
- Nothing was said when the server refused a new password or did not confirm a registration.
- The tooltips disappeared after a download.
- A brute added with a typed master was stored with the master "na".
- The icons beside the masters did not react when the program was started with `-create` or `-fights`.

### Texts

- "You IP" is now "Your IP", "tournement" is "tournament" and "statisticalfigures" is "statistical figures".
- A missing brute is announced as a missing brute, and no longer as a missing master.

### Source code

- The main form had 3,760 lines, and the other windows used its public variables. Its work is now divided between small classes that do not share public variables: see [Architecture](Architecture.md).
- `Option Strict` is on everywhere. There is no `GoTo` and no empty `Catch` left.
- The SQL requests use parameters.
- Procedures without any caller, disabled code and unused pictures were removed.
