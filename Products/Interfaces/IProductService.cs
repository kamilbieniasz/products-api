using Products.Models;

namespace Products.Interfaces;

public interface IProductService
{
    int Create(CreateProductDto product);
    PageResult<ProductDto> GetAll(ProductsQuery query);
    ProductDto GetById(int id);
    void Delete(int id);
    void Update(int id, UpdateProductDto product);
}