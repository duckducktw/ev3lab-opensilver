using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class PanelEventTable
{
	private Dictionary<PanelEventTableKey, List<PanelEventTableEntry>> _table;

	public Dictionary<PanelEventTableKey, List<PanelEventTableEntry>>.KeyCollection Keys => _table.Keys;

	public PanelEventTable(Panel root)
	{
		_table = new Dictionary<PanelEventTableKey, List<PanelEventTableEntry>>();
		Collection<UIElement> collection = new Collection<UIElement>();
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)root.Children)
		{
			collection.Add(item);
		}
		PopulateTable(collection);
	}

	private void PopulateTableFromElement(FrameworkElement f, EventContainer ec)
	{
		IEnumerator<EventInfo> enumerator = ec.Events.GetEnumerator();
		while (enumerator.MoveNext())
		{
			EventInfo current = enumerator.Current;
			PanelEventTableKey key = new PanelEventTableKey(f.Name, current.EventType);
			PanelEventTableEntry item = new PanelEventTableEntry(f.Name, current.EventData, current.EventType, current.EventActionType, current.EventAnimationActionInfo, current.EventSetPropertyActionInfo, current.EventScriptActionInfo);
			if (_table.ContainsKey(key))
			{
				List<PanelEventTableEntry> list = _table[key];
				list.Add(item);
			}
			else
			{
				List<PanelEventTableEntry> list2 = new List<PanelEventTableEntry>();
				list2.Add(item);
				_table.Add(key, list2);
			}
		}
	}

	private void PopulateTable(IEnumerable<UIElement> Children)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		foreach (FrameworkElement Child in Children)
		{
			FrameworkElement val = Child;
			if (((DependencyObject)val).GetValue(EventProperties.EventsProperty) is EventContainer ec)
			{
				PopulateTableFromElement(val, ec);
			}
			Panel val2 = (Panel)(object)((val is Panel) ? val : null);
			if (val2 != null)
			{
				Collection<UIElement> collection = new Collection<UIElement>();
				foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)val2.Children)
				{
					collection.Add(item);
				}
				PopulateTable(collection);
			}
			ContentControl val3 = (ContentControl)(object)((val is ContentControl) ? val : null);
			if (val3 != null && val3.Content is UIElement)
			{
				Collection<UIElement> collection2 = new Collection<UIElement>();
				collection2.Add((UIElement)val3.Content);
				PopulateTable(collection2);
			}
			Viewbox val4 = (Viewbox)(object)((val is Viewbox) ? val : null);
			if (val4 != null && val4.Child != null)
			{
				Collection<UIElement> collection3 = new Collection<UIElement>();
				collection3.Add(val4.Child);
				PopulateTable(collection3);
			}
			ItemsControl val5 = (ItemsControl)(object)((val is ItemsControl) ? val : null);
			if (val5 != null && ((PresentationFrameworkCollection<object>)(object)val5.Items).Count > 0)
			{
				Collection<UIElement> collection4 = new Collection<UIElement>();
				collection4.AddRange(((IEnumerable)val5.Items).Cast<UIElement>());
				PopulateTable(collection4);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<PanelEventTableEntry> GetEventInfo(string controlName, EventInfoEventType eventType)
	{
		PanelEventTableKey key = new PanelEventTableKey(controlName, eventType);
		if (_table.ContainsKey(key))
		{
			return _table[key];
		}
		return new List<PanelEventTableEntry>();
	}
}
