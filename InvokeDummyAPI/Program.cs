using InvokeDummyIntermediate.Service;
using InvokeDummyService.Contract; // Verify namespace in IInvokeAPI.cs
using InvokeDummyService.Service;  // Verify namespace in InvokeAPI.cs
using InvokeDummyIntermediate.Contract;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.NetworkInformation;


namespace InvokeDummyAPI
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            
            var services = new ServiceCollection();
            
            services.AddTransient<IInvokeAPI, InvokeAPI>();
            services.AddTransient<IIntermediate, Intermediate>();
            
            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            var apiService = serviceProvider.GetRequiredService<IIntermediate>();

            var data = await apiService.GetUserById(13567);

            Console.WriteLine("Hello, World!");
        }
    }
}
