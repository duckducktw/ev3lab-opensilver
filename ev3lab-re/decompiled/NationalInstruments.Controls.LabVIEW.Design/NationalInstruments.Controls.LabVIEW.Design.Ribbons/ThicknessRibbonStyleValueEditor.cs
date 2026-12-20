using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class ThicknessRibbonStyleValueEditor : IRibbonStyleValueEditor
{
	private DataModel<string> _thicknessModel = new DataModel<string>();

	private string _lastStringValue = string.Empty;

	private Thickness? _lastThickness = default(Thickness);

	private StyleRibbonGroup _owner;

	private RibbonTextBox _valueTextBox;

	private NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters.ThicknessConverter _converter;

	public string DataTemplateName => "ThicknessValueTemplate";

	public object Value
	{
		get
		{
			return _lastThickness;
		}
		set
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (value != null)
			{
				_lastThickness = (Thickness)value;
				_lastStringValue = _converter.ConvertToString(value);
				_thicknessModel.PropertyChanged -= OnThicknessDataModelChanged;
				_thicknessModel.Value = _lastStringValue;
				_thicknessModel.PropertyChanged += OnThicknessDataModelChanged;
			}
			else
			{
				_lastStringValue = string.Empty;
				_lastThickness = null;
			}
		}
	}

	public ThicknessRibbonStyleValueEditor(StyleRibbonGroup owner)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		_thicknessModel.PropertyChanged += OnThicknessDataModelChanged;
		_owner = owner;
	}

	private void OnThicknessDataModelChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_lastThickness = (Thickness)_converter.ConvertFromString(((TextBox)_valueTextBox).Text);
			_owner.SetValue(this, _lastThickness.Value);
		}
		catch (Exception)
		{
			_thicknessModel.PropertyChanged -= OnThicknessDataModelChanged;
			_thicknessModel.Value = _lastStringValue;
			_thicknessModel.PropertyChanged += OnThicknessDataModelChanged;
		}
	}

	public void Initialize(FrameworkElement f)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		_valueTextBox = (RibbonTextBox)f.FindName("_valueTextBox");
		XamlElement xamlElement = _owner.Models[0];
		_converter = xamlElement.Host.CreateInstance<NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters.ThicknessConverter>();
		Binding val = new Binding("Value");
		val.Source = _thicknessModel;
		val.Mode = (BindingMode)3;
		((FrameworkElement)_valueTextBox).SetBinding(TextBox.TextProperty, val);
	}

	public void Cleanup()
	{
	}

	public void SetMixed()
	{
		_thicknessModel.PropertyChanged -= OnThicknessDataModelChanged;
		_lastStringValue = string.Empty;
		_thicknessModel.Value = _lastStringValue;
		_thicknessModel.PropertyChanged += OnThicknessDataModelChanged;
	}
}
