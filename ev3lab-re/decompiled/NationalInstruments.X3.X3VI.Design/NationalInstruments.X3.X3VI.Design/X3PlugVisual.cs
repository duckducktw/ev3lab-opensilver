using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design;

public partial class X3PlugVisual : UserControl, IAsyncTransactionCreator
{




	public X3PlugViewModel ViewModel => ((FrameworkElement)this).DataContext as X3PlugViewModel;

	public WireJoint WireJoint => ViewModel.WireJoint;

	public ITransactionManager TransactionManager => WireJoint.TransactionManager;

	public X3PlugVisual()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)this).MouseLeftButtonDown += OnMouseLeftButtonDown;
		((FrameworkElement)this).Loaded += X3PlugVisual_Loaded;
	}

	private void X3PlugVisual_Loaded(object sender, RoutedEventArgs e)
	{
		X3Log.DebugLog.Assert(ViewModel != null, "Warning: ViewModel == null. ViewModel can't be null in X3PlugVisual_Loaded.");
		ViewModel.InjectDimensions(((FrameworkElement)SequenceOutWiringBump).Width, ((FrameworkElement)SequenceOutWiringBump).Height, ((FrameworkElement)SequenceOutWiringBump.WireableRegion).Width, ((FrameworkElement)SequenceOutWiringBump.WireableRegion).Height, ((FrameworkElement)X3DataPlugControl).Width, ((FrameworkElement)X3DataPlugControl).Height);
	}

	private void OnSelectedMouseButtonDown(object sender, RoutedEventArgs e)
	{
		SelectedMouseButtonDownEventArgs e2 = (SelectedMouseButtonDownEventArgs)(object)e;
		e2.MouseButtonEventArgs.Handled = false;
		OnMouseLeftButtonDown(sender, e2.MouseButtonEventArgs);
		e2.MouseButtonEventArgs.Handled = true;
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		WiringTool wiringTool = WiringTool.GetWiringTool((FrameworkElement)(object)this);
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (wiringTool == null || WireJoint == null || WireJoint.Wire == null || WireJoint.Terminal == null || !WireJoint.Terminal.Connected)
		{
			return;
		}
		Wire wire = WireJoint.Wire;
		int num = Enumerable.Count(wire.InputTerminals);
		int num2 = Enumerable.Count(wire.OutputTerminals);
		X3Log.DebugLog.Assert(num == 1, "Warning: If we ever hit this it means we added multiple inputs to wires (sequence wires) and we need to fix this.");
		if (num == 0)
		{
			return;
		}
		if (wire.InputTerminals[0] == WireJoint.Terminal)
		{
			WireTerminal terminal = WireJoint.Terminal;
			WireableTerminal wireableTerminal = (WireableTerminal)terminal.ConnectedTerminal;
			Element parent = wireableTerminal.Parent;
			FrameworkElement child = designer.TryGetVisualForModel(parent);
			wiringTool.StartOrEndWiringFromTerminal(wireableTerminal, child);
			return;
		}
		if (num2 >= 0)
		{
			WireableTerminal wireableTerminal2 = (WireableTerminal)wire.InputTerminals[0].ConnectedTerminal;
			FrameworkElement child2 = designer.TryGetVisualForModel(wireableTerminal2.Parent);
			ITransactionManager transactionManager = TransactionManager;
			transactionManager.BeginAsyncTransaction("Delete branch and wire", this);
			X3Log.DebugLog.Assert(transactionManager.ActiveTransactionOwner == this, "Warning: 1. transactionManager.ActiveTransactionOwner != this. Transaction owner should be this - X3PlugVisual");
			using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Deleting wire branch", TransactionPurpose.NonUser))
			{
				if (wire.TryGetSegment(WireJoint, WireJoint.AdjacentJoints[0], out var segment))
				{
					wire = wire.DeleteBranchWithSegment(segment).FirstOrDefault();
				}
				activeTransaction.Commit();
			}
			X3Log.DebugLog.Assert(transactionManager.ActiveTransactionOwner == this, "Warning: 2. transactionManager.ActiveTransactionOwner != this. Transaction owner should be this - X3PlugVisual");
			wiringTool.StartOrEndWiringFromTerminalWhileAlreadyTracking(wireableTerminal2, child2);
			if (transactionManager.ActiveTransactionOwner == this)
			{
				X3Log.DebugLog.Assert(condition: false, " Transaction owner should *not* be this - X3PlugVisual - should be WiringTool");
				transactionManager.EndAsyncTransaction(this, cancel: true);
			}
			return;
		}
		X3Log.DebugLog.Assert(condition: false, " w40985jm8q. I want to know if this ever gets hit.");
		using IActiveTransaction activeTransaction2 = TransactionManager.BeginTransaction("Deleting Wire", TransactionPurpose.User);
		wire.Delete();
		activeTransaction2.Commit();
	}

	public void CompleteTransaction(bool cancel)
	{
		if (TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.PassOwnership;
	}

}
