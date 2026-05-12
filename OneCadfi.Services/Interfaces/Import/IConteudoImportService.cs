using OneCadfi.DTOs.VOs;

namespace OneCadfi.Services.Interfaces.Import
{
    public interface IConteudoImportService
    {
        Task<bool> ImportarDaCvmAsync(CadfiVO cadfiEntity);
    }
}
