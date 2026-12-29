# Database

Pupil Commander keeps everything in one SQLite 3 file, without encryption. The file is beside the program and has its name: `PupilCommander.exe` uses `PupilCommander.s3db`.

It contains passwords as plain text. Do not publish it. The `.gitignore` file of this repository leaves out `*.s3db` and the exported files.

The tables are created in [`DatabaseSchema.vb`](../src/PupilCommander/Data/DatabaseSchema.vb). Every table has an automatic key, `idsql`. A yes/no column holds 1 or 0.

## Tables

### `pupils`

| Column | Meaning |
| --- | --- |
| `name` | Name, in the form used in web addresses |
| `id` | ID of the brute in the game, or -1 if unknown |
| `master` | Name of the master, in lower case |
| `server` | `COM`, `FR`, `ES` or `DE` |
| `password` | Password, as plain text |
| `level` | Level, or -1 if unknown |
| `timestamp` | Last training: seconds since 1 January 2011 at 01:01:01, local time |

### `opponents`

`name`, `level` (-1 if unknown) and `server`. A new database receives the 641 opponents of [`BuiltInOpponents.txt`](../src/PupilCommander/Data/BuiltInOpponents.txt).

### `ips`

One row per pupil created: `ip`, `server`, `master` and `xp`. The last column is 1 if the pupil gave experience, 0 if it did not, and -1 for the rows written before version 1.2.0.

### `config` (one row)

| Columns | Meaning |
| --- | --- |
| `com1`, `com2`, `fr1`, `fr2`, `es1`, `es2`, `de1`, `de2` | Names of the masters |
| `pwdcom1` ... `pwdde2` | Passwords of their pupils |
| `oncom1` ... `onde2` | Master enabled |
| `ipgetter`, `ipresetter`, `delay` | Change of IP address |
| `traincreate` | Do fights while creating |
| `warningfights` | Show the warning before the fights |
| `autodelete` | Erase the missing pupils without asking |

### `fightsconfig` (one row)

| Columns | Meaning |
| --- | --- |
| `nthread` | Number of threads |
| `skip`, `hours` | Skip the pupils trained less than this number of hours ago |
| `com`, `fr`, `es`, `de` | Servers to train on |
| `serverorderenabled`, `serverorder` | Order of the servers, for example `DE->ES->COM->FR` |
| `skipipban` | Skip a server after an IP ban |
| `descending` | Highest levels first |
| `erasenotexist` | Erase the pupils that no longer exist |
| `exitfights` | End the training after 15 seconds without any finished pupil |
| `scheduler1`, `h1`, `m1`, `h2`, `m2` | First pause: enabled, start and end |
| `scheduler2`, `h3`, `m3`, `h4`, `m4` | Second pause |

### `gfxnameconfig` (one row)

| Columns | Meaning |
| --- | --- |
| `prefix`, `prefixtext` | Prefix of the names |
| `number`, `numbermin`, `numbermax` | Number at the end |
| `randomonly`, `randomonlylen`, `numchar`, `numonly`, `charonly` | Random sequence: length and characters |
| `pron`, `pronmin`, `pronmax` | Pronounceable name: number of syllables |
| `randomgfx`, `samegfx`, `samegfxcode`, `listgfx` | Choice of the graphic code |

### `gfx`

The list of graphic codes: `code` and `enabled`.

## Databases of older versions

Versions 1.1.0, 1.1.2, 1.1.4, 1.1.5, 1.2.0, 1.2.6 and 1.2.10 added columns. When the program opens an older database, it adds the missing ones with their usual values. Versions 1.3.0 and 1.3.1 did not change the tables, so version 1.2.11 can still open the same file.

## Import and export files

An exported file has a title, then one pupil per line:

```
name;id;master;server;password;level
```

An imported file has the same format. The title and the level are optional. This is a valid file:

```
sioc-nut14;856729;spczpdygj;COM;mypassword
sioc-aafe3;;;ES;mypassword
sioc-dwqr;;;DE;
```

| Field | Rule |
| --- | --- |
| Name | Required. Kept whole, even with more than 16 characters |
| ID, master, password | May be empty, but the semicolons must stay |
| Server | Required: `COM`, `FR`, `ES` or `DE` |
| Level | Ignored |

If one line is wrong, nothing is imported. When a pupil is there twice, only the oldest row stays.

## Repairing a database

1. Close the program and copy the database somewhere else.
2. Open the copy in an SQLite program and run `PRAGMA integrity_check`.
3. Export what can still be read with `SELECT name, id, master, server, password FROM pupils`, with semicolons between the columns.
4. Move the damaged file away, start the program, which creates a new database, and import the exported file.
