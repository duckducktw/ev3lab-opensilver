using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class LeftShiftRegister : BorderNode
{
	internal RightShiftRegister AssociatedRightShiftRegister { get; set; }

	internal int HistoryDepth { get; private set; }

	private IStackObject Data { get; set; }

	internal bool IsInitialized { get; private set; }

	public LeftShiftRegister(Structure parent, int id, int historyDepth, bool isInitialized)
		: base(parent, id, "LeftShiftRegister", BorderNodeDirection.Input)
	{
		HistoryDepth = historyDepth;
		IsInitialized = isInitialized;
	}

	public void AssociateRightShiftRegister(RightShiftRegister rightShiftRegister)
	{
		if (AssociatedRightShiftRegister != null || rightShiftRegister.AssociatedLeftShiftRegister != null)
		{
			throw new InvalidOperationException("Should not associate a shift register multiple times");
		}
		AssociatedRightShiftRegister = rightShiftRegister;
		AssociatedRightShiftRegister.AssociatedLeftShiftRegister = this;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "diagram", Justification = "TODO")]
	internal IStackObject GetDataStorage(IDataType type, Diagram diagram)
	{
		if (Data == null)
		{
			if (!IsInitialized)
			{
				Data = new UnserializedDataContextField(FindParentOfType<VirtualInstrument>(), "shiftRegisterData", type);
			}
			else
			{
				Data = new LocalStackObject(type);
			}
		}
		return Data;
	}

	internal IStackObject GetDataStorage()
	{
		Data.VerifyArgumentIsNotNull("Data");
		return Data;
	}

	internal override Terminal CreateInnerTerminal(IDataType type, Diagram diagram)
	{
		if (HistoryDepth == 1)
		{
			if (diagram.ShouldGenerateMethod)
			{
				AddStorageForDiagram(diagram, new Parameter(diagram, GetOuterTerminal().Name, null, type, isPassByReference: true, !IsInitialized));
			}
			else
			{
				AddStorageForDiagram(diagram, GetOuterTerminal());
			}
			GetDataStorage(type, diagram);
			Terminal terminal = new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Output);
			terminal.OutputWire = new Wire(diagram, terminal);
			return terminal;
		}
		throw new NotImplementedException("Have not implemented shift registers with history");
	}

	internal override void Initialize(Diagram diagram)
	{
		if (IsInitialized)
		{
			IStackObject storageForDiagram = GetStorageForDiagram(diagram);
			storageForDiagram.LoadOnStack(diagram.ILGenerator);
			Data.StoreFromStack(diagram.ILGenerator);
		}
	}

	internal override void CompileAtBeginningOfDiagram(Diagram diagram)
	{
		Terminal innerTerminal = GetInnerTerminal(diagram);
		if (innerTerminal.IsOutputWired)
		{
			Data.LoadOnStack(diagram.ILGenerator);
			innerTerminal.StoreFromStack(diagram.ILGenerator);
		}
	}
}
