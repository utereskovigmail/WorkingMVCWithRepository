using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkingMVC.Data;
using WorkingMVC.Data.Entities;
using WorkingMVC.Interfaces;
using WorkingMVC.Models.Category;

namespace WorkingMVC.Services.CategoryServices;

public class CategoryService : ICategoryService
{
    private MyAppDbContext _myAppDbContext;
    private IMapper mapper;
    private IConfiguration configuration;
    private IImageService imageService;
    public CategoryService(MyAppDbContext myAppDbContext,
        IConfiguration configuration,
        IMapper mapper,
        IImageService imageService)
    {
        this._myAppDbContext = myAppDbContext;
        this.configuration = configuration;
        this.imageService = imageService;
        this.mapper = mapper;
    }
    
    public async Task<List<CategoryItemModel>> Index()
    {
        if (_myAppDbContext?.Categories == null)
        {
            return new List<CategoryItemModel>();
        }

        var list = await _myAppDbContext.Categories
            .Where(c => !c.isDeleted) // або EF.Property<bool>(c, "isDeleted") == false
            .ProjectTo<CategoryItemModel>(mapper.ConfigurationProvider)
            .ToListAsync();
        return list;
    }
    
    
    public async Task<ServiceResult> Create(CategoryCreateModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            return new ServiceResult { Success = false, Message = "Name is required" };

        var name = model.Name.Trim().ToLower();
        var entity = _myAppDbContext.Categories
            .SingleOrDefault(c => c.Name.ToLower() == name);

        if (entity != null)
            return new ServiceResult { Success = false, Message = $"Category {name} already exists" };

        entity = new CategoryEntity
        {
            Name = model.Name,
            isDeleted = false
        };

        if (model.Image != null)
        {
            entity.Image = await imageService.UploadImageAsync(model.Image);
        }

        _myAppDbContext.Categories.Add(entity);
        await _myAppDbContext.SaveChangesAsync();

        return new ServiceResult { Success = true, Message = "Category created successfully" };
    }


    public ServiceResult Delete(int id)
    {
        var category = _myAppDbContext.Categories.Find(id);
        if (category != null)
        {
            category.isDeleted = true;
            _myAppDbContext.SaveChanges();
            return new ServiceResult { Success = false, Message = "Something went wrong" };
        }
        return new ServiceResult { Success = true, Message = "Category created successfully" };
    }

    public async Task<CategoryItemModel> Update(int id)
    {
        var category = await _myAppDbContext.Categories
            .ProjectTo<CategoryItemModel>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return null;

        return category;
    }

    public async Task<CategoryItemModel> Update(UpdateModel model)
    {
        var categoryDb = await _myAppDbContext.Categories.FindAsync(model.Id);

        if (categoryDb == null)
            return null; // Could also throw exception depending on your design

        // If the Name is empty, return a model with existing data
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return new CategoryItemModel
            {
                Id = model.Id,
                Name = categoryDb.Name,
                Image = categoryDb.Image
            };
        }
        
        categoryDb.Name = model.Name.Trim();

        if (model.Image != null)
        {
            categoryDb.Image = await imageService.UploadImageAsync(model.Image);
        }

        await _myAppDbContext.SaveChangesAsync();
        return new CategoryItemModel
        {
            Id = categoryDb.Id,
            Name = categoryDb.Name,
            Image = categoryDb.Image
        };
    }

}