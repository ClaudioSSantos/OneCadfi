using OneCadfi.Domain.Models;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces
{
    public interface IRegistroFundoRepository
        : IBaseRepository<RegistroFundo, RegistroFundoVO, RegistroFundoListaVO>
    {
        Task<IEnumerable<RegistroFundoVO>> GetTodosPorCadfiIdAsync(long cadfiId);
        Task<IEnumerable<RegistroFundoVO>> GetTodosOperacionaisPorCadfiIdAsync(long cadfiId);
        Task<RegistroFundoVO?> GetRegistroPorCnpjFundoAsync(string cnpjFundo);
        Task<RegistroFundoVO?> GetRegistroPorCnpjFundoECadfiIdAsync(string cnpjFundo, long cadfiId);
    }
}
