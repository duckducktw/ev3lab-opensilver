using System.Windows;
using System.Windows.Input;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class ArrayAdornerViewModel : ViewModelBase
{
	private ICommand _addDimension;

	private ICommand _removeDimension;

	private WeakPropertyChangedListener _listener;

	private ArrayViewerProxy _arrayModel;

	public ICommand AddDimensionCommand
	{
		get
		{
			if (_addDimension == null)
			{
				_addDimension = new RelayCommand((object _) =>
				{
					AddDimension();
				});
			}
			return _addDimension;
		}
	}

	public ICommand RemoveDimensionCommand
	{
		get
		{
			if (_removeDimension == null)
			{
				_removeDimension = new RelayCommand((object _) =>
				{
					RemoveDimension();
				}, (object _) => _arrayModel.NumDimensions > 1);
			}
			return _removeDimension;
		}
	}

	public ArrayAdornerViewModel(ArrayViewerProxy model)
	{
		_arrayModel = model;
		_listener = new WeakPropertyChangedListener(_arrayModel, "ArrayRank", OnArrayModelPropertyChanged);
	}

	private void OnArrayModelPropertyChanged(string propertyName)
	{
		CommandManager.InvalidateRequerySuggested();
	}

	private void AddDimension()
	{
		using IActiveTransaction activeTransaction = _arrayModel.TransactionManager.BeginTransaction("Add Dimension", TransactionPurpose.User);
		int numDimensions = _arrayModel.NumDimensions;
		_arrayModel.NumDimensions = numDimensions + 1;
		activeTransaction.Commit();
	}

	private void RemoveDimension()
	{
		using IActiveTransaction activeTransaction = _arrayModel.TransactionManager.BeginTransaction("Remove Dimension", TransactionPurpose.User);
		int numDimensions = _arrayModel.NumDimensions;
		_arrayModel.NumDimensions = numDimensions - 1;
		activeTransaction.Commit();
	}
}
