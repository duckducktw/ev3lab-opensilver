using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

public abstract class PropertyEntry : INotifyPropertyChanged, INotifyFilterStatus, IEquatable<PropertyEntry>, IPropertyFilterTarget
{
	private bool _matchesFilter;

	public abstract string DisplayName { get; }

	public abstract string PropertyName { get; }

	public abstract Type PropertyType { get; }

	public abstract string CategoryName { get; }

	public virtual PropertyValueEditor PropertyValueEditor { get; set; }

	public abstract EditorBrowsableState Browsable { get; }

	public abstract bool IsReadOnly { get; }

	public bool MatchesFilter
	{
		get
		{
			return _matchesFilter;
		}
		protected set
		{
			if (_matchesFilter != value)
			{
				_matchesFilter = value;
				NotifyPropertyChanged("MatchesFilter");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler StatusChanged;

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public virtual bool Equals(PropertyEntry that)
	{
		if (that == null)
		{
			return false;
		}
		if ((object)GetType() != that.GetType())
		{
			return false;
		}
		if (PropertyName == that.PropertyName && (object)PropertyType == that.PropertyType)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return PropertyName.GetHashCode() ^ PropertyType.FullName.GetHashCode();
	}

	protected void NotifyPropertyChanged(string info)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(info));
		}
	}

	public virtual void ApplyFilter(IPropertyFilter filter)
	{
		bool flag = filter.Match(this);
		if (flag != _matchesFilter)
		{
			MatchesFilter = flag;
			NotifyStatusChanged();
		}
	}

	public void NotifyStatusChanged()
	{
		if (StatusChanged != null)
		{
			StatusChanged(this, new EventArgs());
		}
	}
}
