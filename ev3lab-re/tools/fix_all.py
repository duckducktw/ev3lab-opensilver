#!/usr/bin/env python3
"""對所有 decompiled 專案依拓撲順序重跑 autofix，印出 OK/STUCK 摘要。"""
import os, re, subprocess, sys
ROOT = os.path.expanduser('~/Data/Dev/LEGO/ev3lab-re')
DEC = os.path.join(ROOT, 'decompiled')
names = sorted(d for d in os.listdir(DEC) if os.path.isdir(os.path.join(DEC, d)) and os.path.exists(os.path.join(DEC, d, d + '.csproj')))
deps = {}
for n in names:
    src = open(os.path.join(DEC, n, n + '.csproj'), encoding='utf-8').read()
    deps[n] = set(re.findall(r'\.\.\\([^\\]+)\\[^\\]+\.csproj', src))
order, seen = [], set()
def visit(n, st):
    if n in seen or n in st: return
    st.add(n)
    for d in deps.get(n, ()): visit(d, st)
    st.discard(n); seen.add(n); order.append(n)
for n in names: visit(n, set())
ok = []
stuck = []
for n in order:
    csproj = os.path.join(DEC, n, n + '.csproj')
    r = subprocess.run([sys.executable, os.path.join(ROOT, 'tools', 'autofix.py'), csproj], capture_output=True, text=True)
    last = (r.stdout.strip().splitlines() or ['?'])[-1]
    if r.returncode == 0:
        ok.append(n)
    else:
        stuck.append((n, last[:120]))
    print(('OK   ' if r.returncode == 0 else 'STUCK') + ' ' + n + ('' if r.returncode == 0 else ' :: ' + last[:150]), flush=True)
print(f'\nTOTAL OK {len(ok)} STUCK {len(stuck)}')
