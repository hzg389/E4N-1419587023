# perfcheck.py <script> [objects_on_map] : finds EM4 script code that can stall the game (owner 2026-12-18: the triage
# script froze his game by looking up every person's marker by name every 2 s, then was withdrawn).
# Periodic code = OnTimer, GetMissionState (asked very often), and commands that re-run themselves after a wait.
# In periodic code it flags: a whole-map name lookup (Game::GetGameObjects / WithPrefix / ExistsCarWithEnclosedPerson ...)
# inside a loop or in a function called inside a loop; lists of all civilians / gangsters / all persons / all vehicles;
# objects created or deleted inside loops; timers shorter than 2 s. Gives a rough count of map scans per minute.
import sys, re
HEAVY = r'Game::GetGameObjects(?:WithPrefix)?\s*\(|Game::ExistsCarWithEnclosedPerson\s*\(|GetObjectsInRange\s*\(|Game::CollectObstaclesOnTrigger\s*\('
WIDE = r'PersonList\s+\w+\s*(\(\s*(ROLE_CIVILIAN|ROLE_GANGSTER|ROLE_ANIMAL)?\s*\))?\s*;|PersonList\s+\w+\s*\(\s*(ROLE_CIVILIAN|ROLE_GANGSTER)|VehicleList\s+\w+\s*;|VehicleList\s+\w+\s*\(\s*\)'
MAKE = r'Game::Create(?:Object|Person|Vehicle)\s*\(|PushActionDeleteOwner\s*\('
def strip(t): t = re.sub(r'(?s)/\*.*?\*/', '', t); return re.sub(r'//[^\n]*', '', t)
def bodies(t):
    out = {}
    for m in re.finditer(r'(?m)^\s*(?:[\w:<>\*&]+\s+)+(\w+)\s*\(([^;{)]*)\)\s*(?:const)?\s*\{', t):
        name = m.group(1); i = m.end() - 1; d = 0; j = i
        while j < len(t):
            if t[j] == '{': d += 1
            elif t[j] == '}':
                d -= 1
                if d == 0: break
            j += 1
        out.setdefault(name, []).append(t[i:j + 1])
    return out
def loops(body):
    res = []
    for m in re.finditer(r'\b(for|while)\s*\(', body):
        k = body.find('{', m.end()); s = body.find(';', body.find(')', m.end()))
        if k == -1: continue
        d = 0; j = k
        while j < len(body):
            if body[j] == '{': d += 1
            elif body[j] == '}':
                d -= 1
                if d == 0: break
            j += 1
        res.append(body[k:j + 1])
    return res
def main(path, nobj=1000):
    t = strip(open(path, encoding='latin-1').read()); B = bodies(t); out = []; scans = 0.0
    heavy_fn = {n for n, bs in B.items() if any(re.search(HEAVY, b) for b in bs)}
    for _ in range(3):                                    # functions that call heavy functions are heavy too
        heavy_fn |= {n for n, bs in B.items() if any(re.search(r'\b(%s)\s*\(' % '|'.join(heavy_fn), b) for b in bs)} if heavy_fn else set()
    periods = {}
    for m in re.finditer(r'StartIntervalTimer\s*\(\s*"?([\w]+)"?\s*,\s*([\d.]+)', t): periods[m.group(1)] = float(m.group(2))
    selfrun = re.findall(r'PushActionWait\s*\([^,]+,\s*([\d.]+)f?\s*\)\s*;\s*\w+->PushActionExecuteCommand\s*\([^,]+,\s*(\w+)', t)
    periodic = {}
    if 'OnTimer' in B: periodic['OnTimer'] = min(periods.values()) if periods else 5.0
    if 'GetMissionState' in B: periodic['GetMissionState'] = 0.5          # asked many times a second; 0.5 s is a kind guess
    for w, _ in selfrun:
        if 'PushActions' in B: periodic['PushActions'] = float(w)
    for p, s in periods.items():
        if s < 2.0: out.append('TIMER %s every %.1f s (shorter than 2 s)' % (p, s))
    def calls_in(text): return [n for n in heavy_fn if re.search(r'\b%s\s*\(' % n, text)]
    for fn, period in periodic.items():
        for b in B.get(fn, []):
            per_min = 60.0 / period
            direct = len(re.findall(HEAVY, b)); scans += direct * per_min
            for w in re.finditer(WIDE, b): out.append('WIDE LIST in %s (every %.1f s): %s' % (fn, period, w.group(0)[:60]))
            for lp in loops(b):
                if re.search(HEAVY, lp) or calls_in(lp):
                    out.append('LOOKUP IN LOOP in %s (every %.1f s): whole-map name lookup once per list item -> items x %d objects' % (fn, period, nobj))
                    scans += per_min * 50
                if re.search(MAKE, lp) or any(re.search(MAKE, ''.join(B.get(c, []))) for c in re.findall(r'\b(\w+)\s*\(', lp) if c in B):
                    out.append('CREATE/DELETE IN LOOP in %s (every %.1f s)' % (fn, period))
            for c in calls_in(b):
                if c in B and c != fn:
                    for cb in B[c]:
                        for w in re.finditer(WIDE, cb): out.append('WIDE LIST in %s <- %s (every %.1f s): %s' % (c, fn, period, w.group(0)[:60]))
                        for lp in loops(cb):
                            if re.search(HEAVY, lp) or calls_in(lp):
                                out.append('LOOKUP IN LOOP in %s <- %s (every %.1f s): items x %d objects' % (c, fn, period, nobj)); scans += per_min * 50
                            if re.search(MAKE, lp) or any(re.search(MAKE, ''.join(B.get(x, []))) for x in re.findall(r'\b(\w+)\s*\(', lp) if x in B):
                                out.append('CREATE/DELETE IN LOOP in %s <- %s (every %.1f s)' % (c, fn, period))
    bad = [o for o in out if o.startswith(('LOOKUP', 'CREATE', 'TIMER'))]
    print('%s: periodic %s' % (path.split('/')[-1], periodic))
    for o in sorted(set(out)): print('  ' + o)
    print('  about %.0f whole-map scans per minute (%d objects each)  ->  %s' % (scans, nobj, 'STALL RISK' if bad or scans > 300 else 'ok'))
    return 1 if bad or scans > 300 else 0
if __name__ == '__main__': sys.exit(main(sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 1000))
