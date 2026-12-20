using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportXamlElement("System.Windows.Controls.ContentControl")]
public class ContentControlModelElement : FrontPanelModelElement, IDesignerParent, IProvidePropertyBindingBehavior
{
	private bool _moderatorCached;

	private IPropertyTypeModerator _cachedModerator;

	public XamlElement Content => Children.FirstOrDefault() as XamlElement;

	public virtual ReparentingStyle ReparentingStyle => ReparentingStyle.OnDrop;

	protected virtual bool ShouldCreateButtonControlPropertyModerator => false;

	protected virtual bool ShouldDropDataItemOnDrop => true;

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
	}

	protected void SetContentChild(Element contentChild)
	{
		Children.Clear();
		Children.Add(contentChild);
	}

	public virtual void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (Content != infos.First().Element)
		{
			SetContentChild(infos.First().Element);
		}
	}

	public virtual bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (Parent is DataTemplateProxy)
		{
			return false;
		}
		if (infos.Count() != 1)
		{
			return false;
		}
		if (!(infos.First().Element is FrontPanelModelElement frontPanelModelElement))
		{
			return false;
		}
		if (frontPanelModelElement.GetOwnerElement() != null)
		{
			return false;
		}
		return FrontPanelModelElement.IsDroppable((XamlElement)infos.First().Element);
	}

	public virtual bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (infos.Count() == 1 && Enumerable.Count(Children) == 1 && infos.First().Element == Children.First())
		{
			return true;
		}
		return false;
	}

	public virtual void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
	}

	public virtual void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
	}

	public virtual void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
	}

	public virtual bool CanEditText()
	{
		object valueProperty = GetValueProperty(PropertyIdentifier.Content);
		if (valueProperty != null)
		{
			return valueProperty is string;
		}
		return true;
	}

	public override bool CanEditText(FrameworkElement source)
	{
		if (ProxiedObjects.Any((object visual) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected Obj, but got Unknown
			return visual == source || ((DependencyObject)(FrameworkElement)visual).IsAncestorOf((DependencyObject)(object)source);
		}))
		{
			return CanEditText();
		}
		return false;
	}

	public override FrameworkElement EditText(FrameworkElement source)
	{
		if (!CanEditText())
		{
			return null;
		}
		if (source is TextBlock)
		{
			return source;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
		if (designer == null)
		{
			return null;
		}
		FrameworkElement val = designer.TryGetVisualForModel(this);
		if (val == null)
		{
			if (GetFirstAncestorOfType<DataTemplateProxy>() != null)
			{
				val = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)source);
			}
			else
			{
				object proxiedObject = ProxiedObject;
				val = (FrameworkElement)((proxiedObject is FrameworkElement) ? proxiedObject : null);
			}
		}
		TextBlock val2 = VisualTreeWalker.FindVisualChild<TextBlock>((DependencyObject)(object)val);
		if (val2 != null)
		{
			return (FrameworkElement)(object)val2;
		}
		return val;
	}

	public override string GetText(FrameworkElement source)
	{
		if (CanEditText())
		{
			return GetValueProperty(PropertyIdentifier.Content) as string;
		}
		return string.Empty;
	}

	public override void SetText(FrameworkElement source, string value)
	{
		SetValueProperty(PropertyIdentifier.Content, value);
	}

	public IPropertyTypeModerator CreateModerator()
	{
		if (!_moderatorCached)
		{
			_ = ReflectedType;
			if (ShouldCreateButtonControlPropertyModerator)
			{
				_cachedModerator = new ContentControlPropertyTypeModerator(isButton: true);
			}
			else if (!ShouldDropDataItemOnDrop)
			{
				_cachedModerator = new SimpleControlPropertyTypeModerator(string.Empty, null);
			}
			_moderatorCached = true;
		}
		return _cachedModerator;
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		return ReflectedType;
	}
}
