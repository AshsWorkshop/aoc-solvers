# Advent of Code: Language Randomizer

This repository contains the solvers for the [Advent of Code (AoC)](https://adventofcode.com/) puzzle challenges. The puzzles are in a variety of different programming languages as part of a randomizer challenge I put together.

## How the Randomizer Works

The randomizer selects a programming language using a weighted list based on the [TIOBE Index](https://www.tiobe.com/tiobe-index/): a tracker on the popularity of programming languages. Languages are given an integer weight based on their popularity:

| Positions | Weight |
|:---:|:---:|
| 1st - 10th | 100 |
| 11th - 20th | 80 |
| 21st - 30th | 60 |
| 31st - 40th | 40 |
| 41st - 50th | 20 |
| 51st - 100th | 1 |

> If a programming language is chosen twice in a row, the language will be rerandomized.

Programming languages that are impossible to use for one reason or another will be removed from the randomization. Currently, none have been deemed impossible.

Participants will only be allowed to use the 'standard library' for each programming language. What the 'standard library' is will change depending on the language. Additionally, features that allow for language interpolation are banned (i.e., writing a solver in another language which is then called from the selected language).

Any and all resources can be used to construct and optimized solver for the puzzle. However, it is discouraged to use resources that write the solvers for you (e.g., LLMs). This is meant to be a learning experience to have fun with. A hellish one, but I digress...

Since most participants will have either never used or heard of most of these programming languages, it is encouraged to share scripts and environment setups (e.g., Docker, Nix). Spending hours getting a specific dependency working does not need to be done more than once.

## Timeline

This randomizer challenge covers puzzles since AoC's inception in 2015 to its latest release in a more relaxed format. While participants may take as much time as they would like to optimize their solvers, we will generally spend about a week on each puzzle before moving onto the next.

There is no 'winner' for these puzzles, only bragging rights for coming up with the most optimal solution.

So, have fun!
