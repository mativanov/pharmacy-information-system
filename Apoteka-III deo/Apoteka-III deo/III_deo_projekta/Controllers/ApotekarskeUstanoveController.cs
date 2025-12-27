using System;
using Microsoft.AspNetCore.Mvc;

namespace III_deo_projekta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApotekarskeUstanoveController : ControllerBase
    {
        private readonly DataProvider _dataProvider;

        public ApotekarskeUstanoveController(DataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var ustanove = _dataProvider.VratiApotekarskeUstanove();
            return Ok(ustanove);
        }
    }
}


