using System;
using Microsoft.AspNetCore.Mvc;
using III_deo_projekta.DTOs;

namespace III_deo_projekta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DistributeriController : ControllerBase
    {
        private readonly DataProvider _dataProvider;

        public DistributeriController(DataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var distributeri = _dataProvider.VratiDistributere();
            return Ok(distributeri);
        }

    }

}
