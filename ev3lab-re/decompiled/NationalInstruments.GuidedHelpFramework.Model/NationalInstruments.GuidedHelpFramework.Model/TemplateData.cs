using System.Collections.ObjectModel;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;

namespace NationalInstruments.GuidedHelpFramework.Model;

public abstract class TemplateData
{
	public string UniqueID { get; set; }

	public ObservableCollection<AbstractSimpleData> TemplateParts { get; private set; }

	protected TemplateData()
	{
		TemplateParts = new ObservableCollection<AbstractSimpleData>();
	}

	public abstract void InitializeParts();

	protected void InitializeParts(int numberOfParts)
	{
		TemplateParts.Add(new RichTextTitleSimpleData());
		for (int i = 0; i < numberOfParts; i++)
		{
			TemplateParts.Add(new EmptySimpleData());
		}
	}
}
