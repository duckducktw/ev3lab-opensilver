using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Documents;

namespace NationalInstruments.SourceModel.Designer;

public class AdornerManager
{
	private class ElementAdorners : Dictionary<FrameworkElement, List<KeyValuePair<object, Adorner>>>
	{
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		internal IEnumerable<KeyValuePair<object, Adorner>> AllAdorners()
		{
			return Values.SelectMany((List<KeyValuePair<object, Adorner>> x, int y) => x);
		}
	}

	private readonly ElementAdorners _activeAdorners;

	private Collection<Adorner> _hiddenAdorners;

	private Collection<object> _adornerHiders;

	public static readonly AdornerManager EmptyManager = new AdornerManager();

	internal AdornerManager()
	{
		_activeAdorners = new ElementAdorners();
		_adornerHiders = new Collection<object>();
	}

	public static AdornerManager GetAdornerManager(DependencyObject source)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner(source);
		if (designer != null)
		{
			return designer.AdornerManager;
		}
		return EmptyManager;
	}

	public void HideAllAdorners(object requestor, Adorner except)
	{
		HideAllAdornersInternal(requestor, except, null);
	}

	public void HideAllAdornersExceptType(object requestor, Type exceptType)
	{
		HideAllAdornersInternal(requestor, null, exceptType);
	}

	[Todo("jason case", "If _hiddenAdorners != null, early return. This seems to assume everytime a hide is called, the same items will be hidden. The test MultiHideRestoreAdorners_MixedHideCornerCase validates this current behavior. If the behavior changes, the test will need to be updated.")]
	private void HideAllAdornersInternal(object requestor, Adorner except, Type exceptType)
	{
		_adornerHiders.Add(requestor);
		if (_hiddenAdorners != null)
		{
			return;
		}
		_hiddenAdorners = new Collection<Adorner>();
		foreach (KeyValuePair<FrameworkElement, List<KeyValuePair<object, Adorner>>> activeAdorner in _activeAdorners)
		{
			FrameworkElement key = activeAdorner.Key;
			AdornerLayer adornerLayer = GetAdornerLayer(key);
			if (adornerLayer == null)
			{
				continue;
			}
			foreach (KeyValuePair<object, Adorner> item in activeAdorner.Value)
			{
				Adorner value = item.Value;
				bool flag = true;
				if (value == except || ((object)exceptType != null && exceptType.IsAssignableFrom(((object)value).GetType())))
				{
					flag = false;
				}
				if (flag)
				{
					_hiddenAdorners.Add(value);
					((UIElement)value).Visibility = (Visibility)1;
				}
			}
		}
	}

	public void RestoreHiddenAdorners(object requestor)
	{
		if (!_adornerHiders.Contains(requestor))
		{
			return;
		}
		_adornerHiders.Remove(requestor);
		if (_adornerHiders.Count != 0 || _hiddenAdorners == null)
		{
			return;
		}
		foreach (Adorner hiddenAdorner in _hiddenAdorners)
		{
			((UIElement)hiddenAdorner).Visibility = (Visibility)0;
		}
		_hiddenAdorners = null;
	}

	public void AddActiveAdorner(object owner, FrameworkElement child, Adorner adorner)
	{
		if (!Enumerable.Contains(_activeAdorners.Keys, child))
		{
			_activeAdorners[child] = new List<KeyValuePair<object, Adorner>>();
		}
		AdornerLayer adornerLayer = GetAdornerLayer(child);
		if (adornerLayer != null)
		{
			adornerLayer.Add(adorner);
			_activeAdorners[child].Add(new KeyValuePair<object, Adorner>(owner, adorner));
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "I like this design")]
	public T GetElementAdorner<T>(object owner, FrameworkElement child) where T : class
	{
		if (child != null && _activeAdorners.ContainsKey(child))
		{
			foreach (KeyValuePair<object, Adorner> item in _activeAdorners[child])
			{
				if (item.Key == owner && item.Value is T)
				{
					return item.Value as T;
				}
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "I like this design")]
	public T GetAdorner<T>(object owner) where T : Adorner
	{
		foreach (List<KeyValuePair<object, Adorner>> value in _activeAdorners.Values)
		{
			foreach (KeyValuePair<object, Adorner> item in value)
			{
				if (item.Key == owner && item.Value is T)
				{
					return (T)item.Value;
				}
			}
		}
		return null;
	}

	public IEnumerable<Adorner> GetAdorners(object owner)
	{
		List<Adorner> list = new List<Adorner>();
		foreach (List<KeyValuePair<object, Adorner>> value in _activeAdorners.Values)
		{
			foreach (KeyValuePair<object, Adorner> item in value)
			{
				if (item.Key == owner)
				{
					list.Add(item.Value);
				}
			}
		}
		return list;
	}

	public void RemoveAdorner(object owner, Adorner adorner)
	{
		if (adorner != null)
		{
			UIElement adornedElement = adorner.AdornedElement;
			RemoveAdorner(owner, (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), adorner);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "owner", Justification = "TODO")]
	public void RemoveAdorner(object owner, FrameworkElement child, Adorner adorner)
	{
		if (child == null || adorner == null)
		{
			return;
		}
		if (_activeAdorners.ContainsKey(child))
		{
			List<KeyValuePair<object, Adorner>> list = _activeAdorners[child];
			if (list != null && list.Count > 0)
			{
				foreach (KeyValuePair<object, Adorner> item in list)
				{
					if (item.Value == adorner)
					{
						list.Remove(item);
						break;
					}
				}
			}
		}
		GetAdornerLayer((FrameworkElement)(object)adorner)?.Remove(adorner);
	}

	public void RemoveItemAdorners(FrameworkElement child)
	{
		AdornerLayer adornerLayer = GetAdornerLayer(child);
		if (adornerLayer != null && _activeAdorners.ContainsKey(child))
		{
			List<KeyValuePair<object, Adorner>> list = _activeAdorners[child].ToList();
			if (list != null)
			{
				foreach (KeyValuePair<object, Adorner> item in list)
				{
					adornerLayer.Remove(item.Value);
					_activeAdorners[child].Remove(item);
				}
			}
		}
		_activeAdorners.Remove(child);
		FrameworkElement val = DesignerNodeHelpers.ModeledVisualFromElement(child);
		if (val != child)
		{
			RemoveItemAdorners(val);
		}
	}

	public void RemoveItemAdorners(object owner, FrameworkElement child)
	{
		AdornerLayer adornerLayer = GetAdornerLayer(child);
		if (adornerLayer != null && _activeAdorners.ContainsKey(child))
		{
			List<KeyValuePair<object, Adorner>> list = _activeAdorners[child].ToList();
			if (list != null)
			{
				foreach (KeyValuePair<object, Adorner> item in list)
				{
					if (item.Key == owner)
					{
						adornerLayer.Remove(item.Value);
						_activeAdorners[child].Remove(item);
					}
				}
			}
		}
		if (_activeAdorners.ContainsKey(child) && Enumerable.Count(_activeAdorners[child]) == 0)
		{
			_activeAdorners.Remove(child);
		}
		FrameworkElement val = DesignerNodeHelpers.ModeledVisualFromElement(child);
		if (val != child)
		{
			RemoveItemAdorners(owner, val);
		}
	}

	internal void RemoveAllAdorners(object owner, FrameworkElement exceptChild)
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.AddRange(_activeAdorners.Keys);
		FrameworkElement objB = DesignerNodeHelpers.ModeledVisualFromElement(exceptChild);
		foreach (FrameworkElement item in list)
		{
			if (!object.ReferenceEquals(item, exceptChild) && !object.ReferenceEquals(item, objB))
			{
				RemoveItemAdorners(owner, item);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "I like this design")]
	public void RemoveAllAdornersExceptType<T>(object owner)
	{
		IEnumerable<Adorner> adorners = GetAdorners(owner);
		IEnumerable<Adorner> enumerable = adorners.Where((Adorner adorner) => !(adorner is T));
		foreach (Adorner item in enumerable)
		{
			RemoveAdorner(owner, item);
		}
	}

	internal void UpdateToHardSelect(FrameworkElement child)
	{
		if (child == null)
		{
			return;
		}
		AdornerLayer adornerLayer = GetAdornerLayer(child);
		if (adornerLayer == null)
		{
			return;
		}
		Adorner[] adorners = adornerLayer.GetAdorners((UIElement)(object)child);
		if (adorners == null)
		{
			return;
		}
		Adorner[] array = adorners;
		foreach (Adorner adorner in array)
		{
			if (adorner is ISoftSelectionAdorder softSelectionAdorder)
			{
				softSelectionAdorder.UpdateToHardSelection();
			}
		}
	}

	internal void ReselectAdorners(FrameworkElement child)
	{
		if (child == null)
		{
			return;
		}
		AdornerLayer adornerLayer = GetAdornerLayer(child);
		if (adornerLayer == null)
		{
			return;
		}
		Adorner[] adorners = adornerLayer.GetAdorners((UIElement)(object)child);
		if (adorners == null)
		{
			return;
		}
		Adorner[] array = adorners;
		foreach (Adorner adorner in array)
		{
			if (adorner is IReselectableAdorner reselectableAdorner)
			{
				reselectableAdorner.Reselect();
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private AdornerLayer GetAdornerLayer(FrameworkElement element)
	{
		AdornerLayer adornerLayer = null;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)element);
		if (designer != null && designer.EditPanel != null)
		{
			adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)designer.EditPanel);
		}
		if (adornerLayer == null)
		{
			adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)element);
		}
		return adornerLayer;
	}
}
