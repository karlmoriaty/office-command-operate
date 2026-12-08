# Docker MCP Catalog — build and submission notes

Status: assets prepared (Dockerfile + draft `server.yaml`), image **not yet
built or pushed** — the Docker Desktop engine was not running on this machine.

## Build and push

Requires Docker Desktop with the Linux engine running and `buildx`:

```bash
docker login ghcr.io -u karlmoriaty       # password: a PAT with write:packages
docker buildx build \
  --platform linux/amd64,linux/arm64 \
  --build-arg VERSION=1.3.4 \
  -t ghcr.io/karlmoriaty/cmd-op:1.3.4 \
  -t ghcr.io/karlmoriaty/cmd-op:latest \
  --push .
```

Smoke test:

```bash
docker run --rm ghcr.io/karlmoriaty/cmd-op:1.3.4 --version
printf '{"args":["help"]}\n' | docker run -i --rm ghcr.io/karlmoriaty/cmd-op:1.3.4 mcp
```

## Submit to the catalog

1. Fork <https://github.com/docker/mcp-registry>.
2. Add `servers/cmd-op/` containing this `Dockerfile` and `server.yaml`
   (check the repo's `CONTRIBUTING.md` — the schema and folder layout may have
   changed since this draft was written).
3. Follow their validation steps (usually `task validate` or the GitHub Action
   on the PR), then open a PR titled `Add cmd-op: Office suite for AI agents`.
4. Make the GHCR package public after the first push: GitHub → profile →
   Packages → `cmd-op` → Package settings → Change visibility → Public.

## Why this channel

The catalog feeds Docker Desktop's MCP Toolkit and hub.docker.com/mcp, which is
a much larger audience than the classic MCP directories. It also gives the
project a container image for CI and sandboxed agent environments.
