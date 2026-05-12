using OneCadfi.DTOs.VOs;

namespace OneCadfi.Services.Interfaces.Import
{
    public interface IRegistroFundoImportService
    {
        Task<bool> ImportarDaCvmAsync(CadfiVO cadfiEntity);
    }
}
