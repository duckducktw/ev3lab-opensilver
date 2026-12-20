using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[Export(typeof(IProvideDefaultIcon))]
public class IconResources : IProvideDefaultIcon
{
	private bool _addedResources;

	[Import]
	public IUserInterface UserInterface { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public Panel GetDefaultIconPanel()
	{
		if (!_addedResources)
		{
			UserInterface.AddApplicationResources((IProvidePresentationResources)Host.CreateInstance<VIGlobalApplicationResources>());
			_addedResources = true;
		}
		if (Application.Current != null)
		{
			object obj = Application.Current.Resources[(object)"DefaultIcon"];
			DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
			if (val != null)
			{
				DependencyObject val2 = val.LoadContent();
				return (Panel)(object)((val2 is Panel) ? val2 : null);
			}
		}
		return (Panel)(object)new IconPanel();
	}
}
