using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Browser;
using System.Security;
using System.Text;
using System.Threading;

namespace NationalInstruments.Internal;

internal static class HttpLibrary
{
	private class HttpMethod
	{
		private string _verb;

		private bool _hasContentBody;

		[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
		private static Dictionary<string, HttpMethod> _supportedMethods = new Dictionary<string, HttpMethod>();

		public static readonly HttpMethod Get = new HttpMethod("GET", hasContentBody: false);

		public static readonly HttpMethod Put = new HttpMethod("PUT", hasContentBody: true);

		public static readonly HttpMethod Post = new HttpMethod("POST", hasContentBody: true);

		public static readonly HttpMethod Delete = new HttpMethod("DELETE", hasContentBody: false);

		public string Verb => _verb;

		public bool HasContentBody => _hasContentBody;

		public HttpMethod(string verb, bool hasContentBody)
		{
			_verb = verb;
			_hasContentBody = hasContentBody;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1064:ExceptionsShouldBePublic", Justification = "This is only an internal abstraction, not used outside the library")]
	private interface IHttpRequestHandler
	{
		HttpWebRequest CreateHttpRequest(Uri uri);

		Dictionary<string, HttpMethod> GetSupportedHttpMethods();

		void SetRequestHeader(HttpWebRequest request, string headerKey, string headerVal);

		string[] GetResponseHeaders(HttpWebResponse response);
	}

	private class DefaultHttpRequestHandler : IHttpRequestHandler
	{
		public virtual HttpWebRequest CreateHttpRequest(Uri uri)
		{
			return (HttpWebRequest)WebRequestCreator.ClientHttp.Create(uri);
		}

		public virtual Dictionary<string, HttpMethod> GetSupportedHttpMethods()
		{
			Dictionary<string, HttpMethod> dictionary = new Dictionary<string, HttpMethod>();
			dictionary.Add("GET", HttpMethod.Get);
			dictionary.Add("PUT", HttpMethod.Put);
			dictionary.Add("POST", HttpMethod.Post);
			dictionary.Add("DELETE", HttpMethod.Delete);
			return dictionary;
		}

		[SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "Conversion is one-way")]
		public virtual void SetRequestHeader(HttpWebRequest request, string headerKey, string headerVal)
		{
			headerKey = headerKey.ToLower(CultureInfo.InvariantCulture);
			switch (headerKey)
			{
			case "content-type":
				request.ContentType = headerVal;
				break;
			case "cookie":
			{
				if (!request.SupportsCookieContainer)
				{
					break;
				}
				request.CookieContainer = new CookieContainer();
				string[] array = headerVal.Split(new char[1] { ';' });
				string[] array2 = array;
				foreach (string text in array2)
				{
					int num = text.IndexOf('=');
					if (num > 1 && num < text.Length - 1)
					{
						request.CookieContainer.Add(request.RequestUri, new Cookie(text.Substring(0, num), text.Substring(num + 1)));
					}
				}
				break;
			}
			case "accept":
				request.Accept = headerVal;
				break;
			default:
				request.Headers[headerKey] = headerVal;
				break;
			case "connection":
			case "content-length":
			case "expect":
			case "date":
			case "host":
			case "if-modified-since":
			case "range":
			case "referer":
			case "transfer-encoding":
			case "user-agent":
				break;
			}
		}

		public virtual string[] GetResponseHeaders(HttpWebResponse response)
		{
			string[] allKeys = response.Headers.AllKeys;
			string[] array = new string[allKeys.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = allKeys[i] + ":" + response.Headers[allKeys[i]];
			}
			return array;
		}
	}

	private class BrowserHttpRequestHandler : DefaultHttpRequestHandler
	{
		public override HttpWebRequest CreateHttpRequest(Uri uri)
		{
			return (HttpWebRequest)WebRequestCreator.BrowserHttp.Create(uri);
		}

		public override Dictionary<string, HttpMethod> GetSupportedHttpMethods()
		{
			Dictionary<string, HttpMethod> dictionary = new Dictionary<string, HttpMethod>();
			dictionary.Add("GET", HttpMethod.Get);
			dictionary.Add("POST", HttpMethod.Post);
			return dictionary;
		}

		public override string[] GetResponseHeaders(HttpWebResponse response)
		{
			return null;
		}
	}

	private class HttpRequestState
	{
		public HttpWebRequest Request { get; private set; }

		public byte[] RequestBody { get; private set; }

		public ManualResetEvent WaitHandle { get; private set; }

		public HttpWebResponse Response { get; set; }

		public Exception Error { get; set; }

		public bool TimedOut { get; set; }

		public HttpRequestState(HttpWebRequest request, byte[] requestBody)
		{
			Request = request;
			RequestBody = requestBody;
			WaitHandle = new ManualResetEvent(initialState: false);
		}
	}

	private const int ResponseTimeout = 30000;

	private static readonly Encoding _defaultEncoding = Encoding.UTF8;

	private static readonly IHttpRequestHandler _defaultRequestHandler = new DefaultHttpRequestHandler();

	private static readonly IHttpRequestHandler _browserRequestHandler = new BrowserHttpRequestHandler();

	internal static string GetResponseAsString(string contentType, byte[] response)
	{
		if (response != null && response.Length > 0)
		{
			Encoding encoding = _defaultEncoding;
			if (contentType != null)
			{
				string[] array = contentType.Split(new char[4] { ';', ',', '=', ' ' });
				bool flag = false;
				string text = null;
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						if (flag)
						{
							text = text2;
						}
						else if (text2 == "charset")
						{
							flag = true;
						}
					}
				}
				if (text != null)
				{
					try
					{
						encoding = Encoding.GetEncoding(text);
					}
					catch (ArgumentException)
					{
					}
					catch (NotSupportedException)
					{
					}
				}
			}
			int num = 0;
			byte[] preamble = encoding.GetPreamble();
			if (preamble != null && preamble.Length > 0 && response.Length >= preamble.Length)
			{
				int j;
				for (j = 0; j < preamble.Length && preamble[j] == response[j]; j++)
				{
				}
				if (j == preamble.Length)
				{
					num = preamble.Length;
				}
			}
			return encoding.GetString(response, num, response.Length - num);
		}
		return string.Empty;
	}

