using System.ComponentModel.Composition;
using NationalInstruments.Composition;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public class SimpleDataType<T> : ISimpleDataType where T : AbstractSimpleData, new()
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected SimpleDataType()
	{
	}

	public AbstractSimpleData CreateData()
	{
		return Host.CreateInstance<T>();
	}
}
