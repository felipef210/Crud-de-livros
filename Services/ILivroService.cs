using Crud.Dto.Livro;
using Crud.Models;

namespace Crud.Services.Livro;

public interface ILivroService
{
    Task<ResponseModel<List<LivroModel>>> ListarLivros();
    Task<ResponseModel<LivroModel>> BuscarLivroPorId(int idLivro);
    Task<ResponseModel<List<LivroModel>>> CriarLivro(LivroCriacaoDto livroCriacaoDto);
    Task<ResponseModel<List<LivroModel>>> EditarLivro(LivroCriacaoDto livroCriacaoDto, int idLivro);
    Task<ResponseModel<List<LivroModel>>> DeletarLivro(int idAutor);

}
