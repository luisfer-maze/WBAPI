using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WBAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class CrudController : ControllerBase
    {
        private static List<Item> items = new List<Item>();

        [HttpGet]
        public IEnumerable<Item> Get() => items;

        [HttpGet("{id}")]
        public ActionResult<Item> Get(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null) 
                return NotFound();
            return item;
        }

        [HttpPost]
        public ActionResult<Item> Post(Item item)
        {
            item.Id = items.Count > 0 ? items.Max(x => x.Id) + 1 : 1;
            items.Add(item);
            return CreatedAtAction(nameof(Post), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Item item)
        {
            var existing = items.FirstOrDefault(x => x.Id == id);
            if (existing == null) 
                return NotFound();
            existing.Name = item.Name;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null) 
                return NotFound();
            items.Remove(item);
            return NoContent();
        }
    }

    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
