using AutoMapper;
using BarberBoss.Application.AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace BarberBoss.Application.Tests.Fakes;

// O mesmo AutoMapper da aplicação, com o mesmo perfil de mapeamentos.
public static class MapperFactory
{
    public static IMapper Create() =>
        new MapperConfiguration(config => config.AddProfile<AutoMapping>(), NullLoggerFactory.Instance)
            .CreateMapper();
}
