using OneCadfi.Common.Enums;

namespace OneCadfi.Domain
{
    public interface IEntity
    {
        long Id { get; set; }
        StatusEnum Status { get; set; }
    }
}
