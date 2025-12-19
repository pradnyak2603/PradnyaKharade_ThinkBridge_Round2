using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace DisplayInvoice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly string _connectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=InvoiceDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        [HttpGet]
        public IActionResult GetInvoice()
        {
            var items = new List<Item>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT Name, Price FROM InvoiceItems WHERE InvoiceID = 1", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Item
                        {
                            name = reader.GetString(0),
                            price = reader.GetDecimal(1)
                        });
                    }
                }
            }
            if (items.Count > 0)
            {
                return Ok(new { items });
            }
            return NotFound("No invoice found");
        }

        public class Item
        {
            public string? name { get; set; }
            public decimal price { get; set; }
        }
    }
}