using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public class SimpleControlType<T> : ISimpleControlType where T : class, ISimpleControl, new()
{
	[Import]
	public ICompositionHost Host { get; set; }

	public string Name { get; set; }

	public string ContextHelpKey { get; set; }

	public string SelectorImagePath { get; set; }

	public double Weight { get; set; }

	protected SimpleControlType()
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public ISimpleControl CreateControl()
	{
		T val = Host.CreateInstance<T>();
		if (this is IProvideInitObject && val is IAcceptInitObject)
		{
			((IAcceptInitObject)val).Initialize(((IProvideInitObject)this).InitObject);
		}
		return val;
	}
}
