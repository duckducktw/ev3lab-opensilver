using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security;
using System.Text;
using System.Threading;

namespace Microsoft.Silverlight.Testing.Service;

public class WebTestService
{
	private class CrossThreadState
	{
		public Action<ServiceResult> Callback { get; private set; }

		public WebServiceResult Result { get; private set; }

		public CrossThreadState(Action<ServiceResult> callback, WebServiceResult result)
		{
			Callback = callback;
			Result = result;
		}
	}

	private class RequestData
	{
		public string PostData { get; set; }

		public HttpWebRequest Request { get; private set; }

		public Uri RequestUri { get; private set; }

		public Action<ServiceResult> Callback { get; private set; }

		public RequestData(Uri uri, HttpWebRequest request, Action<ServiceResult> callback)
		{
			Request = request;
			RequestUri = uri;
			Callback = callback;
		}

		public WebServiceResult ConvertToResult(WebResponse response)
		{
			return new WebServiceResult(Request, response, this);
		}
	}

	private Uri _serviceUri;

	private SynchronizationContext _sync;

	public WebTestService(Uri serviceUri)
	{
		_sync = SynchronizationContext.Current;
		_serviceUri = serviceUri;
	}

	protected Uri CreateUri(string service, Dictionary<string, string> arguments)
	{
		return CreateUri(service, arguments, string.Empty);
	}

	protected Uri CreateUri(string service, Dictionary<string, string> arguments, string queryString)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_serviceUri);
		stringBuilder.Append(service);
		stringBuilder.Append("/");
		if (arguments != null)
		{
			foreach (string key in arguments.Keys)
			{
				stringBuilder.Append(Uri.EscapeDataString(key));
				stringBuilder.Append("/");
				stringBuilder.Append(Uri.EscapeDataString(arguments[key]));
				stringBuilder.Append("/");
			}
		}
		if (!string.IsNullOrEmpty(queryString))
		{
			stringBuilder.Append("?");
			stringBuilder.Append(queryString);
		}
		return new Uri(stringBuilder.ToString());
	}

	public static Dictionary<string, string> Dictionary(params object[] parameters)
	{
		if (parameters.Length % 2 != 0)
		{
			throw new InvalidOperationException("There must be an even number of parameters.");
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < parameters.Length; i += 2)
		{
			string key = parameters[i].ToString();
			string value = ((parameters[i + 1] == null) ? string.Empty : parameters[i + 1].ToString());
			dictionary[key] = value;
		}
		return dictionary;
	}

	public void CallMethod(string method, Action<ServiceResult> callback)
	{
		CallMethod(method, null, callback);
	}

	public void CallMethod(string method, Dictionary<string, string> arguments, Action<ServiceResult> callback)
	{
		CallMethod(method, arguments, string.Empty, callback);
	}

	public void CallMethod(string method, Dictionary<string, string> arguments, string postData, Action<ServiceResult> callback)
	{
		string text = "_unique_=" + DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture);
		string queryString = text;
		Uri uri = CreateUri(method, arguments, queryString);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
		RequestData requestData = new RequestData(uri, httpWebRequest, callback);
		if (!string.IsNullOrEmpty(postData))
		{
			requestData.PostData = postData;
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.BeginGetRequestStream(CallMethodPostContinue, requestData);
		}
		else
		{
			httpWebRequest.BeginGetResponse(ResponseCallback, requestData);
		}
	}

	private void CallMethodPostContinue(IAsyncResult ar)
	{
		RequestData requestData = (RequestData)ar.AsyncState;
		HttpWebRequest request = requestData.Request;
		StreamWriter streamWriter = new StreamWriter(request.EndGetRequestStream(ar));
		streamWriter.Write(requestData.PostData);
		streamWriter.Close();
		request.BeginGetResponse(ResponseCallback, requestData);
	}

	private void ResponseCallback(IAsyncResult ar)
	{
		RequestData requestData = (RequestData)ar.AsyncState;
		HttpWebRequest request = requestData.Request;
		Action<ServiceResult> callback = requestData.Callback;
		WebServiceResult webServiceResult = null;
		try
		{
			HttpWebResponse response = (HttpWebResponse)request.EndGetResponse(ar);
			webServiceResult = requestData.ConvertToResult(response);
			webServiceResult.ReadHttpWebResponse();
		}
		catch (SecurityException)
		{
		}
		catch (WebException)
		{
		}
		finally
		{
			_sync.Post(UserInterfaceThreadCallback, new CrossThreadState(callback, webServiceResult));
		}
	}

	private void UserInterfaceThreadCallback(object state)
	{
		CrossThreadState crossThreadState = (CrossThreadState)state;
		if (crossThreadState != null && crossThreadState.Callback != null)
		{
			crossThreadState.Callback(crossThreadState.Result);
		}
	}
}
