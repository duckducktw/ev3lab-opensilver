using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal abstract class ScaleDivisionsPresenter : SingleParentRegionChild
{
	private readonly EdgeDefinition _parentDefinition;

	public EdgeDefinition Edge => _parentDefinition;

	protected ScalePresenter Presenter => ParentRegion.AssertTypeOrNull<ScalePresenter>(new string[0]);

	protected override string ParentDefinition => ((FrameworkElement)_parentDefinition).Name;

	protected ScaleDivisionsPresenter(string parentDefinition)
	{
		EdgeDefinition edgeDefinition = new EdgeDefinition();
		((FrameworkElement)edgeDefinition).Name = parentDefinition;
		_parentDefinition = edgeDefinition;
	}
}
internal abstract class ScaleDivisionsPresenter<TData>(string parentDefinition) : ScaleDivisionsPresenter(parentDefinition)
{
	private readonly NotifyingCollection<TData> _divisions = new NotifyingCollection<TData>();

	private readonly IList<TData> _visibleDivisions = new List<TData>();

	private IRangeDataMapper<TData> _privateBackingFieldForProperty_DataMapper;

	private RangeDivisionsMode _privateBackingFieldForProperty_Mode;

	public NotifyingCollection<TData> Divisions => _divisions;

	protected IList<TData> VisibleDivisions => _visibleDivisions;

	protected bool IsEditing { get; set; }

	protected IRangeDataMapper<TData> DataMapper
	{
		get
		{
			return _privateBackingFieldForProperty_DataMapper;
		}
		set
		{
			if (!EqualityComparer<IRangeDataMapper<TData>>.Default.Equals(_privateBackingFieldForProperty_DataMapper, value))
			{
				_privateBackingFieldForProperty_DataMapper = value;
			}
		}
	}

	protected RangeDivisionsMode Mode
	{
		get
		{
			return _privateBackingFieldForProperty_Mode;
		}
		set
		{
			if (!EqualityComparer<RangeDivisionsMode>.Default.Equals(_privateBackingFieldForProperty_Mode, value))
			{
				_privateBackingFieldForProperty_Mode = value;
			}
		}
	}

	protected void UpdateSettings(IRangeDataMapper<TData> dataMapper, RangeDivisionsMode mode)
	{
		DataMapper = dataMapper;
		Mode = mode;
	}

	protected override void InitializeElements(RegionChildLayoutInfo info)
	{
		if (!IsEditing)
		{
			Divisions.ReplaceAll(GetDivisions(info));
			VisibleDivisions.Clear();
			VisibleDivisions.AddRange(GetVisibleDivisions(Divisions));
		}
		UpdateVisuals(info, VisibleDivisions);
	}

	protected void UpdateVisuals(RegionChildLayoutInfo info, IList<TData> visibleDivisions)
	{
		int count = Math.Max(visibleDivisions.Count, info.Elements.Count);
		UpdateVisuals(info, visibleDivisions, count);
	}

	protected void UpdateVisuals(RegionChildLayoutInfo info, IList<TData> visibleDivisions, int count)
	{
		IList<RegionElement> elements = info.Elements;
		ScalePresenter presenter = Presenter;
		for (int i = 0; i < count; i++)
		{
			if (i < visibleDivisions.Count)
			{
				TData division = visibleDivisions[i];
				UIElement visual = ((i < elements.Count) ? elements[i].Element : null);
				UpdateVisual(i, division, presenter, ref visual);
				elements.UpdateItem(i, info.GenerateElement(visual));
			}
			else
			{
				RegionElement regionElement = elements[i];
				RegionElement regionElement2 = info.GenerateElement(regionElement.Element);
				regionElement2.Bounds.Visibility = RegionGeometryVisibility.Collapsed;
				elements[i] = regionElement2;
			}
		}
	}

	protected abstract IList<TData> GetDivisions(RegionChildLayoutInfo info);

	protected virtual IEnumerable<TData> GetVisibleDivisions(IEnumerable<TData> divisions)
	{
		return divisions.Where(DataMapper.Contains);
	}

	protected virtual void UpdateVisual(int index, TData division, ScalePresenter presenter, ref UIElement visual)
	{
		double value = DataMapper.Map(division);
		RegionPanel.SetRelativeHorizontalPosition(visual, value);
	}
}
