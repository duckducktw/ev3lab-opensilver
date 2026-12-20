using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[ExportMetadata("ModelDefinitionType", "X3VIDocument")]
[Export(typeof(IProvidePresentationResources))]
public class X3VIDiagramStockPresentationProvider : IProvidePresentationResources
{
	private VIDiagramStockPresentationProvider _impl;

	[SuppressMessage("NationalInstruments", "NI1001:DoNotInstantiateMefExportedTypes", MessageId = "NationalInstruments.LabVIEW.VI.Design.VIDiagramStockPresentationProvider.#ctor", Justification = "I want to, really")]
	public X3VIDiagramStockPresentationProvider()
	{
		_impl = new VIDiagramStockPresentationProvider();
	}

	public ResourceDictionary GetApplicationResources()
	{
		return _impl.GetApplicationResources();
	}

	public ResourceDictionary GetResources()
	{
		return _impl.GetResources();
	}
}
