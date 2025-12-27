using System;
using Microsoft.AspNetCore.Mvc;
using III_deo_projekta.DTOs;

namespace III_deo_projekta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZaposleniController : ControllerBase
    {
        private readonly DataProvider _dataProvider;

        public ZaposleniController(DataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var zaposleni = _dataProvider.VratiZaposlene();
            return Ok(zaposleni);
        }

        [HttpGet("{maticniBroj}")]
        public IActionResult GetById(string maticniBroj)
        {
            var zaposleni = _dataProvider.VratiZaposlenog(maticniBroj);
            return zaposleni == null ? NotFound() : Ok(zaposleni);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ZaposleniUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.KreirajZaposlenog(dto);
                return CreatedAtAction(nameof(GetById), new { maticniBroj = dto.MaticniBroj }, null);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{maticniBroj}")]
        public IActionResult Update(string maticniBroj, [FromBody] ZaposleniUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.AzurirajZaposlenog(maticniBroj, dto);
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

        [HttpDelete("{maticniBroj}")]
        public IActionResult Delete(string maticniBroj)
        {
            try
            {
                _dataProvider.ObrisiZaposlenog(maticniBroj);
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

        [HttpPut("{maticniBroj}/raspored")]
        public IActionResult UpsertRaspored(string maticniBroj, [FromBody] RasporedRadaUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.DodajIliAzurirajRasporedRada(maticniBroj, dto);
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

        [HttpDelete("{maticniBroj}/raspored/{prodajnaJedinicaId:int}")]
        public IActionResult DeleteRaspored(string maticniBroj, int prodajnaJedinicaId)
        {
            try
            {
                _dataProvider.ObrisiRasporedRada(maticniBroj, prodajnaJedinicaId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

