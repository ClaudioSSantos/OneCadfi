using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Services.Interfaces.GetMany
{
    public interface IRegistroClasseGetManyService
    {
        Task<IEnumerable<RegistroClasseListaVO>> GetTodosOperacionaisPorIdRegistroFundoECadfiIdAsync(long idRegistroFundo, long cadfiId);
        Task<IEnumerable<RegistroClasseListaVO>> GetTodosOperacionaisPorRegistroFundoIdECadfiIdAsync(long registroFundoId, long cadfiId);
    }
}
