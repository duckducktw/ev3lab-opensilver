using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class TextAlignmentPropertyEditor : UserControl
{
	public static readonly DependencyProperty AlignmentValueProperty = DependencyProperty.Register("AlignmentValue", typeof(Nullable), typeof(TextAlignmentPropertyEditor), (PropertyMetadata)null);




	public TextAlignment? AlignmentValue
	{
		get
		{
			return (TextAlignment?)((DependencyObject)this).GetValue(AlignmentValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AlignmentValueProperty, (object)value);
		}
	}

	public TextAlignmentPropertyEditor()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		InitializeComponent();
		_enumEditor.EnumType = typeof(SilverlightTextAlignment);
		Binding val = new Binding("AlignmentValue");
		val.Source = this;
		val.Mode = (BindingMode)3;
		val.Converter = (IValueConverter)(object)new TextAlignmentConverter();
		((FrameworkElement)_enumEditor).SetBinding(EnumEditor.EnumValueProperty, val);
	}

}
