using Aplication.Pedidos.Command;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Poc_DDD.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PedidoController : ControllerBase
    {

        private readonly ILogger<PedidoController> _logger;
        private readonly IMediator mediatr;
        public PedidoController(ILogger<PedidoController> logger, IMediator mediator)
        {
            _logger = logger;
            mediatr = mediator;
        }

        [HttpPost("PedidoCreate")]
        public async Task<IActionResult> Post(CrearPedidoCommand request) 
        {
            var res  = await mediatr.Send(request);
            return Ok(res);  
        }
    }
}
