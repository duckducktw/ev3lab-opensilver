using System;
using System.Net;

namespace ni.auth.client;

internal interface INIAuthenticatorRequestCallback
{
	IAsyncResult BeginGetRequestStream(HttpWebRequest request, AsyncCallback callback, object state);

	IAsyncResult BeginGetResponse(HttpWebRequest request, AsyncCallback callback, object state);
}
