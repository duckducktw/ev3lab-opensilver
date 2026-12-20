namespace NationalInstruments.LabVIEW.DFIR;

public sealed class AttributeToken<T> : BaseAttributeTokenCore where T : new()
{
	private AttributeListPair<T> _data;

	internal AttributeListPair<T> Data => _data;

	internal AttributeToken(VirtualInstrument vi, string name)
		: base(vi, name)
	{
		_data = new AttributeListPair<T>();
	}
}
