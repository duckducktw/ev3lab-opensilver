using System.ComponentModel;
using System.Net;

namespace ni.auth.client;

public class OpCompletedEventArgs<T> : AsyncCompletedEventArgs
{
	public HttpStatusCode Code { get; protected set; }

	public T Data { get; protected set; }

	public OpCompletedEventArgs(HttpStatusCode code, object userState)
		: base(null, cancelled: false, userState)
	{
		Code = code;
		Data = default;
	}
}
