using System.Collections.ObjectModel;
using NationalInstruments.X3.DataLogExperiment.ViewModels;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class DataTableDataSet
{
	public DatalogDataSetViewModel ViewModel { get; set; }

	public ObservableCollection<DataPointViewModel> Points { get; set; }

	public DataTableDataSet()
	{
		Points = new ObservableCollection<DataPointViewModel>();
	}
}
