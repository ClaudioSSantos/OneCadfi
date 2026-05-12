using OneCadfi.DTOs.VOs;
using OneCadfi.DTOs.VOs.Presentation;

namespace OneCadfi.Services.Interfaces.GetOne
{
    public interface ICadfiGetOneService
    {
        Task<CadfiVO?> GetRegistroPorIdAsync(long entityId);
        Task<CadfiVO?> GetRegistroPorHashAsync(string hash);
        Task<CadfiVO?> GetUltimoAsync();
        Task<CadfiStatusVO?> GetStatusAsync();
        Task<CadfiStatusVO?> GetAtualAsync();
    }
}
