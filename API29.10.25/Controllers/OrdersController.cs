using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyMediator.Interfaces;
using MyMediator.Types;

namespace API29._10._25.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IMediator mediator;
        public OrdersController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("register")]
        public async void GetRegister()
        {

        }
    }
}
