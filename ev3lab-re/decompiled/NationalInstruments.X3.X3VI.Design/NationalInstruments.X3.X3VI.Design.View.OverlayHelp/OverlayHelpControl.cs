using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.X3VI.Design.View.App;

namespace NationalInstruments.X3.X3VI.Design.View.OverlayHelp;

public partial class OverlayHelpControl : UserControl
{
	private RootView _rootView;

	private int _textPadding = 12;






















	[Import]
	public IOpenUrlHelper OpenUrlHelper { get; set; }

	[Import]
	public X3LanguageProvider X3LanguageProvider { get; set; }

	public OverlayHelpControl()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += OverlayHelpControlLoaded;
	}

	private void OverlayHelpControlLoaded(object sender, RoutedEventArgs routedEventArgs)
	{
		_rootView = ((IRootView)UIHelpers.RootVisual).RootView;
		_rootView.ViewModel.HostWrapper.Host.CompositionContainer.SatisfyImportsOnce(this);
		((FrameworkElement)CurriculumPacksTextBlock).Width = ((FrameworkElement)CurriculumPacksTextBlock).ActualWidth + (double)_textPadding;
		((FrameworkElement)OpenProjectTextBlock).Width = ((FrameworkElement)OpenProjectTextBlock).ActualWidth + (double)_textPadding;
		((FrameworkElement)ModeTextBlock).Width = ((FrameworkElement)ModeTextBlock).ActualWidth + (double)_textPadding;
		((FrameworkElement)ConfigureParametersTextBlock).Width = ((FrameworkElement)ConfigureParametersTextBlock).ActualWidth + (double)_textPadding;
		((FrameworkElement)ConfigurePortsTextBlock).Width = ((FrameworkElement)ConfigurePortsTextBlock).ActualWidth + (double)_textPadding;
	}

	public void Close()
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)HelpContent).Children).Clear();
		((UIElement)StaticBlocksHelp).Visibility = (Visibility)1;
		((UIElement)StaticLobbyHelp).Visibility = (Visibility)1;
		((UIElement)OverlayHelpRoot).Visibility = (Visibility)1;
	}

	public void Show(OverlayHelpLocation location)
	{
		if (location == OverlayHelpLocation.Lobby)
		{
			OverlayHelpCatalog.AttachOverlayHelpToLobbyItems();
			DisplayLobbyStaticImage();
		}
		else
		{
			OverlayHelpCatalog.AttachOverlayHelpToEditorItems();
			DisplayEditorStaticImage();
		}
		IEnumerable<FrameworkElement> enumerable = VisualTreeWalker.FindVisualChildren<FrameworkElement>((DependencyObject)(object)_rootView, (Func<FrameworkElement, bool>)ShouldDisplayHelp);
		foreach (FrameworkElement item in enumerable)
		{
			if (OverlayHelpCatalog.OverlayHelpDictionary.TryGetValue(OverlayHelp.GetId((DependencyObject)(object)item), out var value) && (value.Location == location || value.Location == OverlayHelpLocation.Both))
			{
				LayoutArrowAndText(item, value);
			}
		}
		ConstrainHelpContentToWindow();
		((UIElement)OverlayHelpRoot).Visibility = (Visibility)0;
	}

	private void LayoutArrowAndText(FrameworkElement visual, OverlayHelpLayout overlayHelpLayout)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Expected Obj, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Expected Obj, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected Obj, but got Unknown
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Expected Obj, but got Unknown
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		Point val = ((UIElement)visual).TransformToVisual((UIElement)(object)_rootView).Transform(new Point(0.0, 0.0));
		Thickness margin = new Thickness(val.X, val.Y, 0.0, 0.0);
		int num = 32;
		int num2 = 54;
		RotateTransform val2 = new RotateTransform();
		string text = "/NationalInstruments.X3.X3VI.Design;component/View/OverlayHelp/resources/";
		switch (overlayHelpLayout.ArrowDirection)
		{
		case OverlayHelpArrowDirection.Right:
			num = 54;
			num2 = 32;
			margin.Top += (visual.ActualHeight - (double)num2) / 2.0;
			margin.Left -= (double)num;
			text += "RightArrowSmall.png";
			break;
		case OverlayHelpArrowDirection.Down:
			margin.Top -= (double)num2;
			margin.Left += (visual.ActualWidth - (double)num) / 2.0;
			text += "DownArrowSmall.png";
			break;
		case OverlayHelpArrowDirection.DownRight:
			margin.Top -= (double)num2 / 2.0;
			margin.Left -= (double)(num + 10);
			text += "DownArrowSmall.png";
			val2.Angle = 315.0;
			val2.CenterX = 0.0;
			val2.CenterY = 0.0;
			break;
		case OverlayHelpArrowDirection.DownLeft:
			margin.Top -= 40.0;
			margin.Left += (double)(num + 10);
			text += "DownArrowSmall.png";
			val2.Angle = 45.0;
			val2.CenterX = 0.0;
			val2.CenterY = 0.0;
			break;
		case OverlayHelpArrowDirection.UpLeft:
			text += "UpArrowSmall.png";
			margin.Top += visual.ActualHeight;
			margin.Left += visual.ActualWidth / 2.0;
			val2.Angle = 315.0;
			val2.CenterX = 0.0;
			val2.CenterY = 0.0;
			break;
		case OverlayHelpArrowDirection.UpRight:
			text += "UpArrowSmall.png";
			margin.Top += visual.ActualHeight - 5.0;
			margin.Left += (visual.ActualWidth - (double)num) / 2.0 - 5.0;
			val2.Angle = 45.0;
			val2.CenterX = (double)num / 2.0;
			val2.CenterY = 0.0;
			break;
		default:
			text += "UpArrowSmall.png";
			margin.Top += visual.ActualHeight;
			break;
		}
		Image val3 = new Image();
		((FrameworkElement)val3).Margin = margin;
		((FrameworkElement)val3).Width = num;
		((FrameworkElement)val3).Height = num2;
		((FrameworkElement)val3).VerticalAlignment = (VerticalAlignment)0;
		((FrameworkElement)val3).HorizontalAlignment = (HorizontalAlignment)0;
		val3.Source = (ImageSource)new BitmapImage(new Uri(text, UriKind.Relative));
		((UIElement)val3).RenderTransform = (Transform)(object)val2;
		Image val4 = val3;
		TextBlock val5 = new TextBlock();
		val5.Text = overlayHelpLayout.HelpText;
		val5.Foreground = (Brush)new SolidColorBrush(Colors.White);
		((FrameworkElement)val5).Width = overlayHelpLayout.MaxTextWidth;
		((FrameworkElement)val5).VerticalAlignment = (VerticalAlignment)0;
		((FrameworkElement)val5).HorizontalAlignment = (HorizontalAlignment)0;
		val5.FontSize = 12.0;
		val5.TextAlignment = (TextAlignment)0;
		val5.TextWrapping = (TextWrapping)2;
		TextBlock val6 = val5;
		((FrameworkElement)val6).Width = ((FrameworkElement)val6).ActualWidth + (double)_textPadding;
		switch (overlayHelpLayout.ArrowDirection)
		{
		case OverlayHelpArrowDirection.Right:
		{
			Thickness margin14 = ((FrameworkElement)val4).Margin;
			double num9 = margin14.Left - ((FrameworkElement)val6).Width;
			Thickness margin15 = ((FrameworkElement)val4).Margin;
			((FrameworkElement)val6).Margin = new Thickness(num9, margin15.Top - (((FrameworkElement)val6).ActualHeight - ((FrameworkElement)val4).Height) / 2.0, 0.0, 0.0);
			break;
		}
		case OverlayHelpArrowDirection.Down:
		{
			Thickness margin12 = ((FrameworkElement)val4).Margin;
			double num8 = margin12.Left - (((FrameworkElement)val6).Width - ((FrameworkElement)val4).Width) / 2.0;
			Thickness margin13 = ((FrameworkElement)val4).Margin;
			((FrameworkElement)val6).Margin = new Thickness(num8, margin13.Top - ((FrameworkElement)val6).ActualHeight, 0.0, 0.0);
			break;
		}
		case OverlayHelpArrowDirection.DownRight:
		{
			Thickness margin10 = ((FrameworkElement)val4).Margin;
			double num7 = margin10.Left - (((FrameworkElement)val6).Width - ((FrameworkElement)val4).Width) / 2.0;
			Thickness margin11 = ((FrameworkElement)val4).Margin;
			((FrameworkElement)val6).Margin = new Thickness(num7, margin11.Top - ((FrameworkElement)val6).ActualHeight - 10.0, 0.0, 0.0);
			break;
		}
		case OverlayHelpArrowDirection.DownLeft:
		{
			Thickness margin8 = ((FrameworkElement)val4).Margin;
			double num6 = margin8.Left - (((FrameworkElement)val6).Width - ((FrameworkElement)val4).Width) / 2.0;
			Thickness margin9 = ((FrameworkElement)val4).Margin;
			((FrameworkElement)val6).Margin = new Thickness(num6, margin9.Top - ((FrameworkElement)val6).ActualHeight, 0.0, 0.0);
			break;
		}
		case OverlayHelpArrowDirection.UpLeft:
		{
			Thickness margin6 = ((FrameworkElement)val4).Margin;
			double num5 = margin6.Left + ((FrameworkElement)val4).Width - (((FrameworkElement)val6).Width - ((FrameworkElement)val4).Width) / 2.0;
			Thickness margin7 = ((FrameworkElement)val4).Margin;
			((FrameworkElement)val6).Margin = new Thickness(num5, margin7.Top + ((FrameworkElement)val4).Height / 2.0, 0.0, 0.0);
			break;
		}
		case OverlayHelpArrowDirection.UpRight:
		{
			Thickness margin4 = ((FrameworkElement)val4).Margin;
			double num4 = margin4.Left - 10.0 - ((FrameworkElement)val6).Width / 2.0;
			Thickness margin5 = ((FrameworkElement)val4).Margin;
			((FrameworkElement)val6).Margin = new Thickness(num4, margin5.Top + ((FrameworkElement)val4).Height / 2.0 + 5.0, 0.0, 0.0);
			break;
		}
		default:
		{
			Thickness margin2 = ((FrameworkElement)val4).Margin;
			double num3 = margin2.Left - (((FrameworkElement)val6).Width - ((FrameworkElement)val4).Width) / 2.0;
			Thickness margin3 = ((FrameworkElement)val4).Margin;
			((FrameworkElement)val6).Margin = new Thickness(num3, margin3.Top + ((FrameworkElement)val4).Height, 0.0, 0.0);
			break;
		}
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)HelpContent).Children).Add((UIElement)(object)val6);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)HelpContent).Children).Add((UIElement)(object)val4);
	}

	private void DisplayEditorStaticImage()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		int num = 930;
		int num2 = 560;
		if (!(((FrameworkElement)_rootView).ActualHeight < (double)num2))
		{
			int num3 = 191;
			int num4;
			double num5;
			if (((FrameworkElement)_rootView).ActualWidth < (double)num)
			{
				BlocksImage.Source = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/View/OverlayHelp/resources/Blocks.png", UriKind.Relative));
				((FrameworkElement)BlocksImage).Width = 363.0;
				((FrameworkElement)BlocksImage).Height = 93.0;
				((UIElement)ConfigureParametersArrow).Visibility = (Visibility)1;
				((UIElement)ConfigureParametersTextBlock).Visibility = (Visibility)1;
				num4 = 170;
				num5 = CalculateStaticImageLeftShift(num3, 290);
			}
			else
			{
				string uriString = "/NationalInstruments.X3.X3VI.Design;component/View/OverlayHelp/resources/" + X3LanguageProvider.LanguageString + "/blocks_extras.png";
				BlocksImage.Source = (ImageSource)new BitmapImage(new Uri(uriString, UriKind.Relative));
				((FrameworkElement)BlocksImage).Width = 506.0;
				((FrameworkElement)BlocksImage).Height = 329.0;
				((UIElement)ConfigureParametersArrow).Visibility = (Visibility)0;
				((UIElement)ConfigureParametersTextBlock).Visibility = (Visibility)0;
				num4 = 38;
				num5 = CalculateStaticImageLeftShift(num3, 400);
			}
			double num6 = (double)num3 - num5;
			((FrameworkElement)BlocksImage).Margin = new Thickness(num6, (double)num4, 0.0, 0.0);
			((FrameworkElement)ModeArrow).Margin = new Thickness(num6 + 20.0, 263.0, 0.0, 0.0);
			((FrameworkElement)ModeTextBlock).Margin = new Thickness(num6 + 10.0 - (((FrameworkElement)ModeTextBlock).ActualWidth - ((FrameworkElement)ModeArrow).Width) / 2.0, ((FrameworkElement)ModeArrow).Height + 258.0, 0.0, 0.0);
			((FrameworkElement)ConfigurePortsArrow).Margin = new Thickness(num6 + 158.0, 120.0, 0.0, 0.0);
			((FrameworkElement)ConfigurePortsTextBlock).Margin = new Thickness(num6 + 147.0 - (((FrameworkElement)ConfigurePortsTextBlock).ActualWidth - ((FrameworkElement)ConfigurePortsArrow).Width) / 2.0, 120.0 - ((FrameworkElement)ConfigurePortsTextBlock).ActualHeight, 0.0, 0.0);
			((FrameworkElement)ConfigureParametersArrow).Margin = new Thickness(num6 + 120.0, 288.0, 0.0, 0.0);
			TextBlock configureParametersTextBlock = ConfigureParametersTextBlock;
			Thickness margin = ((FrameworkElement)ConfigureParametersArrow).Margin;
			double num7 = margin.Left + ((FrameworkElement)ConfigureParametersArrow).Width;
			Thickness margin2 = ((FrameworkElement)ConfigureParametersArrow).Margin;
			((FrameworkElement)configureParametersTextBlock).Margin = new Thickness(num7, margin2.Top + (((FrameworkElement)ConfigureParametersArrow).Height - ((FrameworkElement)ConfigureParametersTextBlock).ActualHeight) / 2.0, 0.0, 0.0);
			((UIElement)StaticBlocksHelp).Visibility = (Visibility)0;
		}
	}

	private void DisplayLobbyStaticImage()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		double num = ((FrameworkElement)_rootView).ActualHeight / 2.0 - 60.0;
		int num2 = 16;
		((FrameworkElement)LobbyStartImage).Margin = new Thickness((double)num2, num + 24.0, 0.0, 0.0);
		((FrameworkElement)LobbyArrowImage).Margin = new Thickness((double)num2 + ((FrameworkElement)LobbyStartImage).Width + 5.0, num + 30.0, 0.0, 0.0);
		((FrameworkElement)LobbyArrowImage).Width = CalculateLobbyArrowWidth();
		((FrameworkElement)LobbyContentPackImage).Margin = new Thickness((double)num2 + ((FrameworkElement)LobbyStartImage).Width + ((FrameworkElement)LobbyArrowImage).Width + 2.0, num, 0.0, 0.0);
		((FrameworkElement)CurriculumPacksArrow).Margin = new Thickness(70.0, num - 25.0, 0.0, 0.0);
		((FrameworkElement)CurriculumPacksTextBlock).Margin = new Thickness(75.0 - ((FrameworkElement)CurriculumPacksTextBlock).ActualWidth / 2.0, num - 25.0 - ((FrameworkElement)CurriculumPacksTextBlock).ActualHeight, 0.0, 0.0);
		((FrameworkElement)OpenProjectArrow).Margin = new Thickness(505.0, num - ((FrameworkElement)OpenProjectArrow).Height, 0.0, 0.0);
		TextBlock openProjectTextBlock = OpenProjectTextBlock;
		Thickness margin = ((FrameworkElement)OpenProjectArrow).Margin;
		((FrameworkElement)openProjectTextBlock).Margin = new Thickness(margin.Left + 5.0 - ((FrameworkElement)OpenProjectTextBlock).ActualWidth / 2.0, num - ((FrameworkElement)OpenProjectArrow).Height - ((FrameworkElement)OpenProjectTextBlock).ActualHeight, 0.0, 0.0);
		((UIElement)StaticLobbyHelp).Visibility = (Visibility)0;
	}

	private double CalculateStaticImageLeftShift(int marginLeft, int marginRight)
	{
		double num = (double)marginLeft + ((FrameworkElement)BlocksImage).Width - (((FrameworkElement)_rootView).ActualWidth - (double)marginRight);
		if (num < 0.0)
		{
			return 0.0;
		}
		int num2 = marginLeft - 20;
		if (num > (double)num2)
		{
			return num2;
		}
		return num;
	}

	private double CalculateLobbyArrowWidth()
	{
		double num = 250.0;
		double num2 = 198.0;
		int num3 = 900;
		int num4 = 420;
		if (((FrameworkElement)_rootView).ActualWidth <= (double)num3)
		{
			num = (((FrameworkElement)_rootView).ActualWidth - (double)num4) / 2.0;
		}
		if (num < num2)
		{
			num = num2;
		}
		return num;
	}

	private void ConstrainHelpContentToWindow()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		double num = 10.0;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)HelpContent).Children)
		{
			FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
			if (val != null)
			{
				Thickness margin = val.Margin;
				double num2 = num;
				double num3 = num;
				bool flag = false;
				bool flag2 = false;
				if (margin.Left < num)
				{
					flag = true;
				}
				else if (margin.Left + val.Width > ((FrameworkElement)_rootView).ActualWidth)
				{
					num2 = ((FrameworkElement)_rootView).ActualWidth - val.ActualWidth - 2.0 * num;
					flag = true;
				}
				if (margin.Top < num)
				{
					flag2 = true;
				}
				else if (margin.Top + val.ActualHeight + num > ((FrameworkElement)_rootView).ActualHeight)
				{
					num3 = ((FrameworkElement)_rootView).ActualHeight - val.ActualHeight - num;
					flag2 = true;
				}
				if (flag || flag2)
				{
					val.Margin = new Thickness(flag ? num2 : margin.Left, flag2 ? num3 : margin.Top, 0.0, 0.0);
				}
			}
		}
	}

	private bool ShouldDisplayHelp(FrameworkElement visual)
	{
		if (OverlayHelp.GetId((DependencyObject)(object)visual) > 0 && visual.ActualHeight > 0.0 && visual.ActualWidth > 0.0)
		{
			return ((UIElement)visual).IsHitTestVisible;
		}
		return false;
	}

	private void OpenLearnMoreLink(object sender, MouseButtonEventArgs e)
	{
		if (OpenUrlHelper != null)
		{
			OpenUrlHelper.OpenUrl("ev3Help://editor");
		}
	}

	private void OverlayHelpRoot_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		Close();
	}

}
