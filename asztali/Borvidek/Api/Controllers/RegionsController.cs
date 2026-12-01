using Borvidekek.Common;
using Microsoft.AspNetCore.Mvc;

namespace Borvidekek.Api.Controllers;

/// <summary>2. feladat: a végpontokat tartalmazó osztály.</summary>
[ApiController]
[Route("api/regions")]
public class RegionsController : ControllerBase
{
    private readonly RegionRepository _repo;

    public RegionsController(RegionRepository repo) => _repo = repo;

    // GET /api/regions
    [HttpGet]
    public ActionResult<IEnumerable<Region>> GetAll() => Ok(_repo.GetAll());

    // GET /api/regions/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Region> GetById(int id)
    {
        var region = _repo.GetById(id);
        return region is null ? NotFound() : Ok(region);
    }

    // POST /api/regions
    [HttpPost]
    public ActionResult<Region> Create([FromBody] Region region)
    {
        if (!_repo.Add(region))
            return Conflict($"Már létezik borvidék a(z) {region.Id} azonosítóval.");
        return CreatedAtAction(nameof(GetById), new { id = region.Id }, region);
    }
}
