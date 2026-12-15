using Gyogyfurdo_lib;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Gyogyfurdo_API.Controllers
{

    [ApiController]
    [Route("api")]
    public class GyogyfurdoController() : Controller
    {
        private readonly CsvDataStore _store = new();
        private static readonly StringComparer HuComparer =
        StringComparer.Create(new CultureInfo("hu-HU"), ignoreCase: true);

        [HttpGet("furdo")]
        public ActionResult<IEnumerable<DataItem>> GetAll() => Ok(_store.GetAll());

        [HttpGet("furdo/{id:int}")]
        public ActionResult<DataItem> GetById(int id)
        {
            DataItem? item = _store.GetById(id);
            return item is null ? NotFound($"Nincs ilyen azonosító: {id}") : Ok(item);
        }

        [HttpPost("furdo")]
        public ActionResult<DataItem> Create([FromBody] DataItemInput input)
        {
            if (string.IsNullOrWhiteSpace(input.Nev) || string.IsNullOrWhiteSpace(input.Telepules) || input.Irsz > 0 || string.IsNullOrWhiteSpace(input.Megye))
                return BadRequest("Minden kötelező mezőt helyesen meg kell adni.");
            DataItem created = _store.Add(input);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

    }
}
