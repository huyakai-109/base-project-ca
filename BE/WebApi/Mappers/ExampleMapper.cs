using Application.Features.Examples.Commands;
using Application.Features.Examples;
using AutoMapper;
using WebApi.Models.Requests.Example;
using WebApi.Models.Responses.Example;

namespace WebApi.Mappers;

public class ExampleMapper : Profile
{
    public ExampleMapper()
    {
        CreateMap<ExampleSearchReq, ExamplesSearchDto>();
        CreateMap<CreateExampleReq, CreateExampleCommand>();
        CreateMap<ExampleDto, ExampleRes>();
    }
}
