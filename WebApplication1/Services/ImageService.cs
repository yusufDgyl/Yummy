using AutoMapper;
using Yummy.WebApi.Dtos.Image;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class ImageService : IGeneralService<AddImageDto, UpdateImageDto, GetImageDto>
    {

        IGenericRepository<Image> _repo;
        IMapper _mapper;

        public ImageService(IGenericRepository<Image> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddImageDto entity)
        {
            var ImageEntity = _mapper.Map<Image>(entity);
            _repo.Add(ImageEntity);
        }

        public void Delete(int id)
        {
            var entity = _repo.GetById(id);
            if (entity != null)
            {
                _repo.Delete(entity);
            }
        }

        public List<GetImageDto> GetAll()
        {
            var ImageList = _repo.GetAll();
            var ImageDtoList = _mapper.Map<List<GetImageDto>>(ImageList);
            return ImageDtoList;
        }

        public GetImageDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getImageDto = _mapper.Map<GetImageDto>(entity);
            return getImageDto;
        }

        public void Update(UpdateImageDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
