using AerationSterilize.Domain.Enums;
using Contracts.Abstractions.Entities.Domains;

namespace AerationSterilize.Domain.Entities;
public class Batch : EntityAuditBase<int>
{
    public string QRCode { get; set; }
    public DateTimeOffset SterilizeDate { get; set; }
    public string BatchNo { get; set; }
    public AerationStatus? Status { get; set; }

    public ICollection<BatchInAerationPosition> BatchInAerationPositions { get; set; }
    public ICollection<BatchItem> BatchItems { get; set; }
}
