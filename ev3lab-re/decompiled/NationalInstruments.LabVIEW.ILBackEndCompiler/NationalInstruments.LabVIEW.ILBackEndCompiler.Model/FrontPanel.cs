namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class FrontPanel : Element
{
	internal string Xaml { get; private set; }

	public string FullName
	{
		get
		{
			VirtualInstrument virtualInstrument = Parent as VirtualInstrument;
			LogicException.Assert(virtualInstrument != null);
			return virtualInstrument.Class.FullName + "." + virtualInstrument.Name + "." + Name;
		}
	}

	public FrontPanel(Element parent, string name, string xaml)
		: base(parent, name, null)
	{
		parent.VerifyArgumentIsNotNull("parent");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		Xaml = xaml;
	}
}
