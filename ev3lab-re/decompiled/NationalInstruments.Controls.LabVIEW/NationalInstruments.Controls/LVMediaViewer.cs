using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_MediaViewer", Type = typeof(MediaViewer))]
[DefaultProperty("MediaSource")]
public class LVMediaViewer : Control
{
	private const string MediaViewerName = "PART_MediaViewer";

	private MediaViewer _mediaViewer;

	public static readonly DependencyProperty MediaSourceProperty = DependencyProperty.Register("MediaSource", typeof(string), typeof(LVMediaViewer), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVMediaViewer lVMediaViewer)
		{
			lVMediaViewer.OnMediaSourceChanged();
		}
	})));

	[Category("Value")]
	public string MediaSource
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MediaSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MediaSourceProperty, (object)value);
		}
	}

	public LVMediaViewer()
	{
		base.DefaultStyleKey = typeof(LVMediaViewer);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_mediaViewer = base.GetTemplateChild("PART_MediaViewer") as MediaViewer;
		UpdateMediaViewerSource();
	}

	private void OnMediaSourceChanged()
	{
		UpdateMediaViewerSource();
	}

	private void UpdateMediaViewerSource()
	{
		if (_mediaViewer != null)
		{
			Uri result;
			if (string.IsNullOrEmpty(MediaSource))
			{
				_mediaViewer.Source = null;
			}
			else if (Uri.TryCreate(MediaSource, UriKind.Absolute, out result))
			{
				_mediaViewer.Source = result;
			}
			else
			{
				_mediaViewer.Source = null;
			}
		}
	}

	static LVMediaViewer()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
	}
}
