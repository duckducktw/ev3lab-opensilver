using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

public class NonUniqueIdOnPaletteException : Exception
{
	public string UniqueId { get; private set; }

	public NonUniqueIdOnPaletteException()
		: base("Non-Unique ID detected on palette")
	{
	}

	public NonUniqueIdOnPaletteException(string uniqueId)
		: this(uniqueId, "Non-Unique ID detected on palette : " + uniqueId)
	{
	}

	public NonUniqueIdOnPaletteException(string uniqueId, string message)
		: base(message)
	{
		UniqueId = uniqueId;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "excception", Justification = "TODO")]
	public NonUniqueIdOnPaletteException(string message, Exception excception)
		: base(message, excception)
	{
	}
}
