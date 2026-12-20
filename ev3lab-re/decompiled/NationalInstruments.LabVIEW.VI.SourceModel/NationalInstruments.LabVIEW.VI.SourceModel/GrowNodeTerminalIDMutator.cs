using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
public static class GrowNodeTerminalIDMutator
{
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Int32.TryParse(System.String,System.Int32@)", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static string MutateTerminalID(string oldTerminalID, Node growNode)
	{
		if (growNode is ArrayIndex || growNode is ArraySubset || growNode is BuildArray || growNode is Bundle || growNode is ConcatenateStrings || growNode is DecimateArray || growNode is DeleteFromArray || growNode is FormatIntoString || growNode is InitializeArray || growNode is InsertIntoArray || growNode is InterleaveArray || growNode is ReplaceArraySubset || growNode is ReshapeArray || growNode is ScanFromString || growNode is Unbundle)
		{
			int result = 0;
			Match match = Regex.Match(oldTerminalID, "([^0-9]{2,20})([0-9]+)");
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				string value2 = match.Groups[2].Value;
				int.TryParse(value2, out var result2);
				Match match2 = match.NextMatch();
				if (match2.Success)
				{
					int.TryParse(match2.Groups[2].Value, out result);
				}
				else if (growNode is ArrayIndex)
				{
					if (value == "element")
					{
						result = (growNode as ArrayIndex).Rank;
					}
				}
				else if (growNode is ArraySubset)
				{
					if (value == "index")
					{
						result = 0;
					}
					else if (value == "length")
					{
						result = 1;
					}
				}
				else if (growNode is InsertIntoArray)
				{
					if (value == "index")
					{
						return oldTerminalID;
					}
				}
				else if (growNode is ReplaceArraySubset)
				{
					if (value == "element")
					{
						result = (growNode as ReplaceArraySubset).Rank;
					}
				}
				else if (growNode is ScanFromString)
				{
					if (value == "default")
					{
						result = 0;
					}
					else if (value == "output")
					{
						result = 1;
					}
				}
				return VerticalGrowNodeExtensions.CreateTerminalIDString(result2, result);
			}
		}
		return oldTerminalID;
	}
}
