using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal sealed class RegionPanelOperations
{
	private enum LayoutSettingsState
	{
		Unused,
		Used,
		Using,
		Reused
	}

	private struct PointF(float x, float y)
	{
		public readonly float X = x;

		public readonly float Y = y;

		public static explicit operator PointF(Point point)
		{
			return new PointF((float)point.X, (float)point.Y);
		}
	}

	private struct Quad
	{
		private PointF[] _points;

		public bool IsEmpty => _points == null;

		public Quad(RegionElement element)
			: this(element.OcclusionMargin, element.Bounds.GetScreenLayoutBounds(), element.Bounds.UpdateElementTransform(element.Element.RenderTransform))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		}

		private Quad(Thickness occlusionMargin, Rect bounds, Transform transform)
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			this = default;
			double num = bounds.Width + occlusionMargin.Left + occlusionMargin.Right;
			double num2 = bounds.Height + occlusionMargin.Bottom + occlusionMargin.Top;
			if (num <= 0.0 || num2 <= 0.0)
			{
				_points = null;
				return;
			}
			bounds.Width = num;
			bounds.Height = num2;
			bounds.X -= occlusionMargin.Left;
			bounds.Y -= occlusionMargin.Top;
			_points = new PointF[4]
			{
				(PointF)((GeneralTransform)transform).Transform(new Point(bounds.Left, bounds.Top)),
				(PointF)((GeneralTransform)transform).Transform(new Point(bounds.Right, bounds.Top)),
				(PointF)((GeneralTransform)transform).Transform(new Point(bounds.Right, bounds.Bottom)),
				(PointF)((GeneralTransform)transform).Transform(new Point(bounds.Left, bounds.Bottom))
			};
		}

		public static bool AreSeparate(ref Quad left, ref Quad right)
		{
			if (!left.IsEmpty && !right.IsEmpty && !left.IsSeparate(right._points))
			{
				return right.IsSeparate(left._points);
			}
			return true;
		}

		private bool IsSeparate(PointF[] points)
		{
			bool flag = false;
			int num = 0;
			while (!flag && num < points.Length)
			{
				int num2 = num;
				int num3 = (num2 + 1) % points.Length;
				int num4 = (num2 + 2) % points.Length;
				flag = IsSeparatingEdge(ref _points[num2], ref _points[num3], ref _points[num4], points);
				num++;
			}
			return flag;
		}

		private static bool IsSeparatingEdge(ref PointF edgeStart, ref PointF edgeEnd, ref PointF reference, PointF[] points)
		{
			PointF edgeNormal = new PointF(edgeStart.Y - edgeEnd.Y, edgeEnd.X - edgeStart.X);
			int num = DotProduct(ref edgeNormal, ref edgeStart, ref reference);
			bool flag = true;
			int num2 = 0;
			while (flag && num2 < points.Length)
			{
				int num3 = DotProduct(ref edgeNormal, ref edgeStart, ref points[num2]);
				flag = num3 != num;
				num2++;
			}
			return flag;
		}

		private static int DotProduct(ref PointF edgeNormal, ref PointF edgeStart, ref PointF point)
		{
			return Math.Sign(edgeNormal.X * (point.X - edgeStart.X) + edgeNormal.Y * (point.Y - edgeStart.Y));
		}
	}

	private readonly IRegionPanel _privateBackingFieldForProperty_Target;

	private RegionLayout _privateBackingFieldForProperty_FallbackLayout;

	private IWeakEventListener<IRegionLayoutSettingsProvider> _privateBackingFieldForProperty_LayoutSettingsListener;

	private RegionGeometry _root;

	private bool _isClipSet;

	public IRegionPanel Target => _privateBackingFieldForProperty_Target;

	private RegionLayout FallbackLayout
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_FallbackLayout, null))
			{
				FallbackLayout = new CartesianLayout();
			}
			return _privateBackingFieldForProperty_FallbackLayout;
		}
		set
		{
			if (!EqualityComparer<RegionLayout>.Default.Equals(_privateBackingFieldForProperty_FallbackLayout, value))
			{
				_privateBackingFieldForProperty_FallbackLayout = value;
			}
		}
	}

	private IWeakEventListener<IRegionLayoutSettingsProvider> LayoutSettingsListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_LayoutSettingsListener, null))
			{
				LayoutSettingsListener = WeakEvent.CreateRegionLayoutSettingsProviderInvalidatedListener(LayoutSettingsInvalidated);
			}
			return _privateBackingFieldForProperty_LayoutSettingsListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IRegionLayoutSettingsProvider>>.Default.Equals(_privateBackingFieldForProperty_LayoutSettingsListener, value))
			{
				_privateBackingFieldForProperty_LayoutSettingsListener = value;
			}
		}
	}

	public RegionLayout Layout => Target.Layout ?? FallbackLayout;

	public bool IsMeasurePending
	{
		get
		{
			IRegionPanel rootPanel = GetRootPanel();
			return !rootPanel.IsMeasureValid;
		}
	}

	public RegionPanelOperations(IRegionPanel target)
	{
		_privateBackingFieldForProperty_Target = target;
	}

	public void AddDefinition(RegionLayoutDefinition definition)
	{
		LayoutSettingsListener.Add(definition);
		InvalidateMeasure();
	}

	public void RemoveDefinition(RegionLayoutDefinition definition)
	{
		LayoutSettingsListener.Remove(definition);
		InvalidateMeasure();
	}

	public void AddChild(RegionChildLayoutInfo info)
	{
		info.Owner = this;
		InvalidateMeasure();
	}

	public void RemoveChild(RegionChildLayoutInfo info)
	{
		foreach (RegionElement element in info.Elements)
		{
			RegionGeometry bounds = element.Bounds;
			UpdateLayoutSettingsEventSubscription(info, bounds.LayoutSettings, LayoutSettingsState.Used);
		}
		info.Owner = null;
		InvalidateMeasure();
	}

	public void InvalidateMeasure()
	{
		IRegionPanel rootPanel = GetRootPanel();
		rootPanel.InvalidateMeasure();
	}

	public void InvalidateElementLayoutSettings(RegionChildLayoutInfo info, IRegionLayoutSettingsProvider layoutSettings, RegionLayoutInvalidatedEventArgs e)
	{
		if (IsMeasurePending)
		{
			return;
		}
		bool flag = false;
		List<RegionElement> list = new List<RegionElement>();
		foreach (RegionElement element in info.Elements)
		{
			RegionGeometry bounds = element.Bounds;
			if (object.ReferenceEquals(layoutSettings, bounds.LayoutSettings))
			{
				if (bounds.InvalidateLayoutSettings(e))
				{
					flag = true;
					break;
				}
				list.Add(element);
			}
		}
		if (flag)
		{
			InvalidateMeasure();
		}
		else
		{
			ArrangeElements(list);
		}
	}

	public void InitializeElements(RegionChildLayoutInfo info)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		InitializeElements(info.ParentGeometry, Size.Empty);
	}

	public Size Measure(Size availableSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		InitializeElements(null, availableSize);
		Rect screenLayoutBounds = _root.GetScreenLayoutBounds();
		return new Size(screenLayoutBounds.Width, screenLayoutBounds.Height);
	}

	public Size Arrange(Size finalSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		_root.DesiredSize = finalSize;
		OrderElementsByZIndex(Target.ChildrenLayoutInfo, out var zIndexKeys, out var orderedElements);
		MarkOccludedElements(zIndexKeys, orderedElements);
		foreach (int item in zIndexKeys)
		{
			List<RegionElement> regionElements = orderedElements[item];
			ArrangeElements(regionElements);
		}
		if (_root.LayoutSettings.LayoutOptions.HasFlag(RegionLayoutOptions.ClipLayout))
		{
			RegionFrameworkGeometry frameworkGeometry = _root.GetFrameworkGeometry(new Point(0.0, 0.0), new Point(0.0, 1.0), new Point(1.0, 1.0), new Point(1.0, 0.0), new Point(0.0, 0.0));
			((UIElement)Target.Panel).Clip = frameworkGeometry.Geometry;
			_isClipSet = true;
		}
		else if (_isClipSet)
		{
			((DependencyObject)Target.Panel).ClearValue(UIElement.ClipProperty);
			_isClipSet = false;
		}
		return finalSize;
	}

	private IRegionPanel GetRootPanel()
	{
		IRegionPanel regionPanel = Target;
		while (regionPanel.Parent != null)
		{
			regionPanel = regionPanel.Parent;
		}
		return regionPanel;
	}

	private void InitializeRootGeometry(RegionGeometry parent, Size availableSize)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		IRegionLayoutSettingsProvider layoutSettings = Target.LayoutSettings;
		if (_root == null)
		{
			LayoutSettingsListener.Add(layoutSettings);
		}
		RegionGeometry regionGeometry = ((parent == null) ? Layout.CreateRootGeometry(layoutSettings) : parent.GetChildGeometry(layoutSettings));
		bool isDefaultSize = true;
		Size desiredSize = Target.DefaultSize;
		if (desiredSize.IsEmpty)
		{
			desiredSize = availableSize;
			isDefaultSize = false;
		}
		else
		{
			if (!double.IsInfinity(availableSize.Width))
			{
				desiredSize.Width = availableSize.Width;
				isDefaultSize = false;
			}
			if (!double.IsInfinity(availableSize.Height))
			{
				desiredSize.Height = availableSize.Height;
				isDefaultSize = false;
			}
		}
		regionGeometry.DesiredSize = desiredSize;
		regionGeometry.IsDefaultSize = isDefaultSize;
		_root = regionGeometry;
	}

	private static void OrderElementsByZIndex(IEnumerable<RegionChildLayoutInfo> childrenLayoutInfo, out List<int> zIndexKeys, out LazyMap<int, List<RegionElement>> orderedElements)
	{
		zIndexKeys = new List<int>();
		orderedElements = new LazyMap<int, List<RegionElement>>((int i) => new List<RegionElement>());
		foreach (RegionChildLayoutInfo item in childrenLayoutInfo)
		{
			foreach (RegionElement element in item.Elements)
			{
				int zIndex = RegionPanel.GetZIndex(element.Element);
				int num = zIndexKeys.BinarySearch(zIndex);
				if (num < 0)
				{
					num = ~num;
					zIndexKeys.Insert(num, zIndex);
				}
				orderedElements[zIndex].Add(element);
			}
		}
	}

	private static void MarkOccludedElements(IEnumerable<int> zIndexKeys, LazyMap<int, List<RegionElement>> orderedElements)
	{
		Stack<RegionElement> stack = new Stack<RegionElement>();
		foreach (int zIndexKey in zIndexKeys)
		{
			List<RegionElement> list = orderedElements[zIndexKey];
			foreach (RegionElement item in list)
			{
				if (item.Bounds.Visibility != RegionGeometryVisibility.Collapsed)
				{
					item.Bounds.Visibility = RegionGeometryVisibility.Visible;
					if (item.IsOccludable)
					{
						stack.Push(item);
					}
				}
			}
		}
		if (stack.Count <= 1)
		{
			return;
		}
		Quad[] array = new Quad[stack.Count];
		while (stack.Count > 0)
		{
			RegionElement regionElement = stack.Pop();
			int count = stack.Count;
			ref Quad reference = ref array[count];
			reference = new Quad(regionElement);
			for (int i = count + 1; i < array.Length; i++)
			{
				if (!Quad.AreSeparate(ref array[count], ref array[i]))
				{
					array[count] = default;
					regionElement.Bounds.Visibility = RegionGeometryVisibility.Occluded;
					break;
				}
			}
		}
	}

	private void ArrangeElements(IEnumerable<RegionElement> regionElements)
	{
		foreach (RegionElement regionElement in regionElements)
		{
			Target.ArrangeElement(regionElement.Element, regionElement.Bounds);
		}
	}

	private void LayoutSettingsInvalidated(object sender, RegionLayoutInvalidatedEventArgs e)
	{
		InvalidateMeasure();
	}

	private static Dictionary<string, RegionGeometry> GetDefinitionGeometries(RegionGeometry root, IEnumerable<RegionLayoutDefinition> layoutDefinitions)
	{
		StringComparer ordinal = StringComparer.Ordinal;
		List<EdgeDefinition> list = new List<EdgeDefinition>();
		Queue<RegionLayoutDefinition> queue = new Queue<RegionLayoutDefinition>(layoutDefinitions);
		Dictionary<string, RegionGeometry> dictionary = new Dictionary<string, RegionGeometry>(queue.Count, ordinal);
		while (queue.Count > 0 || list.Count > 0)
		{
			bool flag = false;
			if (queue.Count == 0)
			{
				queue.Enqueue(list[0]);
				list.RemoveAt(0);
				flag = true;
			}
			RegionLayoutDefinition regionLayoutDefinition = queue.Dequeue();
			EdgeDefinition edgeDefinition = regionLayoutDefinition as EdgeDefinition;
			RegionGeometry value;
			if (flag || edgeDefinition == null || edgeDefinition.Parent == null)
			{
				regionLayoutDefinition.Geometry = root.GetChildGeometry(regionLayoutDefinition);
			}
			else if (dictionary.TryGetValue(edgeDefinition.Parent, out value))
			{
				regionLayoutDefinition.Geometry = value.GetChildGeometry(edgeDefinition);
			}
			else
			{
				list.Add(edgeDefinition);
				regionLayoutDefinition.Geometry = null;
			}
			string name = ((FrameworkElement)regionLayoutDefinition).Name;
			if (name == null || regionLayoutDefinition.Geometry == null)
			{
				continue;
			}
			if (!dictionary.ContainsKey(name))
			{
				dictionary.Add(name, regionLayoutDefinition.Geometry);
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				EdgeDefinition edgeDefinition2 = list[num];
				if (ordinal.Equals(name, edgeDefinition2.Parent))
				{
					queue.Enqueue(edgeDefinition2);
					list.RemoveAt(num);
				}
			}
		}
		return dictionary;
	}

	private void InitializeElements(RegionGeometry parent, Size availableSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !availableSize.IsEmpty;
		InitializeRootGeometry(parent, availableSize);
		object dataContext = Target.DataContext;
		Target.LayoutDefinitions.ForEach((RegionLayoutDefinition definition) =>
		{
			((FrameworkElement)definition).DataContext = dataContext;
		});
		Dictionary<string, RegionGeometry> definitionGeometries = GetDefinitionGeometries(_root, Target.LayoutDefinitions);
		LazyMap<IRegionLayoutSettingsProvider, LayoutSettingsState> lazyMap = new LazyMap<IRegionLayoutSettingsProvider, LayoutSettingsState>();
		List<RegionElement> list = new List<RegionElement>();
		foreach (RegionChildLayoutInfo item in Target.ChildrenLayoutInfo)
		{
			foreach (RegionElement element2 in item.Elements)
			{
				RegionGeometry bounds = element2.Bounds;
				lazyMap[bounds.LayoutSettings] = LayoutSettingsState.Used;
			}
			IRegionChild child = item.Child;
			item.ParentGeometry = ((child.ParentDefinition == null || !definitionGeometries.ContainsKey(child.ParentDefinition)) ? _root : definitionGeometries[child.ParentDefinition]);
			child.InitializeElements(item);
			foreach (RegionElement element3 in item.Elements)
			{
				UIElement element = element3.Element;
				RegionGeometry bounds2 = element3.Bounds;
				if (element3.DelayedInitializer != null)
				{
					list.Add(element3);
				}
				else if (flag)
				{
					Size desiredSize = Target.MeasureElement(element);
					bounds2.DesiredSize = desiredSize;
				}
				LayoutSettingsState current4 = lazyMap[bounds2.LayoutSettings];
				lazyMap[bounds2.LayoutSettings] = GetNewLayoutSettingsState(current4);
			}
			UpdateLayoutSettingsEventSubscriptions(item, lazyMap.CurrentItems);
			lazyMap.Clear();
		}
		foreach (RegionElement item2 in list)
		{
			item2.DelayedInitializer(item2);
			if (flag)
			{
				Target.MeasureElement(item2.Element);
			}
		}
	}

	private static LayoutSettingsState GetNewLayoutSettingsState(LayoutSettingsState current)
	{
		switch (current)
		{
		case LayoutSettingsState.Used:
		case LayoutSettingsState.Reused:
			return LayoutSettingsState.Reused;
		default:
			return LayoutSettingsState.Using;
		}
	}

	private static void UpdateLayoutSettingsEventSubscriptions(RegionChildLayoutInfo info, IEnumerable<KeyValuePair<IRegionLayoutSettingsProvider, LayoutSettingsState>> usedLayoutSettings)
	{
		foreach (KeyValuePair<IRegionLayoutSettingsProvider, LayoutSettingsState> usedLayoutSetting in usedLayoutSettings)
		{
			IRegionLayoutSettingsProvider key = usedLayoutSetting.Key;
			LayoutSettingsState value = usedLayoutSetting.Value;
			UpdateLayoutSettingsEventSubscription(info, key, value);
		}
	}

	private static void UpdateLayoutSettingsEventSubscription(RegionChildLayoutInfo info, IRegionLayoutSettingsProvider layoutSettings, LayoutSettingsState state)
	{
		switch (state)
		{
		case LayoutSettingsState.Used:
			info.LayoutSettingsListener.Remove(layoutSettings);
			break;
		case LayoutSettingsState.Using:
			info.LayoutSettingsListener.Add(layoutSettings);
			break;
		case LayoutSettingsState.Unused:
		case LayoutSettingsState.Reused:
			break;
		}
	}
}
