using Xunit;
using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;
using TwinandTwinkle.Services;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace TwinandTwinkle.Tests.Services.Order
{
    public class OrderServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_" + System.Guid.NewGuid())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldCreateOrder_WhenCartHasItems()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            // Seed product
            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 50,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            // Seed cart items
            var cartItems = new List<CartItem>
    {
        new CartItem
        {
            ProductId = product.Id,
            Quantity = 2,
            UnitPrice = product.Price,
            CustomizationNote = ""
        }
    };

            var orderService = new OrderService(context);

            string userId = "user-123";

            // Act
            var order = await orderService.CreateOrderAsync(
                userId,
                cartItems,
                firstName: "John",
                lastName: "Doe",
                email: "john@example.com",
                phone: "1234567890",
                shippingAddress: "123 Street",
                city: "City",
                postalCode: "12345",
                paymentMethod: "Credit Card"
            );

            // Assert
            Assert.NotNull(order);
            Assert.Equal(userId, order.UserId);
            Assert.Equal("Pending", order.Status);
            Assert.Equal(100, order.SubTotal); // 50 * 2
            Assert.Equal(0, order.Tax);
            Assert.Equal(100, order.Total);
            Assert.Single(order.OrderItems);
            var item = order.OrderItems.First();
            Assert.Equal(product.Id, item.ProductId);
            Assert.Equal(2, item.Quantity);
            Assert.Equal(50, item.UnitPrice);
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldThrowArgumentException_WhenCartIsEmpty()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var orderService = new OrderService(context);
            string userId = "user-123";

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await orderService.CreateOrderAsync(
                    userId,
                    new List<CartItem>(), // empty cart
                    firstName: "John",
                    lastName: "Doe",
                    email: "john@example.com",
                    phone: "1234567890",
                    shippingAddress: "123 Street",
                    city: "City",
                    postalCode: "12345",
                    paymentMethod: "Credit Card"
                );
            });
        }

        [Fact]
        public async Task GetOrderByIdAsync_ShouldReturnOrder_WhenOrderExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 50,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);

            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                Quantity = 2,
                UnitPrice = product.Price
            };

            var order = new TwinandTwinkle.Models.Order
            {
                UserId = "user-123",
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Phone = "1234567890",
                ShippingAddress = "123 Street",
                City = "City",
                PostalCode = "12345",
                PaymentMethod = "Credit Card",
                SubTotal = 100,
                Tax = 0,
                Total = 100,
                Status = "Pending",
                OrderDate = DateTime.Now,
                OrderItems = new List<OrderItem> { orderItem }
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            var orderService = new OrderService(context);

            // Act
            var result = await orderService.GetOrderByIdAsync(order.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(order.Id, result.Id);
            Assert.Single(result.OrderItems);
            Assert.Equal(product.Id, result.OrderItems.First().ProductId);
        }

        [Fact]
        public async Task GetOrderByIdAsync_ShouldReturnNull_WhenOrderDoesNotExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var orderService = new OrderService(context);

            // Act
            var result = await orderService.GetOrderByIdAsync(999); // non-existent ID

            // Assert
            Assert.Null(result);
        }

        //ussr has orders
        [Fact]
        public async Task GetOrdersByUserAsync_ShouldReturnOrders_WhenUserHasOrders()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 50,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);

            var order1 = new TwinandTwinkle.Models.Order
            {
                UserId = "user-123",
                FirstName = "John",
                LastName = "Doe",
                Email = "john1@example.com",
                Phone = "1234567890",
                ShippingAddress = "123 Street",
                City = "City",
                PostalCode = "12345",
                PaymentMethod = "Credit Card",
                SubTotal = 50,
                Tax = 0,
                Total = 50,
                Status = "Pending",
                OrderDate = DateTime.Now.AddDays(-1),
                OrderItems = new List<OrderItem>
        {
            new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = product.Price }
        }
            };

            var order2 = new TwinandTwinkle.Models.Order
            {
                UserId = "user-123",
                FirstName = "John",
                LastName = "Doe",
                Email = "john2@example.com",
                Phone = "1234567890",
                ShippingAddress = "123 Street",
                City = "City",
                PostalCode = "12345",
                PaymentMethod = "Credit Card",
                SubTotal = 100,
                Tax = 0,
                Total = 100,
                Status = "Pending",
                OrderDate = DateTime.Now,
                OrderItems = new List<OrderItem>
        {
            new OrderItem { ProductId = product.Id, Quantity = 2, UnitPrice = product.Price }
        }
            };

            context.Orders.AddRange(order1, order2);
            await context.SaveChangesAsync();

            var orderService = new OrderService(context);

            // Act
            var result = await orderService.GetOrdersByUserAsync("user-123");

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(order2.Id, result[0].Id); // newest first
            Assert.Equal(order1.Id, result[1].Id);
        }


        //user has noo orders
        [Fact]
        public async Task GetOrdersByUserAsync_ShouldReturnEmptyList_WhenUserHasNoOrders()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var orderService = new OrderService(context);

            // Act
            var result = await orderService.GetOrdersByUserAsync("nonexistent-user");

            // Assert
            Assert.Empty(result);
        }

    }
}
