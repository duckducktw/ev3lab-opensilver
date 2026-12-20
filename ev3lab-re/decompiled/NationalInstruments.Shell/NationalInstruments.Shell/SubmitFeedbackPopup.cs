using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Feedback;

namespace NationalInstruments.Shell;

public partial class SubmitFeedbackPopup : UserControl, IPartImportsSatisfiedNotification
{
	private sealed class SubmitFeedbackStates
	{
		public const string NotLoggedInState = "_NotLoggedInState";

		public const string TextFocusedState = "_TextFocusedState";

		public const string SendingFeedbackState = "_SendingFeedbackState";

		public const string FeedbackErrorState = "_FeedbackErrorState";

		public const string FeedbackSuccessState = "_FeedbackSuccessState";

		private SubmitFeedbackStates()
		{
		}
	}

	private FeedbackServiceClient _feedbackClient;

	private bool _doneFirstFocus;



















	[Import(AllowDefault = true)]
	public ServiceState ServiceState { get; set; }

	[Import(AllowDefault = true)]
	public IProvideLinks LinkProvider { get; set; }

	public PopupOverlay PopupOverlay { get; set; }

	public SubmitFeedbackPopup()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)_FeedbackText).GotFocus += _FeedbackText_GotFocus;
	}

	public void OnImportsSatisfied()
	{
		_feedbackClient = new FeedbackServiceClient(ServiceState);
		if (LinkProvider != null)
		{
			_ContactNILink.NavigateUri = LinkProvider.GetLink("uibuilder-2010-contact-national-instruments");
			_ForumsLink.NavigateUri = LinkProvider.GetLink("uibuilder-2010-product-forum");
		}
		if (!ServiceState.IsLoggedIn)
		{
			VisualStateManager.GoToState((Control)(object)this, "_NotLoggedInState", true);
		}
	}

	private void _FeedbackText_GotFocus(object sender, RoutedEventArgs e)
	{
		if (ServiceState.IsLoggedIn && !_doneFirstFocus)
		{
			VisualStateManager.GoToState((Control)(object)this, "_TextFocusedState", true);
			_FeedbackText.Text = string.Empty;
			_doneFirstFocus = true;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnSubmit(object sender, RoutedEventArgs e)
	{
		string text = _FeedbackText.Text;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		VisualStateManager.GoToState((Control)(object)this, "_SendingFeedbackState", true);
		_feedbackClient.SubmitFeedbackAsync(((Selector)_FeedbackCategories).SelectedValue as string, text, ((DependencyObject)this).Dispatcher, (bool result, Exception error) =>
		{
			if (error != null)
			{
				VisualStateManager.GoToState((Control)(object)this, "_FeedbackErrorState", true);
			}
			else
			{
				VisualStateManager.GoToState((Control)(object)this, "_FeedbackSuccessState", true);
				((Control)_CancelButton).Focus();
			}
		});
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		if (PopupOverlay != null)
		{
			PopupOverlay.ClosePopup();
			PopupOverlay = null;
		}
	}

}
