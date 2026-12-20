using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

public class ClumpView
{
	public string Name { get; set; }

	public int FireCount { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dep", Justification = "TODO")]
	public int DepCount { get; set; }

	public int Address { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "DownStream", Justification = "TODO")]
	public string DownStream { get; set; }
}
