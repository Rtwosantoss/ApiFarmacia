using FarmaApi.Interface;
using FarmaApi.Model;

namespace FarmaApi.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly List<Client> _client = new List<Client>();

        public void AddNewClient(Client client)
        {
            client.Id = _client.Count + 1;
            _client.Add(client);
        }

        public List<Client> GetClientsAll()
        {
            return _client;
        }
    }
}
