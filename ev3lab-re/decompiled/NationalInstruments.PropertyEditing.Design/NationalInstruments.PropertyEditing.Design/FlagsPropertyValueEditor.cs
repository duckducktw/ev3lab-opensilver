using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(ConditionalPropertyValueEditor))]
[SupportedPropertyType(typeof(Enum))]
public partial class FlagsPropertyValueEditor : ConditionalPropertyValueEditor
{

	public FlagsPropertyValueEditor()
	{
		InitializeComponent();
	}

	public override bool SupportsPropertyType(Type t)
	{
		if (!t.IsEnum)
		{
			return false;
		}
		if (!Attribute.IsDefined(t, typeof(FlagsAttribute)))
		{
			return false;
		}
		return true;
	}

}
