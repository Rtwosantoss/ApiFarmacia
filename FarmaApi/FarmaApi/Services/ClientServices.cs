using FarmaApi.DTO;
using FarmaApi.Interface;
using FarmaApi.Model;

namespace FarmaApi.Services
{
    public class ClientServices
    {
        private readonly IClientRepository _clientRepository;

        public ClientServices(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }
        
        public List<Client> ClientList() 
        {
            return _clientRepository.GetClientsAll();
        }

        public void CreateClient(ClientDTO clientDTO) 
        {
            var client = new Client
            {
                Name = clientDTO.Name,
                Email = clientDTO.Email
            };

            _clientRepository.AddNewClient(client);
        }
    }
}
