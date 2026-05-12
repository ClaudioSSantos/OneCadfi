using OneCadfi.Domain.Models.Satelites;
using OneCadfi.DTOs.VOs.Satelites;
using OneCadfi.DTOs.VOs.Satelites.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces.Satelites
{
    public interface ILayoutCampoRepository
        : IBaseRepository<LayoutCampo, LayoutCampoVO, LayoutCampoListaVO>
    {
        Task<IEnumerable<LayoutCampoListaVO>> GetTodosOperacionaisPorLayoutIdAsync(long layoutId);
    }
}
