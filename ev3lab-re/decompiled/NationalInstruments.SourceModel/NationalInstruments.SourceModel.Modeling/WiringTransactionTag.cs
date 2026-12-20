using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public class WiringTransactionTag : ITag
{
	public string TagName => ConvertTagToString(WiringTransaction);

	public WiringTransaction WiringTransaction { get; private set; }

	public WiringTransactionTag(WiringTransaction wiringTransaction)
	{
		WiringTransaction = wiringTransaction;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string ConvertTagToString(WiringTransaction wiringTransaction)
	{
		string result = string.Empty;
		switch (wiringTransaction)
		{
		case WiringTransaction.StartWiring:
			result = "Start_Wiring";
			break;
		case WiringTransaction.InitialStubWire:
			result = "Inital_Stub_Wire";
			break;
		case WiringTransaction.ExtendWire:
			result = "Extend_Wire";
			break;
		case WiringTransaction.AutoWiring:
			result = "Auto_Wire";
			break;
		case WiringTransaction.DisconnectSelection:
			result = "Disconnect_Selection";
			break;
		case WiringTransaction.RemoveWires:
			result = "Remove_Wires";
			break;
		case WiringTransaction.TackWire:
			result = "Tack_Wire";
			break;
		case WiringTransaction.ForceShapingAlways:
			result = "Force_Shaping_Always";
			break;
		}
		return result;
	}
}
