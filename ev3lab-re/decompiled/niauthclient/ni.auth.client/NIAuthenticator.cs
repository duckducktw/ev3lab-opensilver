using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Xml.Serialization;
using Mono.Math;
using SRP6Library;

namespace ni.auth.client;

public class NIAuthenticator : INIAuthenticatorRequestCallback
{
	public delegate void LoginCompletedEventHandler(object sender, LoginCompletedEventArgs e);

	public delegate void LogoutCompletedEventHandler(object sender, LogoutCompletedEventArgs e);

	public delegate void PermissionsChangedEventHandler(object sender, PermissionsChangedEventArgs args);

	public class NIAuthSingletonException : Exception
	{
	}

	public class InvalidCookieException : Exception
	{
	}

	public class OperationInProgressException : Exception
	{
	}

	public class NIAuthOperationFailedException : Exception
	{
		public HttpStatusCode Code { get; private set; }

		public NIAuthOperationFailedException(HttpStatusCode code)
		{
			Code = code;
		}
	}

	public enum BackendSecurityStatus
	{
		Undetermined,
		Installed,
		NotInstalled
	}

	private enum AsyncOp
	{
		OpenEncryptKey,
		CloseEncryptKey
	}

	private class AsyncResult : IAsyncResult
	{
		public object AsyncState { get; private set; }

		public WaitHandle AsyncWaitHandle
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool CompletedSynchronously { get; private set; }

		public bool IsCompleted { get; private set; }

		public HttpStatusCode Code { get; private set; }

		public AsyncOp Operation { get; private set; }

		public AsyncResult(AsyncOp op, object userState, HttpStatusCode code)
		{
			AsyncState = userState;
			CompletedSynchronously = false;
			IsCompleted = false;
			Code = code;
			Operation = op;
		}

		public void setComplete()
		{
			IsCompleted = true;
		}
	}

	private class RequestState
	{
		public object userState;

		public WebRequest request;

		public ReadCompletedEventHandler callback;

		public SendOrPostCallback readCompletedCallback;

		public AsyncCallback userCallback;
	}

	private static readonly PrimeEntry[] PRIMES = new PrimeEntry[5]
	{
		new PrimeEntry
		{
			NEnc = "ieJUvpnjDnS8CjQLseVMV6+bLPH2bNQLFVj1nVgSrCdErkLGUGhosubcgk6I7XoqM417RFquVMZvqgXMwggvoJyvy003qXK1bukOLlW1cRW6KLCzRBljPsMG6WeNbKqAatVX1MDHtc/d35B4q2ZJ/UXDzFCE2H/MbbJH7yylr2c=",
			gEnc = "Cw=="
		},
		new PrimeEntry
		{
			NEnc = "1XFmKuymyyba31KcEoWXHJco2eqggRxU9/ojMPPAkMaMRGw9WxIgEpfZGsxBOlY/ZciBaFWhbZd6gYK3AEYYEiW1N+noFDjBQyonPk3ZguElv9DgB8bv/bw9+U9o8DK1ScjJkrejEvoP2r9Bn6nANPd52l05digkV68v26fzb0c=",
			gEnc = "EQ=="
		},
		new PrimeEntry
		{
			NEnc = "iJWQ/xNLgaQM8A3XgQ4jmr4yOw4EQ8pcjQ2pJENouY9KfM5kjOGJdiOLnVYZqzDM6bk7wIVCBoO883dnWo4iXVvjsP1EPZ8fs9D2/u1bXtfcq7+ZWgvWGAmaiv9k2SAU8tq4W4ftseMg+CD1qtpGXylIxjWiR4GteZdgbFAS8Mc=",
			gEnc = "BQ=="
		},
		new PrimeEntry
		{
			NEnc = "5axg064+LI3qRPuYNbgpjlEqoFLpA6VMdJfHs4kJGo74Cl2o4E5JXwkceD26WxT6PzwhHZeqpDbJOgFHZ32OqLibrkDrLnL2pw3GDmoQ6lIPOLgUJjCmkrN35S+dXsFxMzXOLsZwz8JwojmjF+DwnRKCv+Uf49V378xvX7pg4hc=",
			gEnc = "BQ=="
		},
		new PrimeEntry
		{
			NEnc = "oOFpUEn0CdvWkCF3heD/etjalOiuis53GgbgIaNbh6JTKiFgs5qN1PuKXBIGhtQ9tmxj+JiZAUMzV5AylidbB1YN/l1DMq/7YZoD1nySkDwF0YS3aJMt+Q4S5PzHuoDazCI//ZzCL8nDG565Aunbgx+kQgr37dsYSdDY8rdOOVc=",
			gEnc = "BQ=="
		}
	};

