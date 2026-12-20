using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Usage", "CA2218:OverrideGetHashCodeOnOverridingEquals", Justification = "Hash code behavior for this type is not different.")]
public struct ModelParserOptions
{
	public ModelLoadingLevel LoadingLevel { get; set; }

	public ModelParserBadWireHandling BadWireHandling { get; set; }

	public string Name { get; set; }

	public Version SourceFileVersion { get; set; }

	public override bool Equals(object obj)
	{
		ModelParserOptions modelParserOptions = (ModelParserOptions)obj;
		if (modelParserOptions.LoadingLevel == LoadingLevel)
		{
			return modelParserOptions.BadWireHandling == BadWireHandling;
		}
		return false;
	}

	public static bool operator ==(ModelParserOptions left, ModelParserOptions right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ModelParserOptions left, ModelParserOptions right)
	{
		return !left.Equals(right);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
