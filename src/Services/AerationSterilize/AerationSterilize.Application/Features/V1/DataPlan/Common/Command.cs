using Contracts.Abstractions.Messages;
using Shared.Configurations;

namespace AerationSterilize.Application.Features.V1.DataPlan.Common;
public static class Command
{
    public record SyncPataPlanFromExcelCommand(DataPlanSettings dataPlanSettings) : ICommand;
    public record SyncPataAmiQ411FromExcelCommand(DataPlanSettings dataPlanSettings) : ICommand;
}
