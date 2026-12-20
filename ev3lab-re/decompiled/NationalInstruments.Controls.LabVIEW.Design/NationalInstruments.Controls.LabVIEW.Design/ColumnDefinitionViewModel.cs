using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class ColumnDefinitionViewModel : XamlElementViewModel, IWeakEventListener
{
	private double _actualWidth;

	private static readonly PropertyIdentifier _widthIdentifier = new PropertyIdentifier("Width");

	private static readonly PropertyIdentifier _minWidthIdentifier = new PropertyIdentifier("MinWidth");

	private static readonly PropertyIdentifier _maxWidthIdentifier = new PropertyIdentifier("MaxWidth");

	private static readonly PropertyIdentifier _actualWidthIdentifer = new PropertyIdentifier("ActualWidth");

	private ColumnDefintionViewModelCollection _owningCollection;

	private ColumnDefintionViewModelCollection OwningCollection => _owningCollection;

	public GridLength Width
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (GridLength)Model.GetValueProperty(_widthIdentifier);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			if (Width != value)
			{
				XamlElementViewModelCollection owningCollection = OwningCollection;
				int num = OwningCollection.IndexOf(this);
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing grid length", TransactionPurpose.User))
				{
					owningCollection.Remove(this);
					ColumnDefinition val = new ColumnDefinition();
					val.MinWidth = MinWidth;
					val.MaxWidth = MaxWidth;
					val.Width = value;
					owningCollection.Insert(num, val);
					activeTransaction.Commit();
				}
				owningCollection.Owner.SelectedIndex = num;
			}
		}
	}

	public GridUnitType WidthUnit
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			GridLength width = Width;
			return width.GridUnitType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (WidthUnit != value)
			{
				GridLength width = new GridLength(WidthValue, value);
				Width = width;
			}
		}
	}

	public double WidthValue
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			GridLength width = Width;
			return width.Value;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (WidthValue != value)
			{
				GridLength width = new GridLength(value, WidthUnit);
				Width = width;
			}
		}
	}

	public double ActualWidth => _actualWidth;

	public double MinWidth
	{
		get
		{
			return (double)Model.GetValueProperty(_minWidthIdentifier);
		}
		set
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			if (MinWidth != value)
			{
				XamlElementViewModelCollection owningCollection = OwningCollection;
				int num = OwningCollection.IndexOf(this);
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing grid length", TransactionPurpose.User))
				{
					owningCollection.Remove(this);
					ColumnDefinition val = new ColumnDefinition();
					val.MinWidth = value;
					val.MaxWidth = MaxWidth;
					val.Width = Width;
					owningCollection.Insert(num, val);
					activeTransaction.Commit();
				}
				owningCollection.Owner.SelectedIndex = num;
			}
		}
	}

	public double MaxWidth
	{
		get
		{
			return (double)Model.GetValueProperty(_maxWidthIdentifier);
		}
		set
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			if (MaxWidth != value)
			{
				XamlElementViewModelCollection owningCollection = OwningCollection;
				int num = OwningCollection.IndexOf(this);
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing grid length", TransactionPurpose.User))
				{
					owningCollection.Remove(this);
					ColumnDefinition val = new ColumnDefinition();
					val.MinWidth = MinWidth;
					val.MaxWidth = value;
					val.Width = Width;
					owningCollection.Insert(num, val);
					activeTransaction.Commit();
				}
				owningCollection.Owner.SelectedIndex = num;
			}
		}
	}

	public ColumnDefinitionViewModel(ColumnDefintionViewModelCollection owner, XamlElement element)
		: base(element)
	{
		_owningCollection = owner;
		element.Verify((object)element.ReflectedType == typeof(ColumnDefinition), ExceptionGenerator.Argument, "element");
		ComputeActualWidth();
	}

	protected override void RegisterForModelChanges()
	{
		base.RegisterForModelChanges();
		PropertyChangedEventManager.AddListener(Model, this, string.Empty);
	}

	private void ComputeActualWidth()
	{
		_actualWidth = (double)Model.GetValueProperty(_actualWidthIdentifer);
		if (double.IsPositiveInfinity(_actualWidth))
		{
			_actualWidth = 0.0;
		}
	}

	public void InvalidateActualWidth()
	{
		ComputeActualWidth();
		RaisePropertyChanged("ActualWidth");
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			switch (e2.PropertyName)
			{
			case "Width":
				RaisePropertyChanged("Width");
				RaisePropertyChanged("WidthUnit");
				RaisePropertyChanged("WidthValue");
				break;
			case "MaxWidth":
			case "MinWidth":
				RaisePropertyChanged(e2.PropertyName);
				break;
			}
			return true;
		}
		return false;
	}
}
