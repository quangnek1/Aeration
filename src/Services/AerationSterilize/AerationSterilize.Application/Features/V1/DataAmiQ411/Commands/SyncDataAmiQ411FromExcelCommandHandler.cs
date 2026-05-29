using AerationSterilize.Application.Abstractions.Excel;
using AerationSterilize.Application.Features.V1.DataPlan.Common;
using Contracts.Abstractions.Entities;
using Contracts.Abstractions.Messages;
using Shared.DTOs.Excel;
using Shared.Helpers;

namespace AerationSterilize.Application.Features.V1.DataAmiQ411.Commands;
internal class SyncDataAmiQ411FromExcelCommandHandler : ICommandHandler<Command.SyncPataAmiQ411FromExcelCommand>
{
    private readonly IRepositoryBase<Domain.Entities.DataAmiQ411, int> _dataPlanRepository;
    private readonly IExcelReaderService _excelReaderService;

    public SyncDataAmiQ411FromExcelCommandHandler(IRepositoryBase<Domain.Entities.DataAmiQ411, int> dataPlanRepository,
       IExcelReaderService excelReaderService)
    {
        _dataPlanRepository = dataPlanRepository ?? throw new ArgumentNullException(nameof(dataPlanRepository));
        _excelReaderService = excelReaderService ?? throw new ArgumentNullException(nameof(excelReaderService));
    }
    public async Task<Result> Handle(Command.SyncPataAmiQ411FromExcelCommand request, CancellationToken cancellationToken)
    {
        var data = await _excelReaderService
              .ReadWorkbookAsync(request.dataPlanSettings.DataAmiQ411, 4, 5, cancellationToken);

        // Map DataPlan
        var dataAmiEntities = data.Sheets.Where(sheet =>
                    sheet.Headers.ContainsKey("製品名") &&
                    sheet.Headers.ContainsKey("CHAMBER_A"))
                    .SelectMany(sheet =>
                        sheet.Rows.Select(row =>
                            MapToDataAmiQ411(row, sheet.Headers)))
                    .ToList();

        _dataPlanRepository.AddList(dataAmiEntities);



        return Result.Success(new
        {
            Inserted = dataAmiEntities.Count,
        });
    }

    private Domain.Entities.DataAmiQ411 MapToDataAmiQ411(
    ExcelRowData row,
    Dictionary<string, int> headers)
    {
        return new Domain.Entities.DataAmiQ411
        {
            ProductName = ExcelHelper.GetString(row, headers, "製品名"),

            ProductInformation = ExcelHelper.GetString(row, headers, "Product Information"),

            DrawingNumber = ExcelHelper.GetString(row, headers, "図番"),

            CatalogCode = ExcelHelper.GetString(row, headers, "カタログコード"),

            Destination = ExcelHelper.GetString(row, headers, "仕向け先"),

            ChamberA = ExcelHelper.GetInt(row, headers, "CHAMBER_A"),

            ChamberB = ExcelHelper.GetInt(row, headers, "CHAMBER_B"),

            ChamberC = ExcelHelper.GetInt(row, headers, "CHAMBER_C"),

            ChamberD = ExcelHelper.GetInt(row, headers, "CHAMBER_D"),
        };
    }
}
