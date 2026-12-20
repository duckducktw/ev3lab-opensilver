using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
public sealed class ProxiedElementEntry
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public object ProxiedElement { get; set; }

	public object EditingElement { get; set; }

	public int Id { get; set; }

	public bool GeneratedFromTemplate { get; set; }

	public ProxiedElementEntry()
	{
		ProxiedElement = null;
		EditingElement = null;
		Id = -1;
		GeneratedFromTemplate = false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	public ProxiedElementEntry(object proxiedElement, object editingElement, int id, bool generatedFromTemplate)
	{
		ProxiedElement = proxiedElement;
		EditingElement = editingElement;
		Id = id;
		GeneratedFromTemplate = generatedFromTemplate;
	}

	public bool Equals(ProxiedElementEntry other)
	{
		if (other.ProxiedElement == ProxiedElement)
		{
			return other.EditingElement == EditingElement;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override bool Equals(object obj)
	{
		if (obj is ProxiedElementEntry)
		{
			return Equals((ProxiedElementEntry)obj);
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return ProxiedElement.GetHashCode() ^ EditingElement.GetHashCode() ^ Id;
	}
}
