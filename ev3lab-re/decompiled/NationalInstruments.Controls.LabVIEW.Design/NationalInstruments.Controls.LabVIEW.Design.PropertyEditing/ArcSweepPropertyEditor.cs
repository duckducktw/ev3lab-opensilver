using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public sealed partial class ArcSweepPropertyEditor : UserControl
{
	private PropertyIdentifierDataModel _arcSweepDataModel;

	public static readonly DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(ArcSweepPropertyEditor), new PropertyMetadata((PropertyChangedCallback)null));





	public string PropertyName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(PropertyNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PropertyNameProperty, (object)PropertyName);
		}
	}

	public ArcSweepPropertyEditor()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrEmpty(PropertyName))
		{
			PropertyEditor propertyEditor = VisualTreeWalker.FindAncestorOfType<PropertyEditor>((DependencyObject)(object)this);
			if (propertyEditor != null)
			{
				IEnumerable<XamlElement> models = propertyEditor.InspectedObjects.OfType<XamlElement>();
				_arcSweepDataModel = ArcSweepDataModel.GetCreator().AttemptToCreate(models, new PropertyIdentifier(PropertyName));
				((FrameworkElement)_angleStart).DataContext = _arcSweepDataModel;
				((FrameworkElement)_angleSweep).DataContext = _arcSweepDataModel;
			}
		}
	}

	[DebuggerNonUserCode]
	static ArcSweepPropertyEditor()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
