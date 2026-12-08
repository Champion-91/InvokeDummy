using InvokeDummyService.Contract;
using InvokeDummyService.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvokeDummyAPI
{
    public class InvokeService
    {
        private IInvokeAPI _invokeAPI;  
        public InvokeService(IInvokeAPI invokeAPI) {
            _invokeAPI = invokeAPI;
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _invokeAPI.GetUserById(id);
        }
    }
}
