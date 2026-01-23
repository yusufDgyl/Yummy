using AutoMapper;
using Yummy.WebApi.Dtos.About;
using Yummy.WebApi.Dtos.User;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class UserService : IGeneralService<AddUserDto, UpdateUserDto, GetUserDto>
    {
        IGenericRepository<User> _repo;
        IMapper _mapper;


        public UserService(IGenericRepository<User> userService, IMapper mapper)
        {
            _repo = userService;
            _mapper = mapper;
        }



        public void Add(AddUserDto entity)
        {
            var userEntity = _mapper.Map<User>(entity);
            _repo.Add(userEntity);
        }

        public void Delete(int id)
        {
            var entity = _repo.GetById(id);
            if (entity != null)
            {
                _repo.Delete(entity);
            }
        }

        public List<GetUserDto> GetAll()
        {
            var userList = _repo.GetAll();
            var userDtoList = _mapper.Map<List<GetUserDto>>(userList);
            return userDtoList;
        }

        public GetUserDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getUserDto = _mapper.Map<GetUserDto>(entity);
            return getUserDto;
        }

        public void Update(UpdateUserDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
