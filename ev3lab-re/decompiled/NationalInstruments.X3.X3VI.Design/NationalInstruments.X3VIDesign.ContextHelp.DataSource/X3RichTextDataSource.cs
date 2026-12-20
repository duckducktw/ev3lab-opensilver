using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows.Browser;
using NationalInstruments.ContextHelp.HelpContent;
using NationalInstruments.ContextHelp.HelpDataSource;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3VIDesign.ContextHelp.DataSource;

[Export(typeof(IHelpDataSource))]
[ContentType("RichText")]
public class X3RichTextDataSource : BaseDataSource
{
	private static readonly List<Tuple<string, string>> _xmlCharacterReplacements = new List<Tuple<string, string>>
	{
		new Tuple<string, string>("&quot;", "xmlReplacement_quot_{1CC2646F-7765-4C31-AED2-32F4ECA07803}"),
		new Tuple<string, string>("&amp;", "xmlReplacement_amp_{1CC2646F-7765-4C31-AED2-32F4ECA07803}"),
		new Tuple<string, string>("&apos;", "xmlReplacement_apos_{1CC2646F-7765-4C31-AED2-32F4ECA07803}"),
		new Tuple<string, string>("&lt;", "xmlReplacement_lt_{1CC2646F-7765-4C31-AED2-32F4ECA07803}"),
		new Tuple<string, string>("&gt;", "xmlReplacement_gt_{1CC2646F-7765-4C31-AED2-32F4ECA07803}")
	};

	[Import]
	public BlockHelpSupport BlockHelpSupport { get; set; }

	[Import]
	public ConfigItems ConfigItems { get; set; }

	private string TranslateHtmlIntoXml(string html)
	{
		string text = html;
		if (text == null)
		{
			return text;
		}
		foreach (Tuple<string, string> xmlCharacterReplacement in _xmlCharacterReplacements)
		{
			text = text.Replace(xmlCharacterReplacement.Item1, xmlCharacterReplacement.Item2);
		}
		text = HttpUtility.HtmlDecode(text);
		foreach (Tuple<string, string> xmlCharacterReplacement2 in _xmlCharacterReplacements)
		{
			text = text.Replace(xmlCharacterReplacement2.Item2, xmlCharacterReplacement2.Item1);
		}
		return text;
	}

	protected override IHelpContent RetrieveHelp(HelpSourceInfo sourceInfo, params object[] optionalParameters)
	{
		X3Log.DebugLog.Assert(sourceInfo.HelpFormat.Equals("RichText"), "RichText reader used to fetch non RichText help");
		RichTextHelpContent richTextHelpContent = new RichTextHelpContent();
		if (sourceInfo.HelpId != null)
		{
			Tuple<string, string, string> tuple;
			if (BlockHelpSupport.IsBlockHelpInfoId(sourceInfo.HelpId))
			{
				tuple = BlockHelpSupport.GetHelpFromBlockHelpInfoId(sourceInfo.HelpId);
			}
			else
			{
				string item = X3Localizer.GetString("ContextHelp", sourceInfo.HelpId + "_Title");
				string item2 = X3Localizer.GetString("ContextHelp", sourceInfo.HelpId + "_Content");
				string text = X3Localizer.GetString("ContextHelp", sourceInfo.HelpId + "_Link", allowEmptyStrings: true);
				if (!string.IsNullOrEmpty(text))
				{
					text = "ev3Help://editor/" + text;
				}
				tuple = new Tuple<string, string, string>(item, item2, text);
			}
			Tuple<string, string, string> helpContent = ((tuple != null) ? new Tuple<string, string, string>(tuple.Item1, TranslateHtmlIntoXml(tuple.Item2), tuple.Item3) : null);
			richTextHelpContent.HelpContent = helpContent;
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, "Unexpected null sourceInfo or sourceInfo.HelpId");
			richTextHelpContent.HelpContent = null;
		}
		return richTextHelpContent;
	}
}
