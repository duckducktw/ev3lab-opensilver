using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Shapes;
using Divelements.SandRibbon;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class BlockNodeView : Control, IGetSizableFrameworkElement, ITextEditable
{
	private FrameworkElement _mainBlockPartGrid;

	private CanvasButton _startBlockButton;

	private CanvasButton _switchCaseTypeButton;

	private TextBlock _commentBlockTextBlock;

	private Border _commentBlockTextBorder;

	public static readonly DependencyProperty ExecutingProperty = DependencyProperty.Register("Executing", typeof(bool?), typeof(BlockNodeView), new PropertyMetadata((PropertyChangedCallback)ExecutingChanged));

	public FrameworkElement MainBlockPartGrid
	{
		get
		{
			return _mainBlockPartGrid;
		}
		private set
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			FrameworkElement mainBlockPartGrid = _mainBlockPartGrid;
			if (mainBlockPartGrid != null)
			{
				DesigntimeCanvas.ClearMouseDoubleClick((DependencyObject)(object)MainBlockPartGrid, MainBlockPartGridDoubleClick);
			}
			_mainBlockPartGrid = value;
			if (_mainBlockPartGrid != null)
			{
				DesigntimeCanvas.AddPreviewMouseDoubleClick((DependencyObject)(object)MainBlockPartGrid, MainBlockPartGridDoubleClick);
			}
		}
	}

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public Border PortSelector { get; private set; }

	public BlockModeIndicator BlockModeIndicator { get; private set; }

	private Path SeqOutputRollover { get; set; }

	public FrameworkElement SeqInputVisual { get; private set; }

	public SequenceOutWiringBump SeqOutputVisual { get; private set; }

	public CanvasButton StartBlockButton
	{
		get
		{
			return _startBlockButton;
		}
		set
		{
			if (_startBlockButton != null)
			{
				_startBlockButton.Activate -= StartBlockButton_Activate;
			}
			_startBlockButton = value;
			if (_startBlockButton != null)
			{
				_startBlockButton.Activate += StartBlockButton_Activate;
			}
		}
	}

	public CanvasButton SwitchCaseTypeButton
	{
		get
		{
			return _switchCaseTypeButton;
		}
		set
		{
			if (_switchCaseTypeButton != null)
			{
				_switchCaseTypeButton.Activate -= SwitchCaseTypeButton_Activate;
			}
			_switchCaseTypeButton = value;
			if (_switchCaseTypeButton != null)
			{
				_switchCaseTypeButton.Activate += SwitchCaseTypeButton_Activate;
			}
		}
	}

	public FrameworkElement TerminalList { get; private set; }

	public ItemsControl TerminalListElement { get; private set; }

	private BlockNodeViewModel ViewModel => ((FrameworkElement)this).DataContext as BlockNodeViewModel;

	public TextBlock CommentBlockTextBlock => _commentBlockTextBlock;

	public Border CommentBlockTextBorder => _commentBlockTextBorder;

	private Grid TerminalDockGrid { get; set; }

	protected Grid BlockGrid { get; set; }

	private Grid ExecutionHilightingGrid { get; set; }

	public FrameworkElement SizableFrameworkElement => (FrameworkElement)(object)BlockGrid;

	public BlockNodeView()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(BlockNodeView);
		((FrameworkElement)this).Loaded += BlockNodeView_FirstLoaded;
		((FrameworkElement)this).SetBinding(ExecutingProperty, new Binding("Executing"));
	}

	private static void ExecutingChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		BlockNodeView blockNodeView = (BlockNodeView)sender;
		blockNodeView.ExecutingChanged(e.NewValue != null && (bool)e.NewValue);
	}

	private void ExecutingChanged(bool executing)
	{
		if (ExecutionHilightingGrid != null)
		{
			if (executing)
			{
				VisualStateManager.GoToState((Control)(object)this, "AnimateExecutionHilighting", true);
			}
			else
			{
				VisualStateManager.GoToState((Control)(object)this, "NormalExecutionHilighting", true);
			}
		}
	}

	private void MainBlockPartGridDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (ConfigTokens.DeveloperMode || (ViewModel.IsMyBlock && !ViewModel.IsAccessor))
		{
			ViewModel.OpenTarget((DependencyObject)(object)_mainBlockPartGrid);
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		MainBlockPartGrid = (FrameworkElement)base.GetTemplateChild("MainBlockPartGrid");
		PortSelector = (Border)base.GetTemplateChild("PortSelector");
		BlockModeIndicator = (BlockModeIndicator)(object)base.GetTemplateChild("BlockModeIndicator");
		SeqInputVisual = (FrameworkElement)base.GetTemplateChild("SeqInputVisual");
		SeqOutputVisual = (SequenceOutWiringBump)(object)base.GetTemplateChild("SeqOutputVisual");
		StartBlockButton = (CanvasButton)(object)base.GetTemplateChild("StartBlockButton");
		SwitchCaseTypeButton = (CanvasButton)(object)base.GetTemplateChild("SwitchCaseTypeButton");
		TerminalList = (FrameworkElement)base.GetTemplateChild("TerminalList");
		TerminalListElement = (ItemsControl)base.GetTemplateChild("TerminalListElement");
		TerminalDockGrid = (Grid)base.GetTemplateChild("TerminalDockGrid");
		ExecutionHilightingGrid = (Grid)base.GetTemplateChild("ExecutionHilightingGrid");
		_commentBlockTextBlock = (TextBlock)base.GetTemplateChild("CommentBlockTextBlock");
		_commentBlockTextBorder = (Border)base.GetTemplateChild("CommentBlockTextBorder");
		BlockGrid = (Grid)base.GetTemplateChild("BlockGrid");
	}

	private void BlockNodeView_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= BlockNodeView_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
			UpdateStartBlockMoveable();
		}
	}

	private void UpdateStartBlockMoveable()
	{
		if (((FrameworkElement)this).DataContext is BlockNodeViewModel { Element: StartBlock { OnGraphProgrammingDiagram: not false } })
		{
			DesignerNodeProperties.SetMoveable((DependencyObject)(object)this, moveable: false);
		}
	}

	private void StartBlockButton_Activate(object sender, ActivateEventArgs e)
	{
		if (e.ActivationMethod == ActivationMethod.Mouse && ViewModel.Element is StartBlock { OnGraphProgrammingDiagram: false })
		{
			ViewModel.StartBlockButton_Click();
		}
	}

	private void SwitchCaseTypeButton_Activate(object sender, ActivateEventArgs e)
	{
		if (e.ActivationMethod == ActivationMethod.Mouse)
		{
			ViewModel.SwitchCaseTypeButton_Click();
		}
	}

	public bool CanEditText(FrameworkElement source)
	{
		if (ViewModel != null && ViewModel.Model != null && ViewModel.Model.IsCommentBlock)
		{
			if ((object)source != CommentBlockTextBlock)
			{
				return ((DependencyObject)(object)CommentBlockTextBlock).IsAncestorOf((DependencyObject)(object)source);
			}
			return true;
		}
		return false;
	}

	public FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		if (ViewModel != null && ViewModel.Model != null && ViewModel.Model.IsCommentBlock && navigate == TextEditorNavigation.StartEditFromKey)
		{
			return (FrameworkElement)(object)CommentBlockTextBlock;
		}
		return null;
	}

	public FrameworkElement EditText(FrameworkElement source)
	{
		if (ViewModel != null && ViewModel.Model != null && ViewModel.Model.IsCommentBlock)
		{
			return (FrameworkElement)(object)CommentBlockTextBlock;
		}
		return null;
	}

	public void CustomizeTextBox(TextBox box)
	{
		((FrameworkElement)box).Width = Math.Max(((FrameworkElement)CommentBlockTextBorder).Width - 6.0, 0.0);
		((FrameworkElement)box).Height = Math.Max(((FrameworkElement)CommentBlockTextBorder).ActualHeight - 6.0, 0.0);
		box.TextWrapping = (TextWrapping)2;
		box.AcceptsReturn = true;
	}

	public void FinishEdit(FrameworkElement source)
	{
	}

	public string GetText(FrameworkElement source)
	{
		if (ViewModel != null && ViewModel.Model != null && ViewModel.Model.IsCommentBlock)
		{
			return ViewModel.Model.CommentText;
		}
		return null;
	}

	public void SetText(FrameworkElement source, string value)
	{
		if (ViewModel != null && ViewModel.Model != null && ViewModel.Model.IsCommentBlock)
		{
			ViewModel.Model.CommentText = value;
		}
	}

	static BlockNodeView()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
