using OneCadfi.Common.Enums;
using OneCadfi.Domain.Models.Satelites;
using OneCadfi.DTOs.VOs.Satelites;
using OneCadfi.DTOs.VOs.Satelites.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces.Satelites
{
    public interface ILayoutRepository
        : IBaseRepository<Layout, LayoutVO, LayoutListaVO>
    {
        Task<IEnumerable<LayoutListaVO>> GetTodosNaoOperacionaisAsync();
        Task<IEnumerable<LayoutListaVO>> GetTodosOperacionaisAsync();
        Task<IEnumerable<LayoutListaVO>> GetTodosProcessandoAsync();
        Task<IEnumerable<LayoutListaVO>> GetUltimosAsync(int rows);
        Task<IEnumerable<LayoutVO>> GetTodosOperacionaisCompletoAsync();
        Task<IEnumerable<LayoutVO>> GetTodosOperacionaisPorFormatoCadfiAsync(FormatoCadfiEnum formatoCadfi);
    }
}
