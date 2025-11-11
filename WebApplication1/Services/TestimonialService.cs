using AutoMapper;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Testimonial;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class TestimonialService : IGeneralService<AddTestimonialDto, UpdateTestimonialDto, GetTestimonialDto>
    {
        IGenericRepository<Testimonial> _repo;
        IMapper _mapper;

        public TestimonialService(IGenericRepository<Testimonial> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddTestimonialDto entity)
        {
            var featureEntity = _mapper.Map<Testimonial>(entity);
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

        public List<GetTestimonialDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetTestimonialDto>>(featureList);
            return featureDtoList;
        }

        public GetTestimonialDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetTestimonialDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateTestimonialDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
