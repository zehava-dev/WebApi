using AutoMapper;

namespace WebApi.Tests.Mapping
{
    internal static class TestMapper
    {
        public static IMapper Create() =>
            new MapperConfiguration(configuration => configuration.AddProfile<UserMappingProfile>()).CreateMapper();
    }
}
