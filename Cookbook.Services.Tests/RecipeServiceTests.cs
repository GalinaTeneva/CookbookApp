using Cookbook.Data.Configuration;
using Cookbook.Data.Models;
using Cookbook.Data.Repository.Contracts;
using Cookbook.Services.Core;
using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.Recipe.Request;
using Cookbook.Services.Data.RecipeIngredient;
using Microsoft.Extensions.Logging;
using MockQueryable;
using Moq;
using NUnit.Framework;

namespace Cookbook.Services.Tests
{
    [TestFixture]
    public class RecipeServiceTests
    {
        private Mock<ILogger<RecipeService>> loggerMock = null!;
        private Mock<IRecipeRepository> recipeRepositoryMock = null!;
        private Mock<IIngredientRepository> ingredientRepositoryMock = null!;
        private RecipeService recipeService = null!;


        [SetUp]
        public void SetUp()
        {
            this.loggerMock = new Mock<ILogger<RecipeService>>();
            this.recipeRepositoryMock = new Mock<IRecipeRepository>();
            this.ingredientRepositoryMock = new Mock<IIngredientRepository>();

            recipeService = new RecipeService( recipeRepositoryMock.Object, loggerMock.Object, ingredientRepositoryMock.Object);
        }

        [Test]
        public async Task GetAllUserRecipesAsync_ReturnsUsersRecipesFromRepositoryWithMappedFields_Positive()
        {
            //Arrange
            const string userId = "user-1";

            Recipe pancakes = new Recipe
            {
                Id = 1,
                UserId = userId,
                Title = "Fluffy Homemade Pancakes",
                ImageUrl = "https://example.com/pancakes.jpg",
                CreatedOn = new DateTime(2026, 10, 10),
                Category = new Category { Name = "Breakfast" }
            };

            Recipe pasta = new Recipe
            {
                Id = 3,
                UserId = userId,
                Title = "Tomato and Basil Pasta",
                ImageUrl = null,
                CreatedOn = new DateTime(2026, 10, 16),
                Category = new Category { Name = "Lunch" }
            };

            Recipe otherUsersRecipe = new Recipe
            {
                Id = 2,
                UserId = "user-2",
                Title = "Classic Apple Crumble",
                CreatedOn = new DateTime(2026, 10, 17),
                Category = new Category { Name = "Desserts" }
            };

            recipeRepositoryMock.Setup(r => r.AllAsNoTracking())
                .Returns(new[] { pancakes, pasta, otherUsersRecipe }.BuildMock());

            //Act
            var result = await recipeService.GetAllUserRecipesAsync(new GetAllUserRecipesRequestData { UserId = userId });

            //Assert
            var actual = result
                .Select(r => (r.Id, r.Title, r.ImageUrl, r.CreatedOn, r.CategoryName))
                .ToArray();

            var expected = new[] { pancakes, pasta }
            .Select(r => (r.Id, r.Title, r.ImageUrl, r.CreatedOn, r.Category.Name))
            .ToArray();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [TestCase(" Tomato ", null, new int[] { 1, 2 })]
        [TestCase(null, " Lunch ", new int[] { 1, 3 })]
        [TestCase(" Tomato ", " Lunch ", new int[] { 1 })]
        [TestCase("   ", "   ", new int[] { 1, 2, 3 })]
        [TestCase("Chocolate", null, new int[] { })]
        public async Task GetAllUserRecipesAsync_AppliesOptionalFilters(string? recipeName, string? categoryName, int[] expectedIds)
        {
            //Arrange
            const string userId = "user-1";
            var lunch = new Category { Name = "Quick Lunch" };
            var dinner = new Category { Name = "Dinner" };

            Recipe[] recipes = new[]
            {
                new Recipe { Id = 3, UserId = userId, Title = "Basil Pasta", Category = lunch },
                new Recipe { Id = 2, UserId = userId, Title = "Roasted Tomato Soup", Category = dinner },
                new Recipe { Id = 1, UserId = userId, Title = "Fresh Tomato Pasta", Category = lunch },
                new Recipe { Id = 4, UserId = "user-2", Title = "Fresh Tomato Salad", Category = lunch }
            };

            recipeRepositoryMock.Setup(r => r.AllAsNoTracking()).Returns(recipes.BuildMock());

            //Act
            var result = await recipeService.GetAllUserRecipesAsync(
                new GetAllUserRecipesRequestData
                {
                    UserId = userId,
                    RecipeName = recipeName,
                    CategoryName = categoryName
                });

            //Assert
            Assert.That(result.Select(result => result.Id).ToArray(), Is.EqualTo(expectedIds));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GetAllUserRecipesAsync_RejectsInvalidUserId(string? userId)
        {
            var exception = Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await recipeService.GetAllUserRecipesAsync(
                    new GetAllUserRecipesRequestData { UserId = userId! });
            });

            Assert.That(exception!.ParamName, Is.EqualTo("UserId"));
            recipeRepositoryMock.Verify(r => r.AllAsNoTracking(), Times.Never);
        }
    }
}