	private static object _syncRoot = new object();

	private static volatile NIAuthenticator _Instance;

	private bool _initialPermissionUpdate = true;

	private Permission[] _Permissions = new Permission[0];

	private static readonly string _SESSION_COOKIE_NAME = "_appwebSessionId_";

	private int _operationInProgress = 0;

	public static NIAuthenticator Instance => _Instance;

	public string Username { get; set; }

	public string Password { get; set; }

	public byte[] Salt { get; private set; }

	public Uri Host { get; private set; }

	public bool LoggedIn { get; private set; }

	public BackendSecurityStatus SecurityStatus { get; private set; }

	public Permission[] Permissions
	{
		get
		{
			return _Permissions;
		}
		private set
		{
			bool flag = _initialPermissionUpdate;
			if (_initialPermissionUpdate)
			{
				_initialPermissionUpdate = false;
			}
			if (!flag)
			{
				if (value != null)
				{
					Array.Sort(value, (Permission x, Permission y) => x.ID.CompareTo(y.ID));
				}
				if (_Permissions.Length != 0 && value != null)
				{
					if (_Permissions.Length != value.Length)
					{
						flag = true;
					}
					else
					{
						for (int num = 0; num < _Permissions.Length; num++)
						{
							if (flag)
							{
								break;
							}
							if (_Permissions[num].ID != value[num].ID)
							{
								flag = true;
							}
						}
					}
				}
				else if (value != null || _Permissions.Length != 0)
				{
					flag = true;
				}
			}
			Permission[] array = ((value == null) ? new Permission[0] : value);
			PermissionsChangedEventArgs e = (flag ? new PermissionsChangedEventArgs(_Permissions, array) : null);
			_Permissions = array;
			if (e != null && PermissionsChanged != null)
			{
				PermissionsChanged(this, e);
			}
		}
	}

	public byte[] Key { get; private set; }

	public byte[] EncryptKey { get; private set; }

	public Cookie SessionCookie { get; private set; }

	public event LoginCompletedEventHandler LoginCompleted;

	public event LogoutCompletedEventHandler LogoutCompleted;

	public event PermissionsChangedEventHandler PermissionsChanged;

	private static BigInteger GetG(int i)
	{
		if (i < 0 || i > PRIMES.Length)
		{
			return null;
		}
		if (PRIMES[i].g == null)
		{
			PRIMES[i].g = new BigInteger(Convert.FromBase64String(PRIMES[i].gEnc));
		}
		return PRIMES[i].g;
	}

	private static BigInteger GetN(int i)
	{
		if (i < 0 || i > PRIMES.Length)
		{
			return null;
		}
		if (PRIMES[i].N == null)
		{
			PRIMES[i].N = new BigInteger(Convert.FromBase64String(PRIMES[i].NEnc));
		}
		return PRIMES[i].N;
	}

	public static NIAuthenticator CreateInstance(Uri hostUri)
	{
		if (_Instance == null)
		{
			lock (_syncRoot)
			{
				if (_Instance == null)
				{
					_Instance = new NIAuthenticator(hostUri);
					return _Instance;
				}
			}
		}
		throw new NIAuthSingletonException();
	}

	public static NIAuthenticator CreateInstance(Uri hostUri, string cookieString, bool isNetscapeSpecFormat, string username, string password, string salt, string key)
	{
		if (_Instance == null)
		{
			lock (_syncRoot)
			{
				if (_Instance == null)
				{
					_Instance = new NIAuthenticator(hostUri, cookieString, isNetscapeSpecFormat, username, password, salt, key);
					return _Instance;
				}
			}
		}
		throw new NIAuthSingletonException();
	}

	public static void Destroy()
	{
		_Instance = null;
	}

