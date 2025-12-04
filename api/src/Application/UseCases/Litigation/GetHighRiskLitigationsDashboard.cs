// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;

namespace Application.UseCases.Litigation;

public sealed class GetHighRiskLitigationsDashboardUseCase : IUseCase<List<ViHighRiskLitigations>>;

internal sealed class GetHighRiskLitigationsDashboardHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory) : IHandler<GetHighRiskLitigationsDashboardUseCase, List<ViHighRiskLitigations>>
{
    public async Task<ApiResponse<List<ViHighRiskLitigations>>> Handle(GetHighRiskLitigationsDashboardUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<List<ViHighRiskLitigations>>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        List<ViHighRiskLitigations> data = await litigationRepository.GetHighRiskLitigationsDashboard(cancellationToken);

        return ApiResponse.Success(data, LitigationMessages.ReadSuccess);
    }
}
