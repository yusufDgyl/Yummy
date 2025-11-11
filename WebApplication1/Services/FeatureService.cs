using AutoMapper;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Product;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class FeatureService : IGeneralService<AddFeatureDto, UpdateFeatureDto, GetFeatureDto>
    {
        IGenericRepository<Feature> _repo;
        IMapper _mapper;

        public FeatureService(IGenericRepository<Feature> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddFeatureDto entity)
        {
            var featureEntity = _mapper.Map<Feature>(entity);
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

        public List<GetFeatureDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetFeatureDto>>(featureList);
            return featureDtoList;
        }

        public GetFeatureDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetFeatureDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateFeatureDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
