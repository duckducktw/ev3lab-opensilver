using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[TypeConverter(typeof(BuddyReferenceDictionaryWrapperConverter))]
public class BuddyReferenceDictionaryWrapper
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public Dictionary<string, string> WrappedDictionary { get; set; }

	public BuddyReferenceDictionaryWrapper()
	{
		WrappedDictionary = new Dictionary<string, string>();
	}

	public override string ToString()
	{
		return string.Join(",", WrappedDictionary.Select((KeyValuePair<string, string> pair) => pair.Key + "," + pair.Value).ToArray());
	}
}
