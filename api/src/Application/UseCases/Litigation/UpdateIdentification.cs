// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Litigation;
using Domain.Models.Litigation.Keys;
using Domain.Models.Litigation.Requests;

namespace Application.UseCases.Litigation;

public sealed class UpdateIdentificationUseCase(int litigationId, int identificationId, IdentificationRequest request) : IUseCase<bool>
{
    public int LitigationId { get; } = litigationId;

    public int IdentificationId { get; } = identificationId;

    public PersonTypeKey PersonTypeId { get; } = SetPersonTypeId(request.PersonTypeId);

    public string Name { get; } = request.Name;

    public string Paternal { get; } = request.Paternal;

    public string Maternal { get; } = request.Maternal;

    public RequestingAreaKey RequestingAreaId { get; } = SetRequestingAreaId(request.RequestingAreaId);

    public string Number { get; } = request.Number;

    public decimal Amount { get; } = request.Amount;

    public decimal MaxAmount { get; } = request.MaxAmount;

    public RiskKey RiskId { get; } = SetRiskId(request.RiskId);

    public DateTime ValidFrom { get; } = request.ValidFrom;

    public DateTime ValidTo { get; } = request.ValidTo;

    public string Purpose { get; } = request.Purpose;

    public bool HasAgreement { get; } = request.HasAgreement;

    public string Agreement { get; } = request.Agreement;

    public string Authority { get; } = request.Authority;

    public string Description { get; } = request.Description;

    public ContractTypeKey ContractTypeId { get; } = SetContractTypeId(request.ContractTypeId);

    public InterventionTypeKey InterventionTypeId { get; } = SetInterventionTypeId(request.InterventionTypeId);

    public int TaxEntityId { get; } = request.TaxEntityId;

    public int ResponsibleId { get; } = request.ResponsibleId;

    private static PersonTypeKey SetPersonTypeId(short personTypeId)
    {
        if (personTypeId.Equals(0))
            return PersonTypeKey.None;

        return (PersonTypeKey)personTypeId;
    }

    private static RequestingAreaKey SetRequestingAreaId(short requestingAreaId)
    {
        if (requestingAreaId.Equals(0))
            return RequestingAreaKey.None;

        return (RequestingAreaKey)requestingAreaId;
    }

    private static RiskKey SetRiskId(short riskId)
    {
        if (riskId.Equals(0))
            return RiskKey.None;

        return (RiskKey)riskId;
    }

    private static ContractTypeKey SetContractTypeId(short contractTypeId)
    {
        if (contractTypeId.Equals(0))
            return ContractTypeKey.None;

        return (ContractTypeKey)contractTypeId;
    }

    private static InterventionTypeKey SetInterventionTypeId(short interventionTypeId)
    {
        if (interventionTypeId.Equals(0))
            return InterventionTypeKey.None;

        return (InterventionTypeKey)interventionTypeId;
    }
}

internal sealed class UpdateIdentificationHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, ILitigationRepository> litigationFactory)
    : IHandler<UpdateIdentificationUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(UpdateIdentificationUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Litigations,
            FunctionKey.Update, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(LitigationMessages.Model));

        ILitigationRepository litigationRepository = litigationFactory(authentication.UserId);

        bool updateResult = await litigationRepository.UpdateIdentificationRecord(
            useCase.LitigationId,
            useCase.IdentificationId,
            (short)useCase.PersonTypeId,
            useCase.Name,
            useCase.Paternal,
            useCase.Maternal,
            (short)useCase.RequestingAreaId,
            useCase.Number,
            useCase.Amount,
            useCase.MaxAmount,
            (short)useCase.RiskId,
            useCase.ValidFrom,
            useCase.ValidTo,
            useCase.Purpose,
            useCase.HasAgreement,
            useCase.Agreement,
            useCase.Authority,
            useCase.Description,
            (short)useCase.ContractTypeId,
            (short)useCase.InterventionTypeId,
            useCase.TaxEntityId,
            useCase.ResponsibleId,
            cancellationToken);

        return updateResult
            ? ApiResponse.Success(true, LitigationMessages.UpdateIdentificationSuccess)
            : ApiResponse.Failure<bool>(LitigationMessages.UpdateIdentificationFail);
    }
}
