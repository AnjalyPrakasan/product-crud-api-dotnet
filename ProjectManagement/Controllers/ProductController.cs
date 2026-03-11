using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Data;
using ProjectManagement.Models.Entities;
using ProjectManagement.Models.Entities.DTOs;

namespace ProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public ProductController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        //Get all Products

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await dbContext.Products.ToListAsync();

            var productDtos = products.Select(p => new ProductDto
            {
                Pid = p.Pid,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CreatedDate = p.CreatedDate
            }).ToList();

            return Ok(productDtos);
        }



        //Get By Id

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await dbContext.Products.FindAsync(id);

            if (product == null)
            {
                return BadRequest();

            }

            var productDto = new ProductDto
            {
                Pid = product.Pid,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CreatedDate = product.CreatedDate
            };
            return Ok(productDto);

        }


        //Create

        [HttpPost]
        public async Task<IActionResult> AddProduct(AddProductDto addproductdto)
        {
            var product = new Product
            {
                Name = addproductdto.Name,
                Description = addproductdto.Description,
                Price = addproductdto.Price,
                Stock = addproductdto.Stock,

            };

            await dbContext.Products.AddAsync(product);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductById),
                new { id = product.Pid },
                product);
        }




        //Update
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateProductDto)
        {
            var existingProduct = await dbContext.Products.FindAsync(id);
            if (existingProduct == null)
            { return NotFound(); }

            existingProduct.Name = updateProductDto.Name;
            existingProduct.Description = updateProductDto.Description;
            existingProduct.Price = updateProductDto.Price;
            existingProduct.Stock = updateProductDto.Stock;

            await dbContext.SaveChangesAsync();
            return Ok(existingProduct);
        }




        //Delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await dbContext.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            dbContext.Products.Remove(product);
            await dbContext.SaveChangesAsync();

            return Ok(product);

        }




    }
}
