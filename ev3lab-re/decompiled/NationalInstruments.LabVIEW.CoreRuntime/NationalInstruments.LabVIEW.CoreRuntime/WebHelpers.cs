using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Resources;
using System.Xml.Linq;
using NationalInstruments.Internal;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[Library("VI\\.Lib")]
public static class WebHelpers
{
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "VI's are static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "VI's are static methods")]
	[VirtualInstrument("Parse\\ Web\\ Services")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	public static void ParseWebService([In][Parameter("response")] string response, [In][Parameter("description")] string description, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Parameter("values")] out object[] values, [Parameter("error out")] out Error errorOut)
	{
		errorOut = new Error();
		values = null;
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		if (response == null || description == null)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Invalid or null inputs passed to the function.";
			return;
		}
		try
		{
			WebServiceParser.Parse(response, description, out values);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Get\\ Url")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "useXapDomain", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Xap", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#", Justification = "ForVIsasstaticmethods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	public static void GetWebServiceUrl([Parameter("reference URL")] string referenceUrl, [Parameter("user URL")] string userUrl, [Optional][Parameter("unused")] bool useXapDomain, [Parameter("result URL")] out string url)
	{
		if (!string.IsNullOrEmpty(userUrl))
		{
			url = userUrl;
		}
		else
		{
			url = referenceUrl;
		}
		if (!url.EndsWith("/", StringComparison.Ordinal))
		{
			url += '/';
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "str", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "2#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Bytes\\ To\\ String")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "bytes", Justification = "Can'tcallitanythingelse, thatswhatitis")]
	public static void GetStringResponseFromBytes([In][Parameter("bytes")] byte[] bytes, [In][Parameter("content type")] string contentType, [Parameter("string")] out string str)
	{
		str = HttpLibrary.GetResponseAsString(contentType, bytes);
	}

	[VirtualInstrument("Encode\\ Http\\ String")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#", Justification = "ForVIsasstaticmethods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "For VIs as static methods")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "For VIs as static methods")]
	public static void EncodeHttpString([Parameter("URL")] string url, [Parameter("encoded URL")] out string encodedUrl)
	{
		encodedUrl = Uri.EscapeDataString(url ?? string.Empty);
	}

	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Escape\\ URL\\ String")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#", Justification = "ForVIsasstaticmethods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "For VIs as static methods")]
	public static void EscapeUrlString([Parameter("URL")] string url, [Parameter("escaped URL")] out string escapedUrl)
	{
		EncodeHttpString(url, out escapedUrl);
	}

	[Obsolete("Use \"Escape URL String\" instead.")]
	[VirtualInstrument("Escape\\ Http\\ Url\\ String")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#", Justification = "ForVIsasstaticmethods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "For VIs as static methods")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "For VIs as static methods")]
	public static void EscapeHttpUrlString([Parameter("URL")] string url, [Parameter("escaped URL")] out string escapedUrl)
	{
		EncodeHttpString(url, out escapedUrl);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Escape\\ XML\\ String")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "XML", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "str", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#", Justification = "ForVIsasstaticmethods")]
	public static void EscapeXMLString([Parameter("string")] string str, [Parameter("escaped string")] out string escapedString)
	{
		escapedString = string.Empty;
		if (str != null)
		{
			escapedString = str.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
				.Replace("\"", "&quot;")
				.Replace("'", "&apos;");
		}
	}

	[VirtualInstrument("Find\\ All\\ XML\\ Nodes")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Needtocatchallexceptionshere")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "XML", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	public static void FindAllXMLNodes([In][Parameter("current node in")] XObject currentNodeIn, [Optional][In][Parameter("error in (no error)")] Error errorIn, [In][Parameter("match expression")] string matchExpression, [Parameter("current node out")] out XObject currentNodeOut, [Parameter("error out")] out Error errorOut, [Parameter("result nodes")] out XObject[] resultNodes, [Parameter("values")] out string[] values)
	{
		currentNodeOut = currentNodeIn;
		resultNodes = new XObject[0];
		values = new string[0];
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
		}
		else
		{
			if (!(currentNodeIn is XNode))
			{
				return;
			}
			try
			{
				IEnumerable<XObject> enumerable = (currentNodeIn as XNode).XPathEvaluate2(matchExpression);
				List<string> list = new List<string>();
				if (enumerable != null && enumerable.Count() > 0)
				{
					resultNodes = enumerable.ToArray();
					XObject[] array = resultNodes;
					foreach (XObject node in array)
					{
						list.Add(node.GetContentString());
					}
					values = list.ToArray();
				}
			}
			catch (Exception ex)
			{
				errorOut.Status = true;
				errorOut.Code = 1;
				errorOut.Source = ex.Message;
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Find\\ First\\ XML\\ Node")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Needtocatchallexceptionshere")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "XML", Justification = "TODO")]
	public static void FindFirstXMLNode([In][Parameter("current node in")] XObject currentNodeIn, [Optional][In][Parameter("error in (no error)")] Error errorIn, [In][Parameter("match expression")] string matchExpression, [Parameter("current node out")] out XObject currentNodeOut, [Parameter("error out")] out Error errorOut, [Parameter("result node")] out XObject resultNode, [Parameter("value")] out string value)
	{
		currentNodeOut = currentNodeIn;
		resultNode = null;
		value = string.Empty;
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
		}
		else
		{
			if (!(currentNodeIn is XNode))
			{
				return;
			}
			try
			{
				IEnumerable<XObject> enumerable = (currentNodeIn as XNode).XPathEvaluate2(matchExpression);
				if (enumerable != null && enumerable.Count() > 0)
				{
					resultNode = enumerable.First();
					value = resultNode.GetContentString();
				}
			}
			catch (Exception ex)
			{
				errorOut.Status = true;
				errorOut.Code = 1;
				errorOut.Source = ex.Message;
			}
		}
	}

