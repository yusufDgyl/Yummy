using AutoMapper;
using Yummy.WebApi.Dtos.Message;
using Yummy.WebApi.Dtos.Notification;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class NotificationService : IGeneralService<AddNotificationDto,UpdateNotificationDto,GetNotificationDto> , IMessageService<GetNotificationDto>
    {
        IGenericRepository<Notification> _repo;
        IMapper _mapper;

        public NotificationService(IGenericRepository<Notification> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddNotificationDto entity)
        {
            var featureEntity = _mapper.Map<Notification>(entity);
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

        public List<GetNotificationDto> GetAll()
        {
            var featureList = _repo.GetAll();
            var featureDtoList = _mapper.Map<List<GetNotificationDto>>(featureList);
            return featureDtoList;
        }

        public List<GetNotificationDto> GetAllUnreadMessage()
        {
            var query = _repo.GetAllQueryable();
            var unreadMessages = query.Where(m => m.IsRead == false).ToList();
            var messageListDto = _mapper.Map<List<GetNotificationDto>>(unreadMessages);
            return messageListDto;
        }

        public GetNotificationDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getFeatureDto = _mapper.Map<GetNotificationDto>(entity);
            return getFeatureDto;
        }

        public void Update(UpdateNotificationDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
