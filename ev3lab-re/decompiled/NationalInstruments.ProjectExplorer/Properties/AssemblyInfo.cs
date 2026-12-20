using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using NationalInstruments.Composition;

[assembly: NeutralResourcesLanguage("en")]
[assembly: ComVisible(false)]
[assembly: ParticipatesInComposition]
[assembly: InternalsVisibleTo("NationalInstruments.ProjectExplorer.Tests")]
[assembly: SuppressMessage("Microsoft.Design", "CA1014:MarkAssembliesWithClsCompliant", Justification = "This project will never be visual outside of National Instruments and will probably only be used in C# projects.")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA013:AssembliesHaveTitle", Justification = "TODO")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA009:AssembliesHaveDescription", Justification = "TODO")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA008:AssembliesHaveDefaultAlias", Justification = "TODO")]
[assembly: SuppressMessage("Microsoft.Design", "CA2210:AssembliesShouldHaveValidStrongNames", Justification = "TODO")]
[assembly: SuppressMessage("Microsoft.Design", "CA1020:AvoidNamespacesWithFewTypes", Scope = "namespace", Target = "NationalInstruments.ProjectExplorer.DefaultServices", Justification = "TODO")]
[assembly: AssemblyFileVersion("1.0.10317.5")]
[assembly: AssemblyCopyright("Copyright (C) National Instruments 2020.  All Rights Reserved.")]
[assembly: AssemblyCompany("National Instruments")]
[assembly: AssemblyConfiguration("Release Build")]
[assembly: AssemblyVersion("1.0.2.0")]
