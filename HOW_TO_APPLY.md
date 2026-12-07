# Apply the Fuel Auditor fixes and push them to GitHub

`changes.patch` holds the bug fixes and the new console design for **Codac Logistics Delivery & Fuel Auditor**: 9 files in total (6 C# files, `README.md`, `.gitignore` and this guide). These steps apply it to your `IntroToCSharp_Zarate` repository and commit it as you, so it counts in your GitHub Contribution Activity.

## 1. Get an up-to-date copy of the repository

If you already have the repository on your PC, open a terminal (PowerShell, Git Bash or the Visual Studio terminal) in its folder and update it:

```powershell
cd C:\Users\<you>\source\repos\IntroToCSharp_Zarate
git checkout main
git pull
git status
```

If you don't have it yet, clone it:

```powershell
cd C:\Users\<you>\source\repos
git clone https://github.com/Kortzyy/IntroToCSharp_Zarate.git
cd IntroToCSharp_Zarate
```

`git status` must say `nothing to commit, working tree clean`. The patch is made for commit `5edc469` ("Update README.md"), the current `main`.

## 2. Put the patch two folders above the repository

Save `changes.patch` so the folders look like this:

```text
C:\Users\<you>\source\changes.patch                  <- the patch
C:\Users\<you>\source\repos\IntroToCSharp_Zarate     <- the repository: run every command here
```

Don't open and re-save `changes.patch` in Notepad or another editor. Changing its line endings breaks it.

## 3. Check the patch

From the repository folder (the one with `README.md`):

```powershell
git apply --check -v --whitespace=nowarn ..\..\changes.patch
```

It must print 9 `Checking patch ...` lines and no errors.

If you see `Skipped patch ...`, you are in a subfolder such as the project folder. Go back to the repository folder and try again. From a subfolder, Git silently leaves out `README.md`, `.gitignore` and `HOW_TO_APPLY.md`.

## 4. Apply the patch

```powershell
git apply --whitespace=nowarn ..\..\changes.patch
git status
```

`git status` should show 4 modified and 5 new files.

Keep `--whitespace=nowarn`. Without it, Git prints about 245 harmless warnings about the Windows line endings in the `.cs` files. Never use `--whitespace=fix`: it would damage those files.

To undo before committing: `git apply --reverse --whitespace=nowarn ..\..\changes.patch`

## 5. Check that Git uses your GitHub email

```powershell
git config user.email
```

It must print an email that is on your GitHub account (Settings → Emails), or your GitHub `noreply` email. If it prints nothing or another email, set it:

```powershell
git config --global user.name "Your Name"
git config --global user.email "the-email-on-your-github-account"
```

## 6. Commit and push

```powershell
git add -A
git commit -m "Fix input crashes and calculation bugs; polish console report"
git push origin main
```

If GitHub asks you to sign in, use your browser sign-in or a personal access token (GitHub no longer accepts your account password in the terminal).

The commit shows on your contribution graph because it is on `main` of your own repository and uses your email.

## 7. Run the app (optional)

You need the .NET 10 SDK (https://dotnet.microsoft.com/download/dotnet/10.0). In Visual Studio, open `CodacLogistics.Delivery&FuelAuditor\CodacLogistics.Delivery&FuelAuditor.slnx` and press <kbd>Ctrl</kbd> + <kbd>F5</kbd>. Or, from the repository folder:

```powershell
dotnet build "CodacLogistics.Delivery&FuelAuditor\CodacLogistics.Delivery&FuelAuditor.slnx"
dotnet run --project "CodacLogistics.Delivery&FuelAuditor\CodacLogistics.Delivery&FuelAuditor\CodacLogistics.Delivery&FuelAuditor.csproj"
```

The build should finish with 0 warnings and 0 errors.

## What the patch changes

- **No more crashes:** letters, an empty entry or a huge number now show a short error and ask again. Ending the input early (<kbd>Ctrl</kbd> + <kbd>Z</kbd>) stops with a message instead of a crash.
- **Correct results:**
  - Zero fuel shows "Not Rated" instead of a false "High Efficiency".
  - Negative amounts are rejected.
  - `100,50` is no longer read as `10050`.
  - The average divides by the actual number of days.
- **New console design:** a header, "Step 1 of 2" sections, an aligned report with a daily bar chart, color-coded results, and how much budget is left or over, with the percentage used.
- **README:** input rules, an updated flowchart and project structure, and `dotnet` run steps.
- **.gitignore:** keeps `bin/`, `obj/` and `.vs/` out of the repository.
- **No new packages.** The `.csproj` and `.slnx` are unchanged.

Before you submit, run the app once on your PC and check the report. One thing changed: `Stayed Under Budget: True` now reads `● Within Budget · PHP … remaining` (or `● Over Budget · PHP … over`).
