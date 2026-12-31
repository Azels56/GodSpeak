# GodSpeak

> *In memory of Terry A. Davis (1969–2018), creator of TempleOS.*

A lightweight C# (.NET) console tribute to **TempleOS's GodSpeak** feature. Using the classic `HAPPY.txt` word list, it generates random stream-of-consciousness phrases directly in your terminal.

---

## Background

In [TempleOS](https://en.wikipedia.org/wiki/TempleOS), Terry A. Davis built **GodSpeak** as an oracle that picked random words from a curated dictionary (`HAPPY.TXT`) as a way of conversing with God. This small console recreation honors that legacy in C#.

---

## Features

- Loads the 712-entry `HAPPY.txt` word list relative to the executable (no hardcoded drive paths).
- Prints a randomly generated phrase prefixed with `God says...`.
- Supports an optional CLI argument to customize how many words are generated (defaults to `30`).

---

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download) (or newer)

### Run
```bash
git clone https://github.com/Azels56/GodSpeak.git
cd GodSpeak

# Default (30 words)
dotnet run

# Custom word count (e.g., 15 words)
dotnet run -- 15
```

### Example Output
```text
God says... Heaven Cosmos Peace Light Angel Wisdom Grace ...
```
