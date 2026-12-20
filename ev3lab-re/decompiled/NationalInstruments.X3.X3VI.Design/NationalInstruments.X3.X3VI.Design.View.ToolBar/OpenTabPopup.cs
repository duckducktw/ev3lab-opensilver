using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.ToolBar;

public partial class OpenTabPopup : UserControl
{
	public class HelpfulWrapper
	{
		public const string ProjectPropertiesGuid = "D4C2B392-339C-4A42-883E-F0EE9E02210B";

		public string Text
		{
			get
			{
				if (IsProjectProperties)
				{
					return GeneralEditor.TooltipProjectProperties;
				}
				return Identifier;
			}
		}

		public string Identifier { get; private set; }

		public bool IsProjectProperties => Identifier == "D4C2B392-339C-4A42-883E-F0EE9E02210B";

		public HelpfulWrapper(string identifier)
		{
			Identifier = identifier;
		}
	}

	private PopupOverlay _popup;




	[Import]
	public EditorHelpers EditorHelpers { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	public OpenTabPopup(IEnumerable<string> openTabs)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		InitializeComponent();
		IEnumerable<HelpfulWrapper> itemsSource = from t in "D4C2B392-339C-4A42-883E-F0EE9E02210B".SingleItemAsEnumerable().Concat(openTabs)
			select new HelpfulWrapper(t);
		((ItemsControl)ListBox).ItemsSource = itemsSource;
		((FrameworkElement)this).SizeChanged += OpenTabPopup_SizeChanged;
	}

	private void OpenTabPopup_SizeChanged(object sender, EventArgs e)
	{
		UpdateMenuBound();
	}

	private void UpdateMenuBound()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Rect uIElementBounds = UIHelpers.GetUIElementBounds(UIHelpers.RootVisual);
		Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)this, (FrameworkElement)UIHelpers.RootVisual);
		if (visualRect.Right > uIElementBounds.Right)
		{
			((FrameworkElement)LayoutRoot).Margin = new Thickness(0.0 - ((FrameworkElement)this).ActualWidth + 22.0, 0.0, 0.0, 0.0);
		}
	}

	internal void Initialize(PopupOverlay popup, ICompositionHost host)
	{
		_popup = popup;
		host.CompositionContainer.SatisfyImportsOnce(this);
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count > 0)
		{
			HelpfulWrapper helpfulWrapper = (HelpfulWrapper)e.AddedItems[0];
			if (helpfulWrapper.IsProjectProperties)
			{
				((StudioWindow)(object)UserInterface.ActiveRootVisual).GetCommandForWindow(WelcomeRootWindow.WelcomeWindowID).Execute(null);
			}
			else
			{
				string identifier = helpfulWrapper.Identifier;
				EditorHelpers.OpenDocumentInEditor(identifier);
			}
			_popup.ClosePopup();
		}
	}

}
