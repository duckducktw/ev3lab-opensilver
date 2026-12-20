using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class DatalogSensorViewModel : BlockNodeViewModel
{
	public const string AllowDeletePropertyName = "AllowDelete";

	public const string ShowAddPropertyName = "ShowAdd";

	public const string IsFirstSensorPropertyName = "IsFirstSensor";

	public const string IsLastSensorPropertyName = "IsLastSensor";

	public const string MainMarginPropertyName = "MainMargin";

	private bool _allowDelete;

	private bool _showAdd;

	private bool _isFirstSensor;

	private bool _isLastSensor;

	public BlockNodeViewModel Parent { get; set; }

	protected override string ModeSelectorRootCategoryName => BlockVariant.Datalogger.ToString();

	public bool AllowDelete
	{
		get
		{
			return _allowDelete;
		}
		set
		{
			if (value != _allowDelete)
			{
				_allowDelete = value;
				NotifyPropertyChanged("AllowDelete");
			}
		}
	}

	public bool ShowAdd
	{
		get
		{
			return _showAdd;
		}
		set
		{
			if (value != _showAdd)
			{
				_showAdd = value;
				NotifyPropertyChanged("ShowAdd");
			}
		}
	}

	public bool IsFirstSensor
	{
		get
		{
			return _isFirstSensor;
		}
		set
		{
			if (_isFirstSensor != value)
			{
				_isFirstSensor = value;
				NotifyPropertyChanged("IsFirstSensor");
			}
		}
	}

	public bool IsLastSensor
	{
		get
		{
			return _isLastSensor;
		}
		set
		{
			if (_isLastSensor != value)
			{
				_isLastSensor = value;
				NotifyPropertyChanged("IsLastSensor");
				NotifyPropertyChanged("MainMargin");
			}
		}
	}

	public Thickness MainMargin
	{
		get
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			if (!IsLastSensor)
			{
				return new Thickness(0.0, 0.0, 0.0, 0.0);
			}
			return new Thickness(0.0, 0.0, 6.0, 0.0);
		}
	}

	public DatalogSensorViewModel(MEFPerformanceCache mefPerformanceCache, Element element, BlockNodeViewModel parent)
		: base(mefPerformanceCache, element)
	{
		Parent = parent;
	}

	internal void DeleteSensor()
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Delete sensor", TransactionPurpose.User);
		Model.Delete();
		activeTransaction.Commit();
	}

	internal void AddSensor()
	{
		using IActiveTransaction activeTransaction = Parent.Model.TransactionManager.BeginTransaction("Add sensor", TransactionPurpose.User);
		ConfigurableMethodCall configurableMethodCall = ConfigurableMethodCall.Create<ConfigurableMethodCall>(Host);
		configurableMethodCall.Target = Model.Target;
		configurableMethodCall.FreshlyDroppedFromPalette = true;
		Parent.Model.SensorReadSubVIs.Add(configurableMethodCall);
		activeTransaction.Commit();
	}
}
