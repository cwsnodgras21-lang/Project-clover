# Web deployment

Every pull request and every merge to `main` is built by `.github/workflows/web.yml`. GitHub Actions compiles the Unity Web player, then deploys `Builds/Web`. Vercel does not build the repository. The root `vercel.json` disables Git-triggered Vercel deployments so a source push cannot replace the playable site.

Before the first automatic deploy, add these repository secrets under GitHub Settings, Secrets and variables, Actions:

| Secret | Value |
| --- | --- |
| `UNITY_LICENSE` | Contents of the Personal `.ulf` file. In Unity Hub, open Preferences, Licenses, choose Add, and get a free personal license so Hub writes the file. |
| `UNITY_EMAIL` | Unity account email. |
| `UNITY_PASSWORD` | Unity account password. Avoid special characters; GameCI has failed on those. |
| `VERCEL_TOKEN` | A Vercel token from Account Settings, Tokens. |
| `VERCEL_ORG_ID` | `orgId` from `.vercel/project.json` after linking. |
| `VERCEL_PROJECT_ID` | `projectId` from the same file. Link the existing project with `npx vercel link --project projectclover --scope noiturn`. |

A pull request comment contains that build's preview URL. A merge to `main` updates production.

## Manual build

Use this when you want a local Web player. Unity 6000.3.29f1 needs Web Build Support installed. Run from the Unity project root in PowerShell, with the project closed in the Editor.

```powershell
$editor = 'C:/Program Files/Unity/Hub/Editor/6000.3.29f1/Editor/Unity.exe'
$game = (Get-Location).Path
$buildArgs = @(
    '-batchmode', '-nographics', '-quit',
    '-projectPath', ('"' + $game + '"'),
    '-buildTarget', 'WebGL',
    '-executeMethod', 'ProjectClover.Editor.ProjectAutomation.BuildWeb',
    '-logFile', ('"' + $game + '/Artifacts/unity-web.log"')
)
$build = Start-Process -FilePath $editor -ArgumentList $buildArgs -Wait -PassThru
if ($build.ExitCode -ne 0) { throw "Unity build failed. See Artifacts/unity-web.log." }
```

Move any previous `Builds/Web` directory before building again. Unity writes the deployable site and a copy of `vercel.json` into that ignored directory.

Copy the contents of `Builds/Web` to a staging directory outside the Git checkout. From that directory, sign in to Vercel, link the existing project, and deploy the static export:

```powershell
npx vercel link --project projectclover --scope noiturn
npx vercel pull --environment production --yes
npx vercel build --prod
npx vercel deploy --prebuilt --prod
```

The gzip response headers in `deploy/web/vercel.json` are copied into the build and are required for the generated Unity files. The root `vercel.json` is separate: it only stops Vercel from deploying the Unity source on a Git push.
