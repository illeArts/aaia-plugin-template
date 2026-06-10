# AAIA Plugin Template

[![Build](https://github.com/illeArts/aaia-plugin-template/actions/workflows/build.yml/badge.svg)](https://github.com/illeArts/aaia-plugin-template/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

**Starting point for building AAIA client plugins.** Clone, rename, implement.

## How to use this template

### Option A — GitHub (recommended)

Click **"Use this template"** on GitHub, name your repo `AAIA.Plugin.YourName`, clone it.

### Option B — Clone directly

```bash
git clone https://github.com/illeArts/aaia-plugin-template AAIA.Plugin.YourName
cd AAIA.Plugin.YourName
rm -rf .git && git init
```

## Rename the template

| Find | Replace with |
|------|-------------|
| `Template` | `YourPlugin` (PascalCase) |
| `template-plugin` | `your-plugin` (lowercase) |
| `com.example.template-plugin` | `com.yourcompany.yourplugin` |

## Structure

```
aaia-plugin-template/
├── src/
│   └── AAIA.Plugin.Template/
│       ├── AAIA.Plugin.Template.csproj   ← references AAIA.Shared.Contracts
│       ├── TemplatePlugin.cs             ← plugin entry point
│       └── aaia-extension.json          ← plugin manifest
├── tests/
│   └── AAIA.Plugin.Template.Tests/
│       └── TemplatePluginTests.cs
├── .github/workflows/build.yml
└── README.md
```

## Key differences: Plugin vs Module

| | Module | Plugin |
|-|--------|--------|
| Host | AAIAS (server) | AAIAC (client) |
| Interface | `IAaiaModule` | `IAaiacPlugin` |
| Adds | HTTP endpoints | Client UI / behaviour |
| Manifest host | `"AAIAS"` | `"AAIAC"` |
| Naming | `AAIAS.Module.*` | `AAIA.Plugin.*` |

## Links

- [AAIA.Shared.Contracts on NuGet](https://www.nuget.org/packages/AAIA.Shared.Contracts)
- [Module Template](https://github.com/illeArts/aaia-module-template)
- [Developer Docs](https://github.com/illeArts/aaia-developer-docs)

## License

MIT
