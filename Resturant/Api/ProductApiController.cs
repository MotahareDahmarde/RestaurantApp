using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Resturant.Data;
using Resturant.Models;
using System.Text.Json.Serialization;

namespace Resturant.Api
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class ProductApiController : ControllerBase
    {
        private readonly Repository<Product> products;
        private readonly Repository<Ingredient> ingredients;
        private readonly Repository<Category> categories;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductApiController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            products = new Repository<Product>(context);
            ingredients = new Repository<Ingredient>(context);
            categories = new Repository<Category>(context);
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await products.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await products.GetByIdAsync(id, new QueryOptions<Product>
            {
                Includes = "Category, ProductIngredients.Ingredient",
                Where = p => p.ProductId == id
            });

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] Product product,
            [FromForm] int catId,
            [FromForm] int[] ingredientIds,
            [FromForm] IFormFile? imageFile
            )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            product.CategoryId = catId;

            if (imageFile != null)
            {
                string upLoadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                string uniqueFileName = Guid.NewGuid() + "_" + imageFile.FileName;
                string filePath = Path.Combine(upLoadsFolder, uniqueFileName);

                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fs);
                }

                product.ImageUrl = uniqueFileName;
            }

            product.ProductIngredients = ingredientIds?
                .Distinct()
                .Select(id => new ProductIngredient
                {
                    IngredientId = id
                }).ToList();

            await products.AddAsync(product);

            return CreatedAtAction(nameof(GetById),
                new { id = product.ProductId }, product
                );
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] Product updated,
            [FromForm] int catId,
            [FromForm] int[] ingredientIds,
            [FromForm] IFormFile? imageFile
            )
        {
            var existing = await products.GetByIdAsync(id, new QueryOptions<Product>
            {
                Includes = "ProductIngredients"
            });

            if (existing == null)
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.Price = updated.Price;
            existing.Stock = updated.Stock;

            existing.CategoryId = catId;

            if (imageFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid() + "_" + imageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                existing.ImageUrl = uniqueFileName;
            }

            existing.ProductIngredients ??= new List<ProductIngredient>();
            existing.ProductIngredients.Clear();

            foreach (var ingId in ingredientIds.Distinct())
            {
                existing.ProductIngredients.Add(new ProductIngredient
                {
                    ProductId = id,
                    IngredientId = ingId,
                });
            }

            await products.UpdateAsync(existing);
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await products.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            
            await products.DeleteAsync(id);
            return NoContent();
        }
    }
}
