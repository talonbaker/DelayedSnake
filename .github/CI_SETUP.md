# CI setup

## What runs

`.github/workflows/tests.yml` runs EditMode tests on every PR to `main` and on
every push to `main`. The job uses `game-ci/unity-test-runner@v4`, which boots
Unity in batch mode inside a Docker image for the project's Unity version.

## Required secrets

Set these on the repo at **Settings → Secrets and variables → Actions**:

| Secret           | What it is                                                                 |
| ---------------- | -------------------------------------------------------------------------- |
| `UNITY_LICENSE`  | Contents of your Unity personal license `.ulf` file.                       |
| `UNITY_EMAIL`    | Your Unity ID email (only needed if activating a fresh license in CI).     |
| `UNITY_PASSWORD` | Your Unity ID password (only needed if activating a fresh license in CI).  |

For a Personal license:

1. Run the [`game-ci/unity-request-activation-file`](https://game.ci/docs/github/activation) workflow once locally or from a temporary GitHub Actions run.
2. Upload the resulting `Unity_v*.alf` file to <https://license.unity3d.com/manual>.
3. Sign in, request a free Personal license, and download the `Unity_v*.ulf` file.
4. Open the `.ulf` in a text editor — the whole XML payload is the value of `UNITY_LICENSE`.

Once `UNITY_LICENSE` is set, the workflow runs hands-off.

## Local equivalent

The same EditMode tests run inside the Editor via **Window → General → Test
Runner → EditMode → Run All**.
