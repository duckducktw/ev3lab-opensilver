using System.Windows;
using System.Windows.Controls.Primitives;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class BoolRibbonStyleValueEditor : IRibbonStyleValueEditor
{
	private StyleRibbonGroup _owner;

	private RibbonCheckBox _valueCheckBox;

	public string DataTemplateName => "BoolValueTemplate";

	public object Value
	{
		get
		{
			return ((ToggleButton)_valueCheckBox).IsChecked;
		}
		set
		{
			((ToggleButton)_valueCheckBox).IsChecked = (bool?)value;
		}
	}

	public BoolRibbonStyleValueEditor(StyleRibbonGroup owner)
	{
		_owner = owner;
	}

	public void Initialize(FrameworkElement f)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		_valueCheckBox = (RibbonCheckBox)f.FindName("_valueCheckBox");
		((ToggleButton)_valueCheckBox).Checked += CheckBoxChecked;
		((ToggleButton)_valueCheckBox).Unchecked += CheckBoxUnchecked;
	}

	public void Cleanup()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		((ToggleButton)_valueCheckBox).Checked -= CheckBoxChecked;
		((ToggleButton)_valueCheckBox).Unchecked -= CheckBoxUnchecked;
	}

	private void CheckBoxChecked(object sender, RoutedEventArgs e)
	{
		_owner.SetValue(this, ((ToggleButton)_valueCheckBox).IsChecked);
	}

	private void CheckBoxUnchecked(object sender, RoutedEventArgs e)
	{
		_owner.SetValue(this, ((ToggleButton)_valueCheckBox).IsChecked);
	}

	public void SetMixed()
	{
		Value = null;
	}
}
