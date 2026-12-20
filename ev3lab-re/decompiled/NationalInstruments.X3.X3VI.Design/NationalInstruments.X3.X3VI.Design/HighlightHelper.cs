using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public class HighlightHelper : IWeakEventListener, IDisposable
{
	private DeviceModel _dev;

	private X3VIDiagramControl _diagram;

	private bool _disposed;

	public HighlightHelper(DeviceModel dev, X3VIDiagramControl diagram)
	{
		_dev = dev;
		_diagram = diagram;
		PropertyChangedEventManager.AddListener(_dev, this, string.Empty);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == _dev)
			{
				if (propertyName == "Running" && !_dev.Running && _dev.RunningVIDocument == _diagram.VIDocument)
				{
					StopHighlighting();
				}
				if (propertyName == "ExecutionHighlightInfo" && _dev.RunningVIDocument == _diagram.VIDocument)
				{
					RefreshHighlight();
				}
			}
		}
		return true;
	}

	private void RefreshHighlight()
	{
		Definition mainDefinition = _diagram.VIDocument.SourceFile.MainDefinition;
		Diagram blockDiagram = (mainDefinition as VirtualInstrument).BlockDiagram;
		string text = mainDefinition.Name.ToString();
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)_diagram);
		if (activeDesigner == null)
		{
			return;
		}
		X3VIBlockNodeView x3VIBlockNodeView = null;
		foreach (ExHighlightInfo item in _dev.ExecutionHighlightInfo)
		{
			if (item.VIName == text)
			{
				Connectable modelElement = null;
				try
				{
					modelElement = blockDiagram.GetConnectableWithPath(item.SymbolPath);
				}
				catch (ArgumentException)
				{
				}
				if (activeDesigner.TryGetVisualForModel(modelElement) is X3VIBlockNodeView x3VIBlockNodeView2)
				{
					x3VIBlockNodeView2.ViewModel.Executing = item.HasRunSinceLastQuery;
				}
			}
		}
	}

	private void StopHighlighting()
	{
		DesignerEditControl designer = _diagram.Designer;
		if (designer == null)
		{
			return;
		}
		foreach (DesignerItem modelVisual in designer.ModelVisuals)
		{
			if (modelVisual.ViewModel is BlockNodeViewModel blockNodeViewModel)
			{
				blockNodeViewModel.Executing = false;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				PropertyChangedEventManager.RemoveListener(_dev, this, string.Empty);
			}
		}
	}
}
