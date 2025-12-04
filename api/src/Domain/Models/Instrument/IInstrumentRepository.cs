// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Instrument.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Domain.Models.Instrument;
public interface IInstrumentRepository
{
    Task<ViGrid<ViInstrument>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken);

    Task<ViInstrumentDetail?> GetRecordById(int instrumentId, CancellationToken cancellationToken);

    Task<int> CreateRecord(string name, string paternalSurname, string maternalSurname, bool moralityPerson,
        string socialReason, DateTime date, short communicationType, CancellationToken cancellationToken);

    Task<bool> DeleteRecord(int instrumentId, CancellationToken cancellationToken);

    Task<int> CreateGeneralInformationRecord(int instrumentId, string instrumentName, DateTime dateSignature, DateTime initialValidity, DateTime finalValidity,
    bool earlyTermination, DateTime endDate, short instrumentTypeId, CancellationToken cancellationToken);

    Task<ViGeneralInformationDetail?> GetGeneralInformationRecordById(int instrumentId, CancellationToken cancellationToken);
}
