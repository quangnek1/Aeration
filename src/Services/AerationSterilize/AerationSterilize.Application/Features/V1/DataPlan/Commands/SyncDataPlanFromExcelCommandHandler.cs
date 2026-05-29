using AerationSterilize.Application.Abstractions.Excel;
using AerationSterilize.Application.Features.V1.DataPlan.Common;
using Contracts.Abstractions.Entities;
using Contracts.Abstractions.Messages;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Excel;
using Shared.Helpers;

namespace AerationSterilize.Application.Features.V1.DataPlan.Commands;
public class SyncDataPlanFromExcelCommandHandler : ICommandHandler<Command.SyncPataPlanFromExcelCommand>
{
    private readonly IRepositoryBase<Domain.Entities.DataPlan, int> _dataPlanRepository;
    private readonly IExcelReaderService _excelReaderService;

    public SyncDataPlanFromExcelCommandHandler(IRepositoryBase<Domain.Entities.DataPlan, int> dataPlanRepository,
       IExcelReaderService excelReaderService)
    {
        _dataPlanRepository = dataPlanRepository ?? throw new ArgumentNullException(nameof(dataPlanRepository));
        _excelReaderService = excelReaderService ?? throw new ArgumentNullException(nameof(excelReaderService));
    }

    public async Task<Result> Handle(Command.SyncPataPlanFromExcelCommand request, CancellationToken cancellationToken)
    {
        var task1 = _excelReaderService
            .ReadSheetAsync(request.dataPlanSettings.PlanCAG, sheetIndex: 1, headerRow: 2, skipRow: 1, cancellationToken);

        var task2 = _excelReaderService
            .ReadSheetAsync(request.dataPlanSettings.PlanPTCA, sheetIndex: 1, headerRow: 2, skipRow: 1, cancellationToken);

        var dataPlan = await Task.WhenAll(task1, task2);

        // Map DataPlan
        var dataPlanEntities = dataPlan
            .SelectMany(sheet =>
                sheet.Rows.Select(row =>
                    MapToDataPlan(row, sheet.Headers)))
            .Where(x => !string.IsNullOrWhiteSpace(x.InternalLot))
            .ToList();

        CalculateMEChia(dataPlanEntities);

        // key dùng để check tồn tại
        var inernalLots = dataPlanEntities
            .Select(x => x.InternalLot!)
            .Distinct()
            .ToList();

        // query 1 lần
        var dbEntities = await _dataPlanRepository.FindAllWithChecking(x =>
                inernalLots.Contains(x.InternalLot!))
            .ToListAsync(cancellationToken);

        // convert dictionary
        var dbDict = dbEntities.ToDictionary(x => x.InternalLot!);

        var insertList = new List<Domain.Entities.DataPlan>();

        var updatedCount = 0;

        foreach (var excel in dataPlanEntities)
        {
            var key = excel.InternalLot!;

            // chưa có -> insert
            if (!dbDict.TryGetValue(key, out var dbEntity))
            {
                insertList.Add(excel);
                continue;
            }

            bool changed = false;

            // compare ME
            if (dbEntity.ME != excel.ME)
            {
                dbEntity.ME = excel.ME;
                changed = true;
            }

            // compare Ster
            if (dbEntity.Ster != excel.Ster)
            {
                dbEntity.Ster = excel.Ster;
                changed = true;
            }

            // compare InternalLot
            if (dbEntity.InternalLot != excel.InternalLot)
            {
                dbEntity.InternalLot = excel.InternalLot;
                changed = true;
            }

            if (changed)
            {
                updatedCount++;
            }
        }

        // insert mới
        if (insertList.Count > 0)
        {
            _dataPlanRepository.AddList(insertList);
        }

        return Result.Success(new
        {
            Inserted = insertList.Count,
            Updated = updatedCount,
            Skipped = dataPlanEntities.Count
                  - insertList.Count
                  - updatedCount
        });
    }

    private Domain.Entities.DataPlan MapToDataPlan(
    ExcelRowData row,
    Dictionary<string, int> headers)
    {
        return new Domain.Entities.DataPlan
        {
            PONo = ExcelHelper.GetString(row, headers, "PO No."),
            TT = ExcelHelper.GetString(row, headers, "TT"),
            MaterialTypeC = ExcelHelper.GetString(row, headers, "Material No Type C"),
            ItemCodeTypeC = ExcelHelper.GetString(row, headers, "Item Code Type C"),
            PldOrd = ExcelHelper.GetString(row, headers, "PldOrd"),
            Material = ExcelHelper.GetString(row, headers, "Material No"),
            ItemCode = ExcelHelper.GetString(row, headers, "Item code"),
            ItemName = ExcelHelper.GetString(row, headers, "Item name"),
            Qty = ExcelHelper.GetInt(row, headers, "Q'ty"),
            CompleteDate = ExcelHelper.GetDate(row, headers, "Complete Date"),
            InternalLot = ExcelHelper.GetString(row, headers, "Internal Lot"),
            ExternalLot1 = ExcelHelper.GetString(row, headers, "External Lot Ster"),
            QtyInput = ExcelHelper.GetInt(row, headers, "Q'ty Input"),
            QATest = ExcelHelper.GetInt(row, headers, "QA test"),
            KeepAeration = ExcelHelper.GetInt(row, headers, "KEEP"),
            Destination = ExcelHelper.GetString(row, headers, "Destination"),
            Label = ExcelHelper.GetDate(row, headers, "External Lot Ster"),
            Bioburden = ExcelHelper.GetString(row, headers, "Label"),
            Seal = ExcelHelper.GetDate(row, headers, "Seal"),
            Ster = ExcelHelper.GetDate(row, headers, "Ster"),
            ME = ExcelHelper.GetString(row, headers, "MẺ"),
            Phase = ExcelHelper.GetString(row, headers, "Phase"),
            BOXING = ExcelHelper.GetString(row, headers, "BOXING"),
            TestEndotoxin = ExcelHelper.GetString(row, headers, "Test Endotoxin ( pcs)"),
            TestParticle = ExcelHelper.GetString(row, headers, "Test Particle ( pcs)"),
            LabelData = ExcelHelper.GetDouble(row, headers, "Label"),
            SealData = ExcelHelper.GetDouble(row, headers, "Seal"),
            BoxingData = ExcelHelper.GetDouble(row, headers, "Boxing"),
            ETD = ExcelHelper.GetDate(row, headers, "ETD"),
            Family = ExcelHelper.GetString(row, headers, "Family"),
            KeepStorage = ExcelHelper.GetInt(row, headers, "ngày lưu kho"),


        };
    }

    private void CalculateMEChia(List<Domain.Entities.DataPlan> dataPlans)
    {
        var meGroups = dataPlans
         .Where(x =>
             !string.IsNullOrWhiteSpace(x.ME) &&
             x.Ster.HasValue &&
             x.KeepStorage.HasValue)
         .GroupBy(x => new
         {
             Ster = x.Ster!.Value.Date,
             x.ME
         });

        foreach (var meGroup in meGroups)
        {
            // distinct KeepStorage
            var keepStorageMap = meGroup
                .Select(x => x.KeepStorage!.Value)
                .Distinct()
                .OrderBy(x => x)
                .Select((value, index) => new
                {
                    Value = value,
                    Index = index + 1
                })
                .ToDictionary(
                    x => x.Value,
                    x => x.Index);

            foreach (var item in meGroup)
            {
                var suffix = keepStorageMap[item.KeepStorage!.Value];

                item.MEChia = $"{item.ME}-{suffix}";
            }
        }
    }


}
