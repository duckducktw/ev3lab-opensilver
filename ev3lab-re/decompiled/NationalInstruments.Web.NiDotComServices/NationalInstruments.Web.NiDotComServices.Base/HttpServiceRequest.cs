using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Browser;
using System.Security;

namespace NationalInstruments.Web.NiDotComServices.Base;

public class HttpServiceRequest : IServiceRequest
{
	protected sealed class HttpHeaders
	{
		public const string MethodOverride = "X-HTTP-Method-Override";

		private HttpHeaders()
		{
		}
	}

	private HttpWebRequest _request;

	private ServiceState _serviceState;

	protected HttpWebRequest Request => _request;

	protected ServiceState ServiceState => _serviceState;

	public string ContentType
	{
		get
		{
			return _request.ContentType;
		}
		set
		{
			_request.ContentType = value;
		}
	}

	public HttpServiceRequest(Uri uri, ServiceState serviceState, IWebRequestCreate requestCreator, string method, bool useMethodOverride)
	{
		_serviceState = serviceState;
		_request = (HttpWebRequest)requestCreator.Create(uri);
		Initialize(method, useMethodOverride);
	}

	public HttpServiceRequest(Uri uri, ServiceState serviceState, string method, bool useMethodOverride)
	{
		_serviceState = serviceState;
		_request = (HttpWebRequest)WebRequestCreator.ClientHttp.Create(uri);
		Initialize(method, useMethodOverride);
	}

	private void Initialize(string method, bool useMethodOverride)
	{
		_request.Headers["x-ni-client-id"] = _serviceState.ClientId;
		if (_serviceState.Session != null)
		{
			_request.Headers["x-ni-authtoken"] = _serviceState.Session.AuthToken;
		}
		if (useMethodOverride)
		{
			_request.Method = "POST";
			_request.Headers["X-HTTP-Method-Override"] = method;
		}
		else
		{
			_request.Method = method;
		}
	}

	public virtual Exception GetExceptionForStatusXml(StatusXml status)
	{
		ErrorCode errorCode = ErrorCode.InternalError;
		switch (status.StatusCode)
		{
		case 200:
		case 201:
			return null;
		case 401:
			errorCode = ErrorCode.NotAuthenticated;
			break;
		}
		switch (status.SubCode)
		{
		case 1:
			errorCode = ErrorCode.CompilationFailed;
			break;
		case 3:
			errorCode = ErrorCode.NotAuthorized;
			break;
		case 2:
			errorCode = ErrorCode.NotAuthenticated;
			break;
		}
		return new ServiceException(status.ToString(), errorCode);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exception is returned to caller")]
	public virtual void GetRequestStreamAsync(GetStreamComplete getComplete)
	{
		_request.BeginGetRequestStream((IAsyncResult asyncResult) =>
		{
			Stream stream = null;
			Exception exception = null;
			try
			{
				stream = _request.EndGetRequestStream(asyncResult);
			}
			catch (Exception ex)
			{
				exception = ex;
			}
			getComplete(stream, exception);
		}, null);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exception is returned to caller")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "The stream may be kept by the getComplete delegate so we can't dispose here")]
	public virtual void GetResponseStreamAsync(GetStreamComplete getComplete)
	{
		_request.BeginGetResponse((IAsyncResult asyncResult) =>
		{
			Exception ex = null;
			Stream stream = null;
			try
			{
				HttpWebResponse httpWebResponse = null;
				try
				{
					httpWebResponse = (HttpWebResponse)_request.EndGetResponse(asyncResult);
				}
				catch (WebException ex2)
				{
					httpWebResponse = ex2.Response as HttpWebResponse;
					if (httpWebResponse == null || !NiServiceHelpers.IsStatusResponse(httpWebResponse))
					{
						ex = ex2;
					}
				}
				if (ex == null)
				{
					bool flag = NiServiceHelpers.IsStatusResponse(httpWebResponse);
					Stream responseStream = httpWebResponse.GetResponseStream();
					if (responseStream.CanSeek)
					{
						byte[] buffer = new byte[responseStream.Length];
						responseStream.Read(buffer, 0, (int)responseStream.Length);
						stream = new MemoryStream(buffer, writable: false);
					}
					else
					{
						MemoryStream memoryStream = new MemoryStream();
						byte[] array = new byte[4096];
						int num;
						do
						{
							num = responseStream.Read(array, 0, array.Length);
							memoryStream.Write(array, 0, num);
						}
						while (num > 0);
						memoryStream.Seek(0L, SeekOrigin.Begin);
						stream = memoryStream;
					}
					httpWebResponse.Close();
					if (flag)
					{
						StatusXml statusXml = NiServiceHelpers.GetStatusXml(stream);
						stream.Position = 0L;
						if (statusXml != null)
						{
							if (statusXml.StatusCode < 200 || statusXml.StatusCode >= 300)
							{
								ex = GetExceptionForStatusXml(statusXml);
								stream = null;
							}
						}
						else
						{
							ex = new ServiceException("Malformed status response", ErrorCode.InternalError);
						}
					}
				}
			}
			catch (SecurityException ex3)
			{
				ex = ex3;
			}
			catch (Exception ex4)
			{
				ex = ex4;
			}
			getComplete(stream, ex);
		}, null);
	}
}
