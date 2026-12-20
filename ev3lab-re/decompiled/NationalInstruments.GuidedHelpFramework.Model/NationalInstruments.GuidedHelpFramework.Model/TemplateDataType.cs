using System.ComponentModel.Composition;
using NationalInstruments.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class TemplateDataType<T> : ITemplateDataType where T : TemplateData, new()
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected TemplateDataType()
	{
	}

	public TemplateData CreateData()
	{
		return Host.CreateInstance<T>();
	}
}
