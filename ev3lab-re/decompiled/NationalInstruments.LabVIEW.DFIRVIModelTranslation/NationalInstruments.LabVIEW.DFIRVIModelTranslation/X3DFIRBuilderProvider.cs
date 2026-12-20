using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.DFIRVIModelTranslation;

[Export]
public class X3DFIRBuilderProvider
{
	private Dictionary<VirtualInstrument, DFIRBuilder> _viToDFIRBuilderDictionary = new Dictionary<VirtualInstrument, DFIRBuilder>();

	public void ProvideDFIRBuilder(VirtualInstrument vi, DFIRBuilder builder)
	{
		if (vi.Name.Leaf.Contains("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMaster"))
		{
			_viToDFIRBuilderDictionary[vi] = builder;
		}
	}

	public DFIRBuilder GetDFIRBuilder(VirtualInstrument vi)
	{
		_viToDFIRBuilderDictionary.TryGetValue(vi, out var value);
		return value;
	}
}
