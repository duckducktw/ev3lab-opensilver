using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Xml;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Base;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ni", Justification = "TODO")]
public sealed class NiServiceHelpers
{
	private NiServiceHelpers()
	{
	}

	public static bool IsStatusResponse(WebResponse response)
	{
		return response.ContentType.Split(new char[2] { ';', ' ' })[0] == "application/vnd.ni.com.wlv.status+xml";
	}

	public static StatusXml GetStatusXml(Stream stream)
	{
		StatusXml result = null;
		TextReader input = new StreamReader(stream);
		XmlReader xmlReader = XmlReader.Create(input);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(StatusXml));
		try
		{
			result = (StatusXml)xmlSerializer.Deserialize(xmlReader);
		}
		catch (InvalidOperationException)
		{
		}
		return result;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2202:Donotdisposeobjectsmultipletimes", Justification = "Ifyoutakeouttheusing, thenthecodefails")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "TODO")]
	public static void SerializeXmlToStream<TXmlType>(Stream stream, TXmlType input, out ServiceException error) where TXmlType : class
	{
		error = null;
		if (stream == null)
		{
			return;
		}
		if (stream.CanWrite)
		{
			try
			{
				using TextWriter output = new StreamWriter(stream);
				XmlWriter xmlWriter = XmlWriter.Create(output);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TXmlType));
				xmlSerializer.Serialize(xmlWriter, input);
				xmlWriter.Close();
				return;
			}
			catch (ArgumentException innerException)
			{
				error = new ServiceException("Error writing to input stream", innerException, ErrorCode.InternalError);
				return;
			}
			catch (InvalidOperationException innerException2)
			{
				error = new ServiceException("Error writing to input stream", innerException2, ErrorCode.InternalError);
				return;
			}
		}
		error = new ServiceException("Cannot write to input stream", ErrorCode.InternalError);
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times", Justification = "If you take out the using, then the code fails")]
	public static TXmlType DeserializeXmlFromStream<TXmlType>(Stream stream, out ServiceException error) where TXmlType : class
	{
		TXmlType result = null;
		error = null;
		if (stream != null)
		{
			if (stream.CanRead)
			{
				using TextReader input = new StreamReader(stream);
				XmlReader xmlReader = XmlReader.Create(input);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TXmlType));
				try
				{
					result = (TXmlType)xmlSerializer.Deserialize(xmlReader);
				}
				catch (InvalidOperationException innerException)
				{
					error = new ServiceException("Malformed response", innerException, ErrorCode.InternalError);
				}
				xmlReader.Close();
			}
			else
			{
				error = new ServiceException("Cannot read output stream", ErrorCode.InternalError);
			}
		}
		return result;
	}
}
