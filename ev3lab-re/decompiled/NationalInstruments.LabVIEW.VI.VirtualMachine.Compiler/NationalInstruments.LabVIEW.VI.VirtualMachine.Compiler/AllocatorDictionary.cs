using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;

public class AllocatorDictionary : Dictionary<object, DataBuilder>
{
	public AllocatorDictionary()
		: base(200)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public DataBuilder Find(Terminal t)
	{
		DataBuilder value = null;
		TryGetValue(t, out value);
		return value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "n", Justification = "TODO")]
	public DataBuilder Find(Node n)
	{
		DataBuilder value = null;
		TryGetValue(n, out value);
		return value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "TODO")]
	public DataBuilder Find(string s)
	{
		DataBuilder value = null;
		TryGetValue(s, out value);
		return value;
	}

	public DataBuilder Find(KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound> caseSelectorPair)
	{
		DataBuilder value = null;
		TryGetValue(caseSelectorPair, out value);
		return value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public DataBuilder Find(DataItem d)
	{
		DataBuilder value = null;
		TryGetValue(d, out value);
		return value;
	}
}
