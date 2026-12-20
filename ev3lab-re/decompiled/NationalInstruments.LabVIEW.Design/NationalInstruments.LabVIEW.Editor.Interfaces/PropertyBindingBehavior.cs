using System;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public class PropertyBindingBehavior
{
	public Type DataType { get; set; }

	public bool AdaptOnDiagram { get; set; }

	public int BufferSize { get; set; }

	public bool IsLatched { get; set; }

	public PropertyBindingBehavior(Type type)
		: this(type, adapt: false, 1)
	{
	}

	public PropertyBindingBehavior(Type type, bool adapt)
		: this(type, adapt, 1)
	{
	}

	public PropertyBindingBehavior(Type type, bool adapt, int bufferSize)
		: this(type, adapt, bufferSize, latched: false)
	{
	}

	public PropertyBindingBehavior(Type type, bool adapt, int bufferSize, bool latched)
	{
		DataType = type;
		AdaptOnDiagram = adapt;
		BufferSize = bufferSize;
		IsLatched = latched;
	}
}
