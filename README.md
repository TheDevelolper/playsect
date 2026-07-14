# Playsect

A .NET tool that automates [Git Bisect](https://git-scm.com/docs/git-bisect) with [Playwright](https://playwright.dev/) browser tests. Automatically finds the commit that introduced a bug by running your Playwright test against each commit in a bisect range.

## Why?

You know _what_ broke — your Playwright test fails. You know roughly _when_ — a range of commits. But manually bisecting and running the browser test at each step is tedious and error-prone. Playsect handles the entire workflow: bisecting, checking out each commit, building, running Playwright, and marking commits as good or bad.

## How It Works

All the user needs to do is to identify a test.

1. Runs the test against `HEAD`.
2. If the test passes, there is no regression to bisect.
3. If the test fails, search backwards through history using exponentially increasing offsets:
   - `HEAD~1`
   - `HEAD~2`
   - `HEAD~4`
   - `HEAD~8`
   - `HEAD~16`
   - ...
4. Continue until a known good revision is found.
5. Start `git bisect` using:
   - Good revision: the first passing revision found.
   - Bad revision: `HEAD`.
6. Allow `git bisect` to perform the binary search between those two revisions, running the test after each checkout until the first bad commit is identified.

## Prerequisites

- [.NET 9.0+](https://dotnet.microsoft.com/download) SDK
- [Git](https://git-scm.com/) installed and on your PATH
- [Playwright for .NET](https://playwright.dev/dotnet/) browsers installed (`pwsh bin/Debug/netX/playwright.ps1 install`)

## Installation

```bash
dotnet tool install --global playsect
```

Or build from source:

```bash
git clone https://github.com/your-org/playsect.git
cd playsect
dotnet build
```

## Usage

```bash
playsect bisect --bad HEAD~20 --good HEAD~5 --test "tests/MyTest.cs"
```

### Options

| Flag              | Description                                                                  |
| ----------------- | ---------------------------------------------------------------------------- |
| `--bad`           | The commit known to have the regression (required)                           |
| `--good`          | The commit known to be working (required)                                    |
| `--test`          | Path to the Playwright test file or test name to run (required)              |
| `--project`       | Path to the .csproj to build at each step (default: auto-detect)             |
| `--build-command` | Custom build command to run at each commit (default: `dotnet build`)         |
| `--test-command`  | Custom test command to run Playwright (default: auto-detected)               |
| `--setup`         | Shell command to run after checkout but before build (e.g. `dotnet restore`) |
| `--timeout`       | Timeout in seconds for each Playwright test run (default: 120)               |
| `--verbose`       | Print full build and test output for each commit                             |

### Example

```bash
playsect bisect \
  --bad abc1234 \
  --good def5678 \
  --test "tests/LoginTests.cs" \
  --project "src/WebApp/WebApp.csproj" \
  --setup "dotnet restore" \
  --verbose
```

### Custom Test Command

If your test runner needs specific flags:

```bash
playsect bisect \
  --bad HEAD~30 --good HEAD~10 \
  --test "Login test" \
  --test-command "dotnet test --filter 'Login test' --logger 'trx;LogFileName=results.trx'"
```

## Output

```
playsect v1.0.0
Bisecting 25 commits between abc1234 and def5678

[1/5] Checking out 1a2b3c4...
  Building... OK
  Running Playwright test... FAIL (2.3s)

[2/5] Checking out 5d6e7f8...
  Building... OK
  Running Playwright test... PASS (1.9s)

...

Bisect complete!
  Bad commit:  3f4g5h6 - "Add new feature X"
  Introduced the failure in "Login test"
  Bisect steps: 5
```

## Exit Codes

| Code | Meaning                                                  |
| ---- | -------------------------------------------------------- |
| 0    | Bisect completed, bad commit found                       |
| 1    | Error (invalid arguments, git error, build failure)      |
| 2    | Bisect completed but could not narrow to a single commit |

## Development

```bash
git clone https://github.com/your-org/playsect.git
cd playsect
dotnet build
dotnet run --project src/Playsect -- --help
```

### Running Tests

```bash
dotnet test
```

## License

MIT
