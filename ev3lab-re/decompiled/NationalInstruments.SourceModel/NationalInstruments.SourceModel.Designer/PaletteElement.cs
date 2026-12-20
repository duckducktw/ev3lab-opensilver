using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Designer;

public abstract class PaletteElement : INotifyPropertyChanged
{
	private bool _enabled;

	private string _imagePath;

	private string _display;

	private string _toolTip;

	private string _summary;

	private object _data;

	private bool _dirty;

	private string _uniqueID;

	private double _weight;

	private UIElement _statusControl;

	public virtual string Display
	{
		get
		{
			return _display;
		}
		set
		{
			_display = value;
			Notify("Display");
			if (string.IsNullOrEmpty(UniqueId))
			{
				UniqueId = Display;
			}
		}
	}

	public virtual string ImagePath
	{
		get
		{
			return _imagePath;
		}
		set
		{
			_imagePath = value;
			Notify("ImagePath");
		}
	}

	public virtual string ToolTip
	{
		get
		{
			if (string.IsNullOrEmpty(_toolTip))
			{
				return _display;
			}
			return _toolTip;
		}
		set
		{
			_toolTip = value;
			Notify("ToolTip");
		}
	}

	public virtual double Weight
	{
		get
		{
			return _weight;
		}
		set
		{
			_weight = value;
			if (Parent != null)
			{
				Parent.Elements.SortByWeightAscending();
			}
		}
	}

	public virtual string UniqueId
	{
		get
		{
			return _uniqueID;
		}
		internal set
		{
			_uniqueID = value;
			Notify("UniqueID");
		}
	}

	public virtual bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			_enabled = value;
			Notify("Enabled");
		}
	}

	public virtual bool Dirty
	{
		get
		{
			return _dirty;
		}
		internal set
		{
			_dirty = value;
		}
	}

	public virtual string Summary
	{
		get
		{
			return _summary;
		}
		set
		{
			_summary = value;
			Notify("Summary");
		}
	}

	public virtual UIElement StatusControl
	{
		get
		{
			return _statusControl;
		}
		set
		{
			_statusControl = value;
			Notify("StatusControl");
		}
	}

	public virtual PaletteElementCategory Parent { get; internal set; }

	public virtual object Data
	{
		get
		{
			return _data;
		}
		set
		{
			_data = value;
			Notify("Data");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	protected PaletteElement(string display, string image, string tooltip, string uniqueId, double weight)
	{
		Display = display;
		ImagePath = image;
		ToolTip = tooltip;
		UniqueId = uniqueId;
		Weight = weight;
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	protected PaletteElement()
	{
		Weight = 0.5;
	}

	internal virtual void SetWeight(string weight)
	{
		Weight = Convert.ToDouble(weight, CultureInfo.InvariantCulture);
	}

	protected void Notify(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
