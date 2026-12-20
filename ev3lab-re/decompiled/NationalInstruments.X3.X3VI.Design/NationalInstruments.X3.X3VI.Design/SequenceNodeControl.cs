using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public partial class SequenceNodeControl : UserControl, IElementPresentation, IProvideTerminalVisuals, ISelectableItem, ISelectableChildItem
{
	public static readonly string SequenceTerminalResourceName = "SequenceTerminalVisual";





	public SequenceNode SequenceNode
	{
		get
		{
			if (ViewModel == null)
			{
				return null;
			}
			return ViewModel.SequenceNode;
		}
	}

	public SequenceNodeViewModel ViewModel => ((FrameworkElement)this).DataContext as SequenceNodeViewModel;

	public bool ShouldShowTerminalNames => false;

	public bool ShouldShowTerminalOptions => true;

	public bool ShowStandardSelectionAdorner => false;

	public Element SelectableParentElement => SequenceNode.ConfigurableCaseStructure;

	public SequenceNodeControl()
	{
		InitializeComponent();
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (((FrameworkElement)this).DataContext == null)
		{
			((FrameworkElement)this).DataContext = new SequenceNodeViewModel(element);
		}
		DesignerNodeProperties.SetMoveable((DependencyObject)(object)this, moveable: false);
		return (IElementViewModel)((FrameworkElement)this).DataContext;
	}

	private void Bump_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateGeometry();
	}

	private void UpdateGeometry()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Rect val = default;
		val = ((SequenceNode.Direction != Direction.Input) ? UIHelpers.GetVisualRect((UIElement)(object)SequenceOut, (FrameworkElement)(object)this) : UIHelpers.GetVisualRect((UIElement)(object)SequenceIn, (FrameworkElement)(object)this));
		if (val.Height > 0.0 && val.Width > 0.0)
		{
			((FrameworkElement)SequenceIn).SizeChanged -= Bump_SizeChanged;
			((FrameworkElement)SequenceOut).SizeChanged -= Bump_SizeChanged;
			SequenceNode.ConfigurableCaseStructure.UpdateSequenceDimensions(new Point(val.Width, val.Height), SequenceNode);
		}
	}

	public void InitializeElement(Element element)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		((FrameworkElement)SequenceIn).SizeChanged += Bump_SizeChanged;
		((FrameworkElement)SequenceOut).SizeChanged += Bump_SizeChanged;
		UpdateGeometry();
	}

	public FrameworkElement CreateTerminalVisual(Terminal terminal)
	{
		if (terminal.Parent == SequenceNode)
		{
			TerminalWiringControl terminalWiringControl = null;
			object obj = ((FrameworkElement)(object)this).TryFindResource(SequenceTerminalResourceName);
			DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
			if (val != null)
			{
				terminalWiringControl = (TerminalWiringControl)(object)val.LoadContent();
			}
			if (SequenceNode.Direction == Direction.Output)
			{
				terminalWiringControl.OverrideTerminalSizing((FrameworkElement)(object)SequenceOut.WireableRegion);
			}
			return (FrameworkElement)(object)terminalWiringControl;
		}
		return null;
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	public void Deselect()
	{
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

}
