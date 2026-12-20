using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

public static class NavigationUriHelpers
{
	private static bool IsSafeScheme(string scheme)
	{
		switch (scheme)
		{
		case "http":
		case "https":
		case "mailto":
		case "mms":
			return true;
		default:
			return false;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "the point to this function is to turn a uri into a string")]
	[SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings", Justification = "the point to this function is to turn a uri into a string")]
	public static bool TryBuildNavigationUri(string url, out Uri uri)
	{
		try
		{
			if (string.IsNullOrEmpty(url))
			{
				uri = null;
				return true;
			}
			UriBuilder uriBuilder = new UriBuilder(url);
			if (IsSafeScheme(uriBuilder.Scheme))
			{
				uri = uriBuilder.Uri;
				if (uri.IsAbsoluteUri)
				{
					return true;
				}
			}
		}
		catch (UriFormatException)
		{
		}
		catch (ArgumentNullException)
		{
		}
		uri = null;
		return false;
	}
}
