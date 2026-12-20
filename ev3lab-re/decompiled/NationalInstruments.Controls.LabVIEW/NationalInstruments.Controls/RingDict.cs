using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dict", Justification = "Cannot have dictionary in the name")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT012:SerializableTypesFollowConventions", Justification = "TODO: -adove")]
[TypeConverter(typeof(RingDictionaryConverter))]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Cannot have dictionary in the name")]
public class RingDict : Dictionary<string, object>
{
	public override string ToString()
	{
		return string.Join(",", this.Select((KeyValuePair<string, object> pair) => pair.Key + "," + pair.Value.ToString()).ToArray());
	}
}
