using Crud.Dto.Livro;
using Crud.Models;
using Crud.Services.Livro;
using Microsoft.AspNetCore.Mvc;

namespace Crud.Controller;

[ApiController]
[Route("api/[controller]")]
public class LivroController : ControllerBase
{
    private readonly ILivroService _livroService;

    public LivroController(ILivroService livroService)
    {
        _livroService = livroService;
    }

    [HttpGet("ListarLivros")]
    public async Task<ActionResult<ResponseModel<List<LivroModel>>>> ListarAutores()
    {
        var livros = await _livroService.ListarLivros();
        return Ok(livros);
    }

    [HttpGet("BuscarLivroPorId/{idLivro}")]
    public async Task<ActionResult<ResponseModel<LivroModel>>> BuscarLivroPorId(int idLivro)
    {
        var livro = await _livroService.BuscarLivroPorId(idLivro);
        return Ok(livro);
    }

    [HttpPost("CriarLivro")]
    public async Task<ActionResult<ResponseModel<List<LivroModel>>>> CriarLivro([FromBody] LivroCriacaoDto livroCriacaoDto)
    {
        var livro = await _livroService.CriarLivro(livroCriacaoDto);
        return Ok(livro);
    }

    [HttpPut("EditarLivro/{idLivro}")]
    public async Task<ActionResult<ResponseModel<List<LivroModel>>>> EditaLivro([FromBody] LivroCriacaoDto livroCriacaoDto, int idLivro)
    {
        var livro = await _livroService.EditarLivro(livroCriacaoDto, idLivro);
        return Ok(livro);
    }

    [HttpDelete("ExcluirLivro/{idLivro}")]
    public async Task<ActionResult<ResponseModel<List<LivroModel>>>> DeletarLivro(int idLivro)
    {
        var livro = await _livroService.DeletarLivro(idLivro);
        return Ok(livro);
    }
}
