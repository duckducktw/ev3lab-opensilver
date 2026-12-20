using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[DebuggerDisplay("{Namespace}:{Name}")]
public sealed class NameWithNamespace
{
	private string _name;

	private string _namespace;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string Namespace
	{
		get
		{
			return _namespace;
		}
		set
		{
			_namespace = value;
		}
	}

	public NameWithNamespace(string typeName, string typeNamespace)
	{
		_name = typeName;
		_namespace = typeNamespace;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || (object)GetType() != obj.GetType())
		{
			return false;
		}
		NameWithNamespace nameWithNamespace = (NameWithNamespace)obj;
		if (nameWithNamespace.Name == Name)
		{
			return nameWithNamespace.Namespace == Namespace;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode() ^ Namespace.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(NameWithNamespace lhs, NameWithNamespace rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return lhs.Equals(rhs);
		}
		return object.ReferenceEquals(rhs, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(NameWithNamespace lhs, NameWithNamespace rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return !lhs.Equals(rhs);
		}
		return !object.ReferenceEquals(rhs, null);
	}
}
