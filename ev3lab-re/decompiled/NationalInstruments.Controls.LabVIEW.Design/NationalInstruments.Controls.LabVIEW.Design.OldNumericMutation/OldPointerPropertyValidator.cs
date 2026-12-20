using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

public abstract class OldPointerPropertyValidator : OldNumericsSimpleNameChangePropertyValidator
{
	private const string NIControlsNamespace = "http://schemas.ni.com/controls/2009/xaml/presentation";

	private const string NINumericsNamespace = "http://schemas.ni.com/controls/2009/xaml/presentation";

	protected abstract RelativeAlignment PrimaryMajorBaselineAlignment { get; }

	protected abstract Size PrimaryMajorSize { get; }

	protected abstract RelativeAlignment PrimaryMinorBaselineAlignment { get; }

	protected abstract Visibility PrimaryMinorVisibility { get; }

	protected abstract Size PrimaryMinorSize { get; }

	public override void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		base.ValidatePropertiesCore(elementToValidate);
		TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
		typelessXamlElement.ParsedType = new NameWithNamespace("NumericScale", "http://schemas.ni.com/controls/2009/xaml/presentation");
		typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Visibility", string.Empty), "Visible");
		AddMajorDivisions(typelessXamlElement);
		AddMinorDivisions(typelessXamlElement);
		NameWithNamespace key = new NameWithNamespace("Scale", "http://schemas.ni.com/controls/2009/xaml/presentation");
		elementToValidate.ElementPropertyValues.Add(key, typelessXamlElement);
	}

	private void AddMajorDivisions(TypelessXamlElement scaleDefinition)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
		typelessXamlElement.ParsedType = new NameWithNamespace("RangeLabeledDivisions", "http://schemas.ni.com/controls/2009/xaml/presentation");
		typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("BaselineAlignment", string.Empty), PrimaryMajorBaselineAlignment.ToString());
		typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("TickSize", string.Empty), ((object)PrimaryMajorSize/*cast due to constrained. prefix*/).ToString());
		scaleDefinition.ElementPropertyValues.Add(new NameWithNamespace("MajorDivisions", string.Empty), typelessXamlElement);
	}

	private void AddMinorDivisions(TypelessXamlElement scaleDefinition)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
		typelessXamlElement.ParsedType = new NameWithNamespace("RangeDivisions", "http://schemas.ni.com/controls/2009/xaml/presentation");
		typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("BaselineAlignment", string.Empty), PrimaryMinorBaselineAlignment.ToString());
		typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("TickVisibility", string.Empty), ((object)PrimaryMinorVisibility).ToString());
		typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("TickSize", string.Empty), ((object)PrimaryMinorSize/*cast due to constrained. prefix*/).ToString());
		scaleDefinition.ElementPropertyValues.Add(new NameWithNamespace("MinorDivisions", string.Empty), typelessXamlElement);
	}
}
