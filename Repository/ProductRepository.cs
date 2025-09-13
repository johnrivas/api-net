using System.Data.Common;
using ApiNet.Models;
using ApiNet.Models.Dtos;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _db;
    public ProductRepository(ApplicationDbContext db)
    {
        _db = db;
    }
    public ICollection<Product> GetProducts()
    {
        return _db.Products.ToList();
    }

    public Product? GetProductById(int productId)
    {
        return _db.Products.FirstOrDefault(p => p.Id == productId);
    }

    public async Task<Product> CreateProduct(CreateProductDto createProductDto)
    {
        var product = new Product
        {
            Name = createProductDto.Name,
            Price = createProductDto.Price,
            CreatedAt = DateTime.UtcNow
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateProduct(int id, UpdateProductDto updateProductDto)
    {
        var product = _db.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return null;

        if (updateProductDto.Name != null)
            product.Name = updateProductDto.Name;
        if (updateProductDto.Price > 0)
            product.Price = updateProductDto.Price.Value;
        
        product.UpdatedAt = DateTime.UtcNow;
        _db.Update(product);
        await _db.SaveChangesAsync();

        return product;
    }
    
    public async Task<bool> DeleteProduct(int productId)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product == null)
            return false;
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return true;
    }
}