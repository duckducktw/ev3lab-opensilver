using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

[assembly: ComVisible(false)]
[assembly: AssemblyConfiguration("Release Build")]
[assembly: SuppressMessage("Microsoft.Design", "CA1014:MarkAssembliesWithClsCompliant", Justification = "This project will never be visial outside of National Instruments and will probably only be used in C# projects.")]
[assembly: AssemblyCompany("National Instruments")]
[assembly: NeutralResourcesLanguage("en")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA009:AssembliesHaveDescription", Justification = "TODO")]
[assembly: InternalsVisibleTo("NationalInstruments.ShellControls.PF.Tests")]
[assembly: SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Scope = "member", Target = "NationalInstruments.ShellControls.Ribbon.RibbonMenuItem.#NationalInstruments.ShellControls.ICheckableCommandParameter.Parameter", Justification = "Need this")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA013:AssembliesHaveTitle", Justification = "TODO")]
[assembly: SuppressMessage("Microsoft.Design", "CA1020:AvoidNamespacesWithFewTypes", Scope = "namespace", Target = "XamlGeneratedNamespace", Justification = "TODO")]
[assembly: AssemblyCopyright("Copyright (C) National Instruments 2020.  All Rights Reserved.")]
[assembly: SuppressMessage("Microsoft.Design", "CA2210:AssembliesShouldHaveValidStrongNames", Justification = "TODO")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA008:AssembliesHaveDefaultAlias", Justification = "TODO")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Scope = "type", Target = "XamlGeneratedNamespace.GeneratedInternalTypeHelper", Justification = "TODO")]
[assembly: AssemblyFileVersion("1.0.10317.5")]
[assembly: AssemblyVersion("1.0.2.0")]
