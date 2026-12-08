

using InvokeDummyService.Model;

namespace InvokeDummyService.Contract
{
    public interface IInvokeAPI
    {
        Task<User?> GetUserById(int id);   
    }
}
