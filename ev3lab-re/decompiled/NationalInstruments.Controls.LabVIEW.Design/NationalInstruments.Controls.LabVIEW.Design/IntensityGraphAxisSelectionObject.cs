using System.ComponentModel;
using System.Windows.Input;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class IntensityGraphAxisSelectionObject : INotifyPropertyChanged
{
	private IntensityGraphAxisDataModel _selectedAxis;

	private XamlElement _graphModel;

	private XamlElement _xAxisModel;

	private XamlElement _yAxisModel;

	private static PropertyIdentifier _hAxisPropIdentifier = new PropertyIdentifier("HorizontalAxis");

	private static PropertyIdentifier _vAxisPropIdentifier = new PropertyIdentifier("VerticalAxis");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private SimpleCommand _swapCommand;

	public IntensityGraphAxisDataModel SelectedAxis
	{
		get
		{
			return _selectedAxis;
		}
		set
		{
			_selectedAxis = value;
			RaisePropertyChanged("SelectedAxis");
		}
	}

	public ICommand SwapCommand
	{
		get
		{
			if (_swapCommand == null)
			{
				_swapCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					SwapAxisLocation();
				});
			}
			return _swapCommand;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public IntensityGraphAxisSelectionObject(XamlElement graphModel)
	{
		_graphModel = graphModel;
		_xAxisModel = _graphModel.GetReferenceProperty(_hAxisPropIdentifier, createIfNotExists: true);
		_yAxisModel = _graphModel.GetReferenceProperty(_vAxisPropIdentifier, createIfNotExists: true);
		SelectedAxis = new IntensityGraphAxisDataModel(_xAxisModel);
	}

	public void SelectAxis(AxisSelection axis)
	{
		switch (axis)
		{
		case AxisSelection.XAxis:
			SelectedAxis = new IntensityGraphAxisDataModel(_xAxisModel);
			break;
		case AxisSelection.YAxis:
			SelectedAxis = new IntensityGraphAxisDataModel(_yAxisModel);
			break;
		}
	}

	private void SwapAxisLocation()
	{
		XamlElement model = SelectedAxis.Model;
		DoubleAxis doubleAxis = model.ProxiedObject as DoubleAxis;
		using IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("Begin transaction for changing axis location", TransactionPurpose.User);
		if (doubleAxis.Location == RelativeLocation.Far)
		{
			model.SetValueProperty(_locationPropIdentifier, RelativeLocation.Near);
		}
		else
		{
			model.SetValueProperty(_locationPropIdentifier, RelativeLocation.Far);
		}
		activeTransaction.Commit();
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
