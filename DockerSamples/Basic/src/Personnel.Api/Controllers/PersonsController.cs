using Microsoft.AspNetCore.Mvc;
using Personnel.Api.Clients;
using Personnel.Contracts;

namespace Personnel.Api.Controllers;

[ApiController]
[Route("api/persons")]
public class PersonsController(PersonnelClient client) : ControllerBase
{
    [HttpGet]
    public Task<RelayResult> GetAll(CancellationToken ct) =>
        client.SendAsync(HttpMethod.Get, "api/persons", null, ct);

    [HttpGet("{id:int}")]
    public Task<RelayResult> Get(int id, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Get, $"api/persons/{id}", null, ct);

    [HttpPost]
    public Task<RelayResult> Create(PersonRequest request, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Post, "api/persons", request, ct);

    [HttpPut("{id:int}")]
    public Task<RelayResult> Update(int id, PersonRequest request, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Put, $"api/persons/{id}", request, ct);

    [HttpDelete("{id:int}")]
    public Task<RelayResult> Delete(int id, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Delete, $"api/persons/{id}", null, ct);
}
