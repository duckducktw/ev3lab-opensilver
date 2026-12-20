using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class MessageAdorner : Adorner
{
	private List<Message> _messages;

	private MessageAdornerControl _adornerControl;

	private VisualCollection _visualChildren;

	private Element _element;

	public Element MessageElement => _element;

	protected override int VisualChildrenCount => _visualChildren.Count;

	internal MessageAdorner(FrameworkElement visual, Element modelElement)
		: base((UIElement)(object)visual)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		_messages = new List<Message>();
		_element = modelElement;
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_adornerControl = new MessageAdornerControl();
		_visualChildren.Add((UIElement)(object)_adornerControl);
		((UIElement)_adornerControl).MouseLeftButtonDown += ShowMessages;
	}

	private void ShowMessages(object sender, MouseButtonEventArgs e)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite != null)
		{
			Control val = editSite.ShowToolWindow(StandardToolWindowIDs.MessageWindowID, activate: true);
			if (val != null)
			{
				IMessageWindow messageWindow = (IMessageWindow)val;
				messageWindow.HighlightMessages(_element.Messages);
				e.Handled = true;
			}
		}
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)_adornerControl).Measure(constraint);
		return default;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (AdornedElement is ICustomizeMessageHighlight { MessagePosition: var messagePosition })
		{
			GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
			Point val = adornerTransform.Transform(messagePosition);
			((UIElement)_adornerControl).Arrange(new Rect(val, ((UIElement)_adornerControl).DesiredSize));
		}
		else
		{
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)AdornedElement, (FrameworkElement)(object)this);
			visualBoundingRect = visualBoundingRect.Inflated(2.0, 2.0);
			((UIElement)_adornerControl).Arrange(visualBoundingRect);
		}
		return finalSize;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	private void UpdateMessageSeverity()
	{
		MessageSeverity messageSeverity = MessageSeverity.Information;
		foreach (Message message in _messages)
		{
			if (message.Severity > messageSeverity)
			{
				messageSeverity = message.Severity;
			}
		}
		_adornerControl.SetSeverity(messageSeverity);
	}

	public void AddMessage(Message message)
	{
		_messages.Add(message);
		UpdateMessageSeverity();
	}

	public bool RemoveMessage(Message message)
	{
		if (_messages.Contains(message))
		{
			_messages.Remove(message);
			UpdateMessageSeverity();
			return true;
		}
		return false;
	}

	public bool HasMessages()
	{
		return _messages.Count != 0;
	}
}
