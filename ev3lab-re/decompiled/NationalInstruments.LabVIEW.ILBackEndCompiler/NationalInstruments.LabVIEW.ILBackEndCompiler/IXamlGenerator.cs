using System;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

public interface IXamlGenerator
{
	string Generate(object value, Type type);
}
