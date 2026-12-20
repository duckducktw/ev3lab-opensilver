using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[ExportXamlElement("System.Windows.UIElement")]
public class UIElementModel : XamlElement, IViewElement, IResizableItem
{
	private class DelayedReparenting
	{
		public UIElementModel Child { get; set; }

		public bool Add { get; set; }

		public int Index { get; set; }
	}

	private Dictionary<UIElementModel, List<DelayedReparenting>> _delayedReparenting;

	private ITransactionManager _attachedTransactionManager;

	public Size MaximumSize
	{
		get
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num = double.PositiveInfinity;
			double num2 = double.PositiveInfinity;
			if (IsValuePropertySet(PropertyIdentifier.MaxWidth))
			{
				num = (double)CurrentPropertyValue(PropertyIdentifier.MaxWidth);
			}
			if (IsValuePropertySet(PropertyIdentifier.MaxHeight))
			{
				num2 = (double)CurrentPropertyValue(PropertyIdentifier.MaxHeight);
			}
			return new Size(num, num2);
		}
		set
		{
			if (value.Width < Width)
			{
				Width = value.Width;
			}
			if (value.Height < Height)
			{
				Height = value.Height;
			}
			SetValueProperty(PropertyIdentifier.MaxWidth, value.Width);
			SetValueProperty(PropertyIdentifier.MaxHeight, value.Height);
		}
	}

	public Element LogicalModel => this;

	public double Left
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (Parent is IChildPositioner childPositioner)
			{
				Point childPosition = childPositioner.GetChildPosition(this);
				return childPosition.X;
			}
			return 0.0;
		}
		set
		{
			if (Parent is IChildPositioner childPositioner)
			{
				childPositioner.SetChildLeftPosition(this, value);
			}
		}
	}

	public double Top
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (Parent is IChildPositioner childPositioner)
			{
				Point childPosition = childPositioner.GetChildPosition(this);
				return childPosition.Y;
			}
			return 0.0;
		}
		set
		{
			if (Parent is IChildPositioner childPositioner)
			{
				childPositioner.SetChildTopPosition(this, value);
			}
		}
	}

	public double Width
	{
		get
		{
			double num = (double)CurrentPropertyValue(PropertyIdentifier.Width);
			if (double.IsNaN(num))
			{
				num = (double)CurrentPropertyValue(PropertyIdentifier.ActualWidth);
			}
			return num;
		}
		set
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			double num = value;
			double num2 = num;
			Size maximumSize = MaximumSize;
			if (num2 > maximumSize.Width)
			{
				Size maximumSize2 = MaximumSize;
				num = maximumSize2.Width;
			}
			double num3 = num;
			Size minimumSize = MinimumSize;
			if (num3 < minimumSize.Width)
			{
				Size minimumSize2 = MinimumSize;
				num = minimumSize2.Width;
			}
			if (Parent is IChildPositioner childPositioner)
			{
				childPositioner.SetChildWidth(this, num);
			}
			else
			{
				SetValueProperty(PropertyIdentifier.Width, num);
			}
		}
	}

	public double Height
	{
		get
		{
			double num = (double)CurrentPropertyValue(PropertyIdentifier.Height);
			if (double.IsNaN(num))
			{
				num = (double)CurrentPropertyValue(PropertyIdentifier.ActualHeight);
			}
			return num;
		}
		set
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			double num = value;
			double num2 = num;
			Size maximumSize = MaximumSize;
			if (num2 > maximumSize.Height)
			{
				Size maximumSize2 = MaximumSize;
				num = maximumSize2.Height;
			}
			double num3 = num;
			Size minimumSize = MinimumSize;
			if (num3 < minimumSize.Height)
			{
				Size minimumSize2 = MinimumSize;
				num = minimumSize2.Height;
			}
			if (Parent is IChildPositioner childPositioner)
			{
				childPositioner.SetChildHeight(this, num);
			}
			else
			{
				SetValueProperty(PropertyIdentifier.Height, num);
			}
		}
	}

	public Rect Bounds
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return new Rect(Left, Top, Width, Height);
		}
		set
		{
			Left = value.Left;
			Top = value.Top;
			Width = value.Width;
			Height = value.Height;
		}
	}

	public Size MinimumSize
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			double num = (double)CurrentPropertyValue(PropertyIdentifier.MinWidth);
			double num2 = (double)CurrentPropertyValue(PropertyIdentifier.MinHeight);
			return new Size(num, num2);
		}
		set
		{
			if (value.Width > Width)
			{
				Width = value.Width;
			}
			if (value.Height > Height)
			{
				Height = value.Height;
			}
			SetValueProperty(PropertyIdentifier.MinWidth, value.Width);
			SetValueProperty(PropertyIdentifier.MinHeight, value.Height);
		}
	}

	public double Scale
	{
		get
		{
			return 1.0;
		}
		set
		{
		}
	}

	public double Angle
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public Transform Transform
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			MatrixTransform val = new MatrixTransform();
			val.Matrix = this.GetMatrix();
			return (Transform)(object)val;
		}
	}

	public string Template
	{
		get
		{
			return string.Empty;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool Resizable => true;

	public virtual bool Selectable => true;

	public virtual bool FavorChildSelection => false;

	public virtual bool Reparentable => true;

	public virtual PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.LowImportance;

	public virtual ResizeDirection ResizeDirections => ResizeDirection.All;

	public virtual PlacementPosition PlacementPosition => PlacementPosition.Center;

	public virtual double MinWidth
	{
		get
		{
			double num = (double)CurrentPropertyValue(PropertyIdentifier.MinWidth);
			if (!double.IsNaN(num))
			{
				return num;
			}
			return 0.0;
		}
	}

	public virtual double MinHeight
	{
		get
		{
			double num = (double)CurrentPropertyValue(PropertyIdentifier.MinHeight);
			if (!double.IsNaN(num))
			{
				return num;
			}
			return 0.0;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "coll", Justification = "TODO")]
	public void AddToUIElementCollection(UIElementCollection coll)
	{
		object editingElement = ProxiedEntries.First().EditingElement;
		((PresentationFrameworkCollection<UIElement>)(object)coll).Add((UIElement)((editingElement is UIElement) ? editingElement : null));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "coll", Justification = "TODO")]
	public void RemoveFromUIElementCollection(UIElementCollection coll)
	{
		object editingElement = ProxiedEntries.First().EditingElement;
		((PresentationFrameworkCollection<UIElement>)(object)coll).Remove((UIElement)((editingElement is UIElement) ? editingElement : null));
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public override void OnChildrenChanged(object sender, NotifyCollectionChangedEventArgs args)
	{
		switch (args.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (UIElementModel item in args.NewItems.OfType<UIElementModel>())
			{
				UIChildAdded(args.NewStartingIndex, item);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (UIElementModel item2 in args.OldItems.OfType<UIElementModel>())
			{
				UIChildRemoved(args.OldStartingIndex, item2);
			}
			break;
		}
		}
	}

	private void InitializeDelayedReparenting()
	{
		if (_delayedReparenting == null)
		{
			_delayedReparenting = new Dictionary<UIElementModel, List<DelayedReparenting>>();
			TransactionManager.AtomicActionComplete += HandleAtomicActionComplete;
			_attachedTransactionManager = TransactionManager;
		}
	}

	private void DelayedReparentingAdd(int index, UIElementModel child)
	{
		InitializeDelayedReparenting();
		List<DelayedReparenting> value = null;
		if (!_delayedReparenting.TryGetValue(child, out value))
		{
			value = new List<DelayedReparenting>();
			_delayedReparenting.Add(child, value);
		}
		if (value.Any() && !value.Last().Add && value.Last().Index == index)
		{
			value.Remove(value.Last());
			return;
		}
		value.Add(new DelayedReparenting
		{
			Add = true,
			Child = child,
			Index = index
		});
	}

	private void DelayedReparentingRemove(int index, UIElementModel child)
	{
		InitializeDelayedReparenting();
		List<DelayedReparenting> value = null;
		if (!_delayedReparenting.TryGetValue(child, out value))
		{
			value = new List<DelayedReparenting>();
			_delayedReparenting.Add(child, value);
		}
		if (value.Any() && value.Last().Add)
		{
			value.Remove(value.Last());
			return;
		}
		value.Add(new DelayedReparenting
		{
			Add = false,
			Child = child,
			Index = index
		});
	}

	private void HandleAtomicActionComplete(object sender, AtomicActionCompleteEventArgs e)
	{
		if (e.Pass != 0)
		{
			return;
		}
		_attachedTransactionManager.AtomicActionComplete -= HandleAtomicActionComplete;
		_attachedTransactionManager = null;
		Dictionary<UIElementModel, List<DelayedReparenting>> delayedReparenting = _delayedReparenting;
		_delayedReparenting = null;
		foreach (List<DelayedReparenting> value in delayedReparenting.Values)
		{
			foreach (DelayedReparenting item in value)
			{
				if (item.Add)
				{
					OnUIChildAdded(item.Index, item.Child);
				}
				else
				{
					OnUIChildRemoved(item.Child);
				}
			}
		}
	}

	internal override void DoAddProxiedObject(ProxiedElementEntry entry)
	{
		base.DoAddProxiedObject(entry);
		object proxiedElement = entry.ProxiedElement;
		Panel val = (Panel)((proxiedElement is Panel) ? proxiedElement : null);
		if (val == null)
		{
			return;
		}
		foreach (XamlElement item in Children.OfType<XamlElement>())
		{
			ProxiedElementEntry proxiedEntryById = item.GetProxiedEntryById(entry.Id, createIfNotExists: true);
			object editingElement = proxiedEntryById.EditingElement;
			FrameworkElement val2 = (FrameworkElement)((editingElement is FrameworkElement) ? editingElement : null);
			if (val2.Parent == null)
			{
				UIElementCollection children = val.Children;
				object editingElement2 = proxiedEntryById.EditingElement;
				((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)((editingElement2 is UIElement) ? editingElement2 : null));
			}
		}
	}

	private void UIChildAdded(int index, UIElementModel child)
	{
		if (TransactionManager != null && TransactionManager.InAtomicAction)
		{
			DelayedReparentingAdd(index, child);
		}
		else
		{
			OnUIChildAdded(index, child);
		}
	}

	protected virtual void OnUIChildAdded(int index, UIElementModel child)
	{
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			object proxiedElement = proxiedEntry.ProxiedElement;
			ProxiedElementEntry proxiedEntryById = child.GetProxiedEntryById(proxiedEntry.Id, createIfNotExists: true);
			object editingElement = proxiedEntryById.EditingElement;
			FrameworkElement val = (FrameworkElement)((editingElement is FrameworkElement) ? editingElement : null);
			DependencyObject parent = val.Parent;
			RemoveVisualFromParent((UIElement)(object)((parent is UIElement) ? parent : null), (UIElement)(object)val);
			AddVisualToParent((UIElement)((proxiedElement is UIElement) ? proxiedElement : null), index, val);
			child.ProxiedObjectManager.OnAddedToVisualTree();
		}
	}

	private void UIChildRemoved(int index, UIElementModel child)
	{
		if (TransactionManager != null && TransactionManager.InAtomicAction)
		{
			DelayedReparentingRemove(index, child);
		}
		else
		{
			OnUIChildRemoved(child);
		}
	}

	protected virtual void OnUIChildRemoved(UIElementModel child)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			object proxiedElement = proxiedEntry.ProxiedElement;
			UIElement parent = (UIElement)((proxiedElement is UIElement) ? proxiedElement : null);
			ProxiedElementEntry proxiedEntryById = child.GetProxiedEntryById(proxiedEntry.Id);
			FrameworkElement val = (FrameworkElement)proxiedEntryById.EditingElement;
			child.ProxiedObjectManager.OnRemovedFromVisualTree();
			AdornerLayer.GetAdornerLayer((UIElement)(object)val)?.Clear((UIElement)(object)val);
			RemoveVisualFromParent(parent, (UIElement)(object)val);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ClearChildElementFromVisualTree(UIElement uiElement)
	{
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)uiElement);
		ContentPresenter val = (ContentPresenter)(object)((parent is ContentPresenter) ? parent : null);
		if (val != null)
		{
			val.Content = null;
		}
	}

	private void RemoveVisualFromParent(UIElement parent, UIElement child)
	{
		Panel val = (Panel)(object)((parent is Panel) ? parent : null);
		if (val != null && ((PresentationFrameworkCollection<UIElement>)(object)val.Children).Contains(child))
		{
			((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove(child);
		}
		ItemsControl val2 = (ItemsControl)(object)((parent is ItemsControl) ? parent : null);
		if (val2 != null && ((PresentationFrameworkCollection<object>)(object)val2.Items).Contains((object)child))
		{
			((PresentationFrameworkCollection<object>)(object)val2.Items).Remove((object)child);
			ClearChildElementFromVisualTree(child);
		}
		ContentControl val3 = (ContentControl)(object)((parent is ContentControl) ? parent : null);
		if (val3 != null && val3.Content == child)
		{
			val3.Content = null;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void AddVisualToParent(UIElement parent, int index, FrameworkElement uiChild)
	{
		Panel val = (Panel)(object)((parent is Panel) ? parent : null);
		if (val != null && !((PresentationFrameworkCollection<UIElement>)(object)val.Children).Contains((UIElement)(object)uiChild))
		{
			((PresentationFrameworkCollection<UIElement>)(object)val.Children).Insert(index, (UIElement)(object)uiChild);
		}
		ItemsControl val2 = (ItemsControl)(object)((parent is ItemsControl) ? parent : null);
		if (val2 != null && !((PresentationFrameworkCollection<object>)(object)val2.Items).Contains((object)uiChild) && val2.ItemsSource == null)
		{
			((PresentationFrameworkCollection<object>)(object)val2.Items).Insert(index, (object)uiChild);
		}
		ContentControl val3 = (ContentControl)(object)((parent is ContentControl) ? parent : null);
		if (val3 != null && val3.Content != uiChild)
		{
			val3.Content = uiChild;
		}
	}

	public bool CheckView(ValidationContext context)
	{
		return context.IsValid;
	}

	public virtual void EnsureView(ValidationContext context)
	{
		EnsureView();
	}

	public virtual void EnsureView()
	{
	}

	public IEnumerable<IViewElement> HitTest(Rect r)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return Children.OfType<IViewElement>().Where((IViewElement element) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return element.Bounds.IntersectsWith(r);
		});
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public GeneralTransform GetTransformToParent()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsPureModel)
		{
			throw new InvalidOperationException();
		}
		UIElement val = (UIElement)ProxiedObjects.First();
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)val);
		UIElement val2 = (UIElement)(object)((parent is UIElement) ? parent : null);
		if (val2 == null)
		{
			MatrixTransform val3 = new MatrixTransform();
			val3.Matrix = Matrix.Identity;
			return (GeneralTransform)(object)val3;
		}
		return val.TransformToAncestor(val2);
	}
}
