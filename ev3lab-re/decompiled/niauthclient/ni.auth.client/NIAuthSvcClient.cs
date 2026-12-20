#define DEBUG
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Browser;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Browser;
using System.Xml.Serialization;

namespace ni.auth.client;

public class NIAuthSvcClient
{
	private class RequestState
	{
		public object userState;

		public WebRequest request;

		public ReadCompletedEventHandler callback;

		public SendOrPostCallback readCompletedCallback;
	}

	private NIAuthenticator _niauth;

	public event EventHandler<GetUserCompletedEventArgs> GetUserCompleted;

	public event EventHandler<GetUsersCompletedEventArgs> GetUsersCompleted;

	public event EventHandler<GetGroupsCompletedEventArgs> GetGroupsCompleted;

	public event EventHandler<GetPermissionsCompletedEventArgs> GetPermissionsCompleted;

	public event EventHandler<GetAuthDBCompletedEventArgs> GetAuthDBCompleted;

	public event EventHandler<SetAuthDBCompletedEventArgs> SetAuthDBCompleted;

	public event EventHandler<SetUserCompletedEventArgs> SetUserCompleted;

	public event EventHandler<GetUserGroupsCompletedEventArgs> GetUserGroupsCompleted;

	public NIAuthSvcClient(NIAuthenticator niauth)
	{
		_niauth = niauth;
	}

	private void OnReadCompleted(object state)
	{
		ReadCompletedEventArgs e = state as ReadCompletedEventArgs;
		(e.UserState as RequestState).callback(this, e);
	}

	private static void RequestCallback(IAsyncResult result)
	{
		RequestState requestState = result.AsyncState as RequestState;
		WebResponse response = null;
		Exception error = null;
		try
		{
			response = requestState.request.EndGetResponse(result);
		}
		catch (Exception ex)
		{
			error = ex;
			if (ex is WebException)
			{
				response = (ex as WebException).Response;
			}
		}
		requestState.readCompletedCallback(new ReadCompletedEventArgs(error, response, requestState));
	}

	private WebRequest CreateWebRequest(Uri uri)
	{
		WebRequest webRequest = ((_niauth != null) ? _niauth.CreateWebRequest(uri) : ((HttpWebRequest)WebRequestCreator.ClientHttp.Create(uri)));
		webRequest.Headers["X-Appweb-Chunk-Transfer"] = "off";
		return webRequest;
	}

	private void DoRequest(Uri uri, object userToken, ReadCompletedEventHandler callback)
	{
		WebRequest webRequest = CreateWebRequest(uri);
		webRequest.BeginGetResponse(RequestCallback, new RequestState
		{
			userState = userToken,
			callback = callback,
			request = webRequest,
			readCompletedCallback = OnReadCompleted
		});
	}

	private HttpStatusCode handleError(Exception e)
	{
		if (e != null && e is WebException)
		{
			return ((e as WebException).Response as HttpWebResponse).StatusCode;
		}
		return HttpStatusCode.OK;
	}

	public void GetUserAsync(string username)
	{
		GetUserAsync(username, null);
	}

