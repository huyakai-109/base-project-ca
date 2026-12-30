using WebApi.Models.Requests.Base;

namespace WebApi.Models.Requests.Example;

public class ExampleSearchReq : SearchReq
{
    public bool? IsActive { get; set; }
}
