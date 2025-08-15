using FarmaApi.DTO;
using FarmaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientController : Controller
    {
        private readonly ClientServices _clientServices;

        public ClientController(ClientServices clientServices)
        {
            _clientServices = clientServices;
        }

        [HttpGet(Name = "GetClient")]
        public IActionResult Get()
        {
            return Ok(_clientServices.ClientList());
        }

        [HttpPost(Name = "PostClient")]

        public IActionResult Post([FromBody] ClientDTO clientDTO) 
        {
            _clientServices.CreateClient(clientDTO);
            return Ok("Cliente criado com sucesso");
        }
        
    }
}
