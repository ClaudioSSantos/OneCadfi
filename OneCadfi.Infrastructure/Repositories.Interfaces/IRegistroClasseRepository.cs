using OneCadfi.Domain.Models;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces
{
    public interface IRegistroClasseRepository
        : IBaseRepository<RegistroClasse, RegistroClasseVO, RegistroClasseListaVO>
    {
        Task<IEnumerable<RegistroClasseVO>> GetTodosOperacionaisPorIdRegistroFundoECadfiIdAsync(long idRegistroFundo, long cadfiId);
        Task<IEnumerable<RegistroClasseVO>> GetTodosOperacionaisPorRegistroFundoIdECadfiIdAsync(long registroFundoId, long cadfiId);
        Task<IEnumerable<RegistroClasseVO>> GetTodosPorCadfiIdAsync(long cadfiId);
        Task<IEnumerable<RegistroClasseVO>> GetTodosOperacionaisPorCadfiIdAsync(long cadfiId);

    }
}
