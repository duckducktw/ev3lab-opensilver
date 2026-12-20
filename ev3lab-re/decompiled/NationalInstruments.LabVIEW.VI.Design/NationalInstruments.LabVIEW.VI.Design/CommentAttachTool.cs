using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class CommentAttachTool : UserControl, IDesignerTool, IAsyncTransactionCreator
{
	private DesignerEditControl _designer;

	private Control _previousTool;

	private Panel _rootPanel;

	private bool _mouseDown;

	private Point _mouseDownPos;

	private Point _selectedPoint;

	private IViewElement _selectedElement;



	public IViewElement SelectedElement
	{
		get
		{
			return _selectedElement;
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("set attached element", TransactionPurpose.NonUser);
			_selectedElement = value;
			Model.AttachedTo = value;
			activeTransaction.Commit();
		}
	}

	public Point SelectedPoint
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _selectedPoint;
		}
		private set
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("set attached point", TransactionPurpose.User);
			_selectedPoint = value;
			Model.AttachedToPoint = value;
			activeTransaction.Commit();
		}
	}

	public bool Canceled { get; private set; }

	private Comment Model { get; set; }

	public bool IsEditTool => true;

	public bool IsModalTool => true;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => true;

	public ITransactionManager TransactionManager => Model.TransactionManager;

	public event EventHandler EditComplete;

	public CommentAttachTool(Comment comment)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		InitializeComponent();
		Model = comment;
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, OnMouseLeftButtonDown);
		DesigntimeCanvas.AddKeyDown((DependencyObject)(object)this, OnKeyDown);
		DesigntimeCanvas.AddMouseMove((DependencyObject)(object)this, OnMouseMove);
		DesigntimeCanvas.AddMouseLeftButtonUp((DependencyObject)(object)this, OnMouseLeftButtonUp);
		Dispatcher dispatcher = ((DependencyObject)this).Dispatcher;
		Action action = () =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonUp), true);
		};
		dispatcher.BeginInvoke(action);
	}

	public void StartEdit(DesignerEditControl designer)
	{
		TransactionManager.BeginAsyncTransaction("Attach comment to...", this);
		_designer = designer;
		_previousTool = _designer.ActiveTool;
		_designer.ActiveTool = (Control)(object)this;
		SelectedElement = null;
	}

	public void EndEdit(bool cancel)
	{
		CompleteTransaction(cancel);
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		_rootPanel = designerPanel;
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
	}

	public void CancelPendingOperations()
	{
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		_mouseDown = true;
		_mouseDownPos = ((MouseEventArgs)e).GetPosition((UIElement)(object)_rootPanel);
		HandleMousePosition((MouseEventArgs)(object)e);
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		HandleMousePosition((MouseEventArgs)(object)e);
		EndEdit(!_mouseDown);
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		HandleMousePosition(e);
	}

	private void HandleMousePosition(MouseEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		PlatformSupport.UserStartedDrag(e);
		Point position = e.GetPosition((UIElement)(object)_rootPanel);
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)_rootPanel, position, null);
		FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementAtPosition);
		if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectableElement) is IViewElement viewElement && !(viewElement is Comment))
		{
			SelectedElement = viewElement;
			return;
		}
		position = DesignerSurfaceProperties.TranslateToModelPosition(_rootPanel, position);
		IViewElement thisViewModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_rootPanel) as IViewElement;
		position = thisViewModel.TransformPoint(position, Model);
		SelectedPoint = position;
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		Key key = e.Key;
		if ((int)key == 8)
		{
			EndEdit(cancel: true);
			e.Handled = true;
		}
	}

	private void OnAnyMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		EndEdit(cancel: true);
	}

	public void CompleteTransaction(bool cancel)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		ITransactionManager transactionManager = TransactionManager;
		if (_designer != null && transactionManager != null)
		{
			transactionManager.EndAsyncTransaction(this, cancel);
			Canceled = cancel;
			if (_previousTool != null)
			{
				_designer.ActiveTool = _previousTool;
			}
			if (EditComplete != null)
			{
				EditComplete(this, EventArgs.Empty);
			}
			_designer = null;
			UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonUp));
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CancelCurrent;
	}

}
