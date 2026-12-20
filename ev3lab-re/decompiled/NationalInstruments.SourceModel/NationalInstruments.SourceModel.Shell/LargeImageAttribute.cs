using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class LargeImageAttribute : Attribute
{
	private readonly string _largeImage;

	public string LargeImage => _largeImage;

	public LargeImageAttribute(string largeImage)
	{
		_largeImage = largeImage;
	}
}
