using WorkingMVC.Data;
using Microsoft.AspNetCore.Mvc;
using WorkingMVC.Data.Entities;
using WorkingMVC.Models.Category;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WorkingMVC.Interfaces;
using WorkingMVC.Services.CategoryServices;

namespace WorkingMVC.Controllers;

//.NEt 8.0 та 9.0
public class MainController(MyAppDbContext myAppDbContext,
    IConfiguration configuration,
    IMapper mapper,
    IImageService imageService,
    ICategoryService categoryService) : Controller
{

    public async Task<IActionResult> Index()
    {
        var list = await categoryService.Index();
        return View(list);
    }
    
    [HttpGet] //Щоб побачити сторінку і внести інформацію про категорію
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost] //Збереження даних
    public async Task<IActionResult> Create(CategoryCreateModel model)
    {
        ServiceResult res = await categoryService.Create(model);
        if (!res.Success)
        {
            return View(res.Message);
        }
        return RedirectToAction(nameof(Index));
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        ServiceResult res = categoryService.Delete(id);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        CategoryItemModel res = await categoryService.Update(id);

        if (res == null)
            return NotFound();

        return View("Update", res);
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateModel model)
    
    {
        var updatedCategory = await categoryService.Update(model);

        if (updatedCategory == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return View(updatedCategory);
        }
        
        return RedirectToAction("Index");
        
    }

    
}