	public void GetUserAsync(string username, object userToken)
	{
		DoRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/GetUser",
			Query = "username=" + username
		}.Uri, userToken, (object sender, ReadCompletedEventArgs e) =>
		{
			OpCompletedCallback(sender, e, (User data, HttpStatusCode code) => new GetUserCompletedEventArgs(data, code, userToken), GetUserCompleted);
		});
	}

	public void GetUsersAsync()
	{
		GetUsersAsync(null);
	}

	public void GetUsersAsync(object userToken)
	{
		DoRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/GetUsers"
		}.Uri, userToken, (object sender, ReadCompletedEventArgs e) =>
		{
			OpCompletedCallback(sender, e, (UserCollection data, HttpStatusCode code) => new GetUsersCompletedEventArgs(data, code, userToken), GetUsersCompleted);
		});
	}

	public void GetGroupsAsync()
	{
		GetGroupsAsync(null);
	}

	public void GetGroupsAsync(object userToken)
	{
		DoRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/GetGroups"
		}.Uri, userToken, (object sender, ReadCompletedEventArgs e) =>
		{
			OpCompletedCallback(sender, e, (GroupCollection data, HttpStatusCode code) => new GetGroupsCompletedEventArgs(data, code, userToken), GetGroupsCompleted);
		});
	}

	public void GetPermissionsAsync()
	{
		GetPermissionsAsync(null);
	}

	public void GetPermissionsAsync(object userToken)
	{
		DoRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/GetPermissions"
		}.Uri, userToken, (object sender, ReadCompletedEventArgs e) =>
		{
			OpCompletedCallback(sender, e, (PermissionCollection data, HttpStatusCode code) => new GetPermissionsCompletedEventArgs(data, code, userToken), GetPermissionsCompleted);
		});
	}

	public void GetAuthDBAsync()
	{
		GetAuthDBAsync(null);
	}

	public void GetAuthDBAsync(object userToken)
	{
		DoRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/GetAuthDB"
		}.Uri, userToken, (object sender, ReadCompletedEventArgs args) =>
		{
			OpCompletedCallback(sender, args, (AuthDB data, HttpStatusCode code) => new GetAuthDBCompletedEventArgs(data, code, userToken), GetAuthDBCompleted);
		});
	}

	public void SetAuthDBAsync(UserCollection users, GroupCollection groups, PermissionCollection permissions)
	{
		SetAuthDBAsync(users, groups, permissions, null);
	}

	public void SetUserAsync(User user)
	{
		SetUserAsync(user, null);
	}

	public void SetUserAsync(User user, object userToken)
	{
		WebRequest webRequest = CreateWebRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/SetUser"
		}.Uri);
		webRequest.Method = "POST";
		webRequest.ContentType = "application/x-www-form-urlencoded";
		webRequest.BeginGetRequestStream((IAsyncResult ar) =>
		{
			RequestState reqState = ar.AsyncState as RequestState;
			Stream stream = reqState.request.EndGetRequestStream(ar);
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				bool flag = !_niauth.Host.Scheme.Equals("https") && _niauth.LoggedIn;
				byte[] key = null;
				byte[] IV = null;
				byte[] array = (flag ? GenerateSalt(16) : null);
				if (flag)
				{
					GetKeyAndIV(array, out key, out IV);
				}
				streamWriter.Write("username=" + _niauth.Username);
				streamWriter.Write("&user=");
				if (flag)
				{
					streamWriter.Write(NIAuthenticator.ToBase64URLString(EncryptData(user, key, IV)));
				}
				else
				{
					StringWriter stringWriter = new StringWriter();
					new XmlSerializer(typeof(User)).Serialize(stringWriter, user);
					streamWriter.Write(HttpUtility.UrlEncode(stringWriter.ToString()));
				}
				if (flag)
				{
					streamWriter.Write("&x=" + NIAuthenticator.ToBase64URLString(array));
				}
			}
			reqState.request.BeginGetResponse((IAsyncResult result) =>
			{
				HttpStatusCode httpStatusCode = HttpStatusCode.OK;
				WebException ex = null;
				try
				{
					httpStatusCode = (reqState.request.EndGetResponse(result) as HttpWebResponse).StatusCode;
				}
				catch (WebException ex2)
				{
					ex = ex2;
					httpStatusCode = (ex.Response as HttpWebResponse).StatusCode;
				}
				if (SetUserCompleted != null)
				{
					SetUserCompleted(this, new SetUserCompletedEventArgs(ex, httpStatusCode, _niauth.Username, reqState.userState));
				}
			}, null);
		}, new RequestState
		{
			request = webRequest,
			userState = userToken
		});
	}

	public void GetUserGroupsAsync()
	{
		GetUserGroupsAsync("", null);
	}

	public void GetUserGroupsAsync(object token)
	{
		GetUserGroupsAsync("", token);
	}

	public void GetUserGroupsAsync(string username)
	{
		GetUserGroupsAsync(username, null);
	}

	public void GetUserGroupsAsync(string username, object token)
	{
		WebRequest webRequest = CreateWebRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/GetUserGroups",
			Query = (string.IsNullOrWhiteSpace(username) ? "" : ("username=" + username))
		}.Uri);
		webRequest.BeginGetResponse((IAsyncResult ar) =>
		{
			RequestState requestState = ar.AsyncState as RequestState;
			HttpStatusCode code = HttpStatusCode.OK;
			Exception e = null;
			GroupCollection groupCollection = null;
			try
			{
				HttpWebResponse httpWebResponse = requestState.request.EndGetResponse(ar) as HttpWebResponse;
				using Stream stream = httpWebResponse.GetResponseStream();
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(GroupCollection));
				groupCollection = xmlSerializer.Deserialize(stream) as GroupCollection;
			}
			catch (WebException ex)
			{
				e = ex;
				code = (ex.Response as HttpWebResponse).StatusCode;
			}
			catch (Exception ex2)
			{
				e = ex2;
				code = HttpStatusCode.NotFound;
			}
			if (GetUserGroupsCompleted != null)
			{
				GetUserGroupsCompleted(this, new GetUserGroupsCompletedEventArgs(e, code, string.IsNullOrWhiteSpace(username) ? _niauth.Username : username, groupCollection.Group, requestState.userState));
			}
		}, new RequestState
		{
			request = webRequest,
			userState = token
		});
	}

	private byte[] GenerateSalt(int len)
	{
		byte[] array = new byte[len];
		new RNGCryptoServiceProvider().GetBytes(array);
		return array;
	}

	private void GetKeyAndIV(byte[] x, out byte[] key, out byte[] IV)
	{
		key = new byte[24];
		Array.Copy(_niauth.Key, key, key.Length);
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(Convert.ToBase64String(_niauth.Key), NIAuthenticator.JoinArrays(NIAuthenticator.JoinArrays(_niauth.Salt, Encoding.UTF8.GetBytes("$")), x));
		IV = rfc2898DeriveBytes.GetBytes(16);
	}

	private byte[] EncryptData<T>(T data, byte[] key, byte[] iv)
	{
		AesManaged aesManaged = new AesManaged();
		aesManaged.Key = key;
		aesManaged.IV = iv;
		AesManaged aesManaged2 = aesManaged;
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream stream = new CryptoStream(memoryStream, aesManaged2.CreateEncryptor(), CryptoStreamMode.Write);
		using (StreamWriter textWriter = new StreamWriter(stream))
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			xmlSerializer.Serialize(textWriter, data);
		}
		return memoryStream.ToArray();
	}

	private string DebugString(byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{ ");
		for (int i = 0; i < bytes.Length; i++)
		{
			stringBuilder.Append(bytes[i].ToString("x2"));
			if (i + 1 < bytes.Length)
			{
				stringBuilder.Append(", ");
			}
		}
		stringBuilder.Append(" }");
		return stringBuilder.ToString();
	}

	public void SetAuthDBAsync(UserCollection users, GroupCollection groups, PermissionCollection permissions, object userToken)
	{
		WebRequest webRequest = CreateWebRequest(new UriBuilder(_niauth.Host)
		{
			Path = "LVWSAuthSvc/SetAuthDB"
		}.Uri);
		webRequest.Method = "POST";
		webRequest.ContentType = "application/x-www-form-urlencoded";
		webRequest.BeginGetRequestStream((IAsyncResult ar) =>
		{
			RequestState requestState = ar.AsyncState as RequestState;
			Stream stream = requestState.request.EndGetRequestStream(ar);
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				bool flag = !_niauth.Host.Scheme.Equals("https") && _niauth.LoggedIn;
				byte[] key = null;
				byte[] IV = null;
				byte[] array = (flag ? GenerateSalt(16) : null);
				if (flag)
				{
					GetKeyAndIV(array, out key, out IV);
					Debug.WriteLine("key = " + DebugString(key) + "; IV = " + DebugString(IV));
				}
				streamWriter.Write("permissions=");
				if (flag)
				{
					streamWriter.Write(NIAuthenticator.ToBase64URLString(EncryptData(permissions, key, IV)));
					streamWriter.Write("&users=");
					streamWriter.Write(NIAuthenticator.ToBase64URLString(EncryptData(users, key, IV)));
					streamWriter.Write("&groups=");
					streamWriter.Write(NIAuthenticator.ToBase64URLString(EncryptData(groups, key, IV)));
				}
				else
				{
					using (StringWriter stringWriter = new StringWriter())
					{
						new XmlSerializer(typeof(PermissionCollection)).Serialize(stringWriter, permissions);
						streamWriter.Write(HttpUtility.UrlEncode(stringWriter.ToString()));
					}
					streamWriter.Write("&users=");
					using (StringWriter stringWriter2 = new StringWriter())
					{
						new XmlSerializer(typeof(UserCollection)).Serialize(stringWriter2, users);
						streamWriter.Write(HttpUtility.UrlEncode(stringWriter2.ToString()));
					}
					streamWriter.Write("&groups=");
					using StringWriter stringWriter3 = new StringWriter();
					new XmlSerializer(typeof(GroupCollection)).Serialize(stringWriter3, groups);
					streamWriter.Write(HttpUtility.UrlEncode(stringWriter3.ToString()));
				}
				if (flag)
				{
					streamWriter.Write("&x=" + NIAuthenticator.ToBase64URLString(array));
				}
			}
			requestState.request.BeginGetResponse((IAsyncResult result) =>
			{
				HttpStatusCode httpStatusCode = HttpStatusCode.OK;
				Exception e = null;
				try
				{
					httpStatusCode = ((!((result.AsyncState as RequestState).request.EndGetResponse(result) is HttpWebResponse httpWebResponse)) ? HttpStatusCode.ServiceUnavailable : httpWebResponse.StatusCode);
				}
				catch (WebException ex)
				{
					e = ex;
					httpStatusCode = (ex.Response as HttpWebResponse).StatusCode;
				}
				catch (Exception ex2)
				{
					e = ex2;
					httpStatusCode = HttpStatusCode.ServiceUnavailable;
				}
				if (SetAuthDBCompleted != null)
				{
					SetAuthDBCompleted(this, new SetAuthDBCompletedEventArgs(e, httpStatusCode, (result.AsyncState as RequestState).userState));
				}
			}, new RequestState
			{
				request = requestState.request,
				userState = requestState.userState
			});
		}, new RequestState
		{
			request = webRequest,
			userState = userToken
		});
	}

	private void OpCompletedCallback<DataT, EventArgsT>(object sender, ReadCompletedEventArgs e, Func<DataT, HttpStatusCode, EventArgsT> eventArgsCreator, EventHandler<EventArgsT> handler) where DataT : class where EventArgsT : EventArgs
	{
		DataT arg = null;
		HttpStatusCode httpStatusCode = handleError(e.Error);
		if (httpStatusCode == HttpStatusCode.OK)
		{
			try
			{
				string text = "";
				using Stream stream = e.Response.GetResponseStream();
				if (_niauth.LoggedIn && !_niauth.Host.Scheme.Equals("https"))
				{
					string text2 = e.Response.Headers["X-NI-AUTH-PARAMS"];
					if (!string.IsNullOrEmpty(text2))
					{
						string text3 = null;
						string[] array = text2.Split(new char[1] { ',' });
						if (array.Length == 1)
						{
							string[] array2 = array[0].Split(new char[1] { '=' });
							if (array2.Length > 2)
							{
								for (int i = 2; i < array2.Length; i++)
								{
									string[] array3;
									(array3 = array2)[1] = array3[1] + "=" + array2[i];
								}
							}
							if (array2[0].Equals("x"))
							{
								text3 = array2[1];
							}
						}
						if (text3 != null)
						{
							using Aes aes = new AesManaged();
							byte[] key = null;
							byte[] IV = null;
							GetKeyAndIV(Convert.FromBase64String(text3), out key, out IV);
							aes.Key = key;
							aes.IV = IV;
							using CryptoStream stream2 = new CryptoStream(stream, aes.CreateDecryptor(), CryptoStreamMode.Read);
							StreamReader streamReader = new StreamReader(stream2);
							text = streamReader.ReadToEnd();
						}
					}
				}
				else
				{
					text = new StreamReader(stream).ReadToEnd();
				}
				if (string.IsNullOrEmpty(text))
				{
					arg = null;
					httpStatusCode = HttpStatusCode.InternalServerError;
				}
				else
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(DataT));
					arg = xmlSerializer.Deserialize(new StringReader(text)) as DataT;
				}
			}
			catch (Exception)
			{
				httpStatusCode = HttpStatusCode.InternalServerError;
			}
		}
		handler?.Invoke(this, eventArgsCreator(arg, httpStatusCode));
	}
}
