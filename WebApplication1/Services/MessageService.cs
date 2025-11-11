using AutoMapper;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Message;
using Yummy.WebApi.Dtos.Testimonial;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class MessageService : IGeneralService<AddMessageDto, UpdateMessageDto, GetMessageDto> , IMessageService<GetMessageDto>
    {
        IGenericRepository<Message> _repo;
        IMapper _mapper;

        public MessageService(IGenericRepository<Message> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddMessageDto entity)
        {
            var featureEntity = _mapper.Map<Message>(entity);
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

        public List<GetMessageDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetMessageDto>>(featureList);
            return featureDtoList;
        }

        public GetMessageDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetMessageDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateMessageDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
        public List<GetMessageDto> GetAllUnreadMessage()
        {
            var query = _repo.GetAllQueryable();
            var unreadMessages = query.Where(m => m.IsRead == false).ToList();
            var messageListDto = _mapper.Map<List<GetMessageDto>>(unreadMessages);
            return messageListDto;
        }
    }
}
