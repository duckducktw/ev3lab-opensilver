using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Base;

[XmlRoot(ElementName = "Status", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class StatusXml
{
	[XmlElement(ElementName = "Code")]
	public int StatusCode { get; set; }

	[XmlElement(ElementName = "SubCode")]
	public int SubCode { get; set; }

	[XmlElement(ElementName = "Summary")]
	public string Summary { get; set; }

	[XmlElement(ElementName = "Detail")]
	public string Detail { get; set; }

	[XmlArrayItem(ElementName = "Resource")]
	[XmlArray(ElementName = "Resources")]
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "XML serialization")]
	public StatusResourceXml[] Resources { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StatusCode: ");
		stringBuilder.Append(StatusCode);
		stringBuilder.AppendLine();
		stringBuilder.Append("SubCode: ");
		stringBuilder.Append(SubCode);
		stringBuilder.AppendLine();
		stringBuilder.Append("Summary: ");
		stringBuilder.AppendLine(Summary);
		stringBuilder.AppendLine();
		stringBuilder.Append("Detail: ");
		stringBuilder.AppendLine(Detail);
		return stringBuilder.ToString();
	}
}
