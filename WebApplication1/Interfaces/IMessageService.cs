using Yummy.WebApi.Dtos.Message;

namespace Yummy.WebApi.Interfaces
{
    public interface IMessageService<T> where T : class // Hem notification hem de massage class'larında kullanacağım.
    {
        public List<T> GetAllUnreadMessage();
    }
}
