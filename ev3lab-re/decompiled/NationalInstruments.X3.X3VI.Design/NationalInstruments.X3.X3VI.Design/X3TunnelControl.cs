using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public partial class X3TunnelControl : UserControl, IElementPresentation, IProvideTerminalVisuals
{
	public static readonly string TunnelTerminalResourceName = "TunnelTerminalVisual";




	public X3TunnelViewModel ViewModel => ((FrameworkElement)this).DataContext as X3TunnelViewModel;

	public Tunnel Tunnel => DesignerNodeProperties.GetModelElement((DependencyObject)(object)this) as Tunnel;

	public bool ShouldShowTerminalNames => false;

	public bool ShouldShowTerminalOptions => false;

	public X3TunnelControl()
	{
		InitializeComponent();
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, element);
		if (((FrameworkElement)this).DataContext == null)
		{
			((FrameworkElement)this).DataContext = new X3TunnelViewModel(element);
		}
		return ViewModel;
	}

	public void InitializeElement(Element element)
	{
	}

	public FrameworkElement CreateTerminalVisual(Terminal terminal)
	{
		TerminalWiringControl result = null;
		object obj = ((FrameworkElement)(object)this).TryFindResource(TunnelTerminalResourceName);
		DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
		if (val != null)
		{
			result = (TerminalWiringControl)(object)val.LoadContent();
		}
		return (FrameworkElement)(object)result;
	}

}
