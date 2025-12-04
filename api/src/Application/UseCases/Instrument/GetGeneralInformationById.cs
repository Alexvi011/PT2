// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Instrument;
using Domain.Models.Instrument.Views;

namespace Application.UseCases.Instrument;

public sealed class GetGeneralInformationByIdUseCase(int instrumentId) : IUseCase<ViGeneralInformationDetail>
{
    public int InstrumentId { get; } = instrumentId;
}

internal sealed class GetGeneralInformationByIdHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IInstrumentRepository> instrumentFactory)
    : IHandler<GetGeneralInformationByIdUseCase, ViGeneralInformationDetail>
{
    public async Task<ApiResponse<ViGeneralInformationDetail>> Handle(GetGeneralInformationByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Corporates,
            FunctionKey.Detail, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViGeneralInformationDetail>(GlobalModelMessages.FeatureNotAllowed(InstrumentMessages.Model));

        IInstrumentRepository instrumentRepository = instrumentFactory(authentication.UserId);

        ViGeneralInformationDetail? data = await instrumentRepository.GetGeneralInformationRecordById(useCase.InstrumentId, cancellationToken);

        return data is not null
        ? ApiResponse.Success(data, InstrumentMessages.DetailSuccess)
        : ApiResponse.Failure<ViGeneralInformationDetail>(InstrumentMessages.NotFound(useCase.InstrumentId));
    }
}

