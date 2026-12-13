using Microsoft.AspNetCore.Mvc;
using VedettAllatok_lib;

namespace VedettAllatok_API.Controllers
{
    [ApiController]
    [Route("api")]
    public class AnimalController(IDataStore store) : Controller
    {
        private static readonly StringComparer HuComparer = StringComparer.Create(new System.Globalization.CultureInfo("hu-HU"), ignoreCase: true);

        [HttpGet("animals")]
        public ActionResult<IEnumerable<DataItem>> GetAll() => Ok(store.GetAll());

        [HttpGet("animalsById/{id:int}")]
        public ActionResult<DataItem> GetById(int id)
        {
            DataItem? item = store.GetById(id);
            return item is null ? NotFound($"Nincs ilyen azonosító: {id}") : Ok(item);
        }

        [HttpGet("animalsByYear/{year:int}")]
        public ActionResult<DataItem> GetByYear(int year)
        {
            return Ok(store.GetAll().Where(x=>x.Year == year).ToList());
        }

        [HttpGet("animalsByCategory/{category:string}")]
        public ActionResult<DataItem> GetByCategory(string category)
        {
            return Ok(store.GetAll().Where(x => string.Equals(x.Category, category, StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("categories")]
        public ActionResult<IEnumerable<string>> GetCategories()
        {
            var categories = store.GetAll().Select(x => x.Category).Distinct(HuComparer).OrderBy(c=>c, HuComparer).ToList();
            return Ok(categories);
        }


    }
}
