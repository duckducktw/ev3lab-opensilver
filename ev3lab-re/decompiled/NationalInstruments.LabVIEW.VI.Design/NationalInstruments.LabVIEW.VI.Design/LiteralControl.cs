using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class LiteralControl : UserControl, ITextEditable, IPlacementNotify
{



	private Literal Model => ((FrameworkElement)this).DataContext as Literal;

	public LiteralControl()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).SizeChanged += LiteralControl_SizeChanged;
		InitializeComponent();
		((FrameworkElement)this).MinWidth = 28.0;
		((FrameworkElement)this).MinHeight = 14.0;
	}

	private void LiteralControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (Model.Width != ((FrameworkElement)this).ActualWidth || Model.Height != ((FrameworkElement)this).ActualHeight)
		{
			UpdateGeometry();
		}
	}

	private void UpdateGeometry()
	{
		if (Model.TransactionManager == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Size", TransactionPurpose.NonUser);
		if (((FrameworkElement)this).ActualWidth > 0.0)
		{
			double num = ((FrameworkElement)this).ActualWidth - Model.Width;
			Model.Left -= num;
			Model.Width = ((FrameworkElement)this).ActualWidth;
		}
		if (((FrameworkElement)this).ActualHeight > 0.0)
		{
			Model.Height = ((FrameworkElement)this).ActualHeight;
		}
		activeTransaction.Commit();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		base.MeasureOverride(availableSize);
		return DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)this, ((UIElement)_root).DesiredSize, 1);
	}

	public void Placed(PlacementReleaseEventArgs args)
	{
		UpdateGeometry();
		if (args.Status != PlacementStatus.Placed || args.NewItems.Count() != 1 || args.IsPaste)
		{
			return;
		}
		TextTool textTool = TextTool.GetTextTool((DependencyObject)(object)this);
		if (textTool != null)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				textTool.EditText((FrameworkElement)(object)_textBlock);
			}));
		}
	}

	public bool CanEditText(FrameworkElement source)
	{
		if ((object)_textBlock != source)
		{
			return ((DependencyObject)(object)_textBlock).IsAncestorOf((DependencyObject)(object)source);
		}
		return true;
	}

	public FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		if (navigate == TextEditorNavigation.StartEditFromKey)
		{
			return (FrameworkElement)(object)_textBlock;
		}
		return null;
	}

	public FrameworkElement EditText(FrameworkElement source)
	{
		return (FrameworkElement)(object)_textBlock;
	}

	public void CustomizeTextBox(TextBox box)
	{
		if (Model.DataType.TypeCode == TypeCode.String)
		{
			box.AcceptsReturn = true;
		}
	}

	public void FinishEdit(FrameworkElement source)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		((FrameworkElement)_textBlock).SetBinding(TextBlock.TextProperty, new Binding("Text"));
	}

	public string GetText(FrameworkElement source)
	{
		return Model.Text;
	}

	public void SetText(FrameworkElement source, string value)
	{
		Model.SetDataFromText(value, CultureInfo.CurrentCulture);
		_textBlock.Text = value;
	}

}
