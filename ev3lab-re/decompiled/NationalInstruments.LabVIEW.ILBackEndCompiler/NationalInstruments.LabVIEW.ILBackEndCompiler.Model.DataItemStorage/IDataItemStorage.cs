using System;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItemStorage;

public interface IDataItemStorage
{
	Type FieldType { get; }

	Type PropertyType { get; }

	void GenerateReadMethod(ILGeneratorWrapper generator);

	void GenerateWriteMethod(ILGeneratorWrapper generator);

	void GenerateSpecificConstructor(ILGeneratorWrapper generator, LocalBuilder local, object defaultValue);
}
