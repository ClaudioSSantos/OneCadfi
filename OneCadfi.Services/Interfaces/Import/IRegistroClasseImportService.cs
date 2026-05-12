using OneCadfi.DTOs.VOs;

namespace OneCadfi.Services.Interfaces.Import
{
    public interface IRegistroClasseImportService
    {
        Task<bool> ImportarDaCvmAsync(CadfiVO cadfiEntity);
    }
}
