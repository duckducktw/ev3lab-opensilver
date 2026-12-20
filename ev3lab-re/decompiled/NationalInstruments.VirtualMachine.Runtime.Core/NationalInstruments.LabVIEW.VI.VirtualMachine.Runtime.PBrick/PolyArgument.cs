using System.Globalization;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public class PolyArgument
{
	public ArgType ArgType { get; set; }

	public int IntValue { get; set; }

	public float SingleValue { get; set; }

	public string StringValue { get; set; }

	public override string ToString()
	{
		switch (ArgType)
		{
		case ArgType.LocalOffset:
			return "L[" + IntValue + "]";
		case ArgType.GlobalOffset:
			return "G[" + IntValue + "]";
		case ArgType.String:
			return "\"" + StringValue + "\"";
		case ArgType.ArrayCommand:
			return ((ArrayCommand)IntValue).ToString();
		case ArgType.FileCommand:
			return ((FileCommand)IntValue).ToString();
		case ArgType.MemoryCommand:
			return ((FileCommand)IntValue).ToString();
		case ArgType.UiWriteCommand:
			return ((UiWriteCommand)IntValue).ToString();
		case ArgType.UiDrawCommand:
			return ((UiWriteCommand)IntValue).ToString();
		case ArgType.StringCommand:
			return ((StringCommand)IntValue).ToString();
		case ArgType.FileNameCommand:
			return ((FileNameCommand)IntValue).ToString();
		case ArgType.Integer:
		case ArgType.ObjectId:
		case ArgType.ProgramSlot:
			return IntValue.ToString();
		case ArgType.FloatingPoint:
			return SingleValue.ToString(CultureInfo.InvariantCulture);
		case ArgType.LabelOffset:
			return "#" + IntValue;
		default:
			return "TODO:" + ArgType;
		}
	}
}
