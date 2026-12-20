namespace NationalInstruments.LabVIEW.DFIR;

public sealed class SparseAttributeToken<T> : BaseAttributeTokenCore where T : new()
{
	private AttributeMapPair<T> _data;

	internal AttributeMapPair<T> Data => _data;

	internal SparseAttributeToken(VirtualInstrument vi, string name)
		: base(vi, name)
	{
		_data = new AttributeMapPair<T>();
	}
}
