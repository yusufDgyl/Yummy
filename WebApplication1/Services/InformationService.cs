using AutoMapper;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Information;
using Yummy.WebApi.Dtos.Product;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class InformationService : IGeneralService<AddInformationDto, UpdateInformationDto, GetInformationDto>
    {
        IGenericRepository<Information> _repo;
        IMapper _mapper;

        public InformationService(IGenericRepository<Information> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddInformationDto entity)
        {
            var featureEntity = _mapper.Map<Information>(entity);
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

        public List<GetInformationDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetInformationDto>>(featureList);
            return featureDtoList;
        }

        public GetInformationDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetInformationDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateInformationDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
