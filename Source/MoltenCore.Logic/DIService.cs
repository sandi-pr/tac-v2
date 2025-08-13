using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public interface IDIService
    {
        T GetService<T>();
    }
    public class DIService : IDIService
    {
        public static DIService Current { get; set; }
        private readonly ServiceProvider _di;

        public DIService(IServiceCollection serviceCollection)
        {
            Current = this;
            _di = serviceCollection.BuildServiceProvider();
        }

        public T GetService<T>()
        {
            return _di.GetRequiredService<T>();
        }
    }
}
