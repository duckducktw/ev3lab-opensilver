namespace NationalInstruments.LabVIEW.DFIR;

public interface ITypePropagationImplementation
{
	void DoTypePropagation(PluginNode node, ITypePropagationAccessor typePropagationAccessor);
}
