# Publishing

## 1. Build the release files

```powershell
cd E:\st2mod\MyCharMod
dotnet publish .\MyCharMod.csproj -c Release
```

The files to distribute are:

```text
MyCharMod.dll
MyCharMod.pck
MyCharMod.json
```

They are copied to:

```text
<Slay the Spire 2>\mods\MyCharMod\
```

and to the convenience folder:

```text
E:\st2mod\MyCharMod\dist\
```

Do **not** include `MyCharMod.pdb` in a normal release.

## 2. Update the manifest

Edit `MyCharMod.json` before publishing:

- `version`: increment for each release, for example `v0.1.0`;
- `description`: describe the character;
- `dependencies`: keep the BaseLib dependency;
- `min_game_version`: match the game branch you tested.

## 3. Push the source to GitHub

Create an empty repository on GitHub first. Do not add a README, `.gitignore`,
or license there if this local project already has them.

> This project is already initialized as a local Git repository, and the source
> files are staged. Set your GitHub identity before the first commit:
>
> ```powershell
> git config user.name "your GitHub name"
> git config user.email "your GitHub email"
> ```
>
> Choose a license before making the repository public if you want others to
> reuse the code.

```powershell
cd E:\st2mod\MyCharMod

git status
git commit -m "Initial character mod scaffold"

git remote add origin https://github.com/<your-name>/<repo-name>.git
git push -u origin main
```

Before `git add`, confirm that `Directory.Build.props`, `bin/`, `obj/`,
`.godot/`, and `dist/` are not staged. They are already ignored by
`.gitignore`.

If GitHub asks for a password, use a Personal Access Token or sign in through
Git Credential Manager; account passwords are not accepted for Git over HTTPS.

## 4. Upload to the Steam Workshop

1. Build the release files.
2. Copy `MyCharMod.dll`, `MyCharMod.pck`, and `MyCharMod.json` into the
   uploader workspace's `content` folder.
3. Use Mega Crit's uploader:
   <https://github.com/megacrit/sts2-mod-uploader>
4. Run:

   ```powershell
   ModUploader.exe upload -w <workspace-folder>
   ```

The Workshop item is what players subscribe to. GitHub is for source code and
issue tracking, not the normal player install path.

## 5. Version checklist

- [ ] `dotnet build` has 0 errors.
- [ ] `dotnet publish` has 0 errors.
- [ ] The three release files are present in `mods/MyCharMod` and `dist/`.
- [ ] The mod loads in-game with BaseLib enabled.
- [ ] Character select, starting deck, and one combat turn work.
- [ ] The manifest version was incremented.
- [ ] No game DLLs or extracted base-game assets are committed.
