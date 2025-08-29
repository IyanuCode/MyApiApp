using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace MyApiApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
       private static List<string> products = new List<string>
        {
            "Laptop",
            "Smartphone",
            "Tablet"
        };
        /* ------------------------------------Get All Products------------------------------------ */
        [HttpGet] //maps http get requests to the method below
        public IEnumerable<string> GetProducts()
        {
            return products; // return the entire list of products
        }

        /* ------------------------------------Get Product by Id------------------------------------ */
        [HttpGet("{id}")]
        public string GetProduct(int id)
        {
            return products[id];
        }

        /*------------------------------------POST a new product ------------------------------------*/
        [HttpPost] //maps HTTP POST requests
        public void AddProduct([FromBody] string product)
        {
            products.Add(product);
            
        }

        /*------------------------------------PUT to update a product ------------------------------------*/
        [HttpPut("{id}")]
        public void updateProduct(int id, [FromBody] string product)
        {
            products[id] = product;
        }

        /*--------------------------------Delete a product ---------------------------------------------*/
        [HttpDelete("{id}")]
        public void DeleteProduct(int id)
        {
            products.RemoveAt(id);
        }



    }
}