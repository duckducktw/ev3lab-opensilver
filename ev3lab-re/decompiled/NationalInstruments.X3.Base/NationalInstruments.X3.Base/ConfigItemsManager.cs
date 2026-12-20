using System;
using System.ComponentModel.Composition;
using System.IO;
using System.Net;
using System.Net.Browser;
using System.Xml.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(ConfigItemsManager))]
public class ConfigItemsManager
{
	public enum ConfigSource
	{
		Default,
		Cache,
		Web
	}

	[Import]
	public IClient Client { get; set; }

	[Import]
	public IX3Editor X3Editor { get; set; }

	[Import]
	public VersionProvider VersionProvider { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public ConfigSource LoadedConfigSource { get; set; }

	public Config Config { get; set; }

	public Config SafeConfig { get; set; }

	private string CachedConfigFolderPath => Client.AbsolutizePath(Path.Combine(Pseudopaths.CachedConfigDirectory, VersionProvider.Version.ToString()));

	private string CachedConfigFilePath => Client.AbsolutizePath(Path.Combine(CachedConfigFolderPath, Pseudopaths.EducationRetailFolderName) + "." + X3Editor.LanguageString + ".xml");

	private string DefaultConfigFilePath => Client.AbsolutizePath(Pseudopaths.DefaultConfigFilePath + "." + X3Editor.LanguageString + ".xml");

	private string UrlLanguageString => Pseudopaths.MapLanguage(X3Editor.LanguageString);

	private Uri WebConfigUrl
	{
		get
		{
			string uriString = (ConfigTokens.EducationVersion ? (Pseudopaths.EducationWebConfigFile + "/" + (Helpers.IsMac ? "osx" : "win") + "/" + VersionProvider.Version.ToString() + "/" + UrlLanguageString) : (Pseudopaths.RetailWebConfigFile + "/" + (Helpers.IsMac ? "osx" : "win") + "/" + VersionProvider.Version.ToString() + "/" + UrlLanguageString));
			return new Uri(uriString);
		}
	}

	public void InitializeConfig(Action callback)
	{
		if (TryParseFile(DefaultConfigFilePath, ConfigSource.Default))
		{
			LoadedConfigSource = ConfigSource.Default;
		}
		if (File.Exists(CachedConfigFilePath) && TryParseFile(CachedConfigFilePath, ConfigSource.Cache))
		{
			LoadedConfigSource = ConfigSource.Cache;
		}
		if (callback != null)
		{
			DownloadWebConfig(callback);
		}
	}

	internal void DownloadWebConfig(Action callback)
	{
		Directory.CreateDirectory(CachedConfigFolderPath);
		WebRequest.RegisterPrefix("https://", WebRequestCreator.ClientHttp);
		HttpWebRequest myHttpWebRequest = (HttpWebRequest)WebRequest.Create(WebConfigUrl);
		myHttpWebRequest.Method = "GET";
		myHttpWebRequest.Accept = "application/xml";
		string tempFilePath = Path.Combine(CachedConfigFolderPath, Guid.NewGuid().ToString());
		myHttpWebRequest.BeginGetResponse((IAsyncResult result) =>
		{
			try
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)myHttpWebRequest.EndGetResponse(result);
				if (httpWebResponse == null)
				{
					throw new AccessViolationException("Null response to HttpWebRequest");
				}
				using Stream stream = httpWebResponse.GetResponseStream();
				try
				{
					CreateTempCacheFromStream(stream, tempFilePath);
					if (TryParseFile(tempFilePath, ConfigSource.Web))
					{
						LoadedConfigSource = ConfigSource.Web;
						try
						{
							if (File.Exists(CachedConfigFilePath))
							{
								File.Delete(CachedConfigFilePath);
							}
							File.Move(tempFilePath, CachedConfigFilePath);
							if (callback != null)
							{
								callback();
							}
							X3Log.DebugLog.WriteLine("Successfully loaded config file {0}", WebConfigUrl);
							return;
						}
						catch (Exception ex)
						{
							X3Log.DebugLog.WriteLine("Error deleting or moving cached web config file: " + ex.Message);
							HandleWebConfigDownloadError(callback, tempFilePath);
							return;
						}
					}
					X3Log.DebugLog.WriteLine("Failed to parse downloaded web config file");
					HandleWebConfigDownloadError(callback, tempFilePath);
				}
				catch (Exception ex2)
				{
					X3Log.DebugLog.WriteLine("Error creating temp cache web config file: " + ex2.Message);
					HandleWebConfigDownloadError(callback, tempFilePath);
				}
			}
			catch (Exception ex3)
			{
				X3Log.DebugLog.WriteLine("Error downloading file Lego App Config: " + ex3.Message);
				HandleWebConfigDownloadError(callback, tempFilePath);
			}
		}, null);
	}

	private static void HandleWebConfigDownloadError(Action callback, string tempFilePath)
	{
		if (File.Exists(tempFilePath))
		{
			File.Delete(tempFilePath);
		}
		callback?.Invoke();
	}

	private void CreateTempCacheFromStream(Stream stream, string tempFilePath)
	{
		stream.Position = 0L;
		using Stream stream2 = File.OpenWrite(tempFilePath);
		stream.CopyTo(stream2);
		stream2.Close();
	}

	private bool IsCorrectLocale(string locale)
	{
		if (!string.IsNullOrEmpty(locale))
		{
			return locale.ToLower() == UrlLanguageString.ToLower();
		}
		return false;
	}

	private bool TryParseFile(string filePath, ConfigSource source)
	{
		XDocument xDocument;
		try
		{
			using FileStream stream = File.OpenRead(filePath);
			xDocument = XDocument.Load((Stream)stream);
		}
		catch (Exception ex)
		{
			X3Log.DebugLog.WriteLine(ex.Message + "\nError loading Lego App Config xml document called via filePath " + filePath);
			return false;
		}
		if (source == ConfigSource.Default)
		{
			SafeConfig = new Config(xDocument);
		}
		Config = new Config(xDocument);
		return IsCorrectLocale(Config.Locale);
	}
}
