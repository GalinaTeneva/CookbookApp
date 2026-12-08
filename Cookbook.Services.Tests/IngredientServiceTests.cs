using Cookbook.Data.Models;
using Cookbook.Data.Repository.Contracts;
using Cookbook.Services.Core;
using Cookbook.Services.Data.Ingredient.Request;
using MockQueryable;
using Moq;
using NUnit.Framework;

namespace Cookbook.Services.Tests
{
    [TestFixture]
    public class IngredientServiceTests
    {
        private Mock<IIngredientRepository> ingredientRepositoryMock = null!;
        private IngredientService ingredientService = null!;

        [SetUp]
        public void SetUp()
        {
            ingredientRepositoryMock = new Mock<IIngredientRepository>();
            ingredientService = new IngredientService(ingredientRepositoryMock.Object);
        }

        [Test]
        public async Task FindOrCreateAsync_WhenIngredientExists_ReturnsItWithoutSaving()
        {
            Ingredient[] ingredients = new[]
            {
                new Ingredient { Id = 1, Name = "Salt" },
                new Ingredient { Id = 7, Name = "Olive Oil" }
            };

            ingredientRepositoryMock.Setup(r => r.AllAsNoTracking())
                .Returns(ingredients.BuildMock());

            var result = await ingredientService.FindOrCreateAsync(
                new IngredientRequestData { Name = "  OLIVE OIL  " });

            Assert.That((result.Id, result.Name), Is.EqualTo((7, "Olive Oil")));

            ingredientRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Ingredient>()), Times.Never);
            ingredientRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task FindOrCreateAsync_WhenIngredientIsMissing_AddsNormalizedNameAndSaves()
        {
            ingredientRepositoryMock.Setup(r => r.AllAsNoTracking())
                .Returns(new[] { new Ingredient { Id = 1, Name = "Salt" } }.BuildMock());

            Ingredient? addedIngredient = null;
            ingredientRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Ingredient>()))
                .Callback<Ingredient>(ingredient => addedIngredient = ingredient)
                .Returns(Task.CompletedTask);
                        
            ingredientRepositoryMock.Setup(r => r.SaveChangesAsync())
                .Callback(() => addedIngredient!.Id = 8)
                .ReturnsAsync(1);

            var result = await ingredientService.FindOrCreateAsync(
                new IngredientRequestData { Name = "  Fresh BASIL  " });

            Assert.That((result.Id, result.Name), Is.EqualTo((8, "fresh basil")));
            ingredientRepositoryMock.Verify(
                r => r.AddAsync(It.Is<Ingredient>(i => i.Name == "fresh basil")),
                Times.Once);
            ingredientRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void FindOrCreateAsync_WhenNameIsBlank_RejectsReques(string? name)
        {
            var request = new IngredientRequestData { Name = name! };

            var exception = Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await ingredientService.FindOrCreateAsync(request);
            });

            Assert.That(exception!.ParamName, Is.EqualTo("requestData"));
            ingredientRepositoryMock.Verify(r => r.AllAsNoTracking(), Times.Never);
            ingredientRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Ingredient>()), Times.Never);
            ingredientRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
    }
}
