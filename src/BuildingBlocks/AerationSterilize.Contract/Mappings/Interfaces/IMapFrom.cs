using AutoMapper;

namespace Contracts.Mappings.Interfaces;
public interface IMapFrom<T>
{
    void Mapping(Profile profile) =>
            profile.CreateMap(sourceType: typeof(T), destinationType: GetType());
}
