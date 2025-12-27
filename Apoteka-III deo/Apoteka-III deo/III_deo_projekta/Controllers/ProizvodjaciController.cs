using System;
using Microsoft.AspNetCore.Mvc;
using III_deo_projekta.DTOs;

namespace III_deo_projekta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProizvodjaciController : ControllerBase
    {
        private readonly DataProvider _dataProvider;

        public ProizvodjaciController(DataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var proizvodjaci = _dataProvider.VratiProizvodjace();
            return Ok(proizvodjaci);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var proizvodjac = _dataProvider.VratiProizvodjaca(id);
            return proizvodjac == null ? NotFound() : Ok(proizvodjac);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ProizvodjacUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var id = _dataProvider.KreirajProizvodjaca(dto);
                return CreatedAtAction(nameof(GetById), new { id }, null);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] ProizvodjacUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.AzurirajProizvodjaca(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _dataProvider.ObrisiProizvodjaca(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

