using System.Net;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Serialization;

namespace Web.Api.Presenters;

public sealed class EmployeeCreatePresenter : IOutputPort<EmployeeCreateResponse>
{
    public JsonContentResult ContentResult { get; }

    public EmployeeCreatePresenter()
    {
        ContentResult = new JsonContentResult();
    }

    public void Handle(EmployeeCreateResponse response)
    {
        ContentResult.StatusCode = (int)(response.Success ? HttpStatusCode.OK : HttpStatusCode.BadRequest);
        ContentResult.Content = JsonSerializer.SerializeObject(response);
    }
}
