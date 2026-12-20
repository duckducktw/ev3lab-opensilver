using System;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class RightShiftRegister : BorderNode
{
	internal LeftShiftRegister AssociatedLeftShiftRegister { get; set; }

	public RightShiftRegister(Structure parent, int id)
		: base(parent, id, "RightShiftRegister", BorderNodeDirection.Output)
	{
	}

	public void AssociateLeftShiftRegister(LeftShiftRegister leftShiftRegister)
	{
		if (AssociatedLeftShiftRegister != null || leftShiftRegister.AssociatedRightShiftRegister != null)
		{
			throw new InvalidOperationException("Should not associate a shift register multiple times");
		}
		AssociatedLeftShiftRegister = leftShiftRegister;
		AssociatedLeftShiftRegister.AssociatedRightShiftRegister = this;
	}

	internal override Terminal CreateInnerTerminal(IDataType type, Diagram diagram)
	{
		if (diagram.ShouldGenerateMethod)
		{
			AddStorageForDiagram(diagram, AssociatedLeftShiftRegister.GetStorageForDiagram(diagram));
		}
		else
		{
			AddStorageForDiagram(diagram, GetOuterTerminal());
		}
		return new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Input);
	}

	internal override Terminal CreateOuterTerminal(IDataType type)
	{
		Terminal outerTerminal = AssociatedLeftShiftRegister.GetOuterTerminal();
		if (outerTerminal.OutputWire == null)
		{
			outerTerminal.OutputWire = new Wire(Parent.Parent, outerTerminal);
		}
		return outerTerminal;
	}

	internal override void CompileAtEndOfDiagram(Diagram diagram)
	{
		GetInnerTerminal(diagram).LoadOnStack(diagram.ILGenerator);
		AssociatedLeftShiftRegister.GetDataStorage().StoreFromStack(diagram.ILGenerator);
	}

	internal override void Finish(Diagram diagram)
	{
		Terminal outerTerminal = GetOuterTerminal();
		if (outerTerminal.OutputWire != null)
		{
			AssociatedLeftShiftRegister.GetDataStorage().LoadOnStack(diagram.ILGenerator);
			GetStorageForDiagram(diagram).StoreFromStack(diagram.ILGenerator);
		}
	}
}
