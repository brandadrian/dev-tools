# dev-tools

[![Build](https://github.com/brandadrian/dev-tools/actions/workflows/build.yml/badge.svg)](https://github.com/brandadrian/dev-tools/actions/workflows/build.yml)
[![Docs](https://github.com/brandadrian/dev-tools/actions/workflows/docs.yml/badge.svg)](https://github.com/brandadrian/dev-tools/actions/workflows/docs.yml)
[![Coverage](https://raw.githubusercontent.com/brandadrian/dev-tools/main/badges/coverage.svg)](https://github.com/brandadrian/dev-tools/actions/workflows/build.yml)
[![Package](https://img.shields.io/badge/package-GitHub%20Packages-blue?logo=github)](https://github.com/brandadrian/dev-tools/pkgs/nuget/DevTools)
[![License](https://img.shields.io/github/license/brandadrian/dev-tools)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](global.json)

Simple command line application with developer helpers

## Table of contents

- [Getting started](#getting-started)
  - [Clone](#clone)
  - [Build](#build)
  - [Install as a global tool](#install-as-a-global-tool)
  - [Uninstall](#uninstall)
- [Features and examples](#features-and-examples)
  - [env-check](#env-check)
  - [kube-merge](#kube-merge)
  - [uuid-v4](#uuid-v4)
  - [uuid-v7](#uuid-v7)
  - [snowflake](#snowflake)
  - [base64-encode](#base64-encode)
  - [base64-decode](#base64-decode)
  - [sync-repos](#sync-repos)
  - [sync-main-branches](#sync-main-branches)
  - [to-upper](#to-upper)
  - [to-lower](#to-lower)
  - [Help](#help)

## Getting started

### Clone

```bash
git clone https://github.com/brandadrian/dev-tools.git
cd dev-tools
```

### Build

From the repository root:

```bash
dotnet build DevTools.slnx
```

### Install as a global tool

Pack the CLI project into a NuGet package, then install it as a .NET global tool. This makes the `dev-tools` command available from anywhere on your machine.

```bash
dotnet pack src/DevTools/DevTools.csproj -c Release
dotnet tool install --add-source ./src/DevTools/bin/Release --global DevTools --prerelease
```

> **Note:** The `--prerelease` flag is required because this project uses [Nerdbank.GitVersioning](https://github.com/dotnet/Nerdbank.GitVersioning) which automatically generates pre-release version numbers (e.g., `1.0.3-g4271ebd321`) based on git history. Without this flag, `dotnet tool install` will not find the package.

Verify the installation:

```bash
dev-tools --help
```

To upgrade after pulling new changes, pack again and run `dotnet tool update` instead of `install`:

```bash
dotnet pack src/DevTools/DevTools.csproj -c Release
dotnet tool update --add-source ./src/DevTools/bin/Release --global DevTools --prerelease
```

The `--prerelease` flag is required for the same reason mentioned above.

### Uninstall

```bash
dotnet tool uninstall --global DevTools
```

## Features and examples

Run these commands from the repository root. Quote text that contains spaces.

### env-check

Checks installed development tools and displays their versions across multiple categories. Useful for verifying your development environment.

**Supported Tool Categories:**

- **Version Control:** Git
- **Core Development:** .NET, Java, Python, Node.js, npm, Ruby, PHP
- **Frontend:** TypeScript, Yarn, React CLI, Angular CLI, Vue CLI
- **Backend:** Go, Rust, Gradle, Maven
- **DevOps & Container:** Docker, Podman, Docker Compose
- **Kubernetes & Orchestration:** Kubernetes (kubectl), Kubectx, Helm, Kustomize, Skaffold, Kind, Minikube
- **Cloud & Infrastructure:** Terraform, AWS CLI, Azure CLI, GCloud CLI
- **Database:** PostgreSQL, MySQL, MongoDB, Redis, SQLite

```bash
dev-tools env-check
```

Output:

```text
✓ Installed Tools:
  .NET            -> 10.0.401
  Docker          -> Docker version 27.4.0, build bde2b89
  Git             -> git version 2.55.0.windows.5
  Java            -> openjdk version "21.0.9" 2025-10-21 LTS
  Kubernetes      -> Client Version: v1.28.0
  Node.js         -> v26.9.0
  Python          -> Python 3.13.2

✗ Missing Tools:
  npm             -> Not found
  Rust            -> Not found

Summary: 6/8 tools installed
```

### kube-merge

Merges the top-level `.yaml` files in a directory into `~/.kube/config` using `kubectl`. Existing output is backed up first. Files are processed in alphabetical order; for conflicting entries, kubectl gives precedence to the first file.

```bash
dev-tools kube-merge --config "C:\path\to\kubeconfigs"
```

### uuid-v4

Generates a random UUID (version 4).

```bash
dotnet run --project src/DevTools -- uuid-v4
dotnet run --project src/DevTools -- uuid-v4 --no-dashes
```

Output:

```text
b61211e8-88be-4cad-9a1e-916917d898fa
43af8c707a3c47979503ab410930aa79
```

### uuid-v7

Generates a time-ordered UUID (version 7), where the leading bits encode the creation timestamp.

```bash
dotnet run --project src/DevTools -- uuid-v7
dotnet run --project src/DevTools -- uuid-v7 --no-dashes
```

Output:

```text
01a0cf7f-48c5-7d9f-b33d-ff7b537f2104
01a0cf7f53e27158b2588ecd327471d2
```

### snowflake

Generates a Twitter-style Snowflake id: a 64-bit, time-ordered integer with no separators.

```bash
dotnet run --project src/DevTools -- snowflake
```

Output:

```text
2102825432419143680
```

### base64-encode

Encodes text to Base64.

```bash
dotnet run --project src/DevTools -- base64-encode "Hello world"
```

Output:

```text
SGVsbG8gd29ybGQ=
```

### base64-decode

Decodes Base64 text.

```bash
dotnet run --project src/DevTools -- base64-decode "SGVsbG8gd29ybGQ="
```

Output:

```text
Hello world
```

### sync-repos

Synchronizes Git repositories defined in a JSON configuration file. Missing repositories are cloned, while existing repositories are checked out to the configured branch and updated with a fast-forward-only pull.

The configuration file can be stored anywhere. Pass its path as the command argument. Relative repository folders are resolved from the current directory by default, or from the directory supplied with `--base-directory`.

Example `repositories.json`:

```json
{
  "metadata": {
    "description": "Repositories used by the development team",
    "version": "1.0"
  },
  "repositories": [
    {
      "gitRepositoryUrl": "git@github.com:example/project.git",
      "name": "project",
      "branch": "main",
      "folder": "./repositories"
    }
  ]
}
```

Run the command from the repository root:

```bash
dotnet run --project src/DevTools -- sync-repos ./repositories.json
```

To sync the DOK repositories under `/Users/me/source/myrepos`, use:

```bash
dotnet run --project /Users/me/dev-tools/src/DevTools -- sync-repos /Users/me/repositories-dok.json --base-directory /Users/me/source/myrepos
```

### sync-main-branches

Recursively finds Git repositories and synchronizes them with the latest changes from the main or master branch. For repositories already on main/master, it performs a direct pull. For repositories on feature branches, it stashes any uncommitted changes, switches to main/master, pulls the latest updates, and then restores the original branch state.

Run the command from any directory:

```bash
dev-tools sync-main-branches
dev-tools sync-main-branches "C:\path\to\repositories"
```

Output:

```text
********************************************************************************
Searching for Git repositories in: C:\path\to\repositories
********************************************************************************

[PROCESSING] Repository: C:\path\to\repositories\project1
[PROCESSING] Repository: C:\path\to\repositories\project2

********************************************************************************
Summary:
********************************************************************************
Total repositories found:       2
Successfully updated:           2
Failed:                         0

✓ Updated repositories:
  - C:\path\to\repositories\project1 (main)
  - C:\path\to\repositories\project2 (master)
```

### to-upper

Converts text to uppercase.

```bash
dotnet run --project src/DevTools -- to-upper "Hello world"
```

Output:

```text
HELLO WORLD
```

### to-lower

Converts text to lowercase.

```bash
dotnet run --project src/DevTools -- to-lower "HELLO WORLD"
```

Output:

```text
hello world
```

### Help

List available commands or show help for a specific command:

```bash
dotnet run --project src/DevTools -- --help
dotnet run --project src/DevTools -- to-upper --help
```
