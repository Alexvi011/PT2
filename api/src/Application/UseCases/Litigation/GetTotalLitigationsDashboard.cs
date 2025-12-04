// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;

namespace Application.UseCases.Litigation;

public sealed class GetTotalLitigationsDashboardUseCase : IUseCase<List<ViTotalLitigations>>;

internal sealed class GetTotalLitigationsDashboardHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory) : IHandler<GetTotalLitigationsDashboardUseCase, List<ViTotalLitigations>>
{
    public async Task<ApiResponse<List<ViTotalLitigations>>> Handle(GetTotalLitigationsDashboardUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<List<ViTotalLitigations>>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        List<ViTotalLitigations> data = await litigationRepository.GetTotalLitigationsDashboard(cancellationToken);

        return ApiResponse.Success(data, LitigationMessages.ReadSuccess);
    }
}
