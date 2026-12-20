using System.Xml.Serialization;

namespace NationalInstruments.X3.LauncherShared;

public class UpdateMenuItem
{
	public string Tag { get; set; }

	[XmlElement(IsNullable = true)]
	public bool? IsEnabled { get; set; }

	[XmlElement(IsNullable = true)]
	public bool? IsChecked { get; set; }

	[XmlElement(IsNullable = true)]
	public bool? IsHidden { get; set; }
}
