using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Auth;

[XmlRoot(ElementName = "UserDetails", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class UserDetailsXml
{
	[XmlElement(ElementName = "Username")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Username", Justification = "TODO")]
	public string Username { get; set; }
}
