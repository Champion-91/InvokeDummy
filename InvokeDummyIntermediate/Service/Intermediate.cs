using InvokeDummyIntermediate.Contract;
using InvokeDummyIntermediate.Model;
using InvokeDummyService.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InvokeDummyIntermediate.Service
{
    public class Intermediate:IIntermediate
    {
        private IInvokeAPI _invokeAPI;
        public Intermediate(IInvokeAPI invokeAPI) {
            _invokeAPI = invokeAPI;
        }
        public async Task<User?>GetUserById(int id)
        {
            var data = JsonSerializer.Serialize(await _invokeAPI.GetUserById(id));
            return JsonSerializer.Deserialize<User>(data);
        }
    }
}
