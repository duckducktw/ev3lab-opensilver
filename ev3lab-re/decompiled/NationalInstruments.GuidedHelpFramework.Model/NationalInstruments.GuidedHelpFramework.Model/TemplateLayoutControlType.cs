using System.ComponentModel.Composition;
using NationalInstruments.Composition;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class TemplateLayoutControlType<T> : ITemplateLayoutControlType where T : class, ITemplateLayoutControl, new()
{
	protected virtual TemplateGridLayoutData TemplateGridLayoutData => null;

	[Import]
	public ICompositionHost Host { get; set; }

	protected TemplateLayoutControlType()
	{
	}

	public ITemplateLayoutControl CreateControl()
	{
		T result = Host.CreateInstance<T>();
		if (TemplateGridLayoutData != null)
		{
			result.TemplateGridLayoutData = TemplateGridLayoutData;
		}
		return result;
	}
}
