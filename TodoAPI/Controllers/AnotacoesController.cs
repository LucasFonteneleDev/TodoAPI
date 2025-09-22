using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.DTO;
using TodoAPI.Services.Implementation;
using TodoAPI.Services.Interface;

namespace TodoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnotacoesController : ControllerBase
    {
        private readonly IAnotacaoService anotacaoService;

        public AnotacoesController(IAnotacaoService _anotacaoService)
        {
            anotacaoService = _anotacaoService;
        }

        [HttpGet("listagem")]
        public async Task<IActionResult> GetList()
        {
            var anotacoes = await anotacaoService.GetAnotacoesAsync();

            if(anotacoes == null || anotacoes.Count == 0)
                return NotFound();

            return Ok(anotacoes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var anotacao = await anotacaoService.GetById(id);
                //todo: isso é problemático, melhoro posteriormente.
                return Ok(anotacao);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]AnotacaoDTO anotacaoDTO)
        {
            if(anotacaoDTO == null)
                return BadRequest();
            else if(string.IsNullOrWhiteSpace(anotacaoDTO.Titulo))
                return BadRequest();
            else if(string.IsNullOrEmpty(anotacaoDTO.Texto))
                return BadRequest();

            var id = await anotacaoService.CreateAsync(anotacaoDTO);

            return Ok(id);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody]AnotacaoDTO anotacaoDTO, int id)
        {
            if (anotacaoDTO == null)
                return BadRequest();
            else if (string.IsNullOrWhiteSpace(anotacaoDTO.Titulo))
                return BadRequest();
            else if (string.IsNullOrEmpty(anotacaoDTO.Texto))
                return BadRequest();

            var _id = await anotacaoService.UpdateAsync(anotacaoDTO, id);

            return Ok(_id);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deletou = false;

            try
            {
                deletou = await anotacaoService.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(deletou);
        }

    }
}
