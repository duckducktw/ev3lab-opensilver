namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public abstract class Primitive : Node
{
	protected Primitive(Element parent, int id, string name)
		: base(parent, id, name)
	{
	}
}
