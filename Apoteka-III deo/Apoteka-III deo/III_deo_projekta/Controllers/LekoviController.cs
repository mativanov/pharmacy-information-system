using System;
using Microsoft.AspNetCore.Mvc;
using III_deo_projekta.DTOs;

namespace III_deo_projekta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LekoviController : ControllerBase
    {
        private readonly DataProvider _dataProvider;

        public LekoviController(DataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var lekovi = _dataProvider.VratiLekove();
            return Ok(lekovi);
        }

        [HttpGet("{komercijalniNaziv}")]
        public IActionResult GetById(string komercijalniNaziv)
        {
            var lek = _dataProvider.VratiLek(komercijalniNaziv);
            return lek == null ? NotFound() : Ok(lek);
        }

        [HttpPost]
        public IActionResult Create([FromBody] LekUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.KreirajLek(dto);
                return CreatedAtAction(nameof(GetById), new { komercijalniNaziv = dto.KomercijalniNaziv }, null);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{komercijalniNaziv}")]
        public IActionResult Update(string komercijalniNaziv, [FromBody] LekUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.AzurirajLek(komercijalniNaziv, dto);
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

        [HttpDelete("{komercijalniNaziv}")]
        public IActionResult Delete(string komercijalniNaziv)
        {
            try
            {
                _dataProvider.ObrisiLek(komercijalniNaziv);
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

        [HttpGet("{komercijalniNaziv}/oblici-pakovanja")]
        public IActionResult GetObliciPakovanja(string komercijalniNaziv)
        {
            var lek = _dataProvider.VratiLek(komercijalniNaziv);
            return lek == null ? NotFound() : Ok(lek.ObliciPakovanja);
        }

        [HttpPost("{komercijalniNaziv}/oblici-pakovanja")]
        public IActionResult AddOblikPakovanja(string komercijalniNaziv, [FromBody] OblikPakovanjaUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var oblikId = _dataProvider.DodajOblikPakovanja(komercijalniNaziv, dto);
                return Created($"api/lekovi/{komercijalniNaziv}/oblici-pakovanja/{oblikId}", null);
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

        [HttpPut("oblici-pakovanja/{oblikId:int}")]
        public IActionResult UpdateOblikPakovanja(int oblikId, [FromBody] OblikPakovanjaUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.AzurirajOblikPakovanja(oblikId, dto);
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

        [HttpDelete("oblici-pakovanja/{oblikId:int}")]
        public IActionResult DeleteOblikPakovanja(int oblikId)
        {
            try
            {
                _dataProvider.ObrisiOblikPakovanja(oblikId);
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
