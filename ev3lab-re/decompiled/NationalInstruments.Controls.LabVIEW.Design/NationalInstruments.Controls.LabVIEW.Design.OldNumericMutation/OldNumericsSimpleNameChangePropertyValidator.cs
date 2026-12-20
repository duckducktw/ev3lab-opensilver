using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

public abstract class OldNumericsSimpleNameChangePropertyValidator : OldNumericsPropertyValidator
{
	protected abstract string NewClassName { get; }

	protected string NewClassNameWithType { get; private set; }

	protected override void RenameClass(TypelessXamlElement elementToValidate)
	{
		NewClassNameWithType = NewTypeName + NewClassName;
		elementToValidate.ParsedType.Name = NewClassNameWithType;
	}
}
