# CI (GitHub Actions)

`ci/workflows/ci.yml` is the project's GitHub Actions workflow. It lives here
instead of `.github/workflows/` because the account that pushed the port has
no `workflow` permission. To turn it on, a maintainer with that permission runs:

```bash
mkdir -p .github/workflows
git mv ci/workflows/ci.yml .github/workflows/ci.yml
git commit -m "Enable the CI workflow"
git push
```

## Jobs

| Job | Needs Unity license | What it does |
| --- | --- | --- |
| `data` | no | `python3 Tools/check_data.py`: every JSON parses and days.json is complete |
| `license` | no | Checks whether the Unity secrets exist; without them the Unity jobs are skipped |
| `tests` | yes | game-ci/unity-test-runner: EditMode and PlayMode tests |
| `build` | yes | game-ci/unity-builder: Linux, Windows and WebGL players as artifacts |

## Secrets (Settings → Secrets and variables → Actions)

None of these are set yet.

| Secret | Value |
| --- | --- |
| `UNITY_LICENSE` | Contents of the `Unity_lic.ulf` file of a Personal license |
| `UNITY_EMAIL` | Email of the Unity account |
| `UNITY_PASSWORD` | Password of the Unity account |

See https://game.ci/docs/github/activation for how to get the `.ulf` file.
