using System;
using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Silverlight.Testing.Client;

public class Notifications : ItemsControl
{
	public Notifications()
	{
		base.DefaultStyleKey = typeof(Notifications);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
	}

	public void AddNotification(Notification notification)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		if (notification == null)
		{
			throw new ArgumentNullException("notification");
		}
		notification.Closed += OnNotificationClosed;
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)notification);
	}

	private void OnNotificationClosed(object sender, RoutedEventArgs e)
	{
		if (sender is Notification notification)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Remove((object)notification);
		}
	}
}
