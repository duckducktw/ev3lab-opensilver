using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportXamlElement("NationalInstruments.Controls.Grouper")]
public class GrouperModelElement : FrontPanelModelElement, IPathHelper, IDropObject
{
	private static readonly PropertyIdentifier _renderTransformOriginIdentifier = new PropertyIdentifier("RenderTransformOrigin");

	private static readonly PropertyIdentifier _animationsIdentifier = new PropertyIdentifier("Animations", typeof(AnimationProperties));

	private static readonly PropertyIdentifier _eventsIdentifier = new PropertyIdentifier("Events", typeof(EventProperties));

	private static readonly PropertyIdentifier _rotationAngleIdentifier = new PropertyIdentifier("RotationAngle", typeof(ControlStateProperties));

	private static readonly PropertyIdentifier _scaleXIdentifier = new PropertyIdentifier("ScaleX", typeof(ControlStateProperties));

	private static readonly PropertyIdentifier _scaleYIdentifier = new PropertyIdentifier("ScaleY", typeof(ControlStateProperties));

	private static readonly PropertyIdentifier _skewXIdentifier = new PropertyIdentifier("SkewX", typeof(ControlStateProperties));

	private static readonly PropertyIdentifier _skewYIdentifier = new PropertyIdentifier("SkewY", typeof(ControlStateProperties));

	private static readonly PropertyIdentifier _translateXIdentifier = new PropertyIdentifier("TranslateX", typeof(ControlStateProperties));

	private static readonly PropertyIdentifier _translateYIdentifier = new PropertyIdentifier("TranslateY", typeof(ControlStateProperties));

	private static readonly PropertyIdentifier _visibilityIdentifier = new PropertyIdentifier("Visibility");

	private static readonly PropertyIdentifier _opacityIdentifier = new PropertyIdentifier("Opacity");

	private static readonly PropertyIdentifier _isHitTestVisibleIdentifier = new PropertyIdentifier("IsHitTestVisible");

	public bool NoStretch { get; set; }

	public new bool IsCandidatePath => false;

	public new bool ShowLabel => false;

	bool IDropObject.IsDropObject => true;

	public override bool DropDefaultTerminal => false;

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		if (IsPropertyAggregated(propIdent))
		{
			foreach (XamlElement child in Children)
			{
				if (child.PropertyExists(propIdent))
				{
					child.SetValueProperty(propIdent, value, useTransactions);
				}
			}
		}
		base.SetValueProperty(propIdent, value, useTransactions);
	}

	private bool IsPropertyAggregated(PropertyIdentifier ident)
	{
		if (ident != PropertyIdentifier.Width && ident != PropertyIdentifier.Height && ident != PropertyIdentifier.CanvasLeft && ident != PropertyIdentifier.CanvasTop && ident != PropertyIdentifier.RenderTransform && ident != PropertyIdentifier.Margin && ident != _renderTransformOriginIdentifier && ident != _animationsIdentifier && ident != _eventsIdentifier && ident != _rotationAngleIdentifier && ident != _scaleXIdentifier && ident != _scaleYIdentifier && ident != _skewXIdentifier && ident != _skewYIdentifier && ident != _translateXIdentifier && ident != _translateYIdentifier && ident != PropertyIdentifier.MaxWidth && ident != PropertyIdentifier.MaxHeight && ident != PropertyIdentifier.MinHeight && ident != PropertyIdentifier.MinWidth && ident != _visibilityIdentifier && ident != _opacityIdentifier && ident != _isHitTestVisibleIdentifier)
		{
			return (object)ident.AttachedType != ReflectedType;
		}
		return false;
	}
}
