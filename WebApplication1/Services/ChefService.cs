using AutoMapper;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class ChefService : IGeneralService<AddChefDto,UpdateChefDto,GetChefDto>
    {
        IGenericRepository<Chef> _repo;
        IMapper _mapper;

        public ChefService(IGenericRepository<Chef> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddChefDto entity)
        {
            var featureEntity = _mapper.Map<Chef>(entity);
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

        public List<GetChefDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetChefDto>>(featureList);
            return featureDtoList;
        }

        public GetChefDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetChefDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateChefDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
