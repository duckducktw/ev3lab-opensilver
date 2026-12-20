using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Divelements.SandRibbon;
using NationalInstruments.Core.Localization.Restricted;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonGroup : Divelements.SandRibbon.RibbonGroup
{
	public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(RibbonGroup), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandPropertyChanged));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(RibbonGroup), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandParameterPropertyChanged));

	public ItemCollection Controls => ((ItemsControl)this).Items;

	public RibbonCommand Command
	{
		get
		{
			return ((DependencyObject)this).GetValue(CommandProperty) as RibbonCommand;
		}
		set
		{
			((DependencyObject)this).SetValue(CommandProperty, (object)value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return ((DependencyObject)this).GetValue(CommandParameterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandParameterProperty, value);
		}
	}

	private static void OnCommandPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RibbonGroup ribbonGroup = d as RibbonGroup;
		ribbonGroup.UpdateFromCommand();
	}

	private static void OnCommandParameterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RibbonGroup ribbonGroup = d as RibbonGroup;
		ribbonGroup.UpdateFromCommand();
	}

	public RibbonGroup()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(Divelements.SandRibbon.RibbonGroup));
		string text = "<ItemsPanelTemplate xmlns='http://schemas.microsoft.com/client/2007' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' xmlns:ribbon='clr-namespace:Divelements.SandRibbon;assembly=Divelements.SandRibbon'><ribbon:CollapsiblePanel/></ItemsPanelTemplate>";
		((ItemsControl)this).ItemsPanel = (ItemsPanelTemplate)XamlReader.Load(text);
		Variants.Add(new GroupVariant(this, RibbonGroupVariant.Medium, 0));
		Variants.Add(new GroupVariant(this, RibbonGroupVariant.Small, 1));
		Variants.Add(new GroupVariant(this, RibbonGroupVariant.Collapsed, 2));
		((FrameworkElement)this).Loaded += RibbonGroup_Loaded;
	}

	private void UpdateFromCommand()
	{
		if (Command != null)
		{
			Header = Command.LabelTitle;
			Image = Command.LargeImageSource;
		}
	}

	private void RibbonGroup_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= RibbonGroup_Loaded;
		string localizedString = LocalizationHelpers.GetLocalizedString(((object)this).GetType());
		if (localizedString != null)
		{
			Header = localizedString;
		}
	}

	static RibbonGroup()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
