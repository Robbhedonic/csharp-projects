using CSharpProjects.Domain;

namespace CSharpProjects.Application;

public class ProductService
{
    public List<Product> GetProducts()
    {
        return new()
        {
            new Product { Id = 1, Name = "Keyboard" },
            new Product { Id = 2, Name = "Mouse" },
            new Product { Id = 3, Name = "Monitor" }
        };
    }
}