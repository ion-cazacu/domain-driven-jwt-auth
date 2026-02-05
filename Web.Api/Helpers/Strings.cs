using System.Text.RegularExpressions;

namespace Web.Api.Helpers;

internal static class Strings
{
	public static string RemoveAllNonPrintableCharacters(string target)
	{
		return Regex.Replace(target, @"\p{C}+", string.Empty);
	}
}
