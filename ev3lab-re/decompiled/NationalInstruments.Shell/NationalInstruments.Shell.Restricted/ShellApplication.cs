using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Browser;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Localization.Restricted;
using NationalInstruments.Core.Logging;
using NationalInstruments.SourceModel.Common;

namespace NationalInstruments.Shell.Restricted;

[Todo("steveno", "See if we can use generics in XAML in SL5 -- i.e. x:TypeArguments. It would make this class way cooler.")]
public abstract class ShellApplication : Application
{
	protected delegate void DOMErrorReporter(ApplicationUnhandledExceptionEventArgs e);

	private const string LanguageSettingToken = "ApplicationLanguage";

	private string _language;

	public string Language
	{
		get
		{
			if (_language == null)
			{
				_language = GetApplicationLanguagePreference(((object)this).GetType());
			}
			return _language;
		}
		set
		{
			SetApplicationLanguagePreference(((object)this).GetType(), value);
			_language = value;
		}
	}

	protected ICompositionHost AppCompositionHost { get; set; }

	protected DOMErrorReporter ErrorReporter { get; set; }

	public static string GetApplicationLanguagePreference(Type appInstanceType)
	{
		return PreferencesHelper.GetPreference(appInstanceType, "ApplicationLanguage", "en-US");
	}

	public static void SetApplicationLanguagePreference(Type appInstanceType, string language)
	{
		PreferencesHelper.SetPreference(appInstanceType, "ApplicationLanguage", language);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Lameness")]
	protected static void AddFeatureSet<TFeatureSet>(ICompositionHost host) where TFeatureSet : class, IApplicationFeatureSet, new()
	{
		CompositionBatch batch = new CompositionBatch();
		IApplicationFeatureSet applicationFeatureSet = host.CreateInstance<TFeatureSet>();
		batch.AddExportedValue(applicationFeatureSet);
		host.CompositionContainer.Compose(batch);
		applicationFeatureSet?.InitializeApplication(Application.Current);
	}

	protected static void AddLog(ICompositionHost host, string name)
	{
		host.VerifyArgumentIsNotNull("host");
		name.VerifyArgumentIsNotNull("name");
		CompositionBatch batch = new CompositionBatch();
		batch.AddExportedValue(Log.Global.AddChildLog(name));
		host.CompositionContainer.Compose(batch);
	}

	protected static void InitializeLanguage(string language)
	{
		CultureInfo cultureInfo = CultureInfo.InvariantCulture;
		bool flag = true;
		try
		{
			cultureInfo = new CultureInfo(language);
		}
		catch (CultureNotFoundException)
		{
			flag = false;
		}
		if (flag)
		{
			Thread.CurrentThread.CurrentCulture = cultureInfo;
			Thread.CurrentThread.CurrentUICulture = cultureInfo;
		}
	}

	protected ShellApplication()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		ErrorReporter = ReportErrorUsingDebugSupport;
		((Application)this).Startup += ShellApplicationStartup;
		((Application)this).Exit += ShellApplicationExit;
		((Application)this).UnhandledException += ShellApplicationUnhandledException;
	}

	protected virtual void ShellApplicationStartup(object sender, StartupEventArgs e)
	{
		InitializeLanguage(Language);
		ShellInstance.CreatePage(GetPageName());
		((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Action)InitializeApplication);
	}

	protected virtual void ShellApplicationExit(object sender, EventArgs e)
	{
		if (AppCompositionHost != null)
		{
			AppCompositionHost.Dispose();
		}
	}

	protected virtual void ShellApplicationUnhandledException(object sender, ApplicationUnhandledExceptionEventArgs e)
	{
		if (!Debugger.IsAttached)
		{
			e.Handled = true;
			((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Action)(() =>
			{
				ReportErrorToDOM(e);
			}));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DOM", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Wewanttocatchallexceptionshere.")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DOM", Justification = "TODO")]
	protected virtual void ReportErrorToDOM(ApplicationUnhandledExceptionEventArgs e)
	{
		try
		{
			ErrorReporter(e);
		}
		catch (Exception)
		{
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.ComponentModel.Composition.Hosting.CompositionBatch", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Lameness")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.ComponentModel.Composition.Hosting.CompositionBatch", Justification = "TODO")]
	protected void InitializeApplication<TFeatureSet>(Action onInitialized) where TFeatureSet : class, IApplicationFeatureSet, new()
	{
		AppCompositionHost = NationalInstruments.Composition.CompositionHost.InitializeNew(null);
		new CompositionBatch();
		AddFeatureSet<TFeatureSet>(AppCompositionHost);
		ShellInstance.InitializeNew(AppCompositionHost);
		ShellInstance.InitializePage(AppCompositionHost, onInitialized);
	}

	protected abstract void InitializeApplication();

	protected abstract string GetPageName();

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Lameness")]
	protected virtual string GetPageName<TFeatureSet>()
	{
		return LocalizationHelpers.GetLocalizedString(typeof(TFeatureSet), "ApplicationName");
	}

	protected static void ReportErrorUsingDebugSupport(ApplicationUnhandledExceptionEventArgs e)
	{
		DebugSupport.ReportInternalErrorToUser(e.ExceptionObject);
	}

	protected static void ReportErrorToHtmlPage(ApplicationUnhandledExceptionEventArgs e)
	{
		string errorReportDetail = DebugSupport.GetErrorReportDetail(e.ExceptionObject);
		errorReportDetail = errorReportDetail.Replace('"', '\'').Replace("\r\n", "\\n");
		HtmlPage.Window.Eval("throw new Error(\"Unhandled Error in Silverlight Application " + errorReportDetail + "\");");
	}
}
