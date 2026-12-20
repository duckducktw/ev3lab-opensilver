#!/usr/bin/env python3
"""把 ilspy 反編譯出的 Silverlight csproj 轉成 OpenSilver (.NET 10) 專案。

- 改 TargetFramework → net10.0、加 OpenSilver PackageReference
- 參考：xap 內的組件 → ProjectReference；框架參考（無 HintPath 或非反編譯清單）→ 丟掉
- 保留原 csproj 為 *.csproj.orig
用法：python3 convert.py [--build] [decompiled_dir]
"""
from __future__ import annotations

import os
import re
import subprocess
import sys
import xml.etree.ElementTree as ET

ROOT = os.path.expanduser('~/Data/Dev/LEGO/ev3lab-re')
DEC = os.path.join(ROOT, 'decompiled')
NS = '{http://schemas.microsoft.com/developer/msbuild/2003}'
OPENSILVER = '3.4.2'


def project_names() -> set[str]:
    return {d for d in os.listdir(DEC) if os.path.isdir(os.path.join(DEC, d))}


def convert(name: str, all_names: set[str]) -> list[str]:
    d = os.path.join(DEC, name)
    csproj = os.path.join(d, f'{name}.csproj')
    if not os.path.exists(csproj):
        cands = [f for f in os.listdir(d) if f.endswith('.csproj')]
        if not cands:
            return ['no csproj']
        csproj = os.path.join(d, cands[0])
    orig = csproj + '.orig'
    if not os.path.exists(orig):
        os.replace(csproj, orig)
    src = open(orig, encoding='utf-8-sig').read()

    refs: list[tuple[str, str | None]] = []
    for m in re.finditer(r'<Reference Include="([^"]+)"\s*(?:/>|>(.*?)</Reference>)', src, re.S):
        name_r, body = m.group(1), m.group(2) or ''
        hint = re.search(r'<HintPath>([^<]+)</HintPath>', body)
        refs.append((name_r, hint.group(1) if hint else None))

    proj_refs, dropped = [], []
    for rname, hint in refs:
        base = os.path.basename(hint).replace('.dll', '') if hint else rname
        if hint and base in all_names:
            proj_refs.append(base)
        else:
            dropped.append(rname)

    items = [f'    <PackageReference Include="OpenSilver" Version="{OPENSILVER}" />']
    for p in sorted(set(proj_refs)):
        items.append(f'    <ProjectReference Include="..\\{p}\\{p}.csproj" />')

    nested = [p for p in all_names if p != name and os.path.exists(os.path.join(d, p, p + '.csproj'))]
    removes = '\n'.join(f'    <Compile Remove="{p}/**" />' for p in nested)
    out = f'''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <AssemblyName>{name}</AssemblyName>
    <GenerateAssemblyInfo>False</GenerateAssemblyInfo>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <AllowUnsafeBlocks>True</AllowUnsafeBlocks>
    <NoWarn>CS0618;CS0612;CS0169;CS0649;CS0414;CS0067;CS0108;CS0114;CS0660;CS0661;CS0162;CS0168;CS0219;CS0169;CS0165;CA1416;SYSLIB0003;SYSLIB0014;SYSLIB0021;SYSLIB0023;SYSLIB0050;SYSLIB0051;CS1998;CS4014</NoWarn>
    <EnableDefaultCompileItems>true</EnableDefaultCompileItems>
    <RootNamespace>{name.replace('.', '_')}</RootNamespace>
    <CheckEolTargetFramework>false</CheckEolTargetFramework>
  </PropertyGroup>
  <ItemGroup>
{chr(10).join(items)}
{removes}
  </ItemGroup>
</Project>
'''
    open(csproj, 'w', encoding='utf-8').write(out)
    return [] if not dropped else dropped


def main() -> int:
    all_names = project_names()
    names = sorted(all_names)
    print(f'{len(names)} projects')
    for n in names:
        convert(n, all_names)
    if '--build' in sys.argv:
        env = dict(os.environ, DOTNET_ROOT=os.path.expanduser('~/.dotnet'),
                   PATH=os.path.expanduser('~/.dotnet') + ':' + os.environ['PATH'],
                   DOTNET_CLI_TELEMETRY_OPTOUT='1')
        # 拓撲排序：先編被參考的
        deps: dict[str, set[str]] = {}
        for n in names:
            csproj = os.path.join(DEC, n, f'{n}.csproj')
            if os.path.exists(csproj):
                src = open(csproj, encoding='utf-8').read()
                deps[n] = set(re.findall(r'\.\.\\([^\\]+)\\[^\\]+\.csproj', src))
        order, seen = [], set()

        def visit(n: str, stack: set[str]) -> None:
            if n in seen or n in stack:
                return
            stack.add(n)
            for d in deps.get(n, ()):
                visit(d, stack)
            stack.discard(n)
            seen.add(n)
            order.append(n)

        for n in names:
            visit(n, set())

        ok, failed = [], []
        for n in order:
            csproj = os.path.join(DEC, n, f'{n}.csproj')
            if not os.path.exists(csproj):
                continue
            r = subprocess.run(['dotnet', 'build', csproj, '-v', 'q', '--nologo', '-p:TreatWarningsAsErrors=false'],
                               capture_output=True, text=True, env=env, cwd=os.path.dirname(csproj))
            if r.returncode == 0:
                ok.append(n)
            else:
                errs = [l for l in (r.stdout + r.stderr).splitlines() if ': error ' in l]
                failed.append((n, len(errs), errs[:3]))
                print(f'FAIL {n}: {len(errs)} errors  {errs[:1]}')
        print(f'\nOK {len(ok)} / FAIL {len(failed)}')
        open(os.path.join(ROOT, 'build_failures.txt'), 'w').write(
            '\n'.join(f'{n} ({c})\n' + '\n'.join('  ' + e for e in e3) for n, c, e3 in failed))
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
