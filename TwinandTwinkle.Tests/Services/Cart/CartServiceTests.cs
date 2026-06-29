using Xunit;
using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Services;
using System.Threading.Tasks;
using System.Linq;

namespace TwinandTwinkle.Tests.Services.Cart
{
    public class CartServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_" + System.Guid.NewGuid())
                .Options;

            return new ApplicationDbContext(options);
        }


        // in this we check that adding to cart works correctly
        [Fact]
        public async Task AddToCartAsync_ShouldAddNewItem_WhenCartIsEmpty()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            // Seed product with all required fields
            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 100,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var cartService = new CartService(context);
            string userId = "user-123";

            // Act
            await cartService.AddToCartAsync(userId, product.Id, customizationNote: "");

            // Assert
            var cart = await context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            Assert.NotNull(cart);
            Assert.Single(cart.Items);
            var item = cart.Items.First();
            Assert.Equal(product.Id, item.ProductId);
            Assert.Equal(1, item.Quantity);
            Assert.Equal(product.Price, item.UnitPrice);
            Assert.Equal("", item.CustomizationNote);
        }


        //in this we check that adding the same product again increases the quantity
        [Fact]
        public async Task AddToCartAsync_ShouldIncreaseQuantity_WhenProductAlreadyInCart()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            // Seed product
            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 100,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var cartService = new CartService(context);
            string userId = "user-123";

            // First add
            await cartService.AddToCartAsync(userId, product.Id, customizationNote: "");

            // Act: Add the same product again
            await cartService.AddToCartAsync(userId, product.Id, customizationNote: "");

            // Assert
            var cart = await context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            Assert.NotNull(cart);
            Assert.Single(cart.Items); // still only 1 item
            var item = cart.Items.First();
            Assert.Equal(product.Id, item.ProductId);
            Assert.Equal(2, item.Quantity); // quantity increased to 2
            Assert.Equal(product.Price, item.UnitPrice);
            Assert.Equal("", item.CustomizationNote);
        }

        // in this we check that adding the same product with different customization notes creates separate items
        [Fact]
        public async Task AddToCartAsync_ShouldAddNewItem_WhenCustomizationNoteDiffers()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            // Seed product
            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 100,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var cartService = new CartService(context);
            string userId = "user-123";

            // First add with empty customization note
            await cartService.AddToCartAsync(userId, product.Id, customizationNote: "");

            // Act: Add the same product with a different customization note
            await cartService.AddToCartAsync(userId, product.Id, customizationNote: "Extra spicy");

            // Assert
            var cart = await context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            Assert.NotNull(cart);
            Assert.Equal(2, cart.Items.Count); // two separate items
            var firstItem = cart.Items.FirstOrDefault(i => i.CustomizationNote == "");
            var secondItem = cart.Items.FirstOrDefault(i => i.CustomizationNote == "Extra spicy");

            Assert.NotNull(firstItem);
            Assert.NotNull(secondItem);
            Assert.Equal(1, firstItem.Quantity);
            Assert.Equal(1, secondItem.Quantity);
        }


    // in this we checl if quantity increse it should increse item quantity
        [Fact]
        public async Task IncreaseQuantityAsync_ShouldIncreaseItemQuantity()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 100,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);

            var cart = new TwinandTwinkle.Models.Cart
            {
                UserId = "user-123",
                Items = new List<CartItem>
        {
            new CartItem
            {
                ProductId = product.Id,
                Quantity = 1,
                UnitPrice = product.Price,
                CustomizationNote = ""
            }
        }
            };
            context.Carts.Add(cart);
            await context.SaveChangesAsync();

            var cartService = new CartService(context);

            var cartItemId = cart.Items.First().Id;

            // Act
            await cartService.IncreaseQuantityAsync(cartItemId);

            // Assert
            var updatedItem = await context.CartItems.FindAsync(cartItemId);
            Assert.Equal(2, updatedItem.Quantity);
        }

        // in this we chexk decreaaseee scemarioo

        [Fact]
        public async Task DecreaseQuantityAsync_ShouldDecreaseItemQuantity_OrRemoveWhenZero()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 100,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);

            var cartItem = new CartItem
            {
                ProductId = product.Id,
                Quantity = 2,
                UnitPrice = product.Price,
                CustomizationNote = ""
            };
            var cart = new TwinandTwinkle.Models.Cart
            {
                UserId = "user-123",
                Items = new List<CartItem> { cartItem }
            };
            context.Carts.Add(cart);
            await context.SaveChangesAsync();

            var cartService = new CartService(context);

            // Act: decrease once
            await cartService.DecreaseQuantityAsync(cartItem.Id);

            // Assert: quantity decreased to 1
            var updatedItem = await context.CartItems.FindAsync(cartItem.Id);
            Assert.Equal(1, updatedItem.Quantity);

            // Act: decrease again (should remove item)
            await cartService.DecreaseQuantityAsync(cartItem.Id);

            // Assert: item removed
            var deletedItem = await context.CartItems.FindAsync(cartItem.Id);
            Assert.Null(deletedItem);
        }

        //in this we check remove cart itrm
        [Fact]
        public async Task RemoveItemAsync_ShouldRemoveCartItem()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            var product = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 100,
                Description = "Test Description",
                ImageUrl = "test-image.jpg",
                GalleryImages = null
            };
            context.Products.Add(product);

            var cartItem = new CartItem
            {
                ProductId = product.Id,
                Quantity = 1,
                UnitPrice = product.Price,
                CustomizationNote = ""
            };
            var cart = new TwinandTwinkle.Models.Cart
            {
                UserId = "user-123",
                Items = new List<CartItem> { cartItem }
            };
            context.Carts.Add(cart);
            await context.SaveChangesAsync();

            var cartService = new CartService(context);

            // Act
            await cartService.RemoveItemAsync(cartItem.Id);

            // Assert
            var deletedItem = await context.CartItems.FindAsync(cartItem.Id);
            Assert.Null(deletedItem);
        }

        //in this we check dlete cart
        [Fact]
        public async Task ClearCartAsync_ShouldRemoveAllItems()
        {
            // Arrange
            var context = GetInMemoryDbContext();

            var product1 = new Product
            {
                Id = 1,
                Name = "Product 1",
                Price = 50,
                Description = "Desc 1",
                ImageUrl = "img1.jpg",
                GalleryImages = null
            };
            var product2 = new Product
            {
                Id = 2,
                Name = "Product 2",
                Price = 100,
                Description = "Desc 2",
                ImageUrl = "img2.jpg",
                GalleryImages = null
            };
            context.Products.AddRange(product1, product2);

            var cart = new TwinandTwinkle.Models.Cart
            {
                UserId = "user-123",
                Items = new List<CartItem>
        {
            new CartItem { ProductId = product1.Id, Quantity = 1, UnitPrice = product1.Price, CustomizationNote = "" },
            new CartItem { ProductId = product2.Id, Quantity = 2, UnitPrice = product2.Price, CustomizationNote = "" }
        }
            };
            context.Carts.Add(cart);
            await context.SaveChangesAsync();

            var cartService = new CartService(context);

            // Act
            await cartService.ClearCartAsync(cart.UserId);

            // Assert
            var remainingItems = await context.CartItems
                .Where(i => i.CartId == cart.Id)
                .ToListAsync();

            Assert.Empty(remainingItems);
        }


    }
}
