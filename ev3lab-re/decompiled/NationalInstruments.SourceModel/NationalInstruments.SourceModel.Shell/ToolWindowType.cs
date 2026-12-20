using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Shell;

public class ToolWindowType<T> : IToolWindowType where T : Control, new()
{
	[Import]
	public ICompositionHost Host { get; set; }

	public Control CreateToolWindow()
	{
		return (Control)(object)Host.CreateInstance<T>();
	}
}
