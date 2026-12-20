using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.SourceModel.ResourceManager;

namespace NationalInstruments.SourceModel.Modeling;

public class Message
{
	private string _cachedFormattedText;

	public Element ReportingElement { get; private set; }

	public string ReportingElementName
	{
		get
		{
			Element element = ReportingElement;
			string text = string.Empty;
			while (element != null)
			{
				if (element is Terminal { Name: var name } terminal)
				{
					text = (string.IsNullOrEmpty(name) ? string.Empty : (": " + name));
					element = terminal.Parent;
					continue;
				}
				if (element is BorderNode borderNode)
				{
					text = " " + borderNode.Documentation.Name + text;
					element = borderNode.Parent;
					continue;
				}
				text = element.Documentation.Name + text;
				break;
			}
			return text;
		}
	}

	public virtual Element HintElement => ReportingElement;

	public MessageSeverity Severity { get; private set; }

	public string Category { get; private set; }

	public int Code { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "An array makes sense")]
	public string[] Arguments { get; private set; }

	public string FormattedText
	{
		get
		{
			if (!string.IsNullOrEmpty(_cachedFormattedText))
			{
				return _cachedFormattedText;
			}
			string formatString = GetFormatString();
			if (!string.IsNullOrEmpty(formatString))
			{
				if (Arguments != null && Arguments.Count() > 0)
				{
					_cachedFormattedText = string.Format((IFormatProvider?)CultureInfo.CurrentCulture, formatString, (object?[])Arguments);
				}
				else
				{
					_cachedFormattedText = formatString;
				}
			}
			else
			{
				_cachedFormattedText = string.Join(", ", Arguments.ToArray());
			}
			return _cachedFormattedText;
		}
	}

	public Message(Element reportingElement, MessageSeverity severity, string category, int code, params string[] arguments)
	{
		ReportingElement = reportingElement;
		Severity = severity;
		Category = category;
		Code = code;
		Arguments = arguments;
	}

	private string GetFormatString()
	{
		if (ReportingElement == null)
		{
			return null;
		}
		if (ReportingElement.File == null)
		{
			return null;
		}
		if (ReportingElement.File.Host == null)
		{
			return null;
		}
		if (ReportingElement.File.Host.CompositionContainer == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(Category))
		{
			return null;
		}
		IResourceManager exportedValue = ReportingElement.File.Host.CompositionContainer.GetExportedValue<IResourceManager>();
		if (exportedValue == null)
		{
			return null;
		}
		string resourceName = "Message_" + Category + "_" + Code;
		Type type = ReportingElement.GetType();
		while ((object)type != null)
		{
			string text = exportedValue.LoadString(type, resourceName);
			if (text != null)
			{
				return text;
			}
			type = type.BaseType;
		}
		return null;
	}
}
