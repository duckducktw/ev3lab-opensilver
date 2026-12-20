namespace NationalInstruments.GuidedHelpFramework.Model;

public class Complex1TemplateData : TemplateData
{
	public Complex1TemplateData()
	{
		UniqueID = "Complex1";
	}

	public override void InitializeParts()
	{
		InitializeParts(4);
	}
}