	private void GetAggregateUserPermissionsCallback(object sender, ReadCompletedEventArgs args)
	{
		if (args.Error == null)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(PermissionCollection));
			Stream responseStream = args.Response.GetResponseStream();
			Permissions = (xmlSerializer.Deserialize(responseStream) as PermissionCollection).Permission;
			SecurityStatus = BackendSecurityStatus.Installed;
			responseStream.Close();
		}
		else
		{
			SecurityStatus = BackendSecurityStatus.NotInstalled;
		}
		Interlocked.CompareExchange(ref _operationInProgress, 0, 1);
	}

	private void UpdatePermissionsHelper()
	{
		DoRequest(new UriBuilder(Host)
		{
			Path = "LVWSAuthSvc/GetAggregateUserPermissions",
			Query = string.Format("username=" + (LoggedIn ? Username : ""), new object[0]),
			Port = 3580
		}.Uri, null, GetAggregateUserPermissionsCallback);
	}

	public void UpdatePermissions()
	{
		if (Interlocked.CompareExchange(ref _operationInProgress, 1, 0) == 1)
		{
			throw new OperationInProgressException();
		}
		UpdatePermissionsHelper();
	}

	public NIAuthenticator(Uri hostUri)
	{
		Host = hostUri;
		Username = "";
		Password = "";
	}

	public NIAuthenticator(Uri hostUri, string cookieString, bool isNetscapeSpecFormat, string username, string password, string salt, string key)
	{
		Host = hostUri;
		Username = username;
		Password = password;
		SessionCookie = ParseCookie(cookieString, isNetscapeSpecFormat);
		if (SessionCookie == null)
		{
			throw new InvalidCookieException();
		}
		Salt = Convert.FromBase64String(salt);
		Key = Convert.FromBase64String(key);
		LoggedIn = true;
	}

	private Cookie ParseCookie(string cookieString, bool isNetscapeSpecFormat)
	{
		string path = "";
		string domain = "";
		string text = "";
		string value = "";
		string comment = "";
		string text2 = "";
		string text3 = "";
		DateTime result = DateTime.MinValue;
		bool secure = false;
		bool httpOnly = false;
		if (!isNetscapeSpecFormat)
		{
			try
			{
				string[] array = cookieString.Split(new string[2] { " ", ";" }, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = array;
				foreach (string text4 in array2)
				{
					string[] array3 = text4.Split(new char[1] { '=' });
					switch (array3.Length)
					{
					case 2:
						if (array3[0].Equals("path", StringComparison.OrdinalIgnoreCase))
						{
							path = array3[1];
						}
						else if (array3[0].Equals("domain", StringComparison.OrdinalIgnoreCase))
						{
							domain = array3[1];
						}
						else if (array3[0].Equals("version", StringComparison.OrdinalIgnoreCase))
						{
							text2 = array3[1];
						}
						else if (array3[0].Equals("expires", StringComparison.OrdinalIgnoreCase))
						{
							DateTime.TryParseExact(array3[1], DateTimeFormatInfo.InvariantInfo.RFC1123Pattern, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AssumeUniversal, out result);
						}
						else if (array3[0].Equals("comment", StringComparison.OrdinalIgnoreCase))
						{
							comment = array3[1];
						}
						else if (array3[0].Equals("max-age", StringComparison.OrdinalIgnoreCase))
						{
							text3 = array3[1];
						}
						else if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(value))
						{
							text = array3[0];
							value = array3[1];
						}
						break;
					case 1:
						if (array3[0].Equals("secure", StringComparison.OrdinalIgnoreCase))
						{
							secure = true;
						}
						else if (array3[0].Equals("httponly", StringComparison.OrdinalIgnoreCase))
						{
							httpOnly = true;
						}
						break;
					default:
						return null;
					}
				}
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(value))
				{
					return null;
				}
				Cookie cookie = new Cookie(text, value, path, domain);
				cookie.Secure = secure;
				cookie.HttpOnly = httpOnly;
				cookie.Expires = result;
				cookie.Comment = comment;
				Cookie cookie2 = cookie;
				if (!string.IsNullOrEmpty(text2))
				{
					cookie2.Version = int.Parse(text2);
				}
				if (!string.IsNullOrEmpty(text3) && uint.Parse(text3) == 0)
				{
					cookie2.Discard = true;
				}
				return cookie2;
			}
			catch (Exception)
			{
				return null;
			}
		}
		if (cookieString.StartsWith("#HttpOnly_"))
		{
			httpOnly = true;
			cookieString = cookieString.Substring("#HttpOnly_".Length);
		}
		if (cookieString[0] == '#')
		{
			return null;
		}
		string[] array4 = cookieString.Split(new char[1] { '\t' });
		if (array4.Length < 6 || array4.Length > 7)
		{
			return null;
		}
		bool flag = array4.Length == 6;
		int num = ((!flag) ? 1 : 0);
		Cookie cookie3 = new Cookie();
		cookie3.Path = (flag ? "/" : array4[2]);
		cookie3.Name = array4[4 + num];
		cookie3.Value = array4[5 + num];
		return cookie3;
	}

	public static string GetMd5Hash(string input)
	{
		MD5Managed mD5Managed = new MD5Managed();
		mD5Managed.Initialize();
		byte[] array = mD5Managed.ComputeHash(Encoding.UTF8.GetBytes(input));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private static byte[] GeneratePasswordSalt()
	{
		byte[] array = new byte[16];
		new RNGCryptoServiceProvider().GetBytes(array);
		return array;
	}

	public static void ParsePasswordHash(string hash, out byte[] salt, out int primeIdx, out byte[] v)
	{
		string[] array = hash.Split(new char[1] { '$' }, StringSplitOptions.RemoveEmptyEntries);
		salt = Convert.FromBase64String(array[1]);
		primeIdx = int.Parse(array[3]);
		v = Convert.FromBase64String(array[2]);
	}

	public static string GetPasswordHash(string username, string password)
	{
		int primeIdx = new Random().Next() % PRIMES.Length;
		byte[] salt = GeneratePasswordSalt();
		return GetPasswordHash(username, password, salt, primeIdx);
	}

	public static string GetPasswordHash(string username, string password, byte[] salt)
	{
		int primeIdx = new Random().Next() % PRIMES.Length;
		return GetPasswordHash(username, password, salt, primeIdx);
	}

	public static string GetPasswordHash(string username, string password, byte[] salt, int primeIdx)
	{
		BigInteger bigInteger = SRPFunctions.CalcV(GetN(primeIdx), GetG(primeIdx), SRPFunctions.Calcx(salt, username.ToLower(), password));
		return $"$1${Convert.ToBase64String(salt)}${Convert.ToBase64String(bigInteger.GetBytes())}${primeIdx}";
	}

	private static byte[] FromHex(string hexStr)
	{
		byte[] array = new byte[hexStr.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)Uri.FromHex(hexStr[2 * i + 1]);
			array[i] |= (byte)(Uri.FromHex(hexStr[2 * i]) << 4);
		}
		return array;
	}

	private static string ToHex(byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (byte b in bytes)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static string ToBase64URLString(byte[] bytes)
	{
		return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_');
	}

	public static byte[] JoinArrays(byte[] a1, byte[] a2)
	{
		byte[] array = new byte[a1.Length + a2.Length];
		Array.Copy(a1, array, a1.Length);
		Array.Copy(a2, 0, array, a1.Length, a2.Length);
		return array;
	}

	private void OpenEncryptKeyCompletedCallback(object sender, ReadCompletedEventArgs e)
	{
		HttpStatusCode code = HttpStatusCode.OK;
		if (e.Error != null)
		{
			if (e.Error is WebException)
			{
				WebException ex = e.Error as WebException;
				code = (e.Response as HttpWebResponse).StatusCode;
				HttpStatusCode statusCode = (e.Response as HttpWebResponse).StatusCode;
				if (statusCode == HttpStatusCode.Forbidden)
				{
					string text = (e.Response as HttpWebResponse).Headers["X-NI-AUTH-PARAMS"];
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = "";
						string text3 = "";
						string text4 = "";
						string ss = "";
						string[] array = text.Split(new char[1] { ',' });
						string[] array2 = array;
						foreach (string text5 in array2)
						{
							string[] array3 = text5.Split(new char[1] { '=' });
							if (array3.Length < 2)
							{
								break;
							}
							if (array3.Length > 2)
							{
								for (int j = 2; j < array3.Length; j++)
								{
									string[] array4;
									(array4 = array3)[1] = array4[1] + "=" + array3[j];
								}
								Array.Resize(ref array3, 2);
							}
							switch (array3[0])
							{
							case "N":
								text2 = array3[1];
								break;
							case "s":
								text3 = array3[1];
								break;
							case "B":
								text4 = array3[1];
								break;
							case "ss":
								ss = array3[1];
								break;
							}
						}
						if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(ss))
						{
							int num = -1;
							try
							{
								num = int.Parse(text2);
								if (num < PRIMES.Length)
								{
									BigInteger n = GetN(num);
									BigInteger bigInteger = new BigInteger(Convert.FromBase64String(text4));
									if (bigInteger % n != 0u)
									{
										BigInteger g = GetG(num);
										BigInteger a = SRPFunctions.Geta();
										BigInteger A = SRPFunctions.CalcA(n, g, a);
										BigInteger bigInteger2 = SRPFunctions.Calcu(A, bigInteger);
										if (bigInteger2 != 0u)
										{
											BigInteger bigInteger3 = SRPFunctions.Calck(n, g);
											if (bigInteger3 != 0u)
											{
												byte[] salt = Convert.FromBase64String(text3);
												BigInteger x = SRPFunctions.Calcx(salt, "", "");
												BigInteger s = SRPFunctions.CalcSClient(n, g, bigInteger, bigInteger3, x, a, bigInteger2);
												byte[] array5 = SRPFunctions.CalcK(s);
												byte[] M = SRPFunctions.CalcM(n, g, "", salt, A, bigInteger, array5);
												EncryptKey = array5;
												WebRequest req = CreateWebRequest(new UriBuilder(Host)
												{
													Path = "OpenKey"
												}.Uri);
												req.Method = "POST";
												req.ContentType = "application/x-www-form-urlencoded";
												req.BeginGetRequestStream((IAsyncResult ar) =>
												{
													Stream stream = req.EndGetRequestStream(ar);
													using (StreamWriter streamWriter = new StreamWriter(stream))
													{
														streamWriter.Write("A=" + ToBase64URLString(A.GetBytes()));
														streamWriter.Write("&M=" + ToBase64URLString(M));
														streamWriter.Write("&ss=" + ss);
													}
													req.BeginGetResponse(RequestCallback, new RequestState
													{
														request = req,
														userState = (e.UserState as RequestState).userState,
														readCompletedCallback = OnReadCompleted,
														callback = OpenEncryptKeyCompletedCallback,
														userCallback = (e.UserState as RequestState).userCallback
													});
												}, null);
												return;
											}
										}
									}
								}
							}
							catch (Exception)
							{
							}
						}
					}
					EncryptKey = null;
				}
				else
				{
					EncryptKey = null;
				}
			}
			else
			{
				EncryptKey = null;
			}
		}
		else if (SessionCookie == null)
		{
			SessionCookie = (e.Response as HttpWebResponse).Cookies[_SESSION_COOKIE_NAME];
		}
		(e.UserState as RequestState).userCallback(new AsyncResult(AsyncOp.OpenEncryptKey, (e.UserState as RequestState).userState, code));
	}

	private void CloseEncryptKeyCompletedCallback(object sender, ReadCompletedEventArgs e)
	{
		HttpStatusCode httpStatusCode = handleError(e.Error);
		if (httpStatusCode == HttpStatusCode.OK)
		{
			EncryptKey = null;
			if (!LoggedIn)
			{
				SessionCookie = null;
			}
		}
		(e.UserState as RequestState).userCallback(new AsyncResult(AsyncOp.CloseEncryptKey, (e.UserState as RequestState).userState, httpStatusCode));
	}

	private void LoginCompletedCallback(object sender, ReadCompletedEventArgs e)
	{
		HttpStatusCode code = HttpStatusCode.OK;
		if (e.Error != null)
		{
			if (e.Error is WebException)
			{
				WebException ex = e.Error as WebException;
				code = (e.Response as HttpWebResponse).StatusCode;
				HttpStatusCode statusCode = (e.Response as HttpWebResponse).StatusCode;
				if (statusCode == HttpStatusCode.Forbidden)
				{
					string text = (e.Response as HttpWebResponse).Headers["X-NI-AUTH-PARAMS"];
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = "";
						string text3 = "";
						string text4 = "";
						string ss = "";
						string[] array = text.Split(new char[1] { ',' });
						string[] array2 = array;
						foreach (string text5 in array2)
						{
							string[] array3 = text5.Split(new char[1] { '=' });
							if (array3.Length < 2)
							{
								break;
							}
							if (array3.Length > 2)
							{
								for (int j = 2; j < array3.Length; j++)
								{
									string[] array4;
									(array4 = array3)[1] = array4[1] + "=" + array3[j];
								}
								Array.Resize(ref array3, 2);
							}
							switch (array3[0])
							{
							case "N":
								text2 = array3[1];
								break;
							case "s":
								text3 = array3[1];
								break;
							case "B":
								text4 = array3[1];
								break;
							case "ss":
								ss = array3[1];
								break;
							}
						}
						if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(ss))
						{
							Salt = Convert.FromBase64String(text3);
							int num = -1;
							try
							{
								num = int.Parse(text2);
								if (num < PRIMES.Length)
								{
									BigInteger n = GetN(num);
									BigInteger bigInteger = new BigInteger(Convert.FromBase64String(text4));
									if (bigInteger % n != 0u)
									{
										BigInteger g = GetG(num);
										BigInteger a = SRPFunctions.Geta();
										BigInteger A = SRPFunctions.CalcA(n, g, a);
										BigInteger bigInteger2 = SRPFunctions.Calcu(A, bigInteger);
										if (bigInteger2 != 0u)
										{
											BigInteger bigInteger3 = SRPFunctions.Calck(n, g);
											if (bigInteger3 != 0u)
											{
												byte[] salt = Convert.FromBase64String(text3);
												BigInteger x = SRPFunctions.Calcx(salt, Username.ToLower(), Password);
												BigInteger s = SRPFunctions.CalcSClient(n, g, bigInteger, bigInteger3, x, a, bigInteger2);
												byte[] array5 = SRPFunctions.CalcK(s);
												byte[] M = SRPFunctions.CalcM(n, g, Username.ToLower(), salt, A, bigInteger, array5);
												Key = array5;
												WebRequest req = CreateWebRequest(new UriBuilder(Host)
												{
													Path = "Login"
												}.Uri);
												req.Method = "POST";
												req.ContentType = "application/x-www-form-urlencoded";
												req.BeginGetRequestStream((IAsyncResult ar) =>
												{
													Stream stream = req.EndGetRequestStream(ar);
													using (StreamWriter streamWriter = new StreamWriter(stream))
													{
														streamWriter.Write("A=" + ToBase64URLString(A.GetBytes()));
														streamWriter.Write("&M=" + ToBase64URLString(M));
														streamWriter.Write("&ss=" + ss);
													}
													req.BeginGetResponse(RequestCallback, new RequestState
													{
														request = req,
														userState = (e.UserState as RequestState).userState,
														readCompletedCallback = OnReadCompleted,
														callback = LoginCompletedCallback
													});
												}, null);
												return;
											}
										}
									}
								}
							}
							catch (Exception)
							{
							}
						}
					}
					LoggedIn = false;
					Key = null;
					Salt = null;
				}
				else
				{
					LoggedIn = false;
					Key = null;
					Salt = null;
				}
			}
			else
			{
				code = HttpStatusCode.NotFound;
				LoggedIn = false;
				Key = null;
				Salt = null;
			}
		}
		else
		{
			Stream responseStream = e.Response.GetResponseStream();
			ReadPermissions(responseStream);
			responseStream.Close();
			if (SessionCookie == null)
			{
				SessionCookie = (e.Response as HttpWebResponse).Cookies[_SESSION_COOKIE_NAME];
			}
			LoggedIn = true;
		}
		if (LoginCompleted != null)
		{
			LoginCompleted(this, new LoginCompletedEventArgs(code, (e.UserState as RequestState).userState));
		}
		_operationInProgress = 0;
	}

	private void ReadPermissions(Stream stream)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(PermissionCollection));
		Permissions = (xmlSerializer.Deserialize(stream) as PermissionCollection).Permission;
	}

	public void BeginOpenEncryptKey(AsyncCallback callback, object state)
	{
		if (callback == null)
		{
			throw new ArgumentNullException();
		}
		if (1 == Interlocked.CompareExchange(ref _operationInProgress, 1, 0))
		{
			throw new OperationInProgressException();
		}
		if (EncryptKey != null)
		{
			new Thread(() =>
			{
				callback(new AsyncResult(AsyncOp.OpenEncryptKey, state, HttpStatusCode.OK));
			}).Start();
		}
		else
		{
			DoRequest(new UriBuilder(Host)
			{
				Path = "openkey"
			}.Uri, state, OpenEncryptKeyCompletedCallback, callback);
		}
	}

	public byte[] EndOpenEncryptKey(IAsyncResult result)
	{
		if (result != null)
		{
			if (!(result is AsyncResult))
			{
				throw new ArgumentException();
			}
			AsyncResult asyncResult = result as AsyncResult;
			if (asyncResult.Operation != AsyncOp.OpenEncryptKey)
			{
				throw new ArgumentException();
			}
			asyncResult.setComplete();
			if (asyncResult.Code != HttpStatusCode.OK)
			{
				_operationInProgress = 0;
				throw new NIAuthOperationFailedException(asyncResult.Code);
			}
			_operationInProgress = 0;
			return EncryptKey;
		}
		throw new ArgumentNullException();
	}

	public void BeginCloseEncryptKey(AsyncCallback callback, object state)
	{
		if (callback == null)
		{
			throw new ArgumentNullException();
		}
		if (1 == Interlocked.CompareExchange(ref _operationInProgress, 1, 0))
		{
			throw new OperationInProgressException();
		}
		if (EncryptKey == null)
		{
			new Thread(() =>
			{
				callback(new AsyncResult(AsyncOp.CloseEncryptKey, state, HttpStatusCode.OK));
			}).Start();
		}
		else
		{
			DoRequest(new UriBuilder(Host)
			{
				Path = "closekey"
			}.Uri, state, CloseEncryptKeyCompletedCallback, callback);
		}
	}

	public void EndCloseEncryptKey(IAsyncResult result)
	{
		if (result != null)
		{
			if (!(result is AsyncResult))
			{
				throw new ArgumentException();
			}
			AsyncResult asyncResult = result as AsyncResult;
			if (asyncResult.Operation != AsyncOp.CloseEncryptKey)
			{
				throw new ArgumentException();
			}
			asyncResult.setComplete();
			if (asyncResult.Code != HttpStatusCode.OK)
			{
				_operationInProgress = 0;
				throw new NIAuthOperationFailedException(asyncResult.Code);
			}
			_operationInProgress = 0;
			return;
		}
		throw new ArgumentNullException();
	}

	public static void Encrypt(byte[] key, byte[] data, out byte[] cipherText)
	{
		cipherText = null;
		if (key != null && data != null)
		{
			SHA256Managed sHA256Managed = new SHA256Managed();
			byte[] array = sHA256Managed.ComputeHash(key);
			using AesManaged aesManaged = new AesManaged();
			aesManaged.KeySize = array.Length * 8;
			aesManaged.Key = array;
			aesManaged.GenerateIV();
			using MemoryStream memoryStream = new MemoryStream();
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aesManaged.CreateEncryptor(), CryptoStreamMode.Write))
			{
				cryptoStream.Write(data, 0, data.Length);
				cryptoStream.FlushFinalBlock();
			}
			byte[] array2 = memoryStream.ToArray();
			cipherText = new byte[aesManaged.BlockSize / 8 + array2.Length];
			Array.Copy(aesManaged.IV, cipherText, aesManaged.BlockSize / 8);
			Array.Copy(array2, 0, cipherText, aesManaged.BlockSize / 8, array2.Length);
			return;
		}
		throw new ArgumentNullException();
	}

	public static void Decrypt(byte[] key, byte[] cipherText, out byte[] data)
	{
		data = null;
		if (key != null && cipherText != null)
		{
			SHA256Managed sHA256Managed = new SHA256Managed();
			byte[] array = sHA256Managed.ComputeHash(key);
			using AesManaged aesManaged = new AesManaged();
			aesManaged.KeySize = array.Length * 8;
			aesManaged.Key = array;
			byte[] array2 = new byte[aesManaged.BlockSize / 8];
			Array.Copy(cipherText, array2, aesManaged.BlockSize / 8);
			aesManaged.IV = array2;
			using MemoryStream memoryStream = new MemoryStream();
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aesManaged.CreateDecryptor(), CryptoStreamMode.Write))
			{
				cryptoStream.Write(cipherText, aesManaged.BlockSize / 8, cipherText.Length - aesManaged.BlockSize / 8);
				cryptoStream.FlushFinalBlock();
			}
			data = memoryStream.ToArray();
			return;
		}
		throw new ArgumentNullException();
	}

	public void LoginAsync(object userToken)
	{
		if (1 == Interlocked.CompareExchange(ref _operationInProgress, 1, 0))
		{
			throw new OperationInProgressException();
		}
		if (!LoggedIn)
		{
			DoRequest(new UriBuilder(Host)
			{
				Path = "Login",
				Query = "username=" + Username
			}.Uri, userToken, LoginCompletedCallback);
		}
	}

	public void LoginAsync()
	{
		LoginAsync(null);
	}

	public void LogoutAsync(object userToken)
	{
		if (Interlocked.CompareExchange(ref _operationInProgress, 1, 0) == 1)
		{
			throw new OperationInProgressException();
		}
		if (LoggedIn)
		{
			DoRequest(new UriBuilder(Host)
			{
				Path = "Logout"
			}.Uri, userToken, LogoutCompletedCallback);
		}
	}

	public void LogoutAsync()
	{
		LogoutAsync(null);
	}

	private void OnReadCompleted(object state)
	{
		ReadCompletedEventArgs e = state as ReadCompletedEventArgs;
		(e.UserState as RequestState).callback(this, e);
	}

	private static void RequestCallback(IAsyncResult ar)
	{
		RequestState requestState = ar.AsyncState as RequestState;
		WebResponse response = null;
		Exception error = null;
		try
		{
			response = requestState.request.EndGetResponse(ar);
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

	private void DoRequest(Uri uri, object userToken, ReadCompletedEventHandler callback)
	{
		WebRequest webRequest = CreateWebRequest(uri);
		webRequest.Headers["X-Appweb-Chunk-Transfer"] = "off";
		webRequest.BeginGetResponse(RequestCallback, new RequestState
		{
			userState = userToken,
			callback = callback,
			request = webRequest,
			readCompletedCallback = OnReadCompleted
		});
	}

	private void DoRequest(Uri uri, object userToken, ReadCompletedEventHandler callback, AsyncCallback userCallback)
	{
		WebRequest webRequest = CreateWebRequest(uri);
		webRequest.Headers["X-Appweb-Chunk-Transfer"] = "off";
		webRequest.BeginGetResponse(RequestCallback, new RequestState
		{
			userState = userToken,
			callback = callback,
			request = webRequest,
			userCallback = userCallback,
			readCompletedCallback = OnReadCompleted
		});
	}

	public WebRequest CreateWebRequest(Uri uri)
	{
		return new NIAuthHttpWebRequest(uri, this);
	}

	public void RefreshState()
	{
		if (!LoggedIn)
		{
			return;
		}
		if (Interlocked.CompareExchange(ref _operationInProgress, 1, 0) == 1)
		{
			throw new OperationInProgressException();
		}
		WebRequest req = CreateWebRequest(new UriBuilder(Host)
		{
			Path = "Login"
		}.Uri);
		req.BeginGetResponse((IAsyncResult ar) =>
		{
			try
			{
				req.EndGetResponse(ar);
			}
			catch (Exception)
			{
				LoggedIn = false;
				Key = null;
				Salt = null;
				SessionCookie = null;
				if (LogoutCompleted != null)
				{
					LogoutCompleted(this, new LogoutCompletedEventArgs(HttpStatusCode.OK, null));
				}
			}
			UpdatePermissionsHelper();
		}, null);
	}

	private void InternalRevokeSession()
	{
		WebRequest req = WebRequest.Create(new UriBuilder(Host)
		{
			Path = "LVWSAuthSvc/GetAggregateUserPermissions",
			Query = "username=",
			Port = 3580
		}.Uri);
		req.BeginGetResponse((IAsyncResult ar) =>
		{
			HttpStatusCode code = HttpStatusCode.OK;
			try
			{
				HttpWebResponse httpWebResponse = req.EndGetResponse(ar) as HttpWebResponse;
				using Stream stream = httpWebResponse.GetResponseStream();
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(PermissionCollection));
				Permissions = (xmlSerializer.Deserialize(stream) as PermissionCollection).Permission;
				EncryptKey = null;
				SessionCookie = null;
				Key = null;
				Salt = null;
				LoggedIn = false;
			}
			catch (WebException ex)
			{
				code = (ex.Response as HttpWebResponse).StatusCode;
			}
			if (LogoutCompleted != null)
			{
				LogoutCompleted(this, new LogoutCompletedEventArgs(code, null));
			}
			_operationInProgress = 0;
		}, null);
	}

	public void RevokeSession()
	{
		if (LoggedIn)
		{
			if (Interlocked.CompareExchange(ref _operationInProgress, 1, 0) == 1)
			{
				throw new OperationInProgressException();
			}
			InternalRevokeSession();
		}
	}

	public IAsyncResult BeginGetRequestStream(HttpWebRequest request, AsyncCallback callback, object state)
	{
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Host = request.RequestUri.Host;
		uriBuilder.Port = request.RequestUri.Port;
		uriBuilder.Scheme = request.RequestUri.Scheme;
		if (!uriBuilder.Uri.Equals((object?)Host))
		{
			return null;
		}
		if (SessionCookie != null)
		{
			request.CookieContainer.Add(request.RequestUri, SessionCookie);
		}
		return request.BeginGetRequestStream(callback, state);
	}

	public IAsyncResult BeginGetResponse(HttpWebRequest req, AsyncCallback callback, object state)
	{
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Host = req.RequestUri.Host;
		uriBuilder.Port = req.RequestUri.Port;
		uriBuilder.Scheme = req.RequestUri.Scheme;
		if (!uriBuilder.Uri.Equals((object?)Host))
		{
			return null;
		}
		if (SessionCookie != null)
		{
			req.CookieContainer.Add(req.RequestUri, SessionCookie);
		}
		return req.BeginGetResponse(callback, state);
	}

	private HttpStatusCode handleError(Exception e)
	{
		if (e != null && e is WebException)
		{
			return ((e as WebException).Response as HttpWebResponse).StatusCode;
		}
		return HttpStatusCode.OK;
	}

	private void LogoutCompletedCallback(object sender, ReadCompletedEventArgs e)
	{
		HttpStatusCode httpStatusCode = handleError(e.Error);
		if (httpStatusCode == HttpStatusCode.OK)
		{
			InternalRevokeSession();
			return;
		}
		if (LogoutCompleted != null)
		{
			LogoutCompleted(this, new LogoutCompletedEventArgs(httpStatusCode, (e.UserState as RequestState).userState));
		}
		_operationInProgress = 0;
	}
}
