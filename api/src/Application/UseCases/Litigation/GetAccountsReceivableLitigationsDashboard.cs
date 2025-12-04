// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;

namespace Application.UseCases.Litigation;

public sealed class GetAccountsReceivableLitigationsDashboardUseCase : IUseCase<List<ViAccountsReceivableLitigations>>;

internal sealed class GetAccountsReceivableLitigationsDashboardHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory) : IHandler<GetAccountsReceivableLitigationsDashboardUseCase, List<ViAccountsReceivableLitigations>>
{
    public async Task<ApiResponse<List<ViAccountsReceivableLitigations>>> Handle(GetAccountsReceivableLitigationsDashboardUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<List<ViAccountsReceivableLitigations>>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        List<ViAccountsReceivableLitigations> data = await litigationRepository.GetAccountsReceivableLitigationsDashboard(cancellationToken);

        return ApiResponse.Success(data, LitigationMessages.ReadSuccess);
    }
}
