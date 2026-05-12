using OneCadfi.DTOs.VOs;

namespace OneCadfi.Services.Interfaces.Import
{
    public interface IRegistroSubclasseImportService
    {
        Task<bool> ImportarDaCvmAsync(CadfiVO cadfiEntity);
    }
}
