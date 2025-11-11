using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Yummy.WebApi.Dtos.Product;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class ProductService : IGeneralService<AddProductDto, UpdateProductDto, GetProductDto>
    {
        IGenericRepository<Product> _repo;
        IMapper _mapper;
        public ProductService(IGenericRepository<Product> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public void Add(AddProductDto entity)
        {
            var dtoEntity = _mapper.Map<Product>(entity);
            _repo.Add(dtoEntity);
        }

        public void Delete(int id)
        {
            var entity = _repo.GetById(id);
            if (entity != null)
            {
                _repo.Delete(entity);
            }
        }
        public List<GetProductDto> GetAll()
        {
            // product'ı CategoryName'i ile bastırmak istediğim için bunu queryable olarak aldım
            // Include işlemi tabloları birleştirir. Yani burada artık oluşan tablo Product+Category tablosu.
            // GetProductDto sınıfımda category'den sadece CategoryName'ini aldığım için sadece Name gösterecektir bu yüzden.
            // Eğerki GetProductDto sınıfıma category zartı zurtu da ekleseydim onları da getiriyor olacak idi.
            var productListQuery = _repo.GetAllQueryable(); 
            var productList = productListQuery.Include(p => p.Category).ToList(); 
            var productDtoList = _mapper.Map<List<GetProductDto>>(productList);
            return productDtoList;
        }

        public GetProductDto GetById(int id)
        {
            var entityQuery = _repo.GetAllQueryable();
            entityQuery = entityQuery.Include(p => p.Category);  
            var entity = entityQuery.FirstOrDefault(p => p.ProductId == id);
            var entityDto = _mapper.Map<GetProductDto>(entity);
            return entityDto;
        }

        public void Update(UpdateProductDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
