using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public class DataflowDiagramCanvas : RootDiagramCanvas
{
	public static bool DiagramSnapToGrid
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DataflowDiagramCanvas), "DiagramSnapToGrid", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DataflowDiagramCanvas), "DiagramSnapToGrid", value);
		}
	}

	public static bool DiagramSnapToObjects
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DataflowDiagramCanvas), "DiagramSnapToObjects", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DataflowDiagramCanvas), "DiagramSnapToObjects", value);
		}
	}

	public static bool DiagramShowGridlines
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DataflowDiagramCanvas), "DiagramShowGridlines", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DataflowDiagramCanvas), "DiagramShowGridlines", value);
		}
	}

	public static bool DiagramShowSnaplines
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DataflowDiagramCanvas), "DiagramShowSnaplines", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DataflowDiagramCanvas), "DiagramShowSnaplines", value);
		}
	}

	public static bool DiagramShowAdorners
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DataflowDiagramCanvas), "DiagramShowAdorners", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DataflowDiagramCanvas), "DiagramShowAdorners", value);
		}
	}

	public DataflowDiagramCanvas()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		DesignerSurfaceProperties.SetCanSnapToGrid((DependencyObject)(object)this, canSnap: true);
		DesignerSurfaceProperties.SetCanSnapToObjects((DependencyObject)(object)this, canSnap: true);
		DesignerSurfaceProperties.SetSnapToGrid((DependencyObject)(object)this, DiagramSnapToGrid);
		DesignerSurfaceProperties.SetSnapToObjects((DependencyObject)(object)this, DiagramSnapToObjects);
		DesignerSurfaceProperties.SetShowGridlines((DependencyObject)(object)this, DiagramShowGridlines);
		DesignerSurfaceProperties.SetShowSnaplines((DependencyObject)(object)this, DiagramShowSnaplines);
		DesignerSurfaceProperties.SetSnapToGridSize((DependencyObject)(object)this, new Size(7.0, 7.0));
		DesignerSurfaceProperties.SetGridlineSpacing((DependencyObject)(object)this, new Size(28.0, 28.0));
		DesignerSurfaceProperties.SetShowControlAdorners((DependencyObject)(object)this, DiagramShowAdorners);
		PlatformInit();
	}

	private void PlatformInit()
	{
	}
}
