using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "TODO")]
internal class Latin1Encoder
{
	private static Encoding _latin1Encoder = Encoding.UTF8;

	public static byte[] GetBytes(string text)
	{
		return _latin1Encoder.GetBytes(text);
	}
}
