using System;
using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class X3LanguageProvider
{
	private bool _initializeCalled;

	private string _implicitFallbackString;

	private string _fallbackString;

	public string LanguageString { get; set; }

	public FlowDirection FlowDirection
	{
		get
		{
			if (!(LanguageString == "ar"))
			{
				return (FlowDirection)0;
			}
			return (FlowDirection)1;
		}
	}

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	private string FallbackString
	{
		get
		{
			if (!_initializeCalled)
			{
				throw new InvalidOperationException("Can't get FallbackString before Initialize");
			}
			if (_fallbackString == null)
			{
				_fallbackString = string.Empty;
				if (ConfigTokens.ExplicitFontFallbackOverride != null)
				{
					X3Log.DebugLog.WriteLine("FallbackString determined via ConfigTokens.ExplicitFontFallbackOverride");
					_fallbackString = ConfigTokens.ExplicitFontFallbackOverride;
				}
				else if (_implicitFallbackString != null)
				{
					X3Log.DebugLog.WriteLine("FallbackString determined via _implicitFallbackString");
					_fallbackString = _implicitFallbackString;
				}
				else if (Helpers.IsMac && (LanguageString == "ja" || LanguageString == "zh-Hans"))
				{
					X3Log.DebugLog.WriteLine("FallbackString defaulting to Arial Unicode MS");
					_fallbackString = "Arial Unicode MS";
				}
				X3Log.DebugLog.WriteLine("FallbackString is \"" + _fallbackString + "\"");
			}
			return _fallbackString;
		}
	}

	public void Initialize(string implicitFallbackString)
	{
		if (_initializeCalled)
		{
			throw new InvalidOperationException("initialize called multiple times");
		}
		_initializeCalled = true;
		_implicitFallbackString = implicitFallbackString;
		X3Log.DebugLog.WriteLine("_implicitFallbackString set to \"" + _implicitFallbackString + "\"");
	}

	public string GetFontFamilyStringWithFallbacks(string primaryFontFamilyString)
	{
		if (!string.IsNullOrEmpty(FallbackString))
		{
			return primaryFontFamilyString + "," + FallbackString;
		}
		return primaryFontFamilyString;
	}

	public static string GetPrimaryFontFamilyString(string fontFamilyStringWithFallbacks)
	{
		if (fontFamilyStringWithFallbacks == null)
		{
			return null;
		}
		return fontFamilyStringWithFallbacks.Split(new char[1] { ',' })[0];
	}
}
