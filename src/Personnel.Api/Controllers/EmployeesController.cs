using Microsoft.AspNetCore.Mvc;
using Personnel.Api.Clients;
using Personnel.Contracts;

namespace Personnel.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(PersonnelClient client) : ControllerBase
{
    [HttpGet]
    public Task<RelayResult> GetAll(CancellationToken ct) =>
        client.SendAsync(HttpMethod.Get, "api/employees", null, ct);

    [HttpGet("{id:int}")]
    public Task<RelayResult> Get(int id, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Get, $"api/employees/{id}", null, ct);

    [HttpPost]
    public Task<RelayResult> Create(EmployeeRequest request, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Post, "api/employees", request, ct);

    [HttpPut("{id:int}")]
    public Task<RelayResult> Update(int id, EmployeeRequest request, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Put, $"api/employees/{id}", request, ct);

    [HttpDelete("{id:int}")]
    public Task<RelayResult> Delete(int id, CancellationToken ct) =>
        client.SendAsync(HttpMethod.Delete, $"api/employees/{id}", null, ct);
}
