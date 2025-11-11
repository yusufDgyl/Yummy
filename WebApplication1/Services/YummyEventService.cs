using AutoMapper;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Testimonial;
using Yummy.WebApi.Dtos.YummyEvent;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class YummyEventService : IGeneralService<AddYummyEventDto, UpdateYummyEventDto, GetYummyEventDto>
    {
        IGenericRepository<YummyEvent> _repo;
        IMapper _mapper;

        public YummyEventService(IGenericRepository<YummyEvent> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddYummyEventDto entity)
        {
            var featureEntity = _mapper.Map<YummyEvent>(entity);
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

        public List<GetYummyEventDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetYummyEventDto>>(featureList);
            return featureDtoList;
        }

        public GetYummyEventDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetYummyEventDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateYummyEventDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
