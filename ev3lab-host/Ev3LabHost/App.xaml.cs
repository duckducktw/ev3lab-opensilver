using System;
using System.Reflection;
using System.Windows;

namespace Ev3LabHost
{
    public sealed partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            Startup += OnStartup;
        }

        private void OnStartup(object sender, StartupEventArgs e)
        {
            try
            {
                var niApp = new NationalInstruments.X3.TestApp.App();
                var m = typeof(NationalInstruments.X3.TestApp.App).GetMethod("Application_Startup", BindingFlags.Instance | BindingFlags.NonPublic);
                m.Invoke(niApp, new object[] { niApp, e });
            }
            catch (Exception ex)
            {
                var outer = ex is TargetInvocationException tie ? tie.InnerException : ex;
                RootVisual = new System.Windows.Controls.TextBlock { Text = outer.ToString() };
            }
        }
    }
}
