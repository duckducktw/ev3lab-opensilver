using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.Data.ColorDataScale")]
public class ColorScaleModelElement : XamlElement
{
	private XamlElement _selectedMarker;

	private ColorDataScale _colorScale;

	private ColorScaleMarkerCollection _markers;

	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			foreach (PropertyEntry entry in GetBaseProperties())
			{
				if (_colorScale != null)
				{
					if (string.Compare(entry.PropertyName, "Markers") == 0)
					{
						yield return new CollectionPropertyEntry(_colorScale.Markers, "ColorScale", "Markers", "Graph");
					}
					else
					{
						yield return entry;
					}
				}
				else
				{
					yield return entry;
				}
			}
		}
	}

	public XamlElement SelectedMarker
	{
		get
		{
			if (_selectedMarker == null)
			{
				ListModelElement listModelElement = GetReferenceProperty(new PropertyIdentifier("Markers"), createIfNotExists: true) as ListModelElement;
				if (listModelElement.Count > 0)
				{
					_selectedMarker = listModelElement[0];
				}
			}
			return _selectedMarker;
		}
		set
		{
			if (!object.ReferenceEquals(value, _selectedMarker))
			{
				_selectedMarker = value;
				OnPropertyChanged("SelectedMarker");
			}
		}
	}

	protected override void OnViewAdded(ProxiedElementEntry entry)
	{
		base.OnViewAdded(entry);
		_colorScale = entry.ProxiedElement as ColorDataScale;
	}

	public IEnumerable<PropertyEntry> GetBaseProperties()
	{
		return base.Properties;
	}

	public override void SetPropertyValue(PropertyEntry prop, object val)
	{
		if (string.Compare(prop.PropertyName, "Markers", StringComparison.CurrentCulture) == 0)
		{
			SetMarkers(val as ColorScaleMarkerCollection, undoCall: false);
		}
		else
		{
			base.SetPropertyValue(prop, val);
		}
	}

	private void SetMarkers(ColorScaleMarkerCollection markers, bool undoCall)
	{
		if (undoCall)
		{
			return;
		}
		_markers = new ColorScaleMarkerCollection();
		_markers.AddRange(_colorScale.Markers);
		ColorScaleMarker item = _markers.FirstOrDefault((ColorScaleMarker p) => !markers.Contains(p));
		ColorScaleMarker colorScaleMarker = markers.FirstOrDefault((ColorScaleMarker p) => !_markers.Contains(p));
		int num = _colorScale.Markers.Count;
		ListModelElement listModelElement = GetReferenceProperty(new PropertyIdentifier("Markers"), createIfNotExists: true) as ListModelElement;
		if (listModelElement.ContainsObject(item))
		{
			num = listModelElement.IndexOfObject(item);
			listModelElement.RemoveObject(item);
			if (num > 0)
			{
				SelectedMarker = listModelElement[num - 1];
			}
			else
			{
				SelectedMarker = listModelElement[0];
			}
		}
		if (colorScaleMarker != null)
		{
			listModelElement.InsertObject(num, colorScaleMarker);
		}
		TransactionRecruiter.EnlistPropertyItem(this, "Markers", _markers, markers, (ColorScaleMarkerCollection t, TransactionItemCallbackReason _) =>
		{
			SetMarkers(t, undoCall: true);
		}, TransactionHints.None);
	}
}
