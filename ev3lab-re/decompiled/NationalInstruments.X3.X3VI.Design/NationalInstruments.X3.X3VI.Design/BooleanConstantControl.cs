using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.X3VI.Design;

public partial class BooleanConstantControl : UserControl
{

	public Literal Model => ((FrameworkElement)this).DataContext as Literal;

	public BooleanConstantControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SizeChanged += BooleanConstantControl_SizeChanged;
		DesigntimeCanvas.AddMouseLeftButtonUp((DependencyObject)(object)this, Grid_MouseLeftButtonUp);
	}

	private void BooleanConstantControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (Model != null && ((((FrameworkElement)this).ActualWidth != 0.0 && Model.Width != ((FrameworkElement)this).ActualWidth) || (((FrameworkElement)this).ActualHeight != 0.0 && Model.Height != ((FrameworkElement)this).ActualHeight)) && Model.TransactionManager != null && Model.TransactionManager.ShouldBeginTransaction() != BeginTransactionState.CannotBeginOne)
		{
			using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Update Size", TransactionPurpose.NonUser))
			{
				Model.Width = ((FrameworkElement)this).ActualWidth;
				Model.Height = ((FrameworkElement)this).ActualHeight;
				activeTransaction.Commit();
			}
		}
	}

	private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		bool flag = !(bool)Model.Data;
		IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Set Literal Value", TransactionPurpose.User);
		Model.Data = flag;
		activeTransaction.Commit();
	}

}
