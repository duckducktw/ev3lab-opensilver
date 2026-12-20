using System.Globalization;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

public abstract class OldRadialPropertyValidator : OldPointerPropertyValidator
{
	protected abstract double DefaultMaxAngle { get; }

	protected abstract double DefaultMinAngle { get; }

	public override void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		base.ValidatePropertiesCore(elementToValidate);
		elementToValidate.RemoveNamedProperty("DisplayMajorTicks");
		elementToValidate.RemoveNamedProperty("DisplayMinorTicks");
		elementToValidate.RemoveNamedProperty("DisplayScale");
		elementToValidate.RemoveNamedProperty("NumberOfTicks");
		TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
		string andRemoveAttribute = OldNumericsPropertyValidator.GetAndRemoveAttribute(elementToValidate, "MaximumAngle", string.Empty);
		string andRemoveAttribute2 = OldNumericsPropertyValidator.GetAndRemoveAttribute(elementToValidate, "MinimumAngle", string.Empty);
		if (string.IsNullOrEmpty(andRemoveAttribute) || string.IsNullOrEmpty(andRemoveAttribute2))
		{
			if (!double.TryParse(andRemoveAttribute, out var result))
			{
				result = DefaultMaxAngle;
			}
			if (!double.TryParse(andRemoveAttribute2, out var result2))
			{
				result2 = DefaultMinAngle;
			}
			double num = result - result2;
			typelessXamlElement.ParsedType = new NameWithNamespace("ArcSweep", elementToValidate.ParsedType.Namespace);
			NameWithNamespace key = new NameWithNamespace("StartAngle", elementToValidate.ParsedType.Namespace);
			NameWithNamespace key2 = new NameWithNamespace("SweepAngle", elementToValidate.ParsedType.Namespace);
			typelessXamlElement.AttributePropertyValues.Add(key, result2.ToString("r", CultureInfo.InvariantCulture));
			typelessXamlElement.AttributePropertyValues.Add(key2, num.ToString("r", CultureInfo.InvariantCulture));
			elementToValidate.ElementPropertyValues.Add(new NameWithNamespace(NewClassNameWithType + ".ScaleArc", elementToValidate.ParsedType.Namespace), typelessXamlElement);
		}
	}
}
