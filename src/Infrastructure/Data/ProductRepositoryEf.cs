using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Data
{
    
    public class ProductRepositoryEf : BaseRepository<Product>, IProductRepository
    {
        private readonly ApplicationContext _context;

        public ProductRepositoryEf(ApplicationContext context) : base(context)
        {
            _context = context;
        }

        public Product? GetByName(string name)
        {
            return _context.Products.FirstOrDefault(p => p.Name == name);
        }
    }
}
