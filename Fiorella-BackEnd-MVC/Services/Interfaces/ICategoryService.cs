using Fiorella_BackEnd_MVC.ViewModels.Category;

namespace Fiorella_BackEnd_MVC.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllUIAsync();
        Task<IEnumerable<CategoryVM>> GetAllAsync();
    }
}
