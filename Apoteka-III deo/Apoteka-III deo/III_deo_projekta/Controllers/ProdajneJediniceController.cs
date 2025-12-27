using System;
using Microsoft.AspNetCore.Mvc;
using III_deo_projekta.DTOs;

namespace III_deo_projekta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdajneJediniceController : ControllerBase
    {
        private readonly DataProvider _dataProvider;

        public ProdajneJediniceController(DataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var prodajneJedinice = _dataProvider.VratiProdajneJedinice();
            return Ok(prodajneJedinice);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var prodajnaJedinica = _dataProvider.VratiProdajnuJedinicu(id);
            return prodajnaJedinica == null ? NotFound() : Ok(prodajnaJedinica);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ProdajnaJedinicaUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var id = _dataProvider.KreirajProdajnuJedinicu(dto);
                return CreatedAtAction(nameof(GetById), new { id }, null);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] ProdajnaJedinicaUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.AzurirajProdajnuJedinicu(id, dto);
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
                _dataProvider.ObrisiProdajnuJedinicu(id);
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

        [HttpGet("{id:int}/radna-vremena")]
        public IActionResult GetRadnaVremena(int id)
        {
            try
            {
                var result = _dataProvider.VratiRadnaVremena(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("{id:int}/radna-vremena")]
        public IActionResult AddRadnoVreme(int id, [FromBody] RadnoVremeUpsertDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var radnoVremeId = _dataProvider.DodajRadnoVreme(id, dto);
                return Created($"api/prodajneJedinice/{id}/radna-vremena/{radnoVremeId}", null);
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

        [HttpDelete("radna-vremena/{radnoVremeId:int}")]
        public IActionResult DeleteRadnoVreme(int radnoVremeId)
        {
            try
            {
                _dataProvider.ObrisiRadnoVreme(radnoVremeId);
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

        [HttpGet("{id:int}/zalihe")]
        public IActionResult GetZalihe(int id)
        {
            try
            {
                var zalihe = _dataProvider.VratiZalihe(id);
                return Ok(zalihe);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("{id:int}/zalihe")]
        public IActionResult AddZaliha(int id, [FromBody] ZalihaUpsertDto dto)
        {
            dto = dto with { ProdajnaJedinicaId = id };
            ModelState.ClearValidationState(nameof(dto));
            if (!TryValidateModel(dto, nameof(dto)))
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var zalihaId = _dataProvider.KreirajZalihu(dto);
                return Created($"api/prodajneJedinice/{id}/zalihe/{zalihaId}", null);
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

        [HttpPut("{id:int}/zalihe/{zalihaId:int}")]
        public IActionResult UpdateZaliha(int id, int zalihaId, [FromBody] ZalihaUpsertDto dto)
        {
            dto = dto with { ProdajnaJedinicaId = id };
            ModelState.ClearValidationState(nameof(dto));
            if (!TryValidateModel(dto, nameof(dto)))
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.AzurirajZalihu(zalihaId, dto);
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

        [HttpDelete("{id:int}/zalihe/{zalihaId:int}")]
        public IActionResult DeleteZaliha(int id, int zalihaId)
        {
            try
            {
                _dataProvider.ObrisiZalihu(zalihaId);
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

        [HttpGet("{id:int}/kontrole")]
        public IActionResult GetKontrole(int id)
        {
            try
            {
                var kontrole = _dataProvider.VratiKontrole(id);
                return Ok(kontrole);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("{id:int}/kontrole")]
        public IActionResult AddKontrola(int id, [FromBody] KontrolaUpsertDto dto)
        {
            dto = dto with { ProdajnaJedinicaId = id };
            ModelState.ClearValidationState(nameof(dto));
            if (!TryValidateModel(dto, nameof(dto)))
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var kontrolaId = _dataProvider.KreirajKontrolu(dto);
                return Created($"api/prodajneJedinice/{id}/kontrole/{kontrolaId}", null);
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

        [HttpPut("{id:int}/kontrole/{kontrolaId:int}")]
        public IActionResult UpdateKontrola(int id, int kontrolaId, [FromBody] KontrolaUpsertDto dto)
        {
            dto = dto with { ProdajnaJedinicaId = id };
            ModelState.ClearValidationState(nameof(dto));
            if (!TryValidateModel(dto, nameof(dto)))
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                _dataProvider.AzurirajKontrolu(kontrolaId, dto);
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

        [HttpDelete("{id:int}/kontrole/{kontrolaId:int}")]
        public IActionResult DeleteKontrola(int id, int kontrolaId)
        {
            try
            {
                _dataProvider.ObrisiKontrolu(kontrolaId);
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

