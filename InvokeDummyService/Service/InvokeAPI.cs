using InvokeDummyService.Contract;
using InvokeDummyService.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InvokeDummyService.Service
{
    public class InvokeAPI: IInvokeAPI
    {
        public InvokeAPI() { }
        public async Task<User?> GetUserById(int id)
        {
            HttpClient client = new() { BaseAddress = new Uri($"https://jsonplaceholder.typicode.com/posts/{id}") };
            var data = await client.GetFromJsonAsync<User>("");
            return data;
        }
    }
}
