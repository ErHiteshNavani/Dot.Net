# Personnel

CRUD for **Person** and **Employee**, split into three deployable parts.

```
Browser → personnel-ui (React, nginx) → Personnel.Api (Web API) → Personnel.Service (EF Core, SQLite)
```

| Folder | What it is |
| --- | --- |
| `src/Personnel.Service` | Microservice that owns the SQLite database |
| `src/Personnel.Api` | Web API that calls the microservice and returns its JSON |
| `src/Personnel.Contracts` | Request and response types shared by the two |
| `src/personnel-ui` | React UI |
| `k8s` | Kubernetes manifests |

An employee is a person plus job details: create the person first, then the employee.
A person who is an employee cannot be deleted until the employee record is removed.

## Endpoints

`/api/persons` and `/api/employees` each support `GET`, `GET /{id}`, `POST`, `PUT /{id}` and `DELETE /{id}`.

## Run locally

Needs the .NET 10 SDK or newer, the ASP.NET Core 10 runtime and Node 22.12 or newer.
Start the three parts in this order, each in its own terminal opened in this folder (`DockerSamples/Basic`).

1. Microservice, on port 5101:

```powershell
dotnet run --project src/Personnel.Service
```

2. API, on port 5100:

```powershell
dotnet run --project src/Personnel.Api
```

3. UI, on port 5173. The install is only needed the first time or when dependencies change:

```powershell
npm --prefix src/personnel-ui install
```

```powershell
npm --prefix src/personnel-ui run dev
```

Open http://localhost:5173.

The local and Docker setups both use port 5100, so run only one at a time.

## Run with Docker

Start Docker Desktop, then:

```powershell
docker compose up --build -d
```

UI: http://localhost:3000. API: http://localhost:5100/api/persons.
`docker compose down` stops it and keeps the data; adding `-v` deletes the data.

## Run on Kubernetes

Enable Kubernetes in Docker Desktop (the kubeadm option, so it can use locally built images), then:

```powershell
docker compose build
```

```powershell
kubectl apply -k k8s
```

```powershell
kubectl get pods,hpa -n personnel
```

UI: http://localhost:8081.

### With kind instead

Use this if Docker Desktop's Kubernetes cannot start, for example because another program holds
port 6443. kind picks a free port for its API server.

```powershell
winget install Kubernetes.kind
```

Open a new terminal, then:

```powershell
docker compose build
```

```powershell
kind create cluster --name personnel
```

```powershell
kind load docker-image --name personnel personnel-service:1.0 personnel-api:1.0 personnel-ui:1.0
```

```powershell
kubectl apply -k k8s
```

kind gives `LoadBalancer` services no external address, so forward the port and leave this running:

```powershell
kubectl port-forward -n personnel svc/personnel-ui 8081:8081
```

UI: http://localhost:8081. After rebuilding an image, load it again and restart its deployment with
`kubectl rollout restart -n personnel deploy/<name>`.
`kind delete cluster --name personnel` removes the cluster **and its data**.

With any other cluster, push the three images to a registry and change the `image:` values.

Autoscaling needs [metrics-server](https://github.com/kubernetes-sigs/metrics-server), which
Docker Desktop does not install. Without it the API and UI stay at 2 replicas. To scale by hand,
change `minReplicas` in the manifests.

## Scaling limits

The API and UI are stateless and scale out. **The microservice does not**: it runs as one replica
because SQLite is a single file with a single writer. To scale it, move to a server database
(PostgreSQL or SQL Server): change the EF Core provider, the connection string and the
case-insensitive collation in `PersonnelDbContext`, then raise `replicas`.

## Before using real data

- There is no authentication, and employee records include salaries.
- There is no TLS.
- The schema is created with `EnsureCreated`, which does not upgrade an existing database.
  Add EF Core migrations before changing the model.
