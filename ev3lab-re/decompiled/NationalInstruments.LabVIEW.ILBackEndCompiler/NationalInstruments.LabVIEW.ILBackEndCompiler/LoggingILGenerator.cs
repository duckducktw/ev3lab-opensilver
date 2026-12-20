using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class LoggingILGenerator : ILGeneratorWrapper
{
	private readonly List<Label> _labels = new List<Label>();

	internal LoggingILGenerator(ILGenerator generator, IXamlGenerator xamlGenerator)
		: base(generator, xamlGenerator)
	{
	}

	internal override Label DefineLabel()
	{
		Label label = base.DefineLabel();
		_labels.Add(label);
		return label;
	}

	internal override void Emit(OpCode opcode)
	{
		base.Emit(opcode);
	}

	internal override void Emit(OpCode opcode, byte arg)
	{
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, int arg)
	{
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, double arg)
	{
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, float arg)
	{
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, string arg)
	{
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, long arg)
	{
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, Label arg)
	{
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, MethodInfo arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, ConstructorInfo arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, LocalBuilder arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, Type arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		base.Emit(opcode, arg);
	}

	internal override void Emit(OpCode opcode, FieldBuilder arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		base.Emit(opcode, arg);
	}

	internal override void MarkLabel(Label arg)
	{
		base.MarkLabel(arg);
	}

	internal override void BeginExceptionBlock()
	{
		base.BeginExceptionBlock();
	}

	internal override void EndExceptionBlock()
	{
		base.EndExceptionBlock();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be called in the future")]
	internal override void BeginFinallyBlock()
	{
		base.BeginFinallyBlock();
	}

	internal override void BeginCatchBlock(Type exceptionType)
	{
		base.BeginCatchBlock(exceptionType);
	}

	internal override void EmitWriteLine(string s)
	{
		base.EmitWriteLine(s);
	}
}
