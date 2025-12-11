using System.Threading.Tasks;

namespace DomainLayer.Contracts
{
    public interface IDataSeeding
    {
        Task DataSeedAsync(); 
    }
}