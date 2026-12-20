using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class LoopEditor : StructureEditor
{
	public Loop Loop => (Loop)Element;

	public bool ContinueIfTrue => ConvertToDefault((bool?)GetProperty((Loop model) => model.Condition != null && model.Condition.ContinueIfTrue));

	public bool StopIfTrue => ConvertToDefault((bool?)GetProperty((Loop model) => model.Condition != null && model.Condition.StopIfTrue));

	public LoopEditor(Loop loop)
		: base(loop)
	{
	}

	public LoopEditor(IEnumerable<Loop> loops)
		: base(loops.Cast<Structure>())
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.LoopAddShiftRegisterCommand, HandleAddShiftRegister));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.LoopStopIfTrueCommand, HandleStopIfTrue, HandleCanStopIfTrue));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.LoopContinueIfTrueCommand, HandleContinueIfTrue, HandleCanContinueIfTrue));
	}

	public void AddShiftRegister()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Thickness outerBorderThickness = Loop.OuterBorderThickness;
		AddShiftRegister(outerBorderThickness.Top);
	}

	public void AddShiftRegister(double top)
	{
		using (TransactionManager.BeginAtomicAction())
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add shift register", TransactionPurpose.User);
			Execute((Loop model) =>
			{
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_0155: Unknown result type (might be due to invalid IL or missing references)
				//IL_015a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0173: Unknown result type (might be due to invalid IL or missing references)
				//IL_0178: Unknown result type (might be due to invalid IL or missing references)
				double num = top;
				double num2 = top;
				Thickness outerBorderThickness = model.OuterBorderThickness;
				top = num - (num2 - outerBorderThickness.Top) % 7.0;
				double val = top;
				Thickness outerBorderThickness2 = model.OuterBorderThickness;
				top = Math.Max(val, outerBorderThickness2.Top);
				double val2 = top;
				double height = model.Height;
				Thickness outerBorderThickness3 = model.OuterBorderThickness;
				top = Math.Min(val2, height - outerBorderThickness3.Bottom - 14.0);
				Rect r = default;
				ref Rect reference = ref r;
				reference = new Rect(0.0, top, 14.0, 14.0);
				Rect r2 = default;
				ref Rect reference2 = ref r2;
				reference2 = new Rect(model.Width - 14.0, top, 14.0, 14.0);
				while (model.BorderNodes.Any((BorderNode node) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0014: Unknown result type (might be due to invalid IL or missing references)
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					return node.Bounds.Overlaps(r) || node.Bounds.Overlaps(r2);
				}))
				{
					ref Rect reference3 = ref r;
					reference3.Y += 7.0;
					ref Rect reference4 = ref r2;
					reference4.Y += 7.0;
				}
				double bottom = r.Bottom;
				double height2 = model.Height;
				Thickness outerBorderThickness4 = model.OuterBorderThickness;
				if (bottom > height2 - outerBorderThickness4.Bottom)
				{
					double bottom2 = r.Bottom;
					Thickness outerBorderThickness5 = model.OuterBorderThickness;
					model.Height = bottom2 + outerBorderThickness5.Bottom;
				}
				RightShiftRegister rightShiftRegister = model.MakeShiftRegisters();
				rightShiftRegister.Top = r.Y;
			});
			activeTransaction.Commit();
		}
	}

	public void ChangeStopBehavior(bool continueIfTrue)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change stop behavior", TransactionPurpose.User);
		Execute((Loop model) =>
		{
			model.Condition.ContinueIfTrue = continueIfTrue;
		});
		activeTransaction.Commit();
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "StopIfTrue" || propertyName == "ContinueIfTrue")
		{
			NotifyPropertyChanged(propertyName);
		}
	}

	private void HandleAddShiftRegister(object sender, ExecutedRoutedEventArgs e)
	{
		object sender2 = ((sender is UIElement) ? sender : null);
		DependencyObject source = e.Source as DependencyObject;
		ProcessAddShiftRegister((UIElement)sender2, (UIElement)(object)((source is UIElement) ? source : null));
	}

	internal void ProcessAddShiftRegister(UIElement sender, UIElement source)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Thickness outerBorderThickness = Loop.OuterBorderThickness;
		double top = outerBorderThickness.Top;
		if (sender != null && source != null)
		{
			Point val = source.TranslatePoint(default, sender);
			top = val.Y;
		}
		AddShiftRegister(top);
	}

	private void HandleCanStopIfTrue(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = StopIfTrue;
		}
		e.CanExecute = true;
	}

	private void HandleStopIfTrue(object sender, ExecutedRoutedEventArgs e)
	{
		ChangeStopBehavior(continueIfTrue: false);
	}

	private void HandleCanContinueIfTrue(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = ContinueIfTrue;
		}
		e.CanExecute = true;
	}

	private void HandleContinueIfTrue(object sender, ExecutedRoutedEventArgs e)
	{
		ChangeStopBehavior(continueIfTrue: true);
	}
}
