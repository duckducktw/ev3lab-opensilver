using System.ComponentModel.Composition;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins;

public static class PluginHost
{
	[Import(typeof(IX3Editor))]
	public static IX3Editor Environment { get; set; }
}
