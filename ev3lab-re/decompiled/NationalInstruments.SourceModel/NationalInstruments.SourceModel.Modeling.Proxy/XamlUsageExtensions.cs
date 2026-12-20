namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class XamlUsageExtensions
{
	public static bool AllowedAtDesign(this XamlUsage xamlUsage)
	{
		if (xamlUsage != XamlUsage.DesignOnly)
		{
			return xamlUsage == XamlUsage.DesignAndCompile;
		}
		return true;
	}

	public static bool AllowedAtCompile(this XamlUsage xamlUsage)
	{
		if (xamlUsage != XamlUsage.CompileOnly)
		{
			return xamlUsage == XamlUsage.DesignAndCompile;
		}
		return true;
	}
}
