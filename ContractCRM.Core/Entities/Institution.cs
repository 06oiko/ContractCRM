using ContractCRM.Core.Common;

namespace ContractCRM.Core.Entities;

public sealed class Institution : SoftDeletableEntity
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Code { get; set; }
}
