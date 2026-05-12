using OneCadfi.Domain.Models;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces
{
    public interface ICadfiRepository
        : IBaseRepository<Cadfi, CadfiVO, CadfiListaVO>
    {
        Task<IEnumerable<CadfiListaVO>> GetTodosNaoOperacionaisAsync();
        Task<IEnumerable<CadfiListaVO>> GetTodosOperacionaisAsync();
        Task<IEnumerable<CadfiListaVO>> GetTodosProcessandoAsync();
        Task<IEnumerable<CadfiListaVO>> GetUltimosAsync(int rows);
        Task<CadfiVO?> GetRegistroPorHashAsync(string hash);
        Task<CadfiVO?> GetUltimoAsync();
        Task<CadfiVO?> GetAtualAsync();
    }
}
