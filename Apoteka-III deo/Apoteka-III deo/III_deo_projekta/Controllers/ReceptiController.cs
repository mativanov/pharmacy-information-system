using System;
using Microsoft.AspNetCore.Mvc;
using III_deo_projekta.DTOs;

namespace III_deo_projekta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReceptiController : ControllerBase
    {
        private readonly DataProvider _dataProvider;

        public ReceptiController(DataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var recepti = _dataProvider.VratiRecepte();
            return Ok(recepti);
        }

        [HttpGet("{serijskiBroj}")]
        public IActionResult GetById(string serijskiBroj)
        {
            var recept = _dataProvider.VratiRecept(serijskiBroj);
            return recept == null ? NotFound() : Ok(recept);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ReceptUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.SacuvajRecept(dto);
                return CreatedAtAction(nameof(GetById), new { serijskiBroj = dto.SerijskiBroj }, null);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{serijskiBroj}")]
        public IActionResult Update(string serijskiBroj, [FromBody] ReceptUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (!string.Equals(serijskiBroj, dto.SerijskiBroj, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Serijski broj u putanji i telu zahteva moraju da se poklapaju.");
            }

            try
            {
                _dataProvider.SacuvajRecept(dto);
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

        [HttpDelete("{serijskiBroj}")]
        public IActionResult Delete(string serijskiBroj)
        {
            try
            {
                _dataProvider.ObrisiRecept(serijskiBroj);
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

