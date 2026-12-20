using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public partial class MessageAdornerControl : UserControl
{



	public MessageAdornerControl()
	{
		InitializeComponent();
	}

	public void SetSeverity(MessageSeverity severity)
	{
		switch (severity)
		{
		case MessageSeverity.Error:
			((Shape)_background).Fill = (Brush)(object)Brushes.Red;
			((Shape)_background).Stroke = (Brush)(object)Brushes.Red;
			_foreground.Foreground = (Brush)(object)Brushes.White;
			break;
		case MessageSeverity.Information:
		case MessageSeverity.Warning:
			((Shape)_background).Fill = (Brush)(object)Brushes.Yellow;
			((Shape)_background).Stroke = (Brush)(object)Brushes.DarkGray;
			_foreground.Foreground = (Brush)(object)Brushes.Black;
			break;
		}
	}

}
