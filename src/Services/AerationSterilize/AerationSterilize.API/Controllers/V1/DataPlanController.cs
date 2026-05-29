using AerationSterilize.API.Abstractions;
using AerationSterilize.Application.Features.V1.DataPlan.Common;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Configurations;

namespace AerationSterilize.API.Controllers.V1;

[ApiVersion(1)]
public class DataPlanController : ApiController
{

    private readonly DataPlanSettings _dataPlanSettings;
    public DataPlanController(ISender sender, DataPlanSettings dataPlanSettings) : base(sender)
    {
        _dataPlanSettings = dataPlanSettings ?? throw new ArgumentNullException(nameof(dataPlanSettings));
    }

    [HttpPost(Name = "SyncDataPlan")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SyncDataPlan(CancellationToken cancellationToken)
    {
        var command = new Command.SyncPataPlanFromExcelCommand(_dataPlanSettings);
        var result = await Sender.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpPost(Name = "SyncDataAmiQ411")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SyncDataAmiQ411(CancellationToken cancellationToken)
    {
        var command = new Command.SyncPataAmiQ411FromExcelCommand(_dataPlanSettings);
        var result = await Sender.Send(command, cancellationToken);

        return Ok(result);
    }
}



