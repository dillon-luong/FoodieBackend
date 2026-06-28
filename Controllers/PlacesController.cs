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
    public async Task<IActionResult> Create([FromBody] CreatePlaceRequest request)
    {
        // once I add JWT auth, pull userid from token claims instead
        var place = await _service.CreateAsync(request, userId: "temp");
        return CreatedAtAction(nameof(GetById), new { id = place.Id }, PlaceResponse.FromPlace(place));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(userId: "temp", id);
        return NoContent();
    }
}