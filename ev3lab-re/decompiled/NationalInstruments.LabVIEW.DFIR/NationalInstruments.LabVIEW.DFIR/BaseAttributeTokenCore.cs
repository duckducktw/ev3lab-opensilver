namespace NationalInstruments.LabVIEW.DFIR;

public abstract class BaseAttributeTokenCore
{
	internal AttributeDictionary OwnerDictionary { get; private set; }

	public int Index { get; protected set; }

	public string Name { get; private set; }

	protected BaseAttributeTokenCore(VirtualInstrument vi, string name)
	{
		Index = vi.GetNewAttribute();
		Name = name;
		OwnerDictionary = vi.AttributeDictionary;
		if (Name != null)
		{
			OwnerDictionary.RegisterToken(this);
		}
	}
}
