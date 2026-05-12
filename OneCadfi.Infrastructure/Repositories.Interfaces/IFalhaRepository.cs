using OneCadfi.Domain.Models;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces
{
    public interface IFalhaRepository
        : IBaseRepository<Falha, FalhaVO, FalhaListaVO>
    {
        Task<IEnumerable<FalhaListaVO>> GetTodosPorCadfiIdAsync(long cadfiId);
    }
}
