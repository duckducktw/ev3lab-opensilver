using System;

namespace NationalInstruments.SourceModel.Design;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public sealed class LibraryAttribute : Attribute
{
	private readonly string _name;

	public string Name => _name;

	public LibraryAttribute(string name)
	{
		_name = name;
	}
}
