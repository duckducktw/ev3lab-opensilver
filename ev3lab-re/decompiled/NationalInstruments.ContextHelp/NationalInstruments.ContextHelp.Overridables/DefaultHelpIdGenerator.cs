using System.Windows;

namespace NationalInstruments.ContextHelp.Overridables;

public class DefaultHelpIdGenerator : IHelpIdGenerator
{
	public string FindOrGenerateHelpId(DependencyObject element)
	{
		if (element == null)
		{
			return string.Empty;
		}
		string text = AttachedProperties.GetHelpId(element);
		if (string.IsNullOrEmpty(text))
		{
			text = ((object)element).GetType().FullName;
		}
		return text;
	}
}
