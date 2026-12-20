using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.Core;

public partial class YesNoCancelDialog : BaseWindow
{



	public MessageBoxResult Result
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public YesNoCancelDialog(string message)
	{
		InitializeComponent();
		Result = (MessageBoxResult)2;
		description.Text = message;
	}

	private void OnYesClick(object sender, RoutedEventArgs e)
	{
		Result = (MessageBoxResult)6;
		Close();
	}

	private void OnNoClick(object sender, RoutedEventArgs e)
	{
		Result = (MessageBoxResult)7;
		Close();
	}

	private void OnCancelClick(object sender, RoutedEventArgs e)
	{
		Result = (MessageBoxResult)2;
		Close();
	}

}
