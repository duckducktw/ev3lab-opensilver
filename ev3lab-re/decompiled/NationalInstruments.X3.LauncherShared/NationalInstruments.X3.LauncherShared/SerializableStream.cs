using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class SerializableStream : MemoryStream, IXmlSerializable
{
	public SerializableStream()
	{
	}

	public SerializableStream(byte[] buffer)
		: base(buffer)
	{
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		Position = 0L;
		SetLength(0L);
		string s = reader.ReadElementContentAsString();
		byte[] array = Convert.FromBase64String(s);
		Write(array, 0, array.Length);
		Position = 0L;
	}

	public void WriteXml(XmlWriter writer)
	{
		byte[] array = ToArray();
		writer.WriteBase64(array, 0, array.Length);
	}
}
