using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Divelements.SandRibbon;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.SourceModel.Shell;

public partial class StandardPaletteRibbonBar : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{
	public static readonly RibbonCommand PaletteCommand = DocumentCommands.CreateRibbonCommand("Palette", typeof(StandardPaletteRibbonBar), "Shell/Images/Palette.png", "Shell/Images/Palette.png");

	private DesignerPalette _activePalette;





	private DesignerPalette ActivePalette
	{
		get
		{
			return _activePalette;
		}
		set
		{
			if (_activePalette != null)
			{
				_activePalette.PaletteElementSelected -= HandlePaletteElementSelected;
			}
			_activePalette = value;
			if (_activePalette != null)
			{
				_activePalette.PaletteElementSelected += HandlePaletteElementSelected;
			}
		}
	}

	public StandardPaletteRibbonBar()
	{
		InitializeComponent();
		InitPalette();
		_popup.BeforeOpen += HandleBeforeOpen;
	}

	private void HandleBeforeOpen(object sender, BeforeOpenEventArgs e)
	{
		InitializePopup();
	}

	private void InitPalette()
	{
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(PaletteCommand, OnPalette, CanShowPalette));
		_button.Command = PaletteCommand;
		_palette.Options.Layout = PaletteLayout.Horizontal;
		_palette.Options.SupportsDropImage = false;
		_palette.ActivePaletteChanged += OnActivePaletteChanged;
		ActivePalette = _palette.ActivePalette;
	}

	private void InitializePopup()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		IUserInterface userInterface = ((DependencyObject)(object)this).GetUserInterface();
		if (userInterface != null)
		{
			ICompositionHost host = ((DependencyObject)(object)this).GetHost();
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(host);
			DependencyObject activeRootVisual = userInterface.ActiveRootVisual;
			FrameworkElement val = (FrameworkElement)(object)((activeRootVisual is FrameworkElement) ? activeRootVisual : null);
			if (activeDesigner != null)
			{
				double width = ((FrameworkElement)activeDesigner).ActualWidth - 100.0;
				double actualHeight = ((FrameworkElement)activeDesigner).ActualHeight;
				((FrameworkElement)_palette).MaxHeight = ((FrameworkElement)activeDesigner).ActualHeight - 100.0;
				((FrameworkElement)_palette).MaxWidth = ((FrameworkElement)activeDesigner).ActualWidth - 100.0;
				((FrameworkElement)_palette).Width = width;
				((FrameworkElement)_palette).Height = actualHeight;
				Point val2 = ((UIElement)(object)activeDesigner).TranslatePoint(new Point(((FrameworkElement)activeDesigner).ActualWidth, 0.0), (UIElement)(object)val);
				((FrameworkElement)_popup).Margin = new Thickness(0.0, 0.0, val.ActualWidth - val2.X + 50.0, 0.0);
			}
		}
	}

	private void HandlePaletteElementSelected(object sender, PaletteElementEventArgs e)
	{
		ICompositionHost host = ((DependencyObject)(object)this).GetHost();
		DesignerEditControl designerEditControl = DesignerEditControl.GetActiveDesigner(host);
		if (designerEditControl != null)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((Control)designerEditControl).Focus();
			}));
		}
	}

	private void OnActivePaletteChanged(object sender, EventArgs e)
	{
		ActivePalette = _palette.ActivePalette;
	}

	private void CanShowPalette(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		ICompositionHost host = ((DependencyObject)(object)this).GetHost();
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(host);
		if (host != null && activeDesigner != null)
		{
			string paletteBaseName = activeDesigner.PaletteBaseName;
			DesignerPaletteBase paletteBase = host.CompositionContainer.GetExportedValue<DesignerPaletteController>().GetPaletteBase(paletteBaseName);
			if (paletteBase != null)
			{
				e.CanExecute = paletteBase.Elements.Any();
			}
		}
	}

	private void OnPalette(object sender, ExecutedRoutedEventArgs e)
	{
	}

}
