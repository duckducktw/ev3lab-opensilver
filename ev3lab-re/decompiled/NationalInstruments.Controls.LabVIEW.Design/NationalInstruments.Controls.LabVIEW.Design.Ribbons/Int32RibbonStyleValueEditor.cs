using System.Windows;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class Int32RibbonStyleValueEditor : IRibbonStyleValueEditor
{
	private StyleRibbonGroup _owner;

	private Int32NullableNumericTextBox _numericValueTextBox;

	public string DataTemplateName => "Int32NumericValueTemplate";

	public object Value
	{
		get
		{
			return _numericValueTextBox.Value;
		}
		set
		{
			_numericValueTextBox.Value = (int?)value;
		}
	}

	public Int32RibbonStyleValueEditor(StyleRibbonGroup owner)
	{
		_owner = owner;
	}

	public void Initialize(FrameworkElement f)
	{
		_numericValueTextBox = (Int32NullableNumericTextBox)f.FindName("_valueNumericTextBox");
		_numericValueTextBox.ValueChanged += NumericValueTextBoxValueChanged;
	}

	public void Cleanup()
	{
		_numericValueTextBox.ValueChanged -= NumericValueTextBoxValueChanged;
	}

	private void NumericValueTextBoxValueChanged(object sender, ValueChangedEventArgs<int?> e)
	{
		_owner.SetValue(this, _numericValueTextBox.Value);
	}

	public void SetMixed()
	{
		Value = null;
	}
}
