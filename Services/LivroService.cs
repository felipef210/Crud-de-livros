

using Crud.Data;
using Crud.Dto.Livro;
using Crud.Models;
using Microsoft.EntityFrameworkCore;

namespace Crud.Services.Livro;

public class LivroService : ILivroService
{
    private readonly AppDbContext _context;

    public LivroService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResponseModel<LivroModel>> BuscarLivroPorId(int idLivro)
    {
        ResponseModel<LivroModel> resposta = new ResponseModel<LivroModel>();

        try
        {
            var livro = await _context.Livros.FirstOrDefaultAsync(l => l.Id == idLivro);

            if (livro is null)
            {
                resposta.Mensagem = "Nenhum livro encontrado!";
                return resposta;
            }

            resposta.Dados = livro;
            resposta.Mensagem = "Livro localizado com sucesso!";
            return resposta;
        }
        
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> CriarLivro(LivroCriacaoDto livroCriacaoDto)
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {

            var livro = new LivroModel()
            {
                Titulo = livroCriacaoDto.Titulo,
            };

            if (livro is null)
            {
                resposta.Mensagem = "Nenhum livro encontrado!";
                return resposta;
            }

            _context.Add(livro);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros.ToListAsync();

            resposta.Mensagem = "Livro criado com sucesso!";
            return resposta;
        }
        
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> DeletarLivro(int idLivro)
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {
            var livro = await _context.Livros.FirstOrDefaultAsync(l => l.Id == idLivro);

            if (livro is null)
            {
                resposta.Mensagem = "Nenhum livro encontrado!";
                return resposta;
            }

            _context.Remove(livro);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros.ToListAsync();

            resposta.Mensagem = "Livro deletado com sucesso!";
            return resposta;
        }
        
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> EditarLivro(LivroCriacaoDto livroCriacaoDto, int idLivro)
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {
            var livro = await _context.Livros.FirstOrDefaultAsync(l => l.Id == idLivro);

            if (livro is null)
            {
                resposta.Mensagem = "Nenhum livro encontrado!";
                return resposta;
            }

            livro.Titulo = livroCriacaoDto.Titulo;

            _context.Update(livro);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros.ToListAsync();
                
            resposta.Mensagem = "Livro editado!";
            return resposta;
        }
        
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> ListarLivros()
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {
            var livros = await _context.Livros.ToListAsync();

            resposta.Dados = livros;
            resposta.Mensagem = "Todos os livros foram coletados!";
            return resposta;
        }
        
        catch (Exception ex)
        {
            resposta.Mensagem = ex.Message;
            resposta.Status = false;
            return resposta;
        }
    }
}
