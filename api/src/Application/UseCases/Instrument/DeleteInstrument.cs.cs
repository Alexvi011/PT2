// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Instrument;
using Domain.Models.Litigation;

namespace Application.UseCases.Instrument;

public sealed class DeleteInstrumentUseCase(int instrumentId) : IUseCase<bool>
{
    public int InstrumentId { get; } = instrumentId;
}

internal sealed class DeleteLitigationHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IInstrumentRepository> litigationFactory)
    : IHandler<DeleteInstrumentUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(DeleteInstrumentUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Corporates,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(InstrumentMessages.Model));

        IInstrumentRepository instrumentRepository = litigationFactory(authentication.UserId);

        bool deleteResult = await instrumentRepository.DeleteRecord(useCase.InstrumentId, cancellationToken);

        return deleteResult
            ? ApiResponse.Success(true, LitigationMessages.DeleteSuccess)
            : ApiResponse.Failure<bool>(LitigationMessages.DeleteFail);
    }
}
