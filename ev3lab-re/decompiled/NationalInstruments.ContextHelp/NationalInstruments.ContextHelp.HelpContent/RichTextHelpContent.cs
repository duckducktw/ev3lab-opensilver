using System;
using System.Text.RegularExpressions;
using NationalInstruments.ContextHelp.HelpBroker;

namespace NationalInstruments.ContextHelp.HelpContent;

public class RichTextHelpContent : IHelpContent
{
	private const string SpanTagUpperCase = "SPAN";

	private const string AnnotationAttribute = "data-annotation";

	private const string ParameterAttribute = "data-parameter";

	private Tuple<string, string, string> _helpContent;

	public string HelpType => "RichTextHelpContent";

	public object HelpContent
	{
		get
		{
			return _helpContent;
		}
		set
		{
			_helpContent = (Tuple<string, string, string>)value;
		}
	}

	public RichTextHelpContent()
	{
	}

	public RichTextHelpContent(Tuple<string, string, string> content)
	{
		_helpContent = content;
	}

	public void ProcessDynamicHelp(IAnnotationAdapter annotationParser)
	{
		if (_helpContent != null)
		{
			string item = _helpContent.Item1;
			string item2 = _helpContent.Item2;
			string item3 = _helpContent.Item3;
			item = AddDynamicText(item, annotationParser);
			item2 = AddDynamicText(item2, annotationParser);
			_helpContent = new Tuple<string, string, string>(item, item2, item3);
		}
	}

	private static string AddDynamicText(string text, IAnnotationAdapter annotationParser)
	{
		text = Regex.Replace(text, "<span[^<]+?>", (Match match) =>
		{
			Annotation annotation = new Annotation();
			Match match2 = Regex.Match(text, "data-annotation=\"([^>]+)\"", RegexOptions.IgnoreCase);
			if (match2.Success && match2.Groups.Count > 1)
			{
				annotation.AnnotationName = match2.Groups[1].Value;
			}
			Match match3 = Regex.Match(text, "data-parameter=\"([^>]+)\"", RegexOptions.IgnoreCase);
			if (match3.Success && match2.Groups.Count > 1)
			{
				annotation.AnnotationParameter = match2.Groups[1].Value;
			}
			return annotationParser.GetValueForAnnotation(annotation);
		});
		return text;
	}
}
