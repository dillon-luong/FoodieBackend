using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PlacesController : ControllerBase
{
    private readonly PlaceService _service;

    public PlacesController(PlaceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var places = await _service.GetAllAsync();
        return Ok(places.Select(PlaceResponse.FromPlace));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var place = await _service.GetByIdAsync(id);
        return Ok(PlaceResponse.FromPlace(place));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreatePlaceRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var place = await _service.CreateAsync(request, userId!);
        return CreatedAtAction(nameof(GetById), new { id = place.Id }, PlaceResponse.FromPlace(place));
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _service.DeleteAsync(userId!, id);
        return NoContent();
    }
}