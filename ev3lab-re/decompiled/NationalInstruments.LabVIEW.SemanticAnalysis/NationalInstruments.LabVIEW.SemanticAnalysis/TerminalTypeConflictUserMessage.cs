using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class TerminalTypeConflictUserMessage : SemanticUserMessage
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public TerminalTypeConflictUserMessage(SemanticUserMessageSeverity severity, SemanticUserMessageCategory category, int resourceID, string description)
		: base(severity, category, resourceID, description)
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string GetTypeString(IDataType dataType)
	{
		if (dataType.IsArray)
		{
			return dataType.GetArrayRank().ToString(CultureInfo.CurrentCulture) + "D Array of " + dataType.GetElementType().ToString();
		}
		return dataType.ToString();
	}

	public string GetErrorString(IDataType wiredType, IDataType expectedType)
	{
		return ToString() + ": " + GetTypeString(wiredType) + " is wired, but expected " + GetTypeString(expectedType);
	}
}
