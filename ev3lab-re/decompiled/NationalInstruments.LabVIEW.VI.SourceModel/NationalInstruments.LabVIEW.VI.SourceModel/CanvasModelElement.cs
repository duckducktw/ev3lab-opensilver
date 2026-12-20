using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportXamlElement("System.Windows.Controls.Canvas")]
public class CanvasModelElement : PanelModelElement, IDropObject
{
	private static ContentControl _forceResize;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _marginIdentifier = new PropertyIdentifier("Margin");

	bool IDropObject.IsDropObject => true;

	public override void SetChildTopPosition(Element child, double topPosition)
	{
		CanvasChildPositionImplementation.SetChildTopPosition(child, topPosition);
	}

	public override void SetChildLeftPosition(Element child, double leftPosition)
	{
		CanvasChildPositionImplementation.SetChildLeftPosition(child, leftPosition);
	}

	public override Point GetChildPosition(Element child)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CanvasChildPositionImplementation.GetChildPosition(child);
	}

	public override void SetChildHeight(Element child, double height)
	{
		CanvasChildPositionImplementation.SetChildHeight(child, height);
	}

	public override void SetChildWidth(Element child, double width)
	{
		CanvasChildPositionImplementation.SetChildWidth(child, width);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	protected override void OnPropertyPushed(ProxiedElementEntry entry, PropertyIdentifier identifier, object value)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (!(identifier == PropertyIdentifier.Width) && !(identifier == PropertyIdentifier.Height))
		{
			return;
		}
		object proxiedElement = entry.ProxiedElement;
		Canvas val = (Canvas)((proxiedElement is Canvas) ? proxiedElement : null);
		if (val != null)
		{
			if (_forceResize == null)
			{
				_forceResize = new ContentControl();
				((UIElement)_forceResize).Opacity = 0.0;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)_forceResize);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Remove((UIElement)(object)_forceResize);
		}
	}
}
