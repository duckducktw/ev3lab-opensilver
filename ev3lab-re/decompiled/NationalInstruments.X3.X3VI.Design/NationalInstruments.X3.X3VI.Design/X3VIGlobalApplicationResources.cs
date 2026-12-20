using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IProvidePresentationResources))]
[ExportMetadata("ModelDefinitionType", "X3VIDocument")]
public class X3VIGlobalApplicationResources : IProvidePresentationResources
{
	private VIGlobalApplicationResources _impl;

	[SuppressMessage("NationalInstruments", "NI1001:DoNotInstantiateMefExportedTypes", MessageId = "NationalInstruments.LabVIEW.VI.Design.VIGlobalApplicationResources.#ctor", Justification = "I want to, really")]
	public X3VIGlobalApplicationResources()
	{
		_impl = new VIGlobalApplicationResources();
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
