# ArithmeticDemo

A YARP gateway that load balances an arithmetic Web API running on two servers.

```
Client -> Gateway (:5100) -> round robin -> Server1 (:5101) / Server2 (:5102)
```

Needs the .NET 10 SDK.

## Run on one machine

Open three terminals in this folder:

```
dotnet run --project src/Arithmetic.Api --launch-profile Server1
dotnet run --project src/Arithmetic.Api --launch-profile Server2
dotnet run --project src/Arithmetic.Gateway
```

Call the gateway a few times; `server` in the response alternates:

```
curl "http://localhost:5100/api/arithmetic/add?a=10&b=2"
```

Operations: `add`, `subtract`, `multiply`, `divide`. Stop one server and calls go to the other
after the next health check (about 5 seconds).

## Deploy to two servers

1. Publish: `dotnet publish src/Arithmetic.Api -c Release -o publish/api`
2. Copy `publish/api` to both servers (each needs the ASP.NET Core 10 runtime) and run:
   `dotnet Arithmetic.Api.dll --urls http://0.0.0.0:5101`
   The response shows the machine name. Set the `ServerName` environment variable to override it.
3. Allow port 5101 through each server's firewall, from the gateway only.
4. Publish the gateway: `dotnet publish src/Arithmetic.Gateway -c Release -o publish/gateway`
5. In the gateway's `appsettings.json`, change the two `Destinations` addresses to your servers.
6. Run: `dotnet Arithmetic.Gateway.dll --urls http://0.0.0.0:5100`

For production, add HTTPS and authentication, and run two gateways so the gateway
is not a single point of failure.

## Tests

```
dotnet test
```
