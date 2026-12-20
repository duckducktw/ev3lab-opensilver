using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[TemplatePart(Name = "PART_RemoveButton", Type = typeof(ButtonBase))]
public class CollectionEditorItem : ContentControl
{
	private const string RemoveButtonPartName = "PART_RemoveButton";

	private ButtonBase _partRemoveButton;

	public event EventHandler RemoveItem;

	public CollectionEditorItem()
	{
		base.DefaultStyleKey = typeof(CollectionEditorItem);
	}

	public override void OnApplyTemplate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (_partRemoveButton != null)
		{
			_partRemoveButton.Click -= OnRemoveButtonClick;
		}
		DependencyObject templateChild = base.GetTemplateChild("PART_RemoveButton");
		_partRemoveButton = (ButtonBase)(object)((templateChild is ButtonBase) ? templateChild : null);
		if (_partRemoveButton != null)
		{
			_partRemoveButton.Click += OnRemoveButtonClick;
		}
	}

	private void OnRemoveButtonClick(object sender, RoutedEventArgs e)
	{
		RaiseRemoveItem(EventArgs.Empty);
	}

	private void RaiseRemoveItem(EventArgs e)
	{
		RemoveItem?.Invoke(this, e);
	}
}
