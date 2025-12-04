// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Keys;
using Domain.Models.Litigation.Requests;

namespace Application.UseCases.Litigation;

public sealed class CreateLitigationUseCase(CreateLitigationRequest request) : IUseCase<int>
{
    public string Alias { get; } = request.Alias;

    public ClasificationKey ClasificationId { get; } = (ClasificationKey)request.ClasificationId;

    public SubjectKey SubjectId { get; } = (SubjectKey)request.SubjectId;

    public AdministrationTypeKey AdministrationId { get; } = SetAdministrationId(request.SubjectId, request.AdministrationId);

    private static AdministrationTypeKey SetAdministrationId(short subject, short administration)
    {
        if (!subject.Equals((short)SubjectKey.Administrative))
            return AdministrationTypeKey.None;

        return (AdministrationTypeKey)administration;
    }
}

internal sealed class CreateLitigationHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<CreateLitigationUseCase, int>
{
    public async Task<ApiResponse<int>> Handle(CreateLitigationUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<int>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        int newId = await litigationRepository.CreateRecord(useCase.Alias, (short)useCase.ClasificationId, (short)useCase.SubjectId, (short)useCase.AdministrationId, cancellationToken);

        return newId > 0
            ? ApiResponse.Success(newId, LitigationMessages.CreateSuccess)
            : ApiResponse.Failure<int>(LitigationMessages.CreateFail);
    }
}
