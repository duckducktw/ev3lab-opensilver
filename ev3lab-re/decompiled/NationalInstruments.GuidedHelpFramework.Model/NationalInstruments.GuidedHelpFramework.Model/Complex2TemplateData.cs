namespace NationalInstruments.GuidedHelpFramework.Model;

public class Complex2TemplateData : TemplateData
{
	public Complex2TemplateData()
	{
		UniqueID = "Complex2";
	}

	public override void InitializeParts()
	{
		InitializeParts(4);
	}
}
