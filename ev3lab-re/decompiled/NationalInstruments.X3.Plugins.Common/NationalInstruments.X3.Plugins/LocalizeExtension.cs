using System;
using System.Windows.Markup;

namespace NationalInstruments.X3.Plugins;

public class LocalizeExtension : MarkupExtension
{
	public string Resource { get; set; }

	public string Id { get; set; }

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return PluginHost.Environment.GetLocalizedString(Resource, Id);
	}
}
