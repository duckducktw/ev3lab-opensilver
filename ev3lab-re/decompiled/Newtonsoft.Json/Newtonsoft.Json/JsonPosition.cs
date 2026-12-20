using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json;

internal struct JsonPosition(JsonContainerType type)
{
	internal JsonContainerType Type = type;

	internal int Position = -1;

	internal string PropertyName = null;

	internal bool HasIndex = TypeHasIndex(type);

	internal void WriteTo(StringBuilder sb)
	{
		switch (Type)
		{
		case JsonContainerType.Object:
			if (sb.Length > 0)
			{
				sb.Append(".");
			}
			sb.Append(PropertyName);
			break;
		case JsonContainerType.Array:
		case JsonContainerType.Constructor:
			sb.Append("[");
			sb.Append(Position);
			sb.Append("]");
			break;
		}
	}

	internal static bool TypeHasIndex(JsonContainerType type)
	{
		if (type != JsonContainerType.Array)
		{
			return type == JsonContainerType.Constructor;
		}
		return true;
	}

	internal static string BuildPath(IEnumerable<JsonPosition> positions)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (JsonPosition position in positions)
		{
			position.WriteTo(stringBuilder);
		}
		return stringBuilder.ToString();
	}

	internal static string FormatMessage(IJsonLineInfo lineInfo, string path, string message)
	{
		if (!message.EndsWith(Environment.NewLine))
		{
			message = message.Trim();
			if (!message.EndsWith("."))
			{
				message += ".";
			}
			message += " ";
		}
		message += "Path '{0}'".FormatWith(CultureInfo.InvariantCulture, path);
		if (lineInfo != null && lineInfo.HasLineInfo())
		{
			message += ", line {0}, position {1}".FormatWith(CultureInfo.InvariantCulture, lineInfo.LineNumber, lineInfo.LinePosition);
		}
		message += ".";
		return message;
	}
}
