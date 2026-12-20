#!/usr/bin/env python3
"""自動修 ilspy→OpenSilver 重編的機械性編譯錯誤（迭代建置直到無新修復）。

規則：
  CS1540 protected member X.M via ((T)this).M → base.M
  CS0165 未賦值區域變數 v → 在宣告加 = default
  CS0433/CS0104 撞名 → 用 OpenSilver 的型別（System.Windows.* 等）全名替換該位置
用法：python3 autofix.py <csproj> [--lang zh|en]
"""
from __future__ import annotations

import os
import re
import subprocess
import sys

DOTNET = os.path.expanduser('~/.dotnet')
ENV = dict(os.environ, DOTNET_ROOT=DOTNET, PATH=DOTNET + ':' + os.environ['PATH'],
           DOTNET_CLI_TELEMETRY_OPTOUT='1', LANG='en_US.UTF-8', LC_ALL='en_US.UTF-8')
DOTNET_ROLL = dict(ENV, DOTNET_ROLL_FORWARD='LatestMajor')
OPENSILVER_LIB = os.path.expanduser('~/.nuget/packages/opensilver/3.4.2/lib/net10.0')

_ns_cache: dict[str, str | None] = {}


def opensilver_fqn(type_name: str) -> str | None:
    """在 OpenSilver 的 dll 裡找 type_name 的完整名稱（只查 namespace 結尾）。"""
    if type_name in _ns_cache:
        return _ns_cache[type_name]
    res = None
    ilspy = os.path.expanduser('~/.dotnet/tools/ilspycmd')
    for f in sorted(os.listdir(OPENSILVER_LIB)):
        if not f.endswith('.dll') or not (f.startswith('OpenSilver') or f.startswith('System.')):
            continue
        out = subprocess.run([ilspy, '-l', 'c', os.path.join(OPENSILVER_LIB, f)],
                             capture_output=True, text=True, env=DOTNET_ROLL).stdout
        for line in out.splitlines():
            if line.endswith('.' + type_name) and line.startswith('Class '):
                res = line.split(' ', 1)[1].strip()
                break
        if res:
            break
    _ns_cache[type_name] = res
    return res


ERR_RE = re.compile(r'^(.*?)\((\d+),(\d+)\): error (CS\d+): (.*?)\s*\[.*\]\s*$')


def parse_errors(out: str):
    errs = []
    for line in out.splitlines():
        m = ERR_RE.match(line.strip())
        if m:
            errs.append((m.group(1), int(m.group(2)), int(m.group(3)), m.group(4), m.group(5)))
    return errs


def replace_at(line: str, col: int, name: str, fqn: str) -> str:
    """在 line 的 col（1-based）附近把 name 換成 fqn。"""
    i = max(0, col - 1 - 2)
    seg = line[i:i + len(name) + 4]
    m = re.search(r'(?<![\w.])' + re.escape(name) + r'(?![\w])', seg)
    if not m:
        return line
    a = i + m.start()
    return line[:a] + fqn + line[a + len(name):]


def apply_fixes(errs) -> int:
    changed = 0
    by_file: dict[str, list] = {}
    for e in errs:
        by_file.setdefault(e[0], []).append(e)
    for path, items in by_file.items():
        if not os.path.exists(path):
            continue
        lines = open(path, encoding='utf-8-sig').read().split('\n')
        touched = False
        for _f, ln, col, code, msg in items:
            idx = ln - 1
            if idx < 0 or idx >= len(lines):
                continue
            line = lines[idx]
            if code == 'CS1540':
                m = re.search(r"protected member '[^']*\.(\w+)'", msg)
                if m:
                    mem = m.group(1)
                    new = re.sub(r'\(\([A-Za-z0-9_]+\)this\)\.' + re.escape(mem) + r'\b', 'base.' + mem, line)
                    if new != line:
                        lines[idx] = new
                        touched = True
            elif code == 'CS0165':
                m = re.search(r"unassigned local variable '(\w+)'", msg)
                if m:
                    var = m.group(1)
                    pat = re.compile(r'\b([\w\.<>\[\]\?]+(?:\s*\[\s*\])?)\s+' + re.escape(var) + r'(\s*;)')
                    for k in range(len(lines)):
                        if k == idx:
                            continue
                        if var in lines[k] and pat.search(lines[k]):
                            new = pat.sub(lambda mm: f'{mm.group(1)} {var} = default{mm.group(2)}', lines[k], count=1)
                            if new != lines[k]:
                                lines[k] = new
                                touched = True
                                break
            elif code in ('CS0433', 'CS0104'):
                if code == 'CS0433':
                    m = re.search(r"The type '([^']+)' exists in both '([^']+)' and '([^']+)'", msg)
                    if not m:
                        continue
                    tname = m.group(1).split('.')[-1]
                    fqn = opensilver_fqn(tname)
                else:
                    m = re.search(r"'(\w+)' is an ambiguous reference between '([^']+)' and '([^']+)'", msg)
                    if not m:
                        continue
                    tname = m.group(1)
                    cands = [m.group(2), m.group(3)]
                    non_ni = [c for c in cands if 'NationalInstruments' not in c]
                    fqn = (non_ni or cands)[0]
                if fqn:
                    new = replace_at(line, col, tname, fqn)
                    if new != line:
                        lines[idx] = new
                        touched = True
        if touched:
            open(path, 'w', encoding='utf-8').write('\n'.join(lines))
            changed += 1
    return changed


def build(csproj: str) -> tuple[bool, str]:
    r = subprocess.run(['dotnet', 'build', csproj, '-v', 'q', '--nologo', '-p:TreatWarningsAsErrors=false'],
                       capture_output=True, text=True, env=ENV)
    return r.returncode == 0, r.stdout + r.stderr


def main() -> int:
    csproj = os.path.abspath(sys.argv[1])
    for it in range(12):
        ok, out = build(csproj)
        if ok:
            print(f'BUILD OK after {it} fix rounds: {csproj}')
            return 0
        errs = parse_errors(out)
        n = apply_fixes(errs)
        uniq = sorted({(e[3], e[4][:80]) for e in errs})
        print(f'round {it}: {len(errs)} errs ({len(uniq)} kinds), fixed files={n}; top: {uniq[:3]}')
        if n == 0:
            print('STUCK')
            return 1
    return 2


if __name__ == '__main__':
    raise SystemExit(main())
