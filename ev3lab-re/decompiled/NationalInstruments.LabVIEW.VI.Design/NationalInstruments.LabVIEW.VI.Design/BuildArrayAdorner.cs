using System;
using System.Windows.Input;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class BuildArrayAdorner : UserControl
{

	public BuildArrayControl AdornedElement { get; set; }

	public BuildArray Model { get; private set; }

	private BuildArrayEditor Editor
	{
		get
		{
			return ((FrameworkElement)this).DataContext as BuildArrayEditor;
		}
		set
		{
			if (Editor != null)
			{
				((UIElement)(object)this).GetCommandBindings().Clear();
			}
			((FrameworkElement)this).DataContext = value;
			if (Editor != null)
			{
				Editor.AddCommandBindings((UIElement)(object)this);
			}
		}
	}

	public BuildArrayAdorner(BuildArray model, BuildArrayControl adornedElement)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		InitializeComponent();
		Model = model;
		AdornedElement = adornedElement;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor = new BuildArrayEditor(Model);
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Editor = null;
	}

	private void OnBuildArray(object sender, ActivateEventArgs e)
	{
		Editor.ConcatenateInputs = false;
	}

	private void OnConcatenateInputs(object sender, ActivateEventArgs e)
	{
		Editor.ConcatenateInputs = true;
	}

}
