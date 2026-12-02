# Web deployment

Merging to `main` publishes https://projectclover-nine.vercel.app. The self-hosted runner on this PC builds the Unity web player and deploys that build. Repository-triggered Vercel builds are skipped, so the Unity project itself is never the website.

## Manual build

Use Unity 6000.6.11f1 with Web Build Support. Run from the Unity project root in PowerShell.

```powershell
$editor = 'C:/Program Files/Unity/Hub/Editor/6000.6.11f1/Editor/Unity.exe'
$game = (Get-Location).Path
$buildArgs = @(
    '-batchmode', '-nographics', '-quit',
    '-projectPath', ('"' + $game + '"'),
    '-buildTarget', 'WebGL',
    '-executeMethod', 'ProjectClover.Editor.ProjectAutomation.BuildWeb',
    '-logFile', ('"' + $game + '/unity-web.log"')
)
$build = Start-Process -FilePath $editor -ArgumentList $buildArgs -Wait -PassThru
if ($build.ExitCode -ne 0) { throw "Unity build failed. See unity-web.log." }
```

Move any previous `Builds/Web` directory before building again. Unity writes the deployable site and a copy of the Vercel configuration into that ignored directory.

Copy the contents of `Builds/Web` to a staging directory outside the Git checkout. From that directory, sign in to Vercel, link the existing project, and deploy the static export:

```powershell
npx vercel link --project projectclover --scope nolturn
npx vercel pull --environment production --yes
npx vercel build --prod
npx vercel deploy --prebuilt --prod
```

The gzip response headers in `vercel.json` are required for the generated Unity files. The manual commands above are the fallback. A merge to `main` runs `.github/workflows/web-release.yml` and does this on the runner.
