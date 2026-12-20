using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public partial class ConfigurableWhileLoopControl : UserControl, ISelectableItem, IElementPresentation, IProvideTerminalVisuals
{
	private WhileLoopEditor _editor;

	public static readonly string SequenceTerminalResourceName = "SequenceTerminalVisual";




	public ConfigurableWhileLoop Model => ((IElementViewModel)((FrameworkElement)this).DataContext).Element as ConfigurableWhileLoop;

	public ConfigurableWhileLoopViewModel ViewModel => ((FrameworkElement)this).DataContext as ConfigurableWhileLoopViewModel;

	public WhileLoopEditor Editor
	{
		get
		{
			return _editor;
		}
		private set
		{
			if (Editor != null)
			{
				((UIElement)(object)this).GetCommandBindings().Clear();
			}
			_editor = value;
			if (Editor != null)
			{
				Editor.AddCommandBindings((UIElement)(object)this);
			}
		}
	}

	public bool ShowStandardSelectionAdorner => false;

	public bool ShouldShowTerminalNames => false;

	public bool ShouldShowTerminalOptions => true;

	public ConfigurableWhileLoopControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor = new WhileLoopEditor(Model);
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Editor = null;
	}

	public void Deselect()
	{
		ViewModel.IsSelected = false;
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
		if (hardSelect)
		{
			ViewModel.IsSelected = true;
		}
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Rule doesn't like WhileLoopEditor returned as part of Adorner")]
	public Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.All);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (((FrameworkElement)this).DataContext == null)
		{
			((FrameworkElement)this).DataContext = new ConfigurableWhileLoopViewModel(element);
		}
		Editor = new WhileLoopEditor(Model);
		return (IElementViewModel)((FrameworkElement)this).DataContext;
	}

	private void ConfigurableWhileLoopBump_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateGeometry();
	}

	private void UpdateGeometry()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		SequenceInWiringBump seqInputVisual = _configurableWhileLoopView.SeqInputVisual;
		Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)seqInputVisual, (FrameworkElement)(object)this);
		SequenceOutWiringBump seqOutputVisual = _configurableWhileLoopView.SeqOutputVisual;
		Rect visualRect2 = UIHelpers.GetVisualRect((UIElement)(object)seqOutputVisual, (FrameworkElement)(object)this);
		if (visualRect.Height > 0.0 && visualRect.Width > 0.0 && visualRect2.Height > 0.0 && visualRect2.Width > 0.0 && !double.IsNaN(((FrameworkElement)this).Width) && !double.IsNaN(((FrameworkElement)this).Height))
		{
			((FrameworkElement)seqInputVisual).SizeChanged -= ConfigurableWhileLoopBump_SizeChanged;
			((FrameworkElement)seqOutputVisual).SizeChanged -= ConfigurableWhileLoopBump_SizeChanged;
			((FrameworkElement)this).SizeChanged -= ConfigurableWhileLoopBump_SizeChanged;
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("SizeAndPlaceTerminals", TransactionPurpose.NonUser);
			Model.SequenceInTerminal.Left = visualRect.Left;
			Model.SequenceInTerminal.Width = visualRect.Width;
			Model.SequenceInTerminal.Height = visualRect.Height;
			Model.SequenceOutTerminal.Left = visualRect2.Left;
			Model.SequenceOutTerminal.Width = visualRect2.Width;
			Model.SequenceOutTerminal.Height = visualRect2.Height;
			activeTransaction.Commit();
		}
	}

	public void InitializeElement(Element element)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		((FrameworkElement)_configurableWhileLoopView.SeqInputVisual).SizeChanged += ConfigurableWhileLoopBump_SizeChanged;
		((FrameworkElement)_configurableWhileLoopView.SeqOutputVisual).SizeChanged += ConfigurableWhileLoopBump_SizeChanged;
		((FrameworkElement)this).SizeChanged += ConfigurableWhileLoopBump_SizeChanged;
		UpdateGeometry();
	}

	public FrameworkElement CreateTerminalVisual(Terminal terminal)
	{
		if (terminal.Parent == Model)
		{
			TerminalWiringControl terminalWiringControl = null;
			object obj = ((FrameworkElement)(object)this).TryFindResource(SequenceTerminalResourceName);
			DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
			if (val != null)
			{
				terminalWiringControl = (TerminalWiringControl)(object)val.LoadContent();
			}
			if (terminal == Model.SequenceOutTerminal)
			{
				terminalWiringControl.OverrideTerminalSizing((FrameworkElement)(object)_configurableWhileLoopView.SeqOutputVisual.WireableRegion);
			}
			return (FrameworkElement)(object)terminalWiringControl;
		}
		return null;
	}

}
