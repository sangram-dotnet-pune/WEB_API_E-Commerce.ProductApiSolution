using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.DTOs.Conversions;
using ProductApi.Application.Interface;
using ProductApi.Domain.Entities;

namespace ProductApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProduct productInterface) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> getProducts()
        {
            var products= await productInterface.GetAllAsync();

            if (!products.Any())
            {
                return NotFound("No Product Detected in database");
            }

            var (_, list) = ProductConversion.FromEntity(null!, products);

            return list!.Any() ? Ok(list) : NotFound("Products Not Found");
        }

        [HttpGet("{id:int}")]

        public async Task<ActionResult<ProductDTO>> getProduct(int id)
        {
            var product = await productInterface.FindByIdAsync(id);

            if(product is  null)
            {
                return NotFound("No Product Detected in database");
            }

            var (_product, _) = ProductConversion.FromEntity(product, null!);

            return _product is not null ? Ok(_product) : NotFound("Not Found");

        }


        [HttpPost]

        public async Task<ActionResult<Response>> CreateProduct([FromBody]ProductDTO product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var Entity=ProductConversion.ToEntity(product);
            var Response =await productInterface.CreateAsync(Entity);
            return Response.flag ? Ok(Response) : BadRequest(Response);
        }


        [HttpPut]
        public async Task<ActionResult<Response>> UpdateProduct([FromBody] ProductDTO product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var Entity = ProductConversion.ToEntity(product);
            var Response = await productInterface.UpdateAsync(Entity);
            return Response.flag ? Ok(Response) : BadRequest(Response);
        }

        [HttpDelete]
        public async Task<ActionResult<Response>> DeleteProduct([FromBody]ProductDTO product)
        {
            var Entity = ProductConversion.ToEntity(product);
            var Response = await productInterface.DeleteAsync(Entity);
            return Response.flag ? Ok(Response) : BadRequest(Response);
        }
        
    }
}
