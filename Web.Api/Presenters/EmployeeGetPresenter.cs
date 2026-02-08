using System.Net;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Serialization;

namespace Web.Api.Presenters;

public sealed class EmployeeGetPresenter : IOutputPort<EmployeeGetResponse>
{
    public JsonContentResult ContentResult { get; }

    public EmployeeGetPresenter()
    {
        ContentResult = new JsonContentResult();
    }

    public void Handle(EmployeeGetResponse response)
    {
        ContentResult.StatusCode = (int)(response.Success ? HttpStatusCode.OK : HttpStatusCode.BadRequest);
        ContentResult.Content = JsonSerializer.SerializeObject(response);
    }
}
