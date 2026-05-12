using OneCadfi.DTOs.VOs.Presentation;

namespace OneCadfi.Services.Interfaces.GetOne
{
    public interface IFundoGetOneService
    {
        Task<FundoVO?> GetRegistroPorCnpjAsync(string cnpjFundo, string traceId);
    }
}
