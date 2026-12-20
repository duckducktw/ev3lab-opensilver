using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Auth;

[EditorBrowsable(EditorBrowsableState.Never)]
[XmlRoot(ElementName = "AuthStatus", IsNullable = false)]
public class SessionStatusXml
{
	[XmlElement(ElementName = "AuthToken")]
	public string AuthToken { get; set; }

	[XmlElement(ElementName = "Secret")]
	public string Secret { get; set; }

	[XmlElement(ElementName = "RememberMeToken")]
	public string RememberMeToken { get; set; }

	[XmlElement(ElementName = "UserDetails")]
	public UserDetailsXml UserDetails { get; set; }
}
