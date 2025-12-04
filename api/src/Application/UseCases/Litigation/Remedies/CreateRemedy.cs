// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Keys;
using Domain.Models.Litigation.Requests;

namespace Application.UseCases.Litigation.Remedies;

public sealed class CreateRemedyUseCase(int litigationId, RemedyRequest request) : IUseCase<int>
{
    public int LitigationId { get; } = litigationId;

    public string Appeal { get; } = request.Appeal;

    public JudicialAuthorityKey JudicialAuthorityId { get; } = SetJudicialAuthorityId(request.JudicialAuthorityId);

    public string Number { get; } = request.Number;

    public string ProceduralStatus { get; } = request.ProceduralStatus;

    public DateTime ResolutionDate { get; } = request.ResolutionDate;

    private static JudicialAuthorityKey SetJudicialAuthorityId(short judicialAuthorityId)
    {
        if (judicialAuthorityId.Equals(0))
            return JudicialAuthorityKey.None;

        return (JudicialAuthorityKey)judicialAuthorityId;
    }
}

internal sealed class CreateRemedyHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<CreateRemedyUseCase, int>
{
    public async Task<ApiResponse<int>> Handle(CreateRemedyUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<int>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        int newId = await litigationRepository.CreateRemedyRecord(
            useCase.LitigationId,
            useCase.Appeal,
            (short)useCase.JudicialAuthorityId,
            useCase.Number,
            useCase.ProceduralStatus,
            useCase.ResolutionDate,
            cancellationToken);

        return newId > 0
            ? ApiResponse.Success(newId, LitigationMessages.CreateRemedySuccess)
            : ApiResponse.Failure<int>(LitigationMessages.CreateRemedyFail);
    }
}
