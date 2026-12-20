using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class RowDefinitionViewModel : XamlElementViewModel, IWeakEventListener
{
	private double _actualHeight;

	private static readonly PropertyIdentifier _heightIdentifier = new PropertyIdentifier("Height");

	private static readonly PropertyIdentifier _minHeightIdentifier = new PropertyIdentifier("MinHeight");

	private static readonly PropertyIdentifier _maxHeightIdentifier = new PropertyIdentifier("MaxHeight");

	private static readonly PropertyIdentifier _actualHeightIdentifier = new PropertyIdentifier("ActualHeight");

	private RowDefintionViewModelCollection _owningCollection;

	private RowDefintionViewModelCollection OwningCollection => _owningCollection;

	public GridLength Height
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (GridLength)Model.GetValueProperty(_heightIdentifier);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			if (Height != value)
			{
				XamlElementViewModelCollection owningCollection = OwningCollection;
				int num = OwningCollection.IndexOf(this);
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing grid length", TransactionPurpose.User))
				{
					owningCollection.Remove(this);
					RowDefinition val = new RowDefinition();
					val.MinHeight = MinHeight;
					val.MaxHeight = MaxHeight;
					val.Height = value;
					owningCollection.Insert(num, val);
					activeTransaction.Commit();
				}
				owningCollection.Owner.SelectedIndex = num;
			}
		}
	}

	public GridUnitType HeightUnit
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			GridLength height = Height;
			return height.GridUnitType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (HeightUnit != value)
			{
				GridLength height = new GridLength(HeightValue, value);
				Height = height;
			}
		}
	}

	public double HeightValue
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			GridLength height = Height;
			return height.Value;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (HeightValue != value)
			{
				GridLength height = new GridLength(value, HeightUnit);
				Height = height;
			}
		}
	}

	public double MinHeight
	{
		get
		{
			return (double)Model.GetValueProperty(_minHeightIdentifier);
		}
		set
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			if (MinHeight != value)
			{
				XamlElementViewModelCollection owningCollection = OwningCollection;
				int num = OwningCollection.IndexOf(this);
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing min length", TransactionPurpose.User))
				{
					owningCollection.Remove(this);
					RowDefinition val = new RowDefinition();
					val.MinHeight = value;
					val.MaxHeight = MaxHeight;
					val.Height = Height;
					owningCollection.Insert(num, val);
					activeTransaction.Commit();
				}
				owningCollection.Owner.SelectedIndex = num;
			}
		}
	}

	public double MaxHeight
	{
		get
		{
			return (double)Model.GetValueProperty(_maxHeightIdentifier);
		}
		set
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			if (MaxHeight != value)
			{
				XamlElementViewModelCollection owningCollection = OwningCollection;
				int num = OwningCollection.IndexOf(this);
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing max length", TransactionPurpose.User))
				{
					owningCollection.Remove(this);
					RowDefinition val = new RowDefinition();
					val.MinHeight = MinHeight;
					val.MaxHeight = value;
					val.Height = Height;
					owningCollection.Insert(num, val);
					activeTransaction.Commit();
				}
				owningCollection.Owner.SelectedIndex = num;
			}
		}
	}

	public double ActualHeight => _actualHeight;

	public RowDefinitionViewModel(RowDefintionViewModelCollection owner, XamlElement element)
		: base(element)
	{
		_owningCollection = owner;
		element.Verify((object)element.ReflectedType == typeof(RowDefinition), ExceptionGenerator.Argument, "element");
		ComputeActualHeight();
	}

	protected override void RegisterForModelChanges()
	{
		base.RegisterForModelChanges();
		PropertyChangedEventManager.AddListener(Model, this, string.Empty);
	}

	private void ComputeActualHeight()
	{
		_actualHeight = (double)Model.GetValueProperty(_actualHeightIdentifier);
		if (double.IsPositiveInfinity(_actualHeight))
		{
			_actualHeight = 0.0;
		}
	}

	public void InvalidateActualHeight()
	{
		ComputeActualHeight();
		RaisePropertyChanged("ActualHeight");
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			switch (e2.PropertyName)
			{
			case "Height":
				RaisePropertyChanged("Height");
				RaisePropertyChanged("HeightValue");
				RaisePropertyChanged("HeightUnit");
				break;
			case "MaxHeight":
			case "MinHeight":
				RaisePropertyChanged(e2.PropertyName);
				break;
			}
			return true;
		}
		return false;
	}
}
