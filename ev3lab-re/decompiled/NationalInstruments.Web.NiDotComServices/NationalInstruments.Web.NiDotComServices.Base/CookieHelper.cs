using System.Collections.Generic;

namespace NationalInstruments.Web.NiDotComServices.Base;

public class CookieHelper
{
	private string _allCookies;

	private Dictionary<string, string> _cookies;

	public CookieHelper(string allCookies)
	{
		_cookies = new Dictionary<string, string>();
		_allCookies = allCookies;
		string[] array = (string.IsNullOrEmpty(_allCookies) ? new string[0] : _allCookies.Split(new char[1] { ';' }));
		foreach (string text in array)
		{
			string text2 = text.Trim();
			int num = text2.IndexOf('=');
			if (num > 0 && num < text2.Length - 1)
			{
				_cookies[text2.Substring(0, num)] = text2.Substring(num + 1);
			}
		}
	}

	public string GetCookie(string key)
	{
		if (!_cookies.ContainsKey(key))
		{
			return string.Empty;
		}
		return _cookies[key];
	}
}
