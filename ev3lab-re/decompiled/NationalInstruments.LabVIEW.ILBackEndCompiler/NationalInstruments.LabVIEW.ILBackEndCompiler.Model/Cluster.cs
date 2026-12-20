using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class Cluster : Element
{
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be called in the future")]
	internal Visibility Visiblity { get; private set; }

	public Cluster(Element parent, string name, Visibility visibility)
		: base(parent, name, null)
	{
		parent.VerifyArgumentIsNotNull("parent");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		visibility.VerifyArgumentIsValidEnumValue("visibility");
		Visiblity = visibility;
	}
}
