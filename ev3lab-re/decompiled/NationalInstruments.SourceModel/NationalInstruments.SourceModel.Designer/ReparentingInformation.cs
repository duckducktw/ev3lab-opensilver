using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparenting", Justification = "TODO")]
public class ReparentingInformation
{
	private bool _hasReparentValue;

	private bool _canReparent;

	private bool _hasDeleteValue;

	private bool _canDelete;

	public Element Element { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparentable", Justification = "TODO")]
	public bool Reparentable
	{
		get
		{
			if (_hasReparentValue)
			{
				return _canReparent;
			}
			_hasReparentValue = true;
			if (VisualObject != null)
			{
				_canReparent = DesignerNodeHelpers.GetReparentable((DependencyObject)(object)VisualObject);
			}
			else if (Element is IViewElement viewElement)
			{
				_canReparent = viewElement.Reparentable;
			}
			return _canReparent;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparentable", Justification = "TODO")]
	public bool Deletable
	{
		get
		{
			if (_hasDeleteValue)
			{
				return _canDelete;
			}
			_hasDeleteValue = true;
			if (VisualObject != null)
			{
				_canDelete = DesignerNodeHelpers.GetCanDelete((DependencyObject)(object)VisualObject);
			}
			else if (Element != null)
			{
				_canDelete = Element.CanDelete;
			}
			return _canDelete;
		}
	}

	public FrameworkElement VisualObject { get; private set; }

	public MovementHelper MovementContext { get; private set; }

	public DesignerParentInfo NewDesignerParent => MovementContext.NewDesignerParentInfo;

	public UIPosition NewPoint => MovementContext.NewPosition;

	public IDesignerParent CurrentDesignerParent
	{
		get
		{
			DesignerParentInfo designerParentInfo = DesignerNodeHelpers.GetCurrentDesignerParent(EditControl, Element);
			if (designerParentInfo == null)
			{
				designerParentInfo = DesignerNodeHelpers.GetDesignerParent(VisualObject, interactive: false);
			}
			return designerParentInfo?.Interface;
		}
	}

	public DesignerEditControl EditControl => MovementContext.EditControl;

	public ReparentingInformation(Element element, MovementHelper context)
	{
		Init(element, context.EditControl.TryGetVisualForModel(element), context);
	}

	public ReparentingInformation(FrameworkElement element, MovementHelper context)
	{
		Init(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element), element, context);
	}

	private void Init(Element element, FrameworkElement visual, MovementHelper context)
	{
		Element = element;
		VisualObject = visual;
		MovementContext = context;
	}
}
