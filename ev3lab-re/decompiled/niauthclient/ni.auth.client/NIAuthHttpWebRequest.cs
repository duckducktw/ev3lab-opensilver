using System;
using System.IO;
using System.Net;
using System.Net.Browser;

namespace ni.auth.client;

public class NIAuthHttpWebRequest : WebRequest
{
	private HttpWebRequest _request;

	private INIAuthenticatorRequestCallback _niauth;

	public override string ContentType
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

	public override WebHeaderCollection Headers
	{
		get
		{
			return _request.Headers;
		}
		set
		{
			_request.Headers = value;
		}
	}

	public override string Method
	{
		get
		{
			return _request.Method;
		}
		set
		{
			_request.Method = value;
		}
	}

	public override Uri RequestUri => _request.RequestUri;

	public CookieContainer CookieContainer => _request.CookieContainer;

	internal NIAuthHttpWebRequest(Uri uri, INIAuthenticatorRequestCallback niauth)
	{
		_request = (HttpWebRequest)WebRequestCreator.ClientHttp.Create(uri);
		_request.CookieContainer = new CookieContainer();
		_niauth = niauth;
	}

	public override void Abort()
	{
		_request.Abort();
	}

	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
	{
		return _niauth.BeginGetRequestStream(_request, callback, state);
	}

	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
	{
		return _niauth.BeginGetResponse(_request, callback, state);
	}

	public override Stream EndGetRequestStream(IAsyncResult asyncResult)
	{
		return _request.EndGetRequestStream(asyncResult);
	}

	public override WebResponse EndGetResponse(IAsyncResult asyncResult)
	{
		return _request.EndGetResponse(asyncResult);
	}
}
