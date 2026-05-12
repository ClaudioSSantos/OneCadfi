using OneCadfi.Domain.Models;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces
{
    public interface IRegistroSubclasseRepository
        : IBaseRepository<RegistroSubclasse, RegistroSubclasseVO, RegistroSubclasseListaVO>
    {
        Task<IEnumerable<RegistroSubclasseVO>> GetTodosOperacionaisPorIdRegistroClasseECadfiIdAsync(long idRegistroClasse, long cadfiId);
        Task<IEnumerable<RegistroSubclasseVO>> GetTodosOperacionaisPorRegistroClasseIdECadfiIdAsync(long registroClasseId, long cadfiId);
    }
}
