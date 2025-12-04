// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Instrument;
using Domain.Models.Instrument.Keys;
using Domain.Models.Instrument.Requests;

namespace Application.UseCases.Instrument;

public sealed class CreateInstrumentUseCase(CreateInstrumentRequest request) : IUseCase<int>
{
    public string Name { get; } = request.Name;
    public string PaternalSurname { get; } = request.PaternalSurname;
    public string MaternalSurname { get; } = request.MaternalSurname;
    public bool MoralityPerson { get; } = request.MoralityPerson;
    public string SocialReason { get; } = request.SocialReason;
    public DateTime Date { get; } = request.Date;
    public CommunicationTypeKey CommunicationType { get; } = (CommunicationTypeKey)request.CommunicationTypeId;
}

internal sealed class CreateUserHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IInstrumentRepository> instrumentFactory)
    : IHandler<CreateInstrumentUseCase, int>
{
    public async Task<ApiResponse<int>> Handle(CreateInstrumentUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Corporates,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<int>(GlobalModelMessages.FeatureNotAllowed(InstrumentMessages.Model));

        IInstrumentRepository instrumentRepository = instrumentFactory(authentication.UserId);

        int newId = await instrumentRepository.CreateRecord(useCase.Name, useCase.PaternalSurname, useCase.MaternalSurname,
                useCase.MoralityPerson, useCase.SocialReason, useCase.Date, (short)useCase.CommunicationType, cancellationToken);

        return newId > 0
            ? ApiResponse.Success(newId, InstrumentMessages.CreateSuccess)
            : ApiResponse.Failure<int>(InstrumentMessages.CreateFail);
    }
}
