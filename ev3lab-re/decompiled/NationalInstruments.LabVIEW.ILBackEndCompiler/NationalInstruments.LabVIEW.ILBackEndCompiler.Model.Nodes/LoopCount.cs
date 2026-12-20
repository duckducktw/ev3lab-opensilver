using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class LoopCount : Tunnel, IStackObject
{
	private LocalStackObject _loopCountLocal;

	private bool _hasBeenWritten;

	private LocalStackObject _arrayLengthTemp;

	internal bool IsWired { get; set; }

	internal LoopCount(Structure parent, int id, bool isWired)
		: base(parent, id, BorderNodeDirection.Input, isIndexing: false)
	{
		IsWired = isWired;
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(OutputTerminals.Count() <= 1);
		Compiled = true;
		throw new CompileException("This should never get called.");
	}

	internal override Terminal CreateInnerTerminal(IDataType type, Diagram diagram)
	{
		_loopCountLocal = new LocalStackObject(type);
		Terminal terminal;
		if (IsWired)
		{
			terminal = base.CreateInnerTerminal(type, diagram);
		}
		else
		{
			AddStorageForDiagram(diagram, _loopCountLocal);
			terminal = new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Output);
			terminal.OutputWire = new Wire(diagram, terminal);
		}
		return terminal;
	}

	internal override Terminal CreateOuterTerminal(IDataType type)
	{
		if (IsWired)
		{
			return base.CreateOuterTerminal(type);
		}
		return new Terminal(this, "unused", null, type, TerminalDirection.Input);
	}

	internal override void Initialize(Diagram diagram)
	{
		if (IsWired)
		{
			GetStorageForDiagram(diagram).LoadOnStack(diagram.ILGenerator);
			StoreFromStack(diagram.ILGenerator);
		}
	}

	internal void UpdateLoopCountWithArrayLength(ILGeneratorWrapper ilGenerator, IStackObject array)
	{
		Label arg = ilGenerator.DefineLabel();
		ilGenerator.EmitGetLength(array, 0, checkForNull: true);
		if (_hasBeenWritten)
		{
			if (_arrayLengthTemp == null)
			{
				_arrayLengthTemp = new LocalStackObject(BuiltinDataType.Int32);
			}
			_arrayLengthTemp.StoreFromStack(ilGenerator);
			_arrayLengthTemp.LoadOnStack(ilGenerator);
			LoadOnStack(ilGenerator);
			ilGenerator.EmitTypedOp(OpCodes.Bge, arg, GetStackType());
			_arrayLengthTemp.LoadOnStack(ilGenerator);
		}
		StoreFromStack(ilGenerator);
		ilGenerator.MarkLabel(arg);
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		_loopCountLocal.LoadOnStack(generator);
	}

	public void LoadReferenceOnStack(ILGeneratorWrapper generator)
	{
		_loopCountLocal.LoadReferenceOnStack(generator);
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		_hasBeenWritten = true;
		_loopCountLocal.StoreFromStack(generator);
		Terminal terminal = OutputTerminals.First();
		if (terminal.IsOutputWired)
		{
			LoadOnStack(generator);
			terminal.StoreFromStack(generator);
		}
	}

	public IDataType GetStackType()
	{
		return _loopCountLocal.GetStackType();
	}
}
