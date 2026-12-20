using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Converters;

public sealed class EqualityMatcher : IValueMatcher
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Type is immutable.")]
	public static readonly EqualityMatcher Default = new EqualityMatcher();

	public bool IsMatch(object value, object target)
	{
		return object.Equals(value, target);
	}

	public override string ToString()
	{
		return GetType().Name;
	}
}
