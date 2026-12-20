using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class JavaScriptCommand
{
	private List<string> _argumentNames;

	private List<string> _watermarks;

	public string Text { get; set; }

	public string ContextHelpKey { get; set; }

	public string DefaultText { get; set; }

	public string BaseTag { get; set; }

	public ReadOnlyCollection<string> ArgumentNames
	{
		get
		{
			if (_argumentNames != null)
			{
				return new ReadOnlyCollection<string>(_argumentNames);
			}
			return null;
		}
	}

	public ReadOnlyCollection<string> Watermarks
	{
		get
		{
			if (_argumentNames != null)
			{
				return new ReadOnlyCollection<string>(_watermarks);
			}
			return null;
		}
	}

	public JavaScriptCommand(string text, string defaultText, string baseTag, List<string> argumentNames, string contextHelpKey, List<string> watermarks)
	{
		Text = text;
		BaseTag = baseTag;
		_argumentNames = argumentNames;
		DefaultText = defaultText;
		ContextHelpKey = contextHelpKey;
		_watermarks = watermarks;
	}
}