	public static void GetString(string uri, string[] requestHeaders, out int statusCode, out string contentType, out string[] responseHeaders, out string responseBody)
	{
		byte[] responseBody2 = null;
		Exception warning = null;
		ProcessRequest(_defaultRequestHandler, HttpMethod.Get.Verb, uri, requestHeaders, null, out statusCode, out contentType, out responseHeaders, out responseBody2, out warning);
		responseBody = GetResponseAsString(contentType, responseBody2);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void GetBytes(string uri, string[] requestHeaders, out int statusCode, out string contentType, out string[] responseHeaders, out byte[] responseBody)
	{
		Exception warning = null;
		ProcessRequest(_defaultRequestHandler, HttpMethod.Get.Verb, uri, requestHeaders, null, out statusCode, out contentType, out responseHeaders, out responseBody, out warning);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void PostString(string uri, string[] requestHeaders, string requestBody, out int statusCode, out string contentType, out string[] responseHeaders, out string responseBody)
	{
		byte[] array = null;
		byte[] responseBody2 = null;
		Exception warning = null;
		array = _defaultEncoding.GetBytes(requestBody);
		ProcessRequest(_defaultRequestHandler, HttpMethod.Post.Verb, uri, requestHeaders, array, out statusCode, out contentType, out responseHeaders, out responseBody2, out warning);
		responseBody = GetResponseAsString(contentType, responseBody2);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void PostBytes(string uri, string[] requestHeaders, byte[] requestBody, out int statusCode, out string contentType, out string[] responseHeaders, out byte[] responseBody)
	{
		Exception warning = null;
		ProcessRequest(_defaultRequestHandler, HttpMethod.Post.Verb, uri, requestHeaders, requestBody, out statusCode, out contentType, out responseHeaders, out responseBody, out warning);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void PutString(string uri, string[] requestHeaders, string requestBody, out int statusCode, out string contentType, out string[] responseHeaders, out string responseBody)
	{
		byte[] array = null;
		byte[] responseBody2 = null;
		Exception warning = null;
		array = _defaultEncoding.GetBytes(requestBody);
		ProcessRequest(_defaultRequestHandler, HttpMethod.Put.Verb, uri, requestHeaders, array, out statusCode, out contentType, out responseHeaders, out responseBody2, out warning);
		responseBody = GetResponseAsString(contentType, responseBody2);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void PutBytes(string uri, string[] requestHeaders, byte[] requestBody, out int statusCode, out string contentType, out string[] responseHeaders, out byte[] responseBody)
	{
		Exception warning = null;
		ProcessRequest(_defaultRequestHandler, HttpMethod.Put.Verb, uri, requestHeaders, requestBody, out statusCode, out contentType, out responseHeaders, out responseBody, out warning);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void DeleteString(string uri, string[] requestHeaders, out int statusCode, out string contentType, out string[] responseHeaders, out string responseBody)
	{
		byte[] responseBody2 = null;
		Exception warning = null;
		ProcessRequest(_defaultRequestHandler, HttpMethod.Delete.Verb, uri, requestHeaders, null, out statusCode, out contentType, out responseHeaders, out responseBody2, out warning);
		responseBody = GetResponseAsString(contentType, responseBody2);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void DeleteBytes(string uri, string[] requestHeaders, out int statusCode, out string contentType, out string[] responseHeaders, out byte[] responseBody)
	{
		Exception warning = null;
		ProcessRequest(_defaultRequestHandler, HttpMethod.Delete.Verb, uri, requestHeaders, null, out statusCode, out contentType, out responseHeaders, out responseBody, out warning);
		if (warning != null)
		{
			throw warning;
		}
	}

	public static void GetStringBrowser(string uri, out int statusCode, out string contentType, out string responseBody)
	{
		string[] responseHeaders = null;
		byte[] responseBody2 = null;
		Exception warning = null;
		ProcessRequest(_browserRequestHandler, HttpMethod.Get.Verb, uri, null, null, out statusCode, out contentType, out responseHeaders, out responseBody2, out warning);
		responseBody = GetResponseAsString(contentType, responseBody2);
	}

	public static void GetBytesBrowser(string uri, out int statusCode, out string contentType, out byte[] responseBody)
	{
		string[] responseHeaders = null;
		Exception warning = null;
		ProcessRequest(_browserRequestHandler, HttpMethod.Get.Verb, uri, null, null, out statusCode, out contentType, out responseHeaders, out responseBody, out warning);
	}

	public static void PostStringBrowser(string uri, string[] requestHeaders, string requestBody, out int statusCode, out string contentType, out string responseBody)
	{
		string[] responseHeaders = null;
		byte[] array = null;
		byte[] responseBody2 = null;
		Exception warning = null;
		array = _defaultEncoding.GetBytes(requestBody);
		ProcessRequest(_browserRequestHandler, HttpMethod.Post.Verb, uri, requestHeaders, array, out statusCode, out contentType, out responseHeaders, out responseBody2, out warning);
		responseBody = GetResponseAsString(contentType, responseBody2);
	}

	public static void PostBytesBrowser(string uri, string[] requestHeaders, byte[] requestBody, out int statusCode, out string contentType, out byte[] responseBody)
	{
		string[] responseHeaders = null;
		Exception warning = null;
		ProcessRequest(_browserRequestHandler, HttpMethod.Post.Verb, uri, requestHeaders, requestBody, out statusCode, out contentType, out responseHeaders, out responseBody, out warning);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private static void ProcessRequest(IHttpRequestHandler handler, string method, string uriStr, string[] requestHeaders, byte[] requestBody, out int statusCode, out string contentType, out string[] responseHeaders, out byte[] responseBody, out Exception warning)
	{
		if (uriStr == null)
		{
			throw new ArgumentNullException("uriStr");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (!Uri.IsWellFormedUriString(uriStr, UriKind.Absolute))
		{
			throw new ArgumentException("Invalid URI specified", "uriStr");
		}
		Uri uri = null;
		try
		{
			uri = new Uri(uriStr, UriKind.Absolute);
		}
		catch (UriFormatException)
		{
			throw new ArgumentException("Invalid URI specified", "uriStr");
		}
		if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
		{
			throw new NotSupportedException("Unsupported URI scheme (Not HTTP / HTTPS)");
		}
		statusCode = 0;
		contentType = null;
		responseHeaders = null;
		responseBody = null;
		warning = null;
		HttpWebRequest httpWebRequest = handler.CreateHttpRequest(uri);
		HttpMethod httpMethod = null;
		Dictionary<string, HttpMethod> supportedHttpMethods = handler.GetSupportedHttpMethods();
		method = method.ToUpper(CultureInfo.InvariantCulture);
		if (supportedHttpMethods.ContainsKey(method))
		{
			httpMethod = supportedHttpMethods[method];
		}
		if (httpMethod == null)
		{
			throw new NotSupportedException("Unsupported HTTP method/ verb");
		}
		if (!httpMethod.HasContentBody && requestBody != null)
		{
			throw new ProtocolViolationException("The chosen HTTP method doesn't support a request body");
		}
		httpWebRequest.Method = httpMethod.Verb;
		if (requestHeaders != null)
		{
			foreach (string text in requestHeaders)
			{
				int num = text.IndexOf(':');
				if (num <= 0 || num >= text.Length)
				{
					continue;
				}
				string text2 = text.Substring(0, num);
				if (num < text.Length - 1)
				{
					string headerVal = text.Substring(num + 1);
					Exception ex2 = null;
					try
					{
						handler.SetRequestHeader(httpWebRequest, text2, headerVal);
					}
					catch (ArgumentException ex3)
					{
						ex2 = ex3;
					}
					catch (InvalidOperationException ex4)
					{
						ex2 = ex4;
					}
					if (ex2 != null)
					{
						warning = new WebException("Could not set header " + text2, ex2);
					}
				}
			}
		}
		HttpRequestState httpRequestState = new HttpRequestState(httpWebRequest, requestBody);
		if (requestBody != null)
		{
			httpWebRequest.BeginGetRequestStream(OnRequestStreamCompleted, httpRequestState);
		}
		else
		{
			httpWebRequest.BeginGetResponse(OnResponseCompleted, httpRequestState);
		}
		bool flag = httpRequestState.WaitHandle.WaitOne(30000);
		if (!flag)
		{
			httpRequestState.TimedOut = true;
			httpWebRequest.Abort();
			throw new WebException("HTTP request timed out", WebExceptionStatus.RequestCanceled);
		}
		bool flag2 = false;
		if (httpRequestState.Error != null)
		{
			if (httpRequestState.Error is SecurityException)
			{
				throw new WebException("Cannot connect to server, or missing/ invalid policy file.", httpRequestState.Error);
			}
			if (!(httpRequestState.Error is WebException) || httpRequestState.Response == null)
			{
				throw httpRequestState.Error;
			}
			warning = httpRequestState.Error;
			flag2 = true;
		}
		if (flag)
		{
			HttpWebResponse response = httpRequestState.Response;
			contentType = response.ContentType;
			statusCode = (int)response.StatusCode;
			responseHeaders = handler.GetResponseHeaders(response);
			Stream responseStream = response.GetResponseStream();
			if (response.ContentLength == 0 || responseStream == null)
			{
				responseBody = new byte[0];
			}
			else
			{
				using MemoryStream memoryStream = new MemoryStream();
				byte[] array = new byte[4096];
				int num2;
				do
				{
					num2 = responseStream.Read(array, 0, array.Length);
					memoryStream.Write(array, 0, num2);
				}
				while (num2 > 0);
				responseBody = memoryStream.ToArray();
			}
			response.Close();
		}
		if (!flag2 || statusCode == 0)
		{
			return;
		}
		string text3 = "HTTP Status Code: " + statusCode;
		if (Enum.IsDefined(typeof(HttpStatusCode), statusCode))
		{
			string name = Enum.GetName(typeof(HttpStatusCode), statusCode);
			StringBuilder stringBuilder = new StringBuilder();
			int num3 = 0;
			for (int j = 1; j <= name.Length; j++)
			{
				if (j == name.Length)
				{
					stringBuilder.Append(name.Substring(num3));
				}
				else if (char.IsUpper(name[j]))
				{
					stringBuilder.Append(name.Substring(num3, j - num3));
					stringBuilder.Append(' ');
					num3 = j;
				}
			}
			text3 = text3 + " (" + stringBuilder.ToString() + ")";
		}
		text3 = text3 + "\n\n" + warning.Message;
		warning = new WebException(text3, warning);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "All exceptions caught to handle on originating thread")]
	private static void OnRequestStreamCompleted(IAsyncResult result)
	{
		HttpRequestState httpRequestState = (HttpRequestState)result.AsyncState;
		if (httpRequestState.TimedOut)
		{
			return;
		}
		try
		{
			Stream stream = httpRequestState.Request.EndGetRequestStream(result);
			stream.Write(httpRequestState.RequestBody, 0, httpRequestState.RequestBody.Length);
			stream.Close();
		}
		catch (Exception error)
		{
			httpRequestState.Error = error;
		}
		finally
		{
			if (httpRequestState.Error != null)
			{
				httpRequestState.WaitHandle.Set();
			}
			else
			{
				httpRequestState.Request.BeginGetResponse(OnResponseCompleted, httpRequestState);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "All exceptions caught to handle on originating thread")]
	private static void OnResponseCompleted(IAsyncResult result)
	{
		HttpRequestState httpRequestState = (HttpRequestState)result.AsyncState;
		if (!httpRequestState.TimedOut)
		{
			try
			{
				httpRequestState.Response = (HttpWebResponse)httpRequestState.Request.EndGetResponse(result);
			}
			catch (WebException ex)
			{
				httpRequestState.Response = ex.Response as HttpWebResponse;
				httpRequestState.Error = ex;
			}
			catch (Exception error)
			{
				httpRequestState.Error = error;
			}
			httpRequestState.WaitHandle.Set();
		}
	}
}
