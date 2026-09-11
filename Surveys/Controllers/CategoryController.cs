using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")] //Base URL
    [ApiController] //Defines that this class is an API controller

    //CRUD Controller - Handles HTTP requests
    public class CategoryController : ControllerBase //Inheritance 
    {
        private readonly SurveysDbContext _context;
        public CategoryController(SurveysDbContext context)
        {
            _context = context;
        } //Dependency Injection - the controller needs SurveysDbContext to access the database

        [HttpGet("GetCategories")] //Handles GET requests
        public async Task<ActionResult> GetCategories()
        {
            var categoryList = await _context.Categories.ToListAsync();

            return Ok(categoryList);
        }

        [HttpPost("AddCategories")] //Handles Post requests
        public async Task<ActionResult> AddCategories(CategoryDTO c) //DTO - Carries data between client and API
        {
            //CategoryDTO -> Category Why? Because CategoryDTO is being used to receive data from the client, while Category is your actual database entity.
            var category = new Category
            {
                Name = c.Name,
                Description = c.Description,
            };

            _context.Categories.Add(category); //Prepare/track this object for insertion.

            await _context.SaveChangesAsync(); //Actually commit the changes to the database.

            return Ok(category);
        }

        [HttpPut("UpdateCategory/{id}")]

        public async Task<ActionResult> UpdateCategory(CategoryDTO c, int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            category.Name = c.Name;
            category.Description = c.Description;

            await _context.SaveChangesAsync();

            return Ok(category);
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            bool inUseBySurveys = await _context.Surveys.AnyAsync(s => s.CategoryId == id);
            bool inUseByQuestions = await _context.Questions.AnyAsync(q => q.CategoryId == id);

            if (inUseBySurveys || inUseByQuestions)
            {
                return BadRequest("Cannot delete a category that is still used by surveys or questions.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(category);
        }
        // TODO: Repeat this same "check before delete" pattern in every controller
        // Whose entity has DeleteBehavior.Restrict on a foreign key
        // Otherwise deleting a still-referenced row throws an unhandled 500 instead of a clean 400 message.
    }
}