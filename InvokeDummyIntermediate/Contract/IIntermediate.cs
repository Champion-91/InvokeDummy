using InvokeDummyIntermediate.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvokeDummyIntermediate.Contract
{
    public interface IIntermediate
    {
        Task<UserDTO?> GetUserById(int id);
    }
}