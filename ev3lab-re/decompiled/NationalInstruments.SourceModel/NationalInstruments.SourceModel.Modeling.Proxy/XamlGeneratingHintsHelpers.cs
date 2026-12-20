namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class XamlGeneratingHintsHelpers
{
	public static XamlGeneratorOption OptionFromHints(this XamlGeneratingHints hints)
	{
		if ((hints & XamlGeneratingHints.DesignTime) == 0)
		{
			return XamlGeneratorOption.CompileTime;
		}
		return XamlGeneratorOption.DesignTime;
	}

	public static XamlGeneratingHints HintsFromOption(this XamlGeneratorOption option)
	{
		if (option != XamlGeneratorOption.CompileTime)
		{
			return XamlGeneratingHints.DesignTime;
		}
		return XamlGeneratingHints.CompileTime;
	}
}
