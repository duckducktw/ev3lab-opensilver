using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalInterruptSelectorCore : UserControl
{
	private IPopupControl<string> _iPopupParent;




	[Import]
	public LoopNamesProvider LoopNamesProvider { get; set; }

	public IPopupControl<string> IPopupParent
	{
		get
		{
			return _iPopupParent;
		}
		set
		{
			_iPopupParent = value;
			TextBox.IPopupParent = _iPopupParent;
		}
	}

	public TerminalInterruptSelectorCore()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += TerminalInterruptSelector_Loaded;
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		TextBox.SetInfoForPopup(point, creator);
	}

	private void TerminalInterruptSelector_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= TerminalInterruptSelector_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			RefreshViewModel();
		}
	}

	private void RefreshViewModel()
	{
		List<LoopNameViewModel> newViewModel = new List<LoopNameViewModel>();
		IEnumerable<string> enumerable = LoopNamesProvider.Names;
		if (enumerable != null)
		{
			string match = enumerable.Where((string t) => t == X3Serialization.ParseString(IPopupParent.ControlValue)).FirstOrDefault();
			if (match != null)
			{
				newViewModel.Add(new LoopNameViewModel(match));
				enumerable = enumerable.Where((string t) => t != match);
			}
			enumerable.ForEach((string t) =>
			{
				newViewModel.Add(new LoopNameViewModel(t));
			});
		}
		((FrameworkElement)LayoutRoot).DataContext = newViewModel;
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			LoopNameViewModel loopNameViewModel = (LoopNameViewModel)e.AddedItems[0];
			IPopupParent.ControlValue = X3Serialization.Serialize(loopNameViewModel.Name);
			PopupControlHelpers.ClosePopup((UserControl)(object)this);
		}
	}

}
