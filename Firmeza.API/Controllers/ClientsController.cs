using AutoMapper;
using Firmeza.Application.DTOs;
using Firmeza.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Firmeza.API.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly ClientService _clientService;
    private readonly IMapper _mapper;

    public ClientsController(ClientService clientService, IMapper mapper)
    {
        _clientService = clientService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClientDto>>> Get()
    {
        var clients = await _clientService.GetClientsAsync();
        var dto = _mapper.Map<List<ClientDto>>(clients);
        return Ok(dto);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientDto>> GetById(Guid id)
    {
        var client = await _clientService.GetClientByIdAsync(id);
        if (client == null)
            return NotFound();

        return Ok(_mapper.Map<ClientDto>(client));
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(ClientDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var client = new Firmeza.Domain.Entities.Client
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email
        };

        await _clientService.CreateClientAsync(client);

        return CreatedAtAction(
            nameof(GetById),
            new { id = client.Id },
            _mapper.Map<ClientDto>(client)
        );
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ClientDto dto)
    {
        if (id != dto.Id)
            return BadRequest("Id no coincide");

        var existing = await _clientService.GetClientByIdAsync(id);
        if (existing == null)
            return NotFound();

        existing.FullName = dto.FullName;
        existing.Email = dto.Email;

        await _clientService.UpdateClientAsync(existing);
        return NoContent();
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _clientService.GetClientByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _clientService.DeleteClientAsync(id);
        return NoContent();
    }


}