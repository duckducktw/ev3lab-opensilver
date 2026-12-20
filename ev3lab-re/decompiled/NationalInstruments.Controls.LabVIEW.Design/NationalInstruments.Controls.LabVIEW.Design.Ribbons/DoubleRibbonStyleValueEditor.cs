using System;
using System.Windows;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class DoubleRibbonStyleValueEditor : IRibbonStyleValueEditor
{
	private string _dataTemplateName = "DoubleNumericValueTemplate";

	private StyleRibbonGroup _owner;

	private DoubleNullableRibbonNumericTextBox _numericValueTextBox;

	public string DataTemplateName => _dataTemplateName;

	public object Value
	{
		get
		{
			return _numericValueTextBox.Value;
		}
		set
		{
			_numericValueTextBox.Value = (double?)value;
		}
	}

	public DoubleRibbonStyleValueEditor(StyleRibbonGroup owner, string name)
	{
		_owner = owner;
		if (name.Equals("Opacity", StringComparison.CurrentCulture))
		{
			_dataTemplateName = "OpacityNumericValueTemplate";
		}
	}

	public void Initialize(FrameworkElement f)
	{
		_numericValueTextBox = (DoubleNullableRibbonNumericTextBox)f.FindName("_valueNumericTextBox");
		_numericValueTextBox.ValueChanged += NumericValueTextBoxValueChanged;
	}

	public void Cleanup()
	{
		_numericValueTextBox.ValueChanged -= NumericValueTextBoxValueChanged;
	}

	private void NumericValueTextBoxValueChanged(object sender, ValueChangedEventArgs<double?> e)
	{
		_owner.SetValue(this, _numericValueTextBox.Value);
	}

	public void SetMixed()
	{
		Value = null;
	}
}
