using Microsoft.AspNetCore.Mvc;
using WorkingMVC.Models.Category;

namespace WorkingMVC.Services.CategoryServices;

public interface ICategoryService
{

    Task<List<CategoryItemModel>> Index();
    Task<ServiceResult> Create(CategoryCreateModel model);

    ServiceResult Delete(int id);

    Task<CategoryItemModel> Update(int id);

    Task<CategoryItemModel> Update(UpdateModel model);
    
    

}