using InvokeDummyService.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvokeDummyService.Contract
{
    public interface IInvokeAPI
    {
        Task<User?> GetUserById(int id);   
    }
}