	[VirtualInstrument("Read\\ XML\\ String")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Str", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "XML", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Needtocatchallexceptionshere")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	public static void ReadXMLString([In][Parameter("XML string")] string xmlStr, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Parameter("root node")] out XObject rootNode, [Parameter("error out")] out Error errorOut)
	{
		rootNode = null;
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			XDocument xDocument = XDocument.Parse(xmlStr);
			rootNode = xDocument.Root;
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[VirtualInstrument("HTTP\\ GET\\ String")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	public static void HttpGetString([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [Parameter("response body")] out string responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = string.Empty;
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.GetString(uri, requestHeaders, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[VirtualInstrument("HTTP\\ GET\\ Bytes")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	public static void HttpGetBytes([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [Parameter("response body")] out byte[] responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = new byte[0];
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.GetBytes(uri, requestHeaders, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "8#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[VirtualInstrument("HTTP\\ POST\\ String")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	public static void HttpPostString([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [Parameter("request body")] string requestBody, [Parameter("response body")] out string responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = string.Empty;
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.PostString(uri, requestHeaders, requestBody, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[VirtualInstrument("HTTP\\ POST\\ Bytes")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "8#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	public static void HttpPostBytes([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [In][Parameter("request body")] byte[] requestBody, [Parameter("response body")] out byte[] responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = new byte[0];
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.PostBytes(uri, requestHeaders, requestBody, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[VirtualInstrument("HTTP\\ PUT\\ String")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "8#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	public static void HttpPutString([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [Parameter("request body")] string requestBody, [Parameter("response body")] out string responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = string.Empty;
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.PutString(uri, requestHeaders, requestBody, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[VirtualInstrument("HTTP\\ PUT\\ Bytes")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "8#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	public static void HttpPutBytes([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [In][Parameter("request body")] byte[] requestBody, [Parameter("response body")] out byte[] responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = new byte[0];
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.PutBytes(uri, requestHeaders, requestBody, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	[VirtualInstrument("HTTP\\ DELETE\\ String")]
	public static void HttpDeleteString([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [Parameter("response body")] out string responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = string.Empty;
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.DeleteString(uri, requestHeaders, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Need to catch all exceptions here")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	[VirtualInstrument("HTTP\\ DELETE\\ Bytes")]
	public static void HttpDeleteBytes([Parameter("URI")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Optional][In][Parameter("request headers")] string[] requestHeaders, [Parameter("response body")] out byte[] responseBody, [Parameter("error out")] out Error errorOut, [Parameter("status code")] out int statusCode, [Parameter("content type")] out string contentType, [Parameter("response headers")] out string[] responseHeaders)
	{
		statusCode = 0;
		contentType = string.Empty;
		responseHeaders = new string[0];
		responseBody = new byte[0];
		errorOut = new Error();
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		try
		{
			HttpLibrary.DeleteBytes(uri, requestHeaders, out statusCode, out contentType, out responseHeaders, out responseBody);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "URL", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "0#", Justification = "ForVIsasstaticmethods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	[VirtualInstrument("Application\\ URL")]
	public static void GetApplicationURL([Parameter("URL")] out string url, [Parameter("error out")] out Error errorOut, [Parameter("host URL")] out string hostUrl, [Parameter("query string")] out string queryString)
	{
		System.Windows.Resources.StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri("CompiledAssembly.txt", UriKind.Relative)).Result;
		errorOut = new Error();
		using ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false);
		string[] array = new string[3]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};
		((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Delegate)(Action<string[], ManualResetEvent, Error>)((string[] r, ManualResetEvent waitHandle, Error err) =>
		{
			if (resourceStream != null)
			{
				Uri documentUri = HtmlPage.Document.DocumentUri;
				r[0] = documentUri.AbsoluteUri;
				r[1] = new UriBuilder(documentUri.Scheme, documentUri.Host, documentUri.Port).ToString();
				if (!string.IsNullOrEmpty(documentUri.Query) && documentUri.Query.Length > 1)
				{
					r[2] = documentUri.Query.Substring(1);
				}
			}
			else
			{
				err.Status = true;
				err.Code = 1;
				err.Source = "Only available in deployed applications.";
			}
			waitHandle.Set();
		}), new object[3] { array, manualResetEvent, errorOut });
		manualResetEvent.WaitOne();
		url = array[0];
		hostUrl = array[1];
		queryString = array[2];
	}

	[Obsolete("Use \"HTTP GET String\" instead.")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	[VirtualInstrument("HTTP\\ GET\\ String\\ \\(Browser\\)")]
	public static void HttpGetStringBrowser(string uri, out int statusCode, out string contentType, out string responseBody)
	{
		HttpLibrary.GetStringBrowser(uri, out statusCode, out contentType, out responseBody);
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	[VirtualInstrument("HTTP\\ GET\\ Bytes\\ \\(Browser\\)")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	[Obsolete("Use \"HTTP GET Bytes\" instead.")]
	public static void HttpGetBytesBrowser(string uri, out int statusCode, out string contentType, out byte[] responseBody)
	{
		HttpLibrary.GetBytesBrowser(uri, out statusCode, out contentType, out responseBody);
	}

	[VirtualInstrument("HTTP\\ POST\\ String\\ \\(Browser\\)")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	[Obsolete("Use \"HTTP POST String\" instead.")]
	public static void HttpPostStringBrowser(string uri, [Optional] string[] requestHeaders, string requestBody, out int statusCode, out string contentType, out string responseBody)
	{
		HttpLibrary.PostStringBrowser(uri, requestHeaders, requestBody, out statusCode, out contentType, out responseBody);
	}

	[VirtualInstrument("HTTP\\ POST\\ Bytes\\ \\(Browser\\)")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "LV handles URIs as strings")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[Obsolete("Use \"HTTP POST Bytes\" instead.")]
	public static void HttpPostBytesBrowser(string uri, [Optional] string[] requestHeaders, byte[] requestBody, out int statusCode, out string contentType, out byte[] responseBody)
	{
		HttpLibrary.PostBytesBrowser(uri, requestHeaders, requestBody, out statusCode, out contentType, out responseBody);
	}
}
