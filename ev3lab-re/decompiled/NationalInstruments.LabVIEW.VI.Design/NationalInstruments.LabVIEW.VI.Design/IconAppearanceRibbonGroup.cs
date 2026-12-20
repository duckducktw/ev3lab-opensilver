using System;
using System.Windows.Input;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class IconAppearanceRibbonGroup : RibbonGroup
{
	private IconEditor _editor;










	public FrontPanelModelElement Icon => _editor.Icon;

	public ITransactionManager TransactionManager => Icon.TransactionManager;

	public IconAppearanceRibbonGroup(IconEditor editor)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		InitializeComponent();
		_editor = editor;
		FrontPanelModelElement icon = editor.Icon;
		((FrameworkElement)this).DataContext = icon.ProxiedObject;
		_resetButton.Command = VIIconEditorControl.ResetToDefaultCommand;
		_increaseWidth.Command = VIIconEditorControl.IncreaseIconWidthCommand;
		_increaseHeight.Command = VIIconEditorControl.IncreaseIconHeightCommand;
		_decreaseWidth.Command = VIIconEditorControl.DecreaseIconWidthCommand;
		_decreaseHeight.Command = VIIconEditorControl.DecreaseIconHeightCommand;
		editor.AddCommandBindings((UIElement)(object)this);
		((FrameworkElement)this).Loaded += IconAppearanceRibbonGroup_Loaded;
	}

	private void IconAppearanceRibbonGroup_Loaded(object sender, RoutedEventArgs e)
	{
		((FrameworkElement)this).DataContext = _editor.Icon.ProxiedObject;
		RibbonColorPicker fillColorPicker = _fillColorPicker;
		object valueProperty = Icon.GetValueProperty(new PropertyIdentifier("Background"));
		fillColorPicker.Brush = (Brush)((valueProperty is Brush) ? valueProperty : null);
	}

	private void OnBackgroundBrushPicked(object sender, BrushEventArgs e)
	{
		Brush brush = e.Brush;
		object valueProperty = Icon.GetValueProperty(new PropertyIdentifier("Background"));
		if (brush != ((valueProperty is Brush) ? valueProperty : null))
		{
			using (IActiveTransaction activeTransaction = Icon.TransactionManager.BeginTransaction("Set icon background", TransactionPurpose.User))
			{
				Icon.SetValueProperty(new PropertyIdentifier("Background"), e.Brush);
				activeTransaction.Commit();
			}
			object proxiedObject = Icon.ProxiedObject;
			BrushEditor.AddToRecentColors((FrameworkElement)((proxiedObject is FrameworkElement) ? proxiedObject : null), "Background", e.Brush);
		}
	}

}
