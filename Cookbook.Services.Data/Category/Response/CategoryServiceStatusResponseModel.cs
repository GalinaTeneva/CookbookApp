using Cookbook.Services.Data.Category.Enums;

namespace Cookbook.Services.Data.Category.Response
{
    public class CategoryServiceStatusResponseModel
    {
        public CategoryServiceResponseStatus Status { get; set; }

        public IEnumerable<string> ErrorMessages { get; set; } = new List<string>();
    }
}
