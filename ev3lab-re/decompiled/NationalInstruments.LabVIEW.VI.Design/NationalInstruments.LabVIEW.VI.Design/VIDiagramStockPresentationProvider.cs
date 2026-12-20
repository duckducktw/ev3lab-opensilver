using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportMetadata("ModelDefinitionType", "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[Export(typeof(IProvidePresentationResources))]
public class VIDiagramStockPresentationProvider : PresentationResourceProvider
{
	public VIDiagramStockPresentationProvider()
		: base(string.Empty, "Presentation/VIDiagramStockResources.xaml")
	{
	}

	public override ResourceDictionary GetResources()
	{
		return base.GetResources();
	}

	public override ResourceDictionary GetApplicationResources()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		ResourceDictionary applicationResources = base.GetApplicationResources();
		applicationResources.Add("VIDiagramFontFamily", (object)new FontFamily("Verdana"));
		applicationResources.Add("ParameterUsageToVisibility", (object)new ParameterUsageToVisibilityConverter());
		applicationResources.Add("IconXamlToFrameworkElement", (object)new IconXamlToFrameworkElementConverter());
		return applicationResources;
	}
}
