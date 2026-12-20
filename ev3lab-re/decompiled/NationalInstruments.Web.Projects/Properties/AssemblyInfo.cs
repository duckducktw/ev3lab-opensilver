using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using NationalInstruments.Composition;

[assembly: NeutralResourcesLanguage("en")]
[assembly: SuppressMessage("Microsoft.Design", "CA2210:AssembliesShouldHaveValidStrongNames", Justification = "Temporary supression")]
[assembly: AssemblyConfiguration("Release Build")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA013:AssembliesHaveTitle", Justification = "TODO")]
[assembly: AssemblyCompany("National Instruments")]
[assembly: ParticipatesInComposition]
[assembly: InternalsVisibleTo("NationalInstruments.Web.Projects.PF.Tests")]
[assembly: ComVisible(false)]
[assembly: SuppressMessage("Microsoft.Design", "CA1014:MarkAssembliesWithClsCompliant", Justification = "This project will never be viewable outside of National Instruments and will probably only be used in C# projects.")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA009:AssembliesHaveDescription", Justification = "TODO")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA008:AssembliesHaveDefaultAlias", Justification = "TODO")]
[assembly: SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Scope = "type", Target = "NationalInstruments.Web.Projects.WebProjectViewer+DeleteProjectState", Justification = "TODO")]
[assembly: AssemblyFileVersion("1.0.10317.5")]
[assembly: AssemblyCopyright("Copyright (C) National Instruments 2020.  All Rights Reserved.")]
[assembly: AssemblyVersion("1.0.2.0")]
