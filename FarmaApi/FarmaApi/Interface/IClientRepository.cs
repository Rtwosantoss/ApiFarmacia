using FarmaApi.Model;

namespace FarmaApi.Interface
{
    public interface IClientRepository
    {
        public List<Client> GetClientsAll();
        public void AddNewClient(Client client);
    }
}
