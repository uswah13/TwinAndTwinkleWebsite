using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;
using Dapper;

namespace TwinandTwinkle.Models.Services
{
    public class ProductService : IProductService
    {
        private readonly string _connectionString;
        public ProductService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public List<Product> GetAllProducts()
        {
            using var db = Connection;
            string sql = "SELECT * FROM Products";
            return db.Query<Product>(sql).AsList();
        }

        public Product GetProductById(int id)
        {
            using var db = Connection;
            string sql = "SELECT * FROM Products WHERE Id = @Id";
            return db.QueryFirstOrDefault<Product>(sql, new { Id = id });
        }

        public void AddProduct(Product product)
        {
            using var db = Connection;
            string sql = "INSERT INTO Products(Name, Description, Price, ImageUrl, CategoryId) VALUES(@Name,@Description,@Price,@ImageUrl,@CategoryId)";
            db.Execute(sql, product);
        }

        public void UpdateProduct(Product product)
        {
            using var db = Connection;
            string sql = "UPDATE Products SET Name=@Name, Description=@Description, Price=@Price, ImageUrl=@ImageUrl, CategoryId=@CategoryId WHERE Id=@Id";
            db.Execute(sql, product);
        }

        public void DeleteProduct(int id)
        {
            using var db = Connection;
            string sql = "DELETE FROM Products WHERE Id=@Id";
            db.Execute(sql, new { Id = id });
        }
    }
}
