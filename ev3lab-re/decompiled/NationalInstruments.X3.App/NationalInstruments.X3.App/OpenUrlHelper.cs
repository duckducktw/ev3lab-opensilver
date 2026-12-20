using System;
using System.ComponentModel.Composition;
using System.Windows.Browser;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.App;

[Export(typeof(IOpenUrlHelper))]
[PartMetadata("ForRootCatalog", null)]
public class OpenUrlHelper : IOpenUrlHelper
{
	public const string HelpPrefix = "ev3Help://";

	public const string HelpDirectPrefix = "ev3HelpDirect://";

	public const string HelpDirectEditorPrefix = "ev3HelpDirect://editor";

	public const string HelpContentsUrl = "ev3Help://editor";

	public const string HelpEditorUrlPrefix = "ev3Help://editor";

	public const string HelpBlocksUrlPrefix = "ev3Help://blocks";

	public const string HelpBlocksMainUrl = "ev3Help://blocks/LEGO";

	public const string HelpContentsMainPageUrl = "ev3Help://editor/page.html?Path=";

	[Import]
	public IClient Client { get; set; }

	[Import]
	public IX3Editor X3Editor { get; set; }

	[Import]
	public ConfigItems ConfigItems { get; set; }

	private static bool UrlHasPrefix(string url, string potentialPrefix)
	{
		potentialPrefix = potentialPrefix.TrimEnd(new char[1] { '/' });
		if (url.StartsWith(potentialPrefix, StringComparison.OrdinalIgnoreCase))
		{
			if (url.Length != potentialPrefix.Length)
			{
				return url[potentialPrefix.Length] == '/';
			}
			return true;
		}
		return false;
	}

	private static bool UrlIsEquivalentToMaster(string urlString, string masterUrlString)
	{
		if (UrlHasPrefix(urlString, masterUrlString))
		{
			return string.IsNullOrEmpty(urlString.Substring(masterUrlString.Length).TrimStart(new char[1] { '/' }));
		}
		return false;
	}

	public void OpenUrl(string urlString)
	{
		string text = "localizedMapping_B90BDB05-F70E-4B0B-8CEA-031DCF197215";
		bool flag = true;
		if ((UrlHasPrefix(urlString, "ev3Help://blocks") && !UrlHasPrefix(urlString, "ev3Help://blocks/LEGO")) || urlString.Contains("ev3_user_guide.pdf"))
		{
			flag = false;
		}
		if (UrlHasPrefix(urlString, "ev3Help://"))
		{
			if (UrlIsEquivalentToMaster(urlString, "ev3Help://editor"))
			{
				urlString = (flag ? ConfigItems.HelpContents : "ev3Help://editor");
			}
			else
			{
				string text2 = urlString.Substring("ev3Help://".Length);
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = null;
					string[] array = text2.Split(new char[1] { '#' });
					if (array.Length > 1)
					{
						int num = text2.IndexOf('#');
						if (text2.Length > num + 1)
						{
							text3 = text2.Substring(num + 1);
						}
						text2 = text2.Substring(0, num);
					}
					urlString = (flag ? (ConfigItems.HelpContents + "/page.html?Path=") : "ev3Help://editor/page.html?Path=");
					urlString += HttpUtility.UrlEncode(text2);
					if (array.Length > 1)
					{
						urlString += "#";
					}
					if (text3 != null)
					{
						urlString += HttpUtility.UrlEncode(text3);
					}
				}
			}
			if (!flag)
			{
				string absoluteUri = Client.GetUriForWebserver(Pseudopaths.WebServerDirectory).AbsoluteUri;
				urlString = absoluteUri + text + "/" + X3Editor.LanguageString + "/" + urlString.Substring("ev3Help://".Length);
			}
		}
		else if (UrlHasPrefix(urlString, "ev3HelpDirect://"))
		{
			if (!flag)
			{
				string absoluteUri2 = Client.GetUriForWebserver(Pseudopaths.WebServerDirectory).AbsoluteUri;
				urlString = absoluteUri2 + text + "/" + X3Editor.LanguageString + "/" + urlString.Substring("ev3HelpDirect://".Length);
			}
			else
			{
				string text4 = urlString.Substring("ev3HelpDirect://".Length);
				if (!string.IsNullOrEmpty(text4))
				{
					string text5 = null;
					string[] array2 = text4.Split(new char[1] { '#' });
					if (array2.Length > 1)
					{
						int num2 = text4.IndexOf('#');
						if (text4.Length > num2 + 1)
						{
							text5 = text4.Substring(num2 + 1);
						}
						text4 = text4.Substring(0, num2);
					}
					urlString = ConfigItems.HelpContents + "/page.html?Path=" + HttpUtility.UrlEncode(text4);
					if (array2.Length > 1)
					{
						urlString += "#";
					}
					if (text5 != null)
					{
						urlString += HttpUtility.UrlEncode(text5);
					}
				}
			}
		}
		else if (!UrlHasPrefix(urlString, "http://") && !UrlHasPrefix(urlString, "https://"))
		{
			urlString = "http://" + urlString;
		}
		Client.IssueRequest(new OpenUrlRequest
		{
			UrlString = urlString
		}, null);
	}
}
