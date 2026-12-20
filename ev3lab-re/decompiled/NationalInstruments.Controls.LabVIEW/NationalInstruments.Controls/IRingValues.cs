using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

public interface IRingValues
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Needed for derived classes where it is used")]
	RingDict RingInfo { get; set; }
}
