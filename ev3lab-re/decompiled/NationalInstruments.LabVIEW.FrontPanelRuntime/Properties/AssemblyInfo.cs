using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Markup;

[assembly: SuppressMessage("Microsoft.Design", "CA1014:MarkAssembliesWithClsCompliant", Justification = "This project will never be visial outside of National Instruments and will probably only be used in C# projects.")]
[assembly: ComVisible(false)]
[assembly: NeutralResourcesLanguage("en")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA013:AssembliesHaveTitle", Justification = "TODO")]
[assembly: AssemblyConfiguration("Release Build")]
[assembly: XmlnsPrefix("clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime", "fpruntime")]
[assembly: SuppressMessage("Microsoft.Design", "CA2210:AssembliesShouldHaveValidStrongNames", Justification = "Removing strong name to stay consistant with WPF versions")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA009:AssembliesHaveDescription", Justification = "TODO")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA008:AssembliesHaveDefaultAlias", Justification = "TODO")]
[assembly: AssemblyFileVersion("1.0.10317.5")]
[assembly: AssemblyCopyright("Copyright (C) National Instruments 2020.  All Rights Reserved.")]
[assembly: AssemblyCompany("National Instruments")]
[assembly: AssemblyVersion("1.0.2.0")]
