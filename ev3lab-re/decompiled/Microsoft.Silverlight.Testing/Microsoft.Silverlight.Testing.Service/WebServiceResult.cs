using System;
using System.IO;
using System.Net;

namespace Microsoft.Silverlight.Testing.Service;

public class WebServiceResult : ServiceResult
{
	public WebRequest Request { get; private set; }

	public WebResponse Response { get; private set; }

	public object RequestDetails { get; private set; }

	protected string ResponseString { get; private set; }

	public WebServiceResult(WebRequest request, WebResponse response)
	{
		Request = request;
		Response = response;
	}

	public WebServiceResult(WebRequest request, WebResponse response, object details)
		: this(request, response)
	{
		RequestDetails = details;
	}

	public void ReadHttpWebResponse()
	{
		HttpWebResponse httpWebResponse = (HttpWebResponse)Response;
		if (httpWebResponse.StatusCode == HttpStatusCode.OK)
		{
			using (Stream stream = httpWebResponse.GetResponseStream())
			{
				StreamReader streamReader = new StreamReader(stream);
				ResponseString = streamReader.ReadToEnd();
				streamReader.Close();
				return;
			}
		}
		Exception = new InvalidOperationException("The status code returned was not OK.");
	}

	protected override void ProcessResponse()
	{
		if (Exception == null)
		{
			try
			{
				SetResult(SimpleXElement.Parse(ResponseString));
			}
			catch (Exception exception)
			{
				Exception = exception;
			}
		}
		base.ProcessResponse();
	}
}
