# brand-keeper version pin

This directory pins [`@azure-tools/brand-keeper`](https://dev.azure.com/azure-sdk/public/_artifacts/feed/azure-sdk-tools),
which proposes the `DisplayName` and `ServiceName` for new packages during
`eng/common/scripts/Validate-All-Packages.ps1`. The tool's source is in the Azure SDK tools
`js/brand-keeper` project.

- `package.json` pins the exact tool version.
- `package-lock.json` pins the tool and every transitive dependency with integrity hashes, so
  `npm ci` is reproducible.
- `.npmrc` points at the public azure-sdk-tools feed, which allows anonymous reads.

## Usage

```bash
npm ci --prefix eng/common/brand-keeper
npm exec --prefix eng/common/brand-keeper --no -- brand-keeper propose \
  --package-info <PackageInfo.json> --language <Language> --repo-root .
```

`eng/common/pipelines/templates/steps/validate-all-packages.yml` installs the tool, and
`Validate-All-Packages.ps1` runs it through [`Package-Naming-Helpers.ps1`](Package-Naming-Helpers.ps1)
for brand-new .NET, C++, Java, JavaScript and Python packages (ones with no work item yet),
passing the repo's `$Language` (`dotnet`, `cpp`, `java`, `javascript` or `python`). It needs
Node.js 22.12 or newer and a `COPILOT_GITHUB_TOKEN` (from
`eng/common/pipelines/templates/steps/login-to-copilot.yml`). The names are used only when the
tool exits 0 and they contain only letters, digits, spaces and hyphens. Any failure leaves the
names as `unknown`; it never fails the build.

## Updating the pinned version

```bash
cd eng/common/brand-keeper
npm install --save-exact @azure-tools/brand-keeper@<version>
```

Commit the updated `package.json` and `package-lock.json` together.
