using AutoMapper;
using Yummy.WebApi.Dtos.Category;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class CategoryService : IGeneralService<AddCategoryDto, UpdateCategoryDto, GetCategoryDto>
    {
        IGenericRepository<Category> _repo;
        IMapper _mapper;

        public CategoryService(IGenericRepository<Category> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddCategoryDto entity)
        {
            var featureEntity = _mapper.Map<Category>(entity);
            _repo.Add(featureEntity);
        }

        public void Delete(int id)
        {
            var entity = _repo.GetById(id);
            if (entity != null)
            {
                _repo.Delete(entity);
            }
        }

        public List<GetCategoryDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetCategoryDto>>(featureList);
            return featureDtoList;
        }

        public GetCategoryDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetCategoryDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateCategoryDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
