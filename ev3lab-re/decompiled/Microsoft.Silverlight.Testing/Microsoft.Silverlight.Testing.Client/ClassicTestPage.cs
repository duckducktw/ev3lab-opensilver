using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Silverlight.Testing.Client;

public partial class ClassicTestPage : UserControl, ITestPage
{
	public Panel TestPanel => (Panel)(object)TestLayoutRoot;




	public ClassicTestPage()
	{
		InitializeComponent();
	}

}
