
using E_Commerce.Presentation.Attributes;
using E_Commerce.ServicesAbstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        //Get : BaseUrl/api/Products
        [HttpGet]
        [RedisCache]
        public async Task<ActionResult<PaginationResult<ProductDTO>>> GetProducts([FromQuery]ProductQueryParams queryParams)
        {
            var Products = await _productService.GetAllProductsAsync(queryParams);
            return Ok(Products);
        }

        [HttpGet("{id}")]
        //Get : BaseUrl/api/Products/id

        public async Task<ActionResult<ProductDTO>> GetProduct(int id) {
            var Product = await _productService.GetProductByIdAsync(id);
            return Ok(Product);
        }
        [HttpGet("brands")]
        [RedisCache]
        //Get : BaseUrl/api/Products/Brands

        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
        {
            var Brands = await _productService.GetAllBrandsAsync();
            return Ok(Brands);
        }
        [HttpGet("types")]
        [RedisCache]
        //Get : BaseUrl/api/Products/types
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
        {
            var Types = await _productService.GetAllTypesAsync();
            return Ok(Types);
        }

    }
}
