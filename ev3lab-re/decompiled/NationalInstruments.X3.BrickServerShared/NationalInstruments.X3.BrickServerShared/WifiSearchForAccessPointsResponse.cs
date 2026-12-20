using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class WifiSearchForAccessPointsResponse : BrickServerResponse
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "It's Fine")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "It's Fine")]
	public List<AccessPoint> AccessPoints { get; set; }
}
