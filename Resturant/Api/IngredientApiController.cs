using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders.Composite;
using Resturant.Controllers;
using Resturant.Data;
using Resturant.Models;
using System.Collections.Specialized;
using System.Diagnostics.Contracts;

namespace Resturant.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientApiController : ControllerBase
    {
        private readonly Repository<Ingredient> _ingredients;

        public IngredientApiController(ApplicationDbContext context)
        {
            _ingredients = new Repository<Ingredient>(context);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _ingredients.GetAllAsync();
            return Ok();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ingredient = await _ingredients.GetByIdAsync(id);
            if(ingredient == null)
                return NotFound();

            return Ok(ingredient);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ingredient ingredient)
        {
            ingredient.IngredientId = 0;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _ingredients.AddAsync(ingredient);
            return CreatedAtAction(
                nameof(GetById), 
                new { id = ingredient.IngredientId }, 
                ingredient);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody]Ingredient ingredient)
        {
            if (id != ingredient.IngredientId)
                return BadRequest("ID mismatch.");

            var existing = await _ingredients.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            await _ingredients.UpdateAsync(ingredient);
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var ingredint = await _ingredients.GetByIdAsync(id);

            if(ingredint == null)
                return NotFound();

            await _ingredients.DeleteAsync(id);
            return NoContent();
        }
    }
}
