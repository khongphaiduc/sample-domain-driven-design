using Domain_Driven_Design.Application.DTOS;
using Domain_Driven_Design.Application.Interface;
using Domain_Driven_Design.Infastructure.DbcontextTemparary;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Domain_Driven_Design.API
{
    [Route("api/product")]
    [ApiController]
    public class ProductsAPIController : ControllerBase
    {
        private readonly ICreateNewProduct _ICreateNewProduct;
        private readonly DomainDrivenDesinContext _db;

        public ProductsAPIController(ICreateNewProduct createNewProduct, DomainDrivenDesinContext  domainDrivenDesinContext)
        {
            _ICreateNewProduct = createNewProduct;
            _db = domainDrivenDesinContext;
        }

        [HttpPost]
        public IActionResult CreateNewProduct([FromBody] RequestNewProducts request)
        {
            _ICreateNewProduct.Handle(request);
            return Ok();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var products = _db.Products.ToList();
            return Ok(products);
        }

    }
}
