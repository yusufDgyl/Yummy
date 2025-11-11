using AutoMapper;
using Yummy.WebApi.Dtos.About;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Services
{
	public class AboutService : IGeneralService<AddAboutDto,UpdateAboutDto,GetAboutDto>
	{
		IGenericRepository<About> _repo;
		IMapper _mapper;

		public AboutService(IGenericRepository<About> repo, IMapper mapper)
		{
			_repo = repo;
			_mapper = mapper;
		}

		public void Add(AddAboutDto entity)
		{
			var aboutEntity = _mapper.Map<About>(entity);
			_repo.Add(aboutEntity);
		}

		public void Delete(int id)
		{
			var entity = _repo.GetById(id);
			if (entity != null)
			{
				_repo.Delete(entity);
			}
		}

		public List<GetAboutDto> GetAll()
		{
			var aboutList = _repo.GetAll();
			var aboutDtoList = _mapper.Map<List<GetAboutDto>>(aboutList);
			return aboutDtoList;
		}

		public GetAboutDto GetById(int id)
		{
			var entity = _repo.GetById(id);
			var getAboutDto = _mapper.Map<GetAboutDto>(entity);
			return getAboutDto;
		}

		public void Update(UpdateAboutDto entity, int id)
		{
			var updateEntity = _repo.GetById(id);
			_mapper.Map(entity, updateEntity);
			_repo.Update(updateEntity);
		}
	}
}
