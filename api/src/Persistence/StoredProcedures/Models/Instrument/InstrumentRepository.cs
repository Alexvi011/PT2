// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Instrument;
using Domain.Models.Instrument.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Instrument;

internal sealed class InstrumentRepository(Func<int, IProcExecutor> procExecutorFactory) : IInstrumentRepository
{
    public int UserActionId { get; set; }

    public async Task<ViGrid<ViInstrument>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.InstrumentGetRecords, queryFilter, true);

        return await databaseProvider.GetPaginatedItems<ViInstrument>(cancellationToken);
    }

    public async Task<ViInstrumentDetail?> GetRecordById(int instrumentId, CancellationToken cancellationToken)
    {
        if (instrumentId <= 0)
            return null;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.InstrumentGetRecord, instrumentId);

        return await databaseProvider.GetItem<ViInstrumentDetail>(cancellationToken);
    }

    public async Task<int> CreateRecord(string name, string paternalSurname, string maternalSurname, bool moralPerson,
        string socialReason, DateTime date, short communicationType, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(name) ||
            string.IsNullOrEmpty(paternalSurname) ||
            string.IsNullOrEmpty(maternalSurname) ||
            (moralPerson == true ? string.IsNullOrEmpty(socialReason) : false) ||
            //DateTime.MinValue == date ||
            communicationType <= 1)
            return 0;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.InstrumentCreateRecord, name, paternalSurname,
            maternalSurname, moralPerson, socialReason, date, communicationType);

        return await databaseProvider.CreateItem(cancellationToken);
    }

    public async Task<int> CreateGeneralInformationRecord(int instrumentId, string instrumentName, DateTime dateSignature, DateTime initialValidity, DateTime finalValidity,
        bool earlyTermination, DateTime endDate, short instrumentTypeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(instrumentName) ||
            instrumentTypeId <= 1)
            return 0;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.InstrumentCreateGeneralInformationRecord, instrumentId, instrumentName, dateSignature, initialValidity, finalValidity,
        earlyTermination, endDate, instrumentTypeId);

        return await databaseProvider.CreateItem(cancellationToken);
    }

    public async Task<bool> DeleteRecord(int instrumentId, CancellationToken cancellationToken)
    {
        if (instrumentId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.InstrumentDeleteRecord, instrumentId);

        return await databaseProvider.DeleteItem(cancellationToken);
    }

    public async Task<ViGeneralInformationDetail?> GetGeneralInformationRecordById(int instrumentId, CancellationToken cancellationToken)
    {
        if (instrumentId <= 0)
            return null;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.InstrumentGetGeneralInformationRecord, instrumentId);

        return await databaseProvider.GetItem<ViGeneralInformationDetail>(cancellationToken);
    }
}

