// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Application.UseCases.Litigation;

public sealed class GetLitigationsUseCase(string? sh, string? sc, SortDirectionKey sd, short pn, short ps) : IUseCase<ViGrid<ViLitigation>>
{
    public QueryFilter QueryFilter { get; } = new()
    {
        Search = sh,
        SortColumn = sc,
        SortDirection = sd,
        PageNumber = pn,
        PageSize = ps
    };
}

internal sealed class GetLitigationsHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<GetLitigationsUseCase, ViGrid<ViLitigation>>
{
    public async Task<ApiResponse<ViGrid<ViLitigation>>> Handle(GetLitigationsUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViGrid<ViLitigation>>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        ViGrid<ViLitigation> data = await litigationRepository.GetRecords(useCase.QueryFilter, cancellationToken);

        return ApiResponse.Success(data, LitigationMessages.ReadSuccess);
    }
}
