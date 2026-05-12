using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Services.Interfaces.GetMany
{
    public interface ICadfiGetManyService
    {
        Task<IEnumerable<CadfiListaVO>> GetTodosNaoOperacionaisAsync();
        Task<IEnumerable<CadfiListaVO>> GetTodosOperacionaisAsync();
        Task<IEnumerable<CadfiListaVO>> GetTodosProcessandoAsync();
        Task<IEnumerable<CadfiListaVO>> GetUltimosAsync(int rows);

    }
}
