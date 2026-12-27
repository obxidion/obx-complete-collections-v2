# OBX Complete Collections V2

OBX Complete Collections V2 automatically builds and maintains Jellyfin collections from your media library. Rules can match titles, genres, studios, tags, actors, directors, writers, or entire franchises. A single rule can include both movies and TV series.

## Features

- **Actor and director collections** — find matching people across movie and series metadata.
- **Franchise collections** — match several title fragments as one rule using `|` between aliases.
- **Mixed media** — select All to place movies and TV series in the same collection.
- **Preview before sync** — review expected additions and removals before changing collections.
- **Advanced rules** — combine metadata criteria with boolean expressions.
- **Configuration portability** — export, import, or merge rule sets as JSON.

Example franchise aliases:

| Collection | Match type | Aliases |
| --- | --- | --- |
| Alien Universe | Franchise | `Alien|Prometheus|Alien: Earth|AVP|Alien vs. Predator|Aliens vs. Predator` |
| Jurassic Saga | Franchise | `Jurassic|Jurassic World` |

Aliases are case-insensitive by default and match a fragment in the title. Review the preview to check what your library metadata will match. You can adjust aliases to fit your own naming and metadata.

## Install in Jellyfin

1. Open **Dashboard → Plugins → Repositories**.
2. Add a repository named **OBX Complete Collections V2** with this URL:
   `https://raw.githubusercontent.com/obxidion/obx-complete-collections-v2/main/manifest.json`
3. Save the repository, open **Catalog**, find **OBX Complete Collections V2**, and install it.
4. Restart Jellyfin and open the plugin's settings page.

The catalog banner is included in this repository at `Jellyfin.Plugin.AutoCollections/Images/OBXBanner.jpg`.

## Requirements

- Jellyfin Server 12.0 or later.
- Collection management enabled for the server.
- This release targets Jellyfin 12 / .NET 10.

## Build from source

```sh
dotnet build Jellyfin.Plugin.AutoCollections/Jellyfin.Plugin.AutoCollections.csproj -c Release
make zip
```

## License and attribution

This project is based on [KeksBombe's Jellyfin Auto Collections plugin](https://github.com/KeksBombe/jellyfin-plugin-auto-collections), which in turn builds on the Smart Collections plugin by johnpc. The inherited source is distributed under the MIT License; the original copyright and license notice are retained in `LICENSE`. OBX-specific changes add mixed-media franchise alias matching, the OBX identity, settings-page styling, and the supplied banner.
