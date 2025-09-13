using ApiNet.Models;
using ApiNet.Models.Dtos;

public interface IProductRepository
{
    ICollection<Product> GetProducts();
    Product? GetProductById(int productId);
    Task<Product> CreateProduct(CreateProductDto createProductDto);
    Task<Product?> UpdateProduct(int productId, UpdateProductDto updateProductDto);
    Task<bool> DeleteProduct(int productId);
}