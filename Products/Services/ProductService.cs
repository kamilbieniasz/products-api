using System.Linq.Expressions;
using AutoMapper;
using Products.Entities;
using Products.Exceptions;
using Products.Interfaces;
using Products.Models;

namespace Products.Services;

public class ProductService : IProductService
{
    private readonly ProductsDbContext _dbContext;
    private readonly IMapper _mapper;

    public ProductService(ProductsDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }
    
    public PageResult<ProductDto> GetAll(ProductsQuery? query)
    {
        var baseQuery = _dbContext
            .Products
            .Where(p => query.Search == null || (p.Name.ToLower().Contains(query.Search.ToLower()) || p.Description.ToLower().Contains(query.Search.ToLower())));

        if (!string.IsNullOrEmpty(query.SortBy))
        {
            var columnsSelectors = new Dictionary<string, Expression<Func<Product, object>>>
            {
                { nameof(Product.Name), p => p.Name },
                { nameof(Product.Description), p => p.Description },
                { nameof(Product.Price), p => p.Price },
                { nameof(Product.CreatedAt), p => p.CreatedAt }
            };
            
            var selectedColumn = columnsSelectors[query.SortBy];

            baseQuery = query.SortDirection == SortDirection.ASC
                ? baseQuery.OrderBy(r => r.Name)
                : baseQuery.OrderByDescending(r => r.Name);
        }
        
        var products = baseQuery
            .Skip(query.PageSize * (query.PageNumber - 1))
            .Take(query.PageSize)
            .ToList();
            
        var productsDtos = _mapper.Map<List<ProductDto>>(products);
        var totalItemsCount = baseQuery.Count();
        var result = new PageResult<ProductDto>(productsDtos, totalItemsCount, query.PageSize, query.PageNumber);
        return result;
    }
    
    public ProductDto GetById(int id)
    {
        var product = _dbContext
            .Products
            .FirstOrDefault(p => p.Id == id);

        if (product is null)
        {
            throw new NotFoundException("Product not found");
        }
            
        var productDto = _mapper.Map<ProductDto>(product);
        return productDto;
    }

    public int Create(CreateProductDto productDto)
    {
        var product = _mapper.Map<Product>(productDto);
        _dbContext.Products.Add(product);
        _dbContext.SaveChanges();

        return product.Id;
    }

    public void Delete(int id)
    {
        var product = _dbContext.Products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            throw new NotFoundException("Product not found");
        }
            
        _dbContext.Products.Remove(product);
        _dbContext.SaveChanges();
    }

    public void Update(int id, UpdateProductDto productDto)
    {
        var product = _dbContext.Products.FirstOrDefault(p => p.Id == id);

        if (product is null)
        {
            throw new NotFoundException("Product not found");
        }
        
        product.Name = productDto.Name;
        product.Description = productDto.Description;
        product.Price = productDto.Price;
        
        _dbContext.Products.Update(product);
        _dbContext.SaveChanges();
    }
}