# Alfa MP

Independent multiplayer for GTA V — based on RAGECOOP-V (MIT license).

## What is this?

Alfa MP is a community-driven open-source multiplayer modification for GTA V.
Forked from RAGECOOP-V with our own branding, infrastructure, and improvements.

## Status

- ✅ Server (C# .NET 6) — builds, runs on Linux + Docker
- 🟡 Client (C# .NET FW 4.8 ASI plugin) — Windows-only, builds via GitHub Actions
- 🟡 Resources / RP gameplay — early development
- 🟢 Independent infrastructure: own CDN, own master, own server

## Quick start

### Server (Linux)
```bash
docker build -t alfamp-server .
docker run -d -p 4499:4499/udp --name alfamp-server alfamp-server
```

### Client
Download from http://104.194.140.221/ or GitHub releases.

## Building

Requires .NET 6 SDK + .NET Framework 4.8 SDK (Windows for Client).

```bash
dotnet build AlfaMP-V.sln -c Release
```

## License

MIT. See LICENSE.

Originally based on [RAGECOOP-V](https://github.com/RAGECOOP/RAGECOOP-V) by RAGECOOP team.

## Demo server

`104.194.140.221:4499`

Landing: http://104.194.140.221/
