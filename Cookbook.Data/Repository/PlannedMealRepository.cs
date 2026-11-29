using Cookbook.Data.Models;
using Cookbook.Data.Repository.Contracts;

namespace Cookbook.Data.Repository
{
    public class PlannedMealRepository : BaseRepository<PlannedMeal>, IPlannedMealRepository
    {
        public PlannedMealRepository(CookbookDbContext dbContext) : base(dbContext)
        {
        }
    }
}
