using Contracts.Abstractions.Entities.Domains;
using Contracts.Abstractions.Entities.Domains.Interfaces;

namespace AerationSterilize.Domain.Entities;
public class BatchItem : EntityAuditBase<int>
{
    public int BatchId { get; set; }
    public int DataPlanId { get; set; }
    public int? DataAmiQ411Id { get; set; }

    public Batch Batch { get; set; }
    public DataPlan DataPlan { get; set; }
    public DataAmiQ411 DataAmiQ411 { get; set; }

    // Aeration
    public DateTimeOffset? InputAerationDate { get; set; }
    public DateTimeOffset? PlanOutputAerationDate { get; set; }
    public DateTimeOffset? ActualOutputAerationDate { get; set; }

    // Boxing
    public DateTimeOffset? InputBoxingDate { get; set; }
    public DateTimeOffset? OutputBoxingDate { get; set; }

    // Packing
    public DateTimeOffset? InputPackingDate { get; set; }
    public DateTimeOffset? OutputPackingDate { get; set; }
}
