// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Instrument;
using Domain.Models.Instrument.Keys;
using Domain.Models.Instrument.Requests;

namespace Application.UseCases.Instrument;

public sealed class CreateGeneralInformationUseCase(int instrumentId, CreateGeneralInformationRequest request) : IUseCase<int>
{
    public int InstrumentId { get; } = instrumentId;

    public string InstrumentName { get; } = request.InstrumentName;
    public DateTime DateSignature { get; } = DateTime.Now; //request.DateSignature;
    public DateTime InitialValidity { get; } = DateTime.Now; //request.InitialValidity;
    public DateTime FinalValidity { get; } = DateTime.Now; //request.FinalValidity;
    public bool EarlyTermination { get; } = request.EarlyTermination;
    public DateTime EndDate { get; } = DateTime.Now; //request.EndDate;
    public InstrumentTypeKey InstrumentTypeId { get; } = SetInstrumentTypeId(request.InstrumentTypeId);

    private static InstrumentTypeKey SetInstrumentTypeId(short instrumentTypeId)
    {
        if (instrumentTypeId.Equals(0))
            return InstrumentTypeKey.None;

        return (InstrumentTypeKey)instrumentTypeId;
    }

}

internal sealed class CreateGeneralInformationHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IInstrumentRepository> instrumentFactory)
    : IHandler<CreateGeneralInformationUseCase, int>
{
    public async Task<ApiResponse<int>> Handle(CreateGeneralInformationUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Corporates,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<int>(GlobalModelMessages.FeatureNotAllowed(InstrumentMessages.Model));

        IInstrumentRepository instrumentRepository = instrumentFactory(authentication.UserId);

        int newId = await instrumentRepository.CreateGeneralInformationRecord(
            useCase.InstrumentId,
            useCase.InstrumentName,
            useCase.DateSignature,
            useCase.InitialValidity,
            useCase.FinalValidity,
            useCase.EarlyTermination,
            useCase.EndDate,
            (short)useCase.InstrumentTypeId,
            cancellationToken);

        return newId > 0
            ? ApiResponse.Success(newId, InstrumentMessages.CreateGeneralnformationSuccess)
            : ApiResponse.Failure<int>(InstrumentMessages.CreateGeneralInformationFail);
    }
}
