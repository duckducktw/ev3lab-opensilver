using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace NationalInstruments.Web.Projects;

public class QuotaData : INotifyPropertyChanged
{
	public const double MaxQuotaMB = 1024.0;

	public const long MaxQuotaBytes = 1073741824L;

	private bool _supportsIncrease;

	private double _availableQuotaMB;

	private double _usedQuotaMB;

	private double _totalQuotaMB;

	private double _usedQuotaPercentage;

	private bool _canIncreaseQuota;

	private string _quotaSummary;

	public double AvailableQuotaMB
	{
		get
		{
			return _availableQuotaMB;
		}
		set
		{
			_availableQuotaMB = value;
			NotifyPropertyChanged("AvailableQuotaMB");
			UpdateValues();
		}
	}

	public double UsedQuotaMB
	{
		get
		{
			return _usedQuotaMB;
		}
		set
		{
			_usedQuotaMB = value;
			NotifyPropertyChanged("UsedQuotaMB");
			UpdateValues();
		}
	}

	public double TotalQuotaMB
	{
		get
		{
			return _totalQuotaMB;
		}
		set
		{
			_totalQuotaMB = value;
			NotifyPropertyChanged("TotalQuotaMB");
			UpdateValues();
		}
	}

	public double UsedQuotaPercentage
	{
		get
		{
			return _usedQuotaPercentage;
		}
		set
		{
			_usedQuotaPercentage = value;
			NotifyPropertyChanged("UsedQuotaPercentage");
		}
	}

	public bool CanIncreaseQuota
	{
		get
		{
			return _canIncreaseQuota;
		}
		set
		{
			_canIncreaseQuota = value;
			NotifyPropertyChanged("CanIncreaseQuota");
		}
	}

	public string QuotaSummary
	{
		get
		{
			return _quotaSummary;
		}
		set
		{
			_quotaSummary = value;
			NotifyPropertyChanged("QuotaSummary");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public QuotaData(bool supportsIncrease)
	{
		_supportsIncrease = supportsIncrease;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void UpdateValues()
	{
		if (_totalQuotaMB != 0.0)
		{
			UsedQuotaPercentage = _usedQuotaMB * 100.0 / _totalQuotaMB;
		}
		else
		{
			UsedQuotaPercentage = 0.0;
		}
		CanIncreaseQuota = _totalQuotaMB < 1024.0 && _supportsIncrease;
		QuotaSummary = string.Format(CultureInfo.CurrentCulture, "{0:0.00}MB / {1:0.00}MB", new object[2] { UsedQuotaMB, TotalQuotaMB });
	}
}
