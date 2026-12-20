using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public abstract class DataContextField : Element
{
	protected DataContextField(VirtualInstrument parent, string name, IEnumerable<Attribute> attributes)
		: base(parent, name, attributes)
	{
	}

	internal abstract void DefineMembers(TypeBuilder dataContext);

	internal abstract void GenerateInitialization(ILGeneratorWrapper gen);
}
