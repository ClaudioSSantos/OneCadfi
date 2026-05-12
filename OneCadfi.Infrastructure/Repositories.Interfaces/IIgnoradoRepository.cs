using OneCadfi.Domain.Models;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces
{
    public interface IIgnoradoRepository
        : IBaseRepository<Ignorado, IgnoradoVO, IgnoradoListaVO>
    {
        Task<IEnumerable<IgnoradoListaVO>> GetTodosPorCadfiIdAsync(long cadfiId);
    }
}
