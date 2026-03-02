using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace backend_lab4.Controllers
{
    //  сам api контроллер
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static List<Product> _products = new();
        private static int _nextId = 1;
        // GET api/product
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(_products); // 200
        }
        // GET api/product/{id}
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _products.FirstOrDefault(x => x.Id == id);
            if (product == null)
                return NotFound(); // 404

            return Ok(product); // 200
        }
        // POST api/product
        [HttpPost]
        public ActionResult<Product> Create(CreateProductDto dto)
        {
            var product = new Product
            {
                Id = _nextId++,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CreatedAt = DateTime.UtcNow
            };

            _products.Add(product);

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product); // 201 + ссылка на объект
        }
        // PUT api/product/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateProductDto dto)
        {
            var product = _products.FirstOrDefault(x => x.Id == id);
            if (product == null)
                return NotFound(); // 404

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;

            return NoContent(); // 204
        }
        // DELETE api/product/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(x => x.Id == id);
            if (product == null)
                return NotFound(); // 404 

            _products.Remove(product); 

            return NoContent(); // 204
        }
    }

    // DTO 

    public class CreateProductDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Range(1,10000)]
        public int Price { get; set; }
    }

    public class UpdateProductDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }

        [Range(1, 10000)]
        public int Price { get; set; }
    }
    // моедль продукта
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int Price { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}