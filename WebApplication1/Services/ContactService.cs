using AutoMapper;
using Yummy.WebApi.Dtos.Contact;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
    public class ContactService : IGeneralService<AddContactDto,UpdateContactDto,GetContactDto>
    {

        IGenericRepository<Contact> _repo;
        IMapper _mapper;

        public ContactService(IGenericRepository<Contact> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public void Add(AddContactDto entity)
        {
            var ContactEntity = _mapper.Map<Contact>(entity);
            _repo.Add(ContactEntity);
        }

        public void Delete(int id)
        {
            var entity = _repo.GetById(id);
            if (entity != null)
            {
                _repo.Delete(entity);
            }
        }

        public List<GetContactDto> GetAll()
        {
            var ContactList = _repo.GetAll();
            var ContactDtoList = _mapper.Map<List<GetContactDto>>(ContactList);
            return ContactDtoList;
        }

        public GetContactDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            var getContactDto = _mapper.Map<GetContactDto>(entity);
            return getContactDto;
        }

        public void Update(UpdateContactDto entity, int id)
        {
            var updateEntity = _repo.GetById(id);
            _mapper.Map(entity, updateEntity);
            _repo.Update(updateEntity);
        }
    }
}
