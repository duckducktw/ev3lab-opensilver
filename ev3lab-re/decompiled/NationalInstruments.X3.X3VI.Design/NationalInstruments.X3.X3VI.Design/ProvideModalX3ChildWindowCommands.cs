using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IProvideModalX3ChildWindowCommands))]
public class ProvideModalX3ChildWindowCommands : IProvideModalX3ChildWindowCommands
{
	[Import]
	public ITopLevelProjectProvider TopLevelProjectProvider { get; set; }

	public void ProvideCommands(UIElement forWho)
	{
		if (TopLevelProjectProvider.ActiveX3ProjectInstance != null)
		{
			X3StudioWindow x3StudioWindow = TopLevelProjectProvider.ActiveX3ProjectInstance.RootVisual as X3StudioWindow;
			x3StudioWindow.RegisterActivityCommandBindings(forWho, allowElsewhere: false);
		}
	}
}
