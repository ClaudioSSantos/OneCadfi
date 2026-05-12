using OneCadfi.Domain.Models;
using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Listas;

namespace OneCadfi.Infrastructure.Repositories.Interfaces
{
    public interface IConteudoRepository
        : IBaseRepository<Conteudo, ConteudoVO, ConteudoListaVO>
    {
        Task<ConteudoVO?> GetRegistroPorCnpjFundoAsync(string cnpjFundo);
        Task<ConteudoVO?> GetRegistroPorCnpjFundoECadfiIdAsync(string cnpjFundo, long cadfiId);
    }
}
