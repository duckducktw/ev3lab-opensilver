namespace NationalInstruments.GuidedHelpFramework.Model;

public class Complex3TemplateData : TemplateData
{
	public Complex3TemplateData()
	{
		UniqueID = "Complex3";
	}

	public override void InitializeParts()
	{
		InitializeParts(3);
	}
}
