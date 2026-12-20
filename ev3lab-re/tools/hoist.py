#!/usr/bin/env python3
"""把 CS0165（goto 跳過初始化）的區域變數宣告搬到方法開頭並初始化。"""
from __future__ import annotations
import os, re, subprocess, sys

DOTNET = os.path.expanduser('~/.dotnet')
ENV = dict(os.environ, DOTNET_ROOT=DOTNET, PATH=DOTNET + ':' + os.environ['PATH'], DOTNET_CLI_TELEMETRY_OPTOUT='1')
ERR_RE = re.compile(r'^(.*?)\((\d+),(\d+)\): error (CS\d+): (.*?)\s*\[.*\]\s*$')
METHOD_RE = re.compile(r'^\t+(?:(?:public|private|protected|internal|static|override|virtual|abstract|sealed|extern|unsafe|async|new)\s+)+[^;{}]*\)\s*(?:\{|;)?\s*$')
SKIP_RE = re.compile(r'^\t*(?:if|for|foreach|while|switch|else|catch|using|lock|fixed|goto|return|do|try|\{|\})')

def build(csproj):
    r = subprocess.run(['dotnet', 'build', csproj, '-v', 'q', '--nologo'], capture_output=True, text=True, env=ENV)
    return r.returncode == 0, r.stdout + r.stderr

def parse(out):
    return [m.groups() for line in out.splitlines() if (m := ERR_RE.match(line.strip()))]

def fix_file(path, vars_):
    lines = open(path, encoding='utf-8-sig').read().split('\n')
    changed = False
    for var, errline in vars_:
        idx = errline - 1
        # 找方法起點（往上找 method 標頭 + 其 '{'）
        m = None
        for k in range(min(idx, len(lines) - 1), -1, -1):
            if METHOD_RE.match(lines[k]) and not SKIP_RE.match(lines[k].lstrip('\t')) and not lines[k].lstrip().startswith(('if','for','foreach','while','switch','catch','using','lock','goto','return','else')):
                m = k
                break
        if m is None:
            continue
        b = next((k for k in range(m, min(idx + 1, len(lines))) if lines[k].strip() == '{'), None)
        if b is None:
            continue
        # 找變數宣告（在方法範圍內、errline 前）
        decl = None
        for k in range(m, min(len(lines), max(idx + 1, m + 400))):
            mm = re.match(r'^(\t+)([\w\.<>\[\],\?]+(?:\s*\[\s*\])?)\s+' + re.escape(var) + r'\s*(=\s*[^;]+;|;)\s*$', lines[k])
            if mm and k <= idx:
                decl = (k, mm.group(1), mm.group(2), mm.group(3))
                break
        if decl is None:
            continue
        k, ind, typ, rest = decl
        # 轉成賦值
        if rest.startswith('='):
            lines[k] = f'{ind}{var} {rest}'
        else:
            lines[k] = f'{ind}// {var};'
        init = 'null' if typ not in ('int', 'double', 'bool', 'float', 'long', 'short', 'byte', 'char', 'decimal') and not typ.endswith('?') else 'default'
        if typ.endswith('?'):
            init = 'null'
        lines.insert(b + 1, f'{ind}{typ} {var} = {init};')
        changed = True
    if changed:
        open(path, 'w', encoding='utf-8').write('\n'.join(lines))
    return changed

def main():
    csproj = os.path.abspath(sys.argv[1])
    for it in range(int(sys.argv[2]) if len(sys.argv) > 2 else 10):
        ok, out = build(csproj)
        if ok:
            print('BUILD OK', csproj); return 0
        errs = parse(out)
        c16 = [e for e in errs if e[3] == 'CS0165']
        if not c16:
            uniq = sorted({(e[3], e[4][:90]) for e in errs})
            print('no CS0165 left; remain', len(errs), uniq[:4]); return 1
        byfile = {}
        for f, ln, col, code, msg in c16:
            mv = re.search(r"variable '(\w+)'", msg)
            if mv:
                byfile.setdefault(f, []).append((mv.group(1), int(ln)))
        n = 0
        for f, items in byfile.items():
            if fix_file(f, items):
                n += 1
        print(f'round {it}: cs0165={len(c16)} files={n}')
        if n == 0:
            print('STUCK cs0165'); return 1
    return 2

if __name__ == '__main__':
    raise SystemExit(main())
