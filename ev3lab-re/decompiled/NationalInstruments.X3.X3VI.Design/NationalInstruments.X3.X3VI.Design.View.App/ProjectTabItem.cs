using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.X3VI.Design.View.App;

public class ProjectTabItem : TabItem
{
	public static readonly DependencyProperty HeaderImageSourceUnselectedProperty = DependencyProperty.Register("HeaderImageSourceUnselected", typeof(ImageSource), typeof(ProjectTabItem), (PropertyMetadata)null);

	public static readonly DependencyProperty HeaderImageSourceSelectedProperty = DependencyProperty.Register("HeaderImageSourceSelected", typeof(ImageSource), typeof(ProjectTabItem), (PropertyMetadata)null);

	public static readonly DependencyProperty HeaderLobbyTextProperty = DependencyProperty.Register("HeaderLobbyText", typeof(string), typeof(ProjectTabItem), (PropertyMetadata)null);

	public X3ProjectInstance X3ProjectInstance { get; private set; }

	public ImageSource HeaderImageSourceUnselected
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(HeaderImageSourceUnselectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderImageSourceUnselectedProperty, (object)value);
		}
	}

	public ImageSource HeaderImageSourceSelected
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(HeaderImageSourceSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderImageSourceSelectedProperty, (object)value);
		}
	}

	public string HeaderLobbyText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(HeaderLobbyTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderLobbyTextProperty, (object)value);
		}
	}

	public ProjectTabItem(X3ProjectInstance x3ProjectInstance)
	{
		X3ProjectInstance = x3ProjectInstance;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Left || e.Key == System.Windows.Input.Key.Right || e.Key == System.Windows.Input.Key.Up || e.Key == System.Windows.Input.Key.Down || e.Key == System.Windows.Input.Key.Home || e.Key == System.Windows.Input.Key.End)
		{
			e.Handled = true;
		}
		base.OnKeyDown(e);
	}
}
