using System.Windows;

namespace Microsoft.Silverlight.Testing.Client;

internal static class ValidateExtensions
{
	public static bool IfApplicationHost(this Application app)
	{
		if (app != null)
		{
			return app.Host != null;
		}
		return false;
	}

	public static bool IfApplicationHostSource(this Application app)
	{
		if (app.IfApplicationHost())
		{
			return app.Host.Source != null;
		}
		return false;
	}
}
