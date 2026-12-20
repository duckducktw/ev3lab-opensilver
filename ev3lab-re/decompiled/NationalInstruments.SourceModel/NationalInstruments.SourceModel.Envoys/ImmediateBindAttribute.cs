using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ImmediateBindAttribute : Attribute
{
	private readonly bool _immediateBind;

	public bool ImmediateBind => _immediateBind;

	public ImmediateBindAttribute(bool immediateBind)
	{
		_immediateBind = immediateBind;
	}
}
