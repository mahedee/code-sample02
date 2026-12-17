# Enterprise CI/CD for ASP.NET Core with GitHub Actions

A practical .NET 10 Inventory Management API demonstrating the article's CI/CD lifecycle:

- Pull request CI: restore, build, unit tests and integration tests.
- Release pipeline: build a Docker image and publish it to GitHub Container Registry (GHCR).
- Production deployment: manually dispatched workflow with a protected GitHub Environment approval gate.
- Docker Compose deployment to a Linux host.
- Health endpoint for post-deployment verification.

> This is a learning sample, not a complete production banking platform. Review security, database migrations, backups, observability, network controls, and rollback procedures before production use.

## Prerequisites

- .NET 10 SDK
- Docker Desktop or Docker Engine with Compose
- Git and a GitHub repository
- A GHCR-enabled GitHub account/repository
- For the sample production workflow: a Linux VM with Docker Engine/Compose and SSH access

## 1. Run locally

```bash
dotnet restore InventoryManagement.sln
dotnet build InventoryManagement.sln --configuration Release
dotnet test InventoryManagement.sln --configuration Release
dotnet run --project src/InventoryManagement.Api
```

The API prints its local URL. Useful endpoints:

- `GET /` - service information
- `GET /health` - health check
- `GET /api/products` - list products
- `GET /api/products/{id}` - get a product
- `POST /api/products` - create a product
- `GET /api/inventory/value` - calculate inventory value

Example request:

```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Keyboard","quantity":2,"unitPrice":50}'
```

Use the actual HTTP URL printed by `dotnet run`; it may differ from port 5000.

## 2. Run with Docker Compose

```bash
docker compose up --build -d
curl http://localhost:8080/health
docker compose logs -f inventory-api
docker compose down
```

The SQLite database is stored in a named Docker volume.

## 3. GitHub repository setup

1. Push this project to a GitHub repository.
2. Ensure the default branch is named `main`.
3. Enable GitHub Actions.
4. Ensure repository Actions permissions allow workflows to create packages.
5. The `ci.yml` workflow runs for pull requests targeting `main` and pushes to `main`.
6. The `release.yml` workflow builds and publishes a container image after a push to `main`.

Recommended branch protection for `main`:
- Require pull requests.
- Require at least one reviewer (adjust to team policy).
- Require the CI status check.
- Require conversation resolution.
- Restrict direct pushes where appropriate.

## 4. Configure production deployment

The example `deploy-production.yml` uses SSH to a Linux VM and Docker Compose.

Create a GitHub Environment named `production` and configure required reviewers. Add these environment secrets:

- `PROD_HOST`: DNS name or IP of the deployment VM.
- `PROD_USER`: SSH user on the VM.
- `PROD_SSH_PRIVATE_KEY`: private key used by the workflow.
- `PROD_SSH_KNOWN_HOSTS`: verified host key entry (obtain and verify out of band).
- `PROD_HEALTH_URL`: externally reachable base URL, for example `https://api.example.com`.

The VM must:
- Have Docker Engine and Docker Compose plugin installed.
- Allow SSH from your GitHub-hosted runner network (or use a self-hosted runner/private connectivity).
- Have permission to pull the private GHCR package. For a real environment, prefer a narrowly scoped machine identity or deploy credential; do not use a personal broad-scope token.
- Have a reverse proxy/TLS and firewall rules configured.

The workflow is manually started from Actions > Deploy to Production. Supply the image tag produced by `release.yml` (the commit SHA). GitHub Environment reviewers approve before the deployment job starts.

## 5. Important implementation notes

### Build once, deploy the same artifact

`release.yml` publishes an image tagged with the source commit SHA. Promote that same immutable image reference through Development, QA, UAT, Staging, and Production. Do not rebuild separately for each environment.

### Rollback

This sample demonstrates deployment and health verification, but does not implement automatic rollback. A production-grade rollback should:
1. Record the currently running image digest/tag before deployment.
2. Deploy the candidate image.
3. Run health, smoke, and business validation.
4. If validation fails, restore the previous image reference and verify health.
5. Alert the operations team and preserve logs/evidence.

### Database migrations

The API uses `EnsureCreated()` to keep the tutorial sample simple. For production, replace it with versioned EF Core migrations and run migrations through a controlled deployment step. Plan backward-compatible schema changes for rolling deployments.

### Health checks

The `/health` endpoint is intentionally basic. Production systems should use ASP.NET Core health checks for dependencies and distinguish liveness from readiness.

### Security

- Use least-privilege GitHub workflow permissions.
- Pin third-party actions to verified full commit SHAs for stronger supply-chain protection.
- Use GitHub Environments and required reviewers for production.
- Prefer OIDC-based cloud authentication where supported.
- Never commit credentials, private keys, or production configuration.
- Scan source code, dependencies, and container images according to organizational policy.

## 6. Workflow map

```text
Developer branch
    |
    v
Pull Request -> CI (restore -> build -> unit tests -> integration tests)
    |                                      |
    |                               failure: fix and push
    v
Review and merge to main
    |
    v
Release workflow -> Docker build -> publish image to GHCR (commit SHA)
    |
    v
Promote same image through Development -> QA -> UAT -> Staging
    |
    v
Production Environment approval
    |
    v
Deploy to Linux VM -> health/smoke checks -> monitor
    |
    +-- failure: rollback to previous known-good image and alert
```

## 7. Useful commands

```bash
# List running containers
docker compose ps

# Inspect logs
docker compose logs --tail=200 inventory-api

# Stop the sample stack
docker compose down

# Remove stack and its persistent database volume (destructive)
docker compose down --volumes
```

Be careful: `docker compose down --volumes` deletes the sample database volume.
