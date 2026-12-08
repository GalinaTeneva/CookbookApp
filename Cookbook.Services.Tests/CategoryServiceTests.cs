using Cookbook.Data.Models;
using Cookbook.Data.Repository.Contracts;
using Cookbook.Services.Core;
using Cookbook.Services.Data.Category.Enums;
using Cookbook.Services.Data.Category.Response;
using Microsoft.Extensions.Logging;
using MockQueryable;
using Moq;
using NUnit.Framework;

namespace Cookbook.Services.Tests
{
    [TestFixture]
    public class CategoryServiceTests
    {
        private Mock<ICategoryRepository> categoryRepositoryMock = null!;
        private Mock<ILogger<CategoryService>> loggerMock = null!;
        private CategoryService categoryService = null!;

        [SetUp]
        public void SetUp()
        {
            categoryRepositoryMock = new Mock<ICategoryRepository>();
            loggerMock = new Mock<ILogger<CategoryService>>();

            categoryService = new CategoryService(categoryRepositoryMock.Object, loggerMock.Object);
        }

        [Test]
        public async Task GetAllCategoriesAsync_MapsFieldsAndSortsByName()
        {
            var categories = new[]
            {
                new Category { Id = 1, Name = "Desserts" },
                new Category { Id = 2, Name = "Breakfast" }
            };

            categoryRepositoryMock.Setup(r => r.AllAsNoTracking())
                .Returns(categories.BuildMock());

            var result = await categoryService.GetAllCategoriesAsync();

            Assert.That(
                result.Select(c => (c.Id, c.Name)).ToArray(),
                Is.EqualTo(new[] { (2, "Breakfast"), (1, "Desserts") }));
        }

        [TestCase(2, true)]
        [TestCase(99, false)]
        public async Task CategoryExistsAsync_ChecksRequestedId(int id, bool expected)
        {
            categoryRepositoryMock.Setup(r => r.AllAsNoTracking())
                .Returns(new[] { new Category { Id = 2, Name = "Breakfast" } }.BuildMock());

            bool result = await categoryService.CategoryExistsAsync(id);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(2, "Breakfast")]
        [TestCase(99, null)]
        public async Task GetCategoryByIdAsync_ReturnsMatchingCategoryOrNull(int id, string? expectedName)
        {
            categoryRepositoryMock.Setup(r => r.AllAsNoTracking())
                .Returns(new[]
                {
                    new Category { Id = 1, Name = "Desserts" },
                    new Category { Id = 2, Name = "Breakfast" }
                }.BuildMock());

            GetCategoryResponseData? result = await categoryService.GetCategoryByIdAsync(id);

            if(expectedName is null)
            {
                Assert.That(result, Is.Null);
                return;
            }

            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Name), Is.EqualTo((id, expectedName)));
        }

        [Test]
        public async Task AddCategoryAsync_TrimsNameAndSaves()
        {
            categoryRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Category>())).Returns(Task.CompletedTask);
            categoryRepositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

            var result = await categoryService.AddCategoryAsync("  Breakfast  ");

            Assert.That(result.Status, Is.EqualTo(CategoryServiceResponseStatus.Success));

            categoryRepositoryMock.Verify(r => r.AddAsync(It.Is<Category>(c => c.Name == "Breakfast")), Times.Once);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase(" A ")]
        public async Task AddCategoryAsync_WhenTrimmedNameIsTooShort_DoesNotSave(string name)
        {
            var result = await categoryService.AddCategoryAsync(name);

            Assert.That(result.Status, Is.EqualTo(CategoryServiceResponseStatus.InvalidRequest));
            categoryRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Never);
            categoryRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task EditCategoryAsync_TrimsNameAndSaves()
        {
            var category = new Category { Id = 2, Name = "Breakfast" };

            categoryRepositoryMock.Setup(r => r.GetAll())
                .Returns(new[] { category }.BuildMock());
            categoryRepositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

            CategoryServiceStatusResponseModel? result = await categoryService.EditCategoryAsync(2, "  Brunch  ");

            Assert.That(result.Status, Is.EqualTo(CategoryServiceResponseStatus.Success));
            Assert.That(category.Name, Is.EqualTo("Brunch"));

            categoryRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [TestCase(2, "   ", CategoryServiceResponseStatus.InvalidRequest)]
        [TestCase(99, "Brunch", CategoryServiceResponseStatus.NotFound)]
        public async Task EditCategoryAsync_WhenNameIsInvalidOrCategoryIsMissing_DoesNotSave(int id, string name, CategoryServiceResponseStatus expectedStatus)
        {
            var category = new Category { Id = 2, Name = "Breakfast" };

            categoryRepositoryMock.Setup(r => r.GetAll())
                .Returns(new[] { category }.BuildMock());

            CategoryServiceStatusResponseModel? result = await categoryService.EditCategoryAsync(id, name);

            Assert.That(result.Status, Is.EqualTo(expectedStatus));
            Assert.That(category.Name, Is.EqualTo("Breakfast"));

            categoryRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [TestCase(false, CategoryServiceResponseStatus.Success)]
        [TestCase(true, CategoryServiceResponseStatus.InvalidRequest)]
        public async Task DeleteCategoryAsync_OnlyRemovesCategoriesNotUsedByRecipes(bool isInUse, CategoryServiceResponseStatus expectedStatus)
        {
            Category category = new Category { Id = 2, Name = "Breakfast" };
            if(isInUse)
            {
                category.Recipes.Add(new Recipe { Id = 1, CategoryId = category.Id });
            }

            categoryRepositoryMock.Setup(r => r.GetAll())
                .Returns(new[] { category }.BuildMock());
            categoryRepositoryMock.Setup(r => r.AllAsNoTracking())
                            .Returns(new[] { category }.BuildMock());

            categoryRepositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

            CategoryServiceStatusResponseModel result = await categoryService.DeleteCategoryAsync(category.Id);

            Assert.That(result.Status, Is.EqualTo(expectedStatus));

            if(isInUse)
            {
                categoryRepositoryMock.Verify(r => r.Remove(It.IsAny<Category>()), Times.Never);
                categoryRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
            }
            else
            {
                categoryRepositoryMock.Verify(r => r.Remove(category), Times.Once);
                categoryRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
            }
        }
    }
}
