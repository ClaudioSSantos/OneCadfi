using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Services.Interfaces.GetMany
{
    public interface IRegistroSubclasseGetManyService
    {
        Task<IEnumerable<RegistroSubclasseListaVO>> GetTodosOperacionaisPorIdRegistroClasseECadfiIdAsync(long idRegistroClasse, long cadfiId);
        Task<IEnumerable<RegistroSubclasseListaVO>> GetTodosOperacionaisPorRegistroClasseIdECadfiIdAsync(long registroClasseId, long cadfiId);
    }
}
