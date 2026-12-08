using InvokeDummyIntermediate.Contract;
using InvokeDummyIntermediate.Model;
using InvokeDummyService.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace InvokeDummyIntermediate.Service
{
    public class Intermediate:IIntermediate
    {
        private IInvokeAPI _invokeAPI;
        public Intermediate(IInvokeAPI invokeAPI) {
            _invokeAPI = invokeAPI;
        }
        public async Task<UserDTO?> GetUserById(int id)
        {
            if (id > 10 || id == 0) 
                return null;

            var data = JsonSerializer.Serialize(await _invokeAPI.GetUserById(id));
            return JsonSerializer.Deserialize<UserDTO>(data);           
        }
    }
}
