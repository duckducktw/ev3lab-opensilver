using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class UserCreatableAttribute : Attribute
{
	private readonly bool _userCreatable;

	public bool UserCreatable => _userCreatable;

	public UserCreatableAttribute(bool userCreatable)
	{
		_userCreatable = userCreatable;
	}
}
