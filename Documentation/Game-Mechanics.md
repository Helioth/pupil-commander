# Game mechanics

What Pupil Commander knows about the original MyBrute game. Everything here comes from the source code or from the [original manual](PupilCommanderUserManual.doc). The game is closed, so none of it can be checked any more.

- [Servers](#servers)
- [Experience](#experience)
- [IDs](#ids)
- [Names](#names)
- [Graphic codes](#graphic-codes)
- [Pupils and IP addresses](#pupils-and-ip-addresses)
- [Opponents](#opponents)
- [Tournaments](#tournaments)
- [Security keys](#security-keys)

## Servers

| Code | Language | Address of a brute |
| --- | --- | --- |
| COM | English | `name.mybrute.com` |
| FR | French | `name.labrute.fr` |
| ES | Spanish | `name.elbruto.es` |
| DE | German | `name.meinbrutalo.de` |

Each server had its own brutes. The page `/cellule` of a brute, its *cell*, showed its level, its master, its pupils and its tournament.

## Experience

- A brute had 3 fights per day, and 6 on its first day.
- A victory gave 2 points, or 1 point against an opponent more than two levels lower.
- A defeat gave 1 point.
- A new XP pupil gave 1 point to its master, and 1 more each time it reached a new level.

A brute reaches level *n* with this number of points:

> xp(n) = floor(n^2.3)

Going from level *n* to level *n + 1* therefore takes (n + 1)^2.3 - n^2.3 points. Some examples:

| Level | Points needed to reach it |
| ---: | ---: |
| 2 | 4 |
| 5 | 40 |
| 10 | 199 |
| 20 | 982 |
| 50 | 8,084 |
| 100 | 39,810 |
| 200 | 196,050 |
| 400 | 965,468 |

## IDs

The game had 999,999 different brutes, numbered from 1. The server drew this number, the *ID*, when a brute was created. It decides everything that the brute receives at each level: health, strength, agility and speed, 26 weapons, 28 specialities and 5 pets. The name and the look of the brute change nothing.

This is why the future of a brute can be computed without the game. `Labrute.Inventory.dll` does this calculation.

Three of the pets are dogs. A brute can have one, two or three of them, and also a wolf and a bear.

## Names

The name of a brute was the first part of its web address. The program turns any name into that form:

- spaces become hyphens,
- the other characters are removed, except letters, digits, dots and hyphens,
- repeated dots or hyphens become one,
- a dot at the start or at the end becomes a hyphen,
- everything is written in lower case.

The longest names of the game seem to have had 16 characters: none of the 641 built-in opponents has more. The name generator stays within this length. A longer name that you type or import is kept whole.

The game did not always distinguish two names with the same first characters. For this reason a prefix has at most 5 characters.

## Graphic codes

The look of a brute is a list of 16 numbers separated by semicolons, for example `1;0;3;6;1;1;1;5;0;0;0;0;1;13;6;11`.

| Position | Meaning | Values |
| ---: | --- | --- |
| 1 | Sex | 0 male, 1 female (`%` made the brute invisible) |
| 2 | Clothes | 0 plain, 1 detailed |
| 3 | Muscles (men) | 0 to 7 |
| 4 | Hair | 0 to 11 |
| 5 | Beard (men) or hair decoration (women) | 0 to 5 |
| 6 | T-shirt (men) | 0 no, 1 yes |
| 7 | Shorts | 0 short for men and long for women, 1 the opposite |
| 8 | Overall dress | 0 to 6 |
| 9 to 11 | Unknown | 0 |
| 12 | Skin | -1 (black) to 5 |
| 13 | Colour of the hair | -1 to 9 |
| 14 | First colour of the clothes | -1 to 19 |
| 15 | Second colour of the clothes and colour of the eyes | -1 to 19 |
| 16 | Colour of the T-shirt (men) | -1 to 19 |

## Pupils and IP addresses

A new pupil gave experience to its master only if both conditions were true:

- fewer than two pupils of that server came from this IP address,
- none of them had the same master.

One address could therefore give up to 8 XP pupils: two for each of the four servers. The program stored every address it used, to avoid creating useless pupils later.

A server stopped answering an address after about 1,000 pages in one day.

### Estimate of the IP pool

**Stored IP stats** guesses how many addresses your provider can give, from the ones already seen:

1. Count the different addresses, *A*, and the different networks (the first three numbers of the addresses), *N*.
2. The size of the pool is N × 255 / (1 - N / A). When almost every address brings a new network, many networks are still unknown and the estimate grows. When every address has its own network, the formula has no result: the program then uses (A - 1) / A in place of N / A.

For each server where at least one pupil gave experience:

3. An address is used up after two XP pupils, or after one pupil that gave no experience. *U* is the number of used addresses, *S* the number that gave experience and *F* the number that did not.
4. The remaining addresses are (pool - U) × S / (S + F).

## Opponents

A pupil fought opponents two levels below its own: they were easier to beat and still gave 2 points. When there were not enough of them, the program took the next level, then the level of the pupil itself. Without any opponent, the pupil did not fight.

The program chose 6 opponents for the pupils up to level 2 and 3 for the others, once for the whole training: all the pupils of the same level and server fought the same opponents.

The pupils of levels 0, 1 and 2 all look for their opponents at level 0. This is why the opponents window asks for 6 opponents at level 0 and for 3 at each other level.

## Tournaments

A tournament had one fight every hour, from 5h to 21h. A brute had to be registered beforehand.

## Security keys

The game asked for a key with every creation and every fight, to keep programs out. The source code computes them in [`SecurityKeys.vb`](../src/PupilCommander/Core/SecurityKeys.vb):

- the fight key and the header `X-Http-Magic` use a digest derived from SHA-1, with ten rounds, other constants and another alphabet,
- the creation key uses the first 12 digits of an MD5 digest.

These keys only mattered to servers that no longer exist.
