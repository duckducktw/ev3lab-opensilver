using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class CursorViewModel : XamlElementViewModel, IWeakEventListener
{
	private GraphCursorsViewModel _graphCusorsVM;

	private static PropertyIdentifier _targetSizePropIdentifier = new PropertyIdentifier("TargetSize");

	private static PropertyIdentifier _snapToDataPropIdentifier = new PropertyIdentifier("SnapToData");

	private static PropertyIdentifier _allowablePlotsPropIdentifier = new PropertyIdentifier("AllowablePlots");

	private static PropertyIdentifier _horizontalCrosshairLengthPropIdentifier = new PropertyIdentifier("HorizontalCrosshairLength");

	private static PropertyIdentifier _verticalCrosshairLengthPropIdentifier = new PropertyIdentifier("VerticalCrosshairLength");

	private static PropertyIdentifier _targetBrushPropIdentifier = new PropertyIdentifier("TargetBrush");

	private static PropertyIdentifier _crosshairBrushPropIdentifier = new PropertyIdentifier("CrosshairBrush");

	private static PropertyIdentifier _foregroundPropIdentifier = new PropertyIdentifier("Foreground");

	private static PropertyIdentifier _backgroundPropIdentifier = new PropertyIdentifier("Background");

	private static PropertyIdentifier _crosshairThicknessPropIdentifier = new PropertyIdentifier("CrosshairThickness");

	private static PropertyIdentifier _crosshairDashArrayPropIdentifier = new PropertyIdentifier("CrosshairDashArray");

	private static PropertyIdentifier _labelPropIdentifier = new PropertyIdentifier("Label");

	private static PropertyIdentifier _geometryPropIdentifier = new PropertyIdentifier("Geometry");

	private CursorViewModelCollection _owningCollection;

	private SimpleCommand _cursorStyleCommand;

	private CursorViewModelCollection OwningCollection => _owningCollection;

	public object Label
	{
		get
		{
			return Model.GetValueProperty(_labelPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing cursor label", TransactionPurpose.User);
			Model.SetValueProperty(_labelPropIdentifier, value);
			RaisePropertyChanged("Label");
			activeTransaction.Commit();
		}
	}

	public Size TargetSize
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (Size)Model.GetValueProperty(_targetSizePropIdentifier);
		}
		set
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing cursor target size", TransactionPurpose.User);
			Model.SetValueProperty(_targetSizePropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public Brush TargetBrush
	{
		get
		{
			object valueProperty = Model.GetValueProperty(_targetBrushPropIdentifier);
			return (Brush)((valueProperty is Brush) ? valueProperty : null);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing cursor target brush color", TransactionPurpose.User);
			Model.SetValueProperty(_targetBrushPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public Brush CrosshairBrush
	{
		get
		{
			object valueProperty = Model.GetValueProperty(_crosshairBrushPropIdentifier);
			return (Brush)((valueProperty is Brush) ? valueProperty : null);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing crosshair color", TransactionPurpose.User);
			Model.SetValueProperty(_crosshairBrushPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public double CrosshairThickness
	{
		get
		{
			return (double)Model.GetValueProperty(_crosshairThicknessPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing crosshair thickness", TransactionPurpose.User);
			Model.SetValueProperty(_crosshairThicknessPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public double HorizontalCrosshairLength
	{
		get
		{
			return (double)Model.GetValueProperty(_horizontalCrosshairLengthPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing horizontal crosshair length", TransactionPurpose.User);
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public double VerticalCrosshairLength
	{
		get
		{
			return (double)Model.GetValueProperty(_verticalCrosshairLengthPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing vertical crosshair length", TransactionPurpose.User);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public DoubleCollection CrosshairDashArray
	{
		get
		{
			object valueProperty = Model.GetValueProperty(_crosshairDashArrayPropIdentifier);
			return (DoubleCollection)((valueProperty is DoubleCollection) ? valueProperty : null);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing crosshair dash array", TransactionPurpose.User);
			Model.SetValueProperty(_crosshairDashArrayPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public bool SnapToData
	{
		get
		{
			return (bool)Model.GetValueProperty(_snapToDataPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing cursor snap behavior", TransactionPurpose.User);
			Model.SetValueProperty(_snapToDataPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public PlotsToSearch AllowablePlots
	{
		get
		{
			return (PlotsToSearch)Model.GetValueProperty(_allowablePlotsPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing cursor target plot", TransactionPurpose.User);
			Model.SetValueProperty(_allowablePlotsPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public Brush Foreground
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			return (Brush)Model.GetValueProperty(_foregroundPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing cursor label foreground", TransactionPurpose.User);
			Model.SetValueProperty(_foregroundPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public Brush Background
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			return (Brush)Model.GetValueProperty(_backgroundPropIdentifier);
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing cursor label background", TransactionPurpose.User);
			Model.SetValueProperty(_backgroundPropIdentifier, value);
			activeTransaction.Commit();
		}
	}

	public ICommand CursorStyleCommand
	{
		get
		{
			if (_cursorStyleCommand == null)
			{
				_cursorStyleCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					SetCursorStyle((string)c);
				});
			}
			return _cursorStyleCommand;
		}
	}

	public CursorViewModel(CursorViewModelCollection owner, XamlElement element)
		: base(element)
	{
		_owningCollection = owner;
		_graphCusorsVM = _owningCollection.Owner as GraphCursorsViewModel;
		element.Verify((object)element.ReflectedType == typeof(Cursor), ExceptionGenerator.Argument, "element");
		PropertyChangedEventManager.RemoveListener(element, this, string.Empty);
		PropertyChangedEventManager.AddListener(element, this, string.Empty);
	}

	protected override void RegisterForModelChanges()
	{
		base.RegisterForModelChanges();
	}

	private void SetCursorStyle(string style)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing cursor mode", TransactionPurpose.User);
		switch (style)
		{
		case "None":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 0.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 0.0);
			break;
		case "ShortVertical":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 0.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 10.0);
			break;
		case "LongVertical":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 0.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 5000.0);
			break;
		case "ShortHorizontal":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 10.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 0.0);
			break;
		case "ShortVerticalShortHorizontal":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 10.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 10.0);
			break;
		case "LongVerticalShortHorizontal":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 10.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 5000.0);
			break;
		case "LongHorizontal":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 5000.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 0.0);
			break;
		case "ShortVerticalLongHorizontal":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 5000.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 10.0);
			break;
		case "LongVerticalLongHorizontal":
			Model.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, 5000.0);
			Model.SetValueProperty(_verticalCrosshairLengthPropIdentifier, 5000.0);
			break;
		}
		activeTransaction.Commit();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "TargetFill")
			{
				RaisePropertyChanged("TargetFill");
			}
			else if (e2.PropertyName == "TargetSize")
			{
				RaisePropertyChanged("TargetSize");
			}
			else if (e2.PropertyName == "LineStroke")
			{
				RaisePropertyChanged("LineStroke");
			}
			else if (e2.PropertyName == "StrokeDashArray")
			{
				RaisePropertyChanged("LineStyle");
			}
			else if (e2.PropertyName == "StrokeThickness")
			{
				RaisePropertyChanged("LineWidth");
			}
			else if (e2.PropertyName == "Mode")
			{
				RaisePropertyChanged("Mode");
			}
			else if (e2.PropertyName == "Name")
			{
				RaisePropertyChanged("Name");
			}
			result = true;
		}
		return result;
	}
}
