using AutoMapper;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Billings;

namespace BarberBoss.Application.AutoMapper;

/// <summary>
/// Mapeamentos do AutoMapper entre os objetos da API (Communication)
/// e os do Domain. As propriedades são copiadas pelo nome; os enums
/// das duas camadas têm os mesmos valores, então convertem direto.
/// </summary>
public class AutoMapping : Profile
{
    public AutoMapping()
    {
        RequestToEntity();
        EntityToResponse();
    }

    // O que chega na API vira objeto de domínio
    private void RequestToEntity()
    {
        CreateMap<RequestBillingJson, Billing>();
        CreateMap<RequestBillingFilterJson, BillingFilter>();
    }

    // O que sai do domínio vira resposta da API
    private void EntityToResponse()
    {
        CreateMap<Billing, ResponseRegisteredBillingJson>();
        CreateMap<Billing, ResponseShortBillingJson>();
        CreateMap<Billing, ResponseBillingJson>();
    }
}
