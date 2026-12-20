using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class SmallImageAttribute : Attribute
{
	private readonly string _smallImage;

	public string SmallImage => _smallImage;

	public SmallImageAttribute(string smallImage)
	{
		_smallImage = smallImage;
	}
}
