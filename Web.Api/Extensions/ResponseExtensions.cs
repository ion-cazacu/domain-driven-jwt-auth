using Web.Api.Helpers;

namespace Web.Api.Extensions;

internal static class ResponseExtensions
{
	public static void AddApplicationError(this HttpResponse response, string message)
	{
		response.Headers.Add("Application-Error", Strings.RemoveAllNonPrintableCharacters(message));
		response.Headers.Add("access-control-expose-headers", "Application-Error");
	}
}
