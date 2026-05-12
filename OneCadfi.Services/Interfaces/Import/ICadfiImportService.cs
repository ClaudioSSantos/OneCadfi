using OneCadfi.DTOs.VOs;

namespace OneCadfi.Services.Interfaces.Import
{
    public interface ICadfiImportService
    {
        Task<CadfiVO?> ImportarDaCvmAsync(string traceId);
    }
}
