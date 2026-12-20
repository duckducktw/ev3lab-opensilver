using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[DefaultProperty("TargetUrl")]
public class LVHyperlinkControl : ContentControl
{
	public static readonly DependencyProperty TargetUrlProperty;

	public static readonly DependencyProperty TargetNameProperty;

	private static readonly DependencyProperty NavigateUriPropertyKey;

	internal static readonly DependencyProperty NavigateUriProperty;

	[SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings", Justification = "LabVIEW doesn't support Uris")]
	[Category("Value")]
	public string TargetUrl
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TargetUrlProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetUrlProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public string TargetName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TargetNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetNameProperty, (object)value);
		}
	}

	public Uri NavigateUri
	{
		get
		{
			return (Uri)((DependencyObject)this).GetValue(NavigateUriProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(NavigateUriPropertyKey, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldValue", Justification = "generated")]
	private void OnTargetUrlChanged(string oldValue, string newValue)
	{
		if (NavigationUriHelpers.TryBuildNavigationUri(newValue, out var uri))
		{
			NavigateUri = uri;
		}
		else
		{
			NavigateUri = null;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LVHyperlinkControl()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		TargetNameProperty = DependencyProperty.Register("TargetName", typeof(string), typeof(LVHyperlinkControl), new PropertyMetadata((object)"_blank"));
		TargetUrlProperty = DependencyProperty.Register("TargetUrl", typeof(string), typeof(LVHyperlinkControl), new PropertyMetadata((object)null, (PropertyChangedCallback)TargetUrlChangedShim));
		NavigateUriPropertyKey = DependencyProperty.Register("NavigateUri", typeof(Uri), typeof(LVHyperlinkControl), new PropertyMetadata((object)null));
		NavigateUriProperty = NavigateUriPropertyKey;
	}

	public LVHyperlinkControl()
	{
		base.DefaultStyleKey = typeof(LVHyperlinkControl);
	}

	private static void TargetUrlChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LVHyperlinkControl lVHyperlinkControl = (LVHyperlinkControl)(object)d;
		lVHyperlinkControl.OnTargetUrlChanged((string)e.OldValue, (string)e.NewValue);
	}
}
