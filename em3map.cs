// Nostalgia_EM3 v1.10 - EMERGENCY 3 map (.e3m) -> EMERGENCY 4 map (.e4m) converter.
// Loaded by Nostalgia_EM3.ps1 with Add-Type (C# 5, .NET Framework). Only reads the .e3m bytes it is given
// and returns new bytes; it never touches files itself.
// Format worked out from EM3 m01-m03 vs aerandir's EMERGENCY3_MOD m21-m23 and the LA Mod 2.1 EM4 maps:
//  - texts that EM4 keeps as Unicode (names, groups, prototype paths, ...) are widened, .e3p -> .e4p
//  - class versions are raised (object 0x102->0x103, model 0x116->0x118, vehicle 0x106->0x108,
//    person 0x109->0x10C, water 0x105, virtual 0x104, path 0x105, ... ) and EM4's extra fields are added
//  - the map tail gets EM4's extra blocks and a 256x256 grid
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class Em3MapException : Exception
{
    public Em3MapException(string m) : base(m) { }
}

public class Em3MapResult
{
    public byte[] Data;
    public List<string> UsedOriginal = new List<string>();   // prototype paths as written in the .e3m
    public List<string> UsedFinal = new List<string>();      // prototype paths written into the .e4m
    public List<string> Notes = new List<string>();
    public Dictionary<string, uint> OrigTag = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);   // record kind that uses it (2 object, 4 house, 8 vehicle, 16 person, 0x2000 open house, 0 spawn list)
    public string Eft = "";
    public int Objects;
    public int Dropped;
    public int PersonPaths;       // persons whose walking path name was written (v1.14 fix)
    public int PersonModeFixed;   // persons of mode 0/6 written as mode 1
    public int PersonRoleKept;    // V1.6.19: squad / gangster / drowning persons written with their own role
    public string SelfCheck = "";
}

public static class Em3Map
{
    static readonly byte[] Block20 = Hex("cecccc3ed7cccc3e66668640cdcccc3e01000000");
    static readonly byte[] Block52 = Hex("00000000034c5cbd25a17f3f000000000000803f0000803f000000000000000000000000000096441a0000001a00000000000000");
    static readonly byte[] Water6 = Hex("017701000001");

    static byte[] Hex(string h)
    {
        byte[] b = new byte[h.Length / 2];
        for (int i = 0; i < b.Length; i++) b[i] = System.Convert.ToByte(h.Substring(i * 2, 2), 16);
        return b;
    }

    // ------------------------------------------------------------ reader / writer
    class Rd
    {
        public byte[] X; public int P;
        public Rd(byte[] x) { X = x; P = 0; }
        public uint U32()
        {
            if (P + 4 > X.Length) throw new Em3MapException("unexpected end of file at " + P);
            uint v = BitConverter.ToUInt32(X, P); P += 4; return v;
        }
        public uint Peek(int off)
        {
            if (P + off + 4 > X.Length) return 0xFFFFFFFF;
            return BitConverter.ToUInt32(X, P + off);
        }
        public byte U8()
        {
            if (P + 1 > X.Length) throw new Em3MapException("unexpected end of file at " + P);
            return X[P++];
        }
        public byte[] Raw(int n)
        {
            if (n < 0 || P + n > X.Length) throw new Em3MapException("bad length " + n + " at " + P);
            byte[] b = new byte[n]; Buffer.BlockCopy(X, P, b, 0, n); P += n; return b;
        }
        // EM3 strings: u32 length, bytes, one 0 byte
        public string Str()
        {
            int at = P;
            uint n = U32();
            if (n > 4000) throw new Em3MapException("text length " + n + " at " + at);
            if (P + (int)n + 1 > X.Length) throw new Em3MapException("text past end at " + at);
            if (X[P + (int)n] != 0) throw new Em3MapException("text not terminated at " + at);
            string s = Encoding.GetEncoding(28591).GetString(X, P, (int)n);
            P += (int)n + 1;
            return s;
        }
        // already Unicode in EM3 too (music track names)
        public string WStr()
        {
            int at = P;
            uint n = U32();
            if (n > 4000) throw new Em3MapException("text length " + n + " at " + at);
            string s = Encoding.Unicode.GetString(X, P, (int)n * 2);
            P += (int)n * 2 + 2;
            return s;
        }
    }
    class Wr
    {
        public MemoryStream M = new MemoryStream();
        public void Raw(byte[] b) { M.Write(b, 0, b.Length); }
        public void U32(uint v) { byte[] b = BitConverter.GetBytes(v); M.Write(b, 0, 4); }
        public void U8(byte v) { M.WriteByte(v); }
        public void AStr(string s)
        {
            byte[] b = Encoding.GetEncoding(28591).GetBytes(s);
            U32((uint)b.Length); Raw(b); U8(0);
        }
        public void WStr(string s)
        {
            byte[] b = Encoding.Unicode.GetBytes(s);
            U32((uint)s.Length); Raw(b); U8(0); U8(0);
        }
        public byte[] Bytes() { return M.ToArray(); }
    }

    // ------------------------------------------------------------ context
    class Ctx
    {
        public Dictionary<string, string> ProtoMap;
        public Em3MapResult Res;
        public string Proto(string p, uint tag)
        {
            uint old;
            if (!Res.OrigTag.TryGetValue(p, out old) || old == 0) Res.OrigTag[p] = tag;
            string q;
            if (ProtoMap == null || !ProtoMap.TryGetValue(p, out q))
            {
                q = p;
                if (p.EndsWith(".e3p", StringComparison.OrdinalIgnoreCase)) q = p.Substring(0, p.Length - 4) + ".e4p";
            }
            if (!Res.UsedOriginal.Contains(p)) Res.UsedOriginal.Add(p);
            if (!Res.UsedFinal.Contains(q)) Res.UsedFinal.Add(q);
            return q;
        }
    }

    static bool IsPhysicsXml(string p) { string t = p.ToLowerInvariant().Replace('\\', '/'); return t.EndsWith("persons/personphysics.e4p") || t.EndsWith("persons/personchildphysics.e4p"); }

    static int PersonModeLen(uint mode)
    {
        switch (mode)
        {
            case 0: case 1: case 2: case 5: case 6: return 4;
            case 3: return 28;
            case 4: return 0;
        }
        throw new Em3MapException("unknown person mode " + mode);
    }

    static uint CpPoly(Rd r, Wr w)
    {
        uint v = r.U32(); uint n = r.U32();
        if (v != 0x102) throw new Em3MapException("polygon version " + v.ToString("X") + " at " + (r.P - 8));
        if (n > 100000) throw new Em3MapException("polygon size " + n);
        w.U32(v); w.U32(n); w.Raw(r.Raw((int)(12 * n + 4 + 24)));
        return n;
    }

    static uint CpBase(Rd r, Wr w)
    {
        uint ver = r.U32(); uint typ = r.U32(); uint id = r.U32(); string name = r.Str(); byte[] bb = r.Raw(24);
        if (ver != 0x102) throw new Em3MapException("object header version " + ver.ToString("X") + " at " + (r.P));
        w.U32(0x103); w.U32(typ); w.U32(id); w.WStr(name); w.Raw(bb);
        return typ;
    }

    static string Model(Rd r, Wr w, Ctx c, uint tag)
    {
        uint mv = r.U32(); uint ms = r.U32(); string grp = r.Str(); string proto = r.Str();
        if (mv != 0x116) throw new Em3MapException("model version " + mv.ToString("X"));
        string fin = c.Proto(proto, tag);
        w.U32(0x118); w.U32(ms); w.WStr(grp); w.WStr(fin);
        w.Raw(r.Raw(4 + 12 + 36 + 8));
        uint n = r.U32(); w.U32(n); w.Raw(r.Raw((int)(4 * n + 4)));
        w.AStr(r.Str());                                   // physics / animation name stays ASCII
        n = r.U32(); if (n > 500) throw new Em3MapException("command list " + n);
        w.U32(n);
        for (uint i = 0; i < n; i++) w.AStr(r.Str());      // command names stay ASCII
        w.Raw(r.Raw(4)); n = r.U32(); w.U32(n); w.Raw(r.Raw((int)(4 * n)));
        w.Raw(r.Raw(4)); n = r.U32(); w.U32(n); w.Raw(r.Raw((int)(4 * n)));
        w.Raw(r.Raw(10)); n = r.U32(); w.U32(n); w.Raw(r.Raw((int)(6 * n))); long pb = w.M.Position; w.U8(r.U8());
        w.Raw(new byte[7]);
        uint sv = r.U32();
        if (sv == 0x101) { w.U32(0x101); }
        else if (sv == 0x106)
        {
            w.U32(0x108); w.Raw(r.Raw(10)); w.WStr(r.Str());
            w.Raw(r.Raw(5)); w.U8(0);
            w.WStr(r.Str()); w.Raw(r.Raw(4));
            w.Raw(new byte[] { 0, 0, 0xC0, 0x3F });
        }
        else if (sv == 0x109)
        {
            { long cur = w.M.Position; w.M.Position = pb; w.U8(1); w.M.Position = cur; }   // V1.6.17: every real EM4 person has 1 here
            w.U32(0x10C); w.Raw(r.Raw(20));
            n = r.U32(); if (n > 100) throw new Em3MapException("person list " + n);
            w.U32(n); byte[] l1 = r.Raw((int)(5 * n)); r.Raw((int)(5 * n)); w.Raw(l1);
            uint m = r.U32(); if (m > 200) throw new Em3MapException("person list2 " + m);
            w.U32(m); w.Raw(r.Raw((int)(8 * m))); w.Raw(r.Raw(13));
            w.WStr(r.Str()); w.WStr(r.Str());
            byte[] t = r.Raw(4); t[0] = 1; w.Raw(t);
            // v1.14: checked against 50 000 records of 10 real EM4 maps (LA Mod 2.1, GitHub):
            // EM4 person tail = mode, u8, mode bytes (mode 3: 32, not 28), u8, ASCII path name, 9 bytes.
            // v1.9-v1.13 wrote the path name as UTF-16 + 8 bytes: identical bytes when the name is empty
            // (aerandir's maps), but shifted every following record when it was not -> crash on load.
            uint mode = r.U32(); byte[] ma = r.Raw(1); byte[] mb = r.Raw(PersonModeLen(mode)); byte[] mf = r.Raw(1);
            string s3 = r.Str(); byte[] tl = r.Raw(8);
            // v1.15 conservative + B2 fix 03a: reset all mode-coupled tail bytes (ma, mb, mf, tl) when coercing non-1/5 modes to mode 1,
            // and clear stale base-EM3 witness message groups (msg_*) absent from LA 2.5 talk pools
            // V1.6.19: keep the editor role. 2 squad (president, secret service, soldiers, preplaced officers), 3 gangster, 4 drowning
            // were all written as 1 (civilian) since v1.15, so suspects never fought, squad units could not be selected and
            // "all suspects arrested" was true at the start. EM4 gangster block = EM3's 28 bytes + civilians' flee range (f32 50.0,
            // as LA 2.1 lamod03). Checked with the OpenEM4 strict reader on all 19 maps.
            if (mode == 3) { byte[] g = new byte[32]; Buffer.BlockCopy(mb, 0, g, 0, 28); Buffer.BlockCopy(BitConverter.GetBytes(50.0f), 0, g, 28, 4); mb = g; c.Res.PersonRoleKept++; }
            else if (mode == 2 || mode == 4) { c.Res.PersonRoleKept++; }
            else if (mode != 1 && mode != 5) { mode = 1; ma = new byte[1]; mb = new byte[4]; mf = new byte[1]; tl = new byte[8]; c.Res.PersonModeFixed++; }
            if (s3.StartsWith("msg_", StringComparison.OrdinalIgnoreCase)) { c.Res.Notes.Add("stale witness group cleared: '" + s3 + "'"); s3 = ""; }
            w.U32(mode); w.Raw(ma); w.Raw(mb); w.Raw(mf);
            w.AStr(s3); w.Raw(tl); w.U8(0);
            if (s3.Length > 0) c.Res.PersonPaths++;
        }
        else throw new Em3MapException("unknown object kind " + sv.ToString("X") + " at " + (r.P - 4));
        return fin;
    }

    // ------------------------------------------------------------ section bodies
    static void Body(uint t, Rd r, Wr w, Ctx c)
    {
        uint n;
        switch (t)
        {
            case 0x20:      // water
                r.U32(); w.U32(0x105); CpPoly(r, w); w.Raw(r.Raw(12)); w.AStr(r.Str()); w.Raw(Water6); break;
            case 0x40:      // virtual object
                r.U32(); w.U32(0x104); w.Raw(r.Raw(4)); w.AStr(r.Str()); CpPoly(r, w); w.Raw(r.Raw(2)); w.Raw(new byte[6]); break;
            case 0x80:      // fire / smoke area
                w.U32(r.U32()); w.Raw(r.Raw(20)); w.AStr(r.Str()); w.Raw(r.Raw(4));
                for (int j = 0; j < 2; j++)
                {
                    n = r.U32(); w.U32(n);
                    for (uint i = 0; i < n; i++) { w.AStr(r.Str()); w.Raw(r.Raw(24)); }
                }
                break;
            case 0x100:     // path
                {
                    r.U32(); w.U32(0x105);
                    uint pn = r.Peek(4);
                    int flagAt = r.P + 8 + 12 * (int)pn;
                    byte fl = (flagAt < r.X.Length) ? r.X[flagAt] : (byte)0;
                    CpPoly(r, w); w.Raw(r.Raw(4));
                    int k = (pn > 0) ? (int)pn + (((fl & 1) != 0) ? 1 : 0) : 1;
                    w.Raw(r.Raw(4 * k)); w.U8(1);
                }
                break;
            case 0x800:     // reinforcement area
                r.U32(); w.U32(0x102); w.Raw(r.Raw(8));
                if (r.P + 5 <= r.X.Length && r.X[r.P] == 0)
                {
                    uint nn = BitConverter.ToUInt32(r.X, r.P + 1);
                    if (nn > 0 && nn < 200) r.Raw(1);      // EM3 writes one extra byte before a non-empty name here
                }
                w.WStr(r.Str()); CpPoly(r, w); break;
            case 0x1000:    // street
                {
                    r.U32(); w.U32(0x101); uint sn = CpPoly(r, w);
                    int k = (sn > 1) ? (int)sn - 1 : 0;
                    w.Raw(r.Raw(4 * k)); w.Raw(new byte[4]);
                }
                break;
            case 0x4000:    // spawn point
                r.U32(); w.U32(0x103); w.Raw(r.Raw(14)); w.WStr(r.Str()); w.Raw(r.Raw(5)); w.U8(0); w.Raw(r.Raw(16));
                n = r.U32(); if (n > 1000) throw new Em3MapException("spawn list " + n);
                w.U32(n);
                for (uint i = 0; i < n; i++) { w.WStr(c.Proto(r.Str(), 0)); w.Raw(r.Raw(4)); }
                w.Raw(r.Raw(8)); break;
            case 0x8000:    // ground texture area
                r.U32(); w.U32(0x102); CpPoly(r, w); w.Raw(r.Raw(20)); w.AStr(r.Str()); w.Raw(r.Raw(5)); w.Raw(new byte[4]); break;
            case 0x10000:   // point
                w.U32(r.U32()); w.Raw(r.Raw(49)); break;
            case 0x20000:   // ambient sound area
                r.U32(); w.U32(0x101); CpPoly(r, w); w.WStr(r.Str()); break;
            case 0x80000:   // bus / taxi stop
                r.U32(); w.U32(0x102); w.Raw(r.Raw(60)); CpPoly(r, w); w.WStr(r.Str()); w.Raw(r.Raw(4)); w.U8(1); break;
            default:
                throw new Em3MapException("unknown section type " + t.ToString("X"));
        }
    }

    static void Section(Rd r, Wr w, Ctx c, uint expect)
    {
        int at = r.P;
        uint n = r.U32();
        if (n > 100000) throw new Em3MapException("section count " + n + " at " + at);
        w.U32(n);
        for (uint i = 0; i < n; i++)
        {
            uint t = r.Peek(4);
            if (expect != 0 && t != expect) throw new Em3MapException("section type " + t.ToString("X") + " expected " + expect.ToString("X") + " at " + r.P);
            CpBase(r, w); Body(t, r, w, c);
        }
    }

    static bool ObjectivesEndAt(byte[] X, int p)
    {
        uint k = BitConverter.ToUInt32(X, p + 4);
        if (k > 200) return false;
        Rd rr = new Rd(X); rr.P = p + 8;
        try
        {
            for (uint i = 0; i < k; i++)
            {
                if (rr.U32() != 0x103) return false;
                rr.Str(); rr.U32(); rr.Str(); rr.Raw(12); rr.Str(); rr.Raw(1);
            }
        }
        catch (Em3MapException) { return false; }
        return rr.P == X.Length - 8;
    }

    static void Tail(Rd r, Wr w, Ctx c, string missionName)
    {
        byte[] X = r.X;
        w.Raw(r.Raw(24));
        uint n = r.U32(); w.U32(n);
        for (uint i = 0; i < n; i++) { w.AStr(r.Str()); w.Raw(r.Raw(24)); }     // cameras
        n = r.U32();                                                               // witness talk pools (playlists)
        string[] defTracks = new string[] { "CIVIL01", "CIVIL02", "CIVIL03", "CIVIL04" };
        List<string> plNames = new List<string>();
        List<List<string>> plTracks = new List<List<string>>();
        for (uint i = 0; i < n; i++)
        {
            string pn = r.Str(); uint k = r.U32();
            List<string> tr = new List<string>();
            for (uint j = 0; j < k; j++)
            {
                string tk = r.WStr();
                if (!string.IsNullOrEmpty(tk) && tk.Trim().Length > 0) tr.Add(tk);
                else c.Res.Notes.Add("empty talk track dropped in '" + pn + "'");
            }
            if (string.IsNullOrEmpty(pn)) continue;
            if (tr.Count == 0)
            {
                tr.AddRange(defTracks);
                c.Res.Notes.Add("empty talk pool filled: '" + pn + "'");
            }
            plNames.Add(pn); plTracks.Add(tr);
        }
        string defPl = r.Str();
        if (string.IsNullOrEmpty(defPl)) defPl = (plNames.Count > 0) ? plNames[0] : "default";
        if (!plNames.Contains(defPl))
        {
            plNames.Add(defPl);
            plTracks.Add(new List<string>(defTracks));
            c.Res.Notes.Add("missing defplaylist pool added: '" + defPl + "'");
        }
        bool hasDefLower = false;
        foreach (string pn in plNames) if (string.Equals(pn, "default", StringComparison.OrdinalIgnoreCase)) hasDefLower = true;
        if (!hasDefLower)
        {
            plNames.Add("default");
            plTracks.Add(new List<string>(defTracks));
        }
        w.U32((uint)plNames.Count);
        for (int i = 0; i < plNames.Count; i++)
        {
            w.AStr(plNames[i]); w.U32((uint)plTracks[i].Count);
            for (int j = 0; j < plTracks[i].Count; j++) w.WStr(plTracks[i][j]);
        }
        w.AStr(defPl);
        // 0x40000 records: v1.60 left out (no real EM4 map has one - checked the full layout of 4 LA 2.1 maps with
        // _dev/em3la/e4mparse.py; only LA 2.5 m12 and m18 have one, m12 = the mission with "Out of memory" on load)
        n = r.U32(); w.U32(0);
        for (uint i = 0; i < n; i++)
        {
            Wr skip = new Wr();
            skip.Raw(r.Raw(4)); uint t = CpBase(r, skip);
            if (t != 0x40000) throw new Em3MapException("tail record type " + t.ToString("X"));
            r.Raw(94);
            c.Res.Notes.Add("0x40000 record left out");
        }
        n = r.U32(); w.U32(n);                                                     // bus / taxi stops
        for (uint i = 0; i < n; i++)
        {
            uint t = CpBase(r, w);
            if (t != 0x80000) throw new Em3MapException("tail record type " + t.ToString("X"));
            Body(0x80000, r, w, c);
        }
        w.Raw(r.Raw(16));
        n = r.U32(); w.U32(n);                                                     // minimap outlines
        for (uint i = 0; i < n; i++) { uint k = r.U32(); if (k > 100000) throw new Em3MapException("outline " + k); w.U32(k); w.Raw(r.Raw((int)(8 * k))); }
        string mname = r.Str();
        if (!string.IsNullOrEmpty(missionName)) { c.Res.Notes.Add("mission name '" + mname + "' -> '" + missionName + "'"); mname = missionName; }
        else if (mname.Length > 0) { c.Res.Notes.Add("mission name '" + mname + "' cleared"); mname = ""; }
        w.AStr(mname); w.U32(0);
        int q = -1;
        for (int p = r.P; p + 16 <= X.Length; p++)
        {
            if (BitConverter.ToUInt32(X, p) != 0x100) continue;
            if (ObjectivesEndAt(X, p)) { q = p; break; }
        }
        if (q < 0) throw new Em3MapException("objectives block not found");
        byte[] grid = null; int pend = q;
        if (q - 65544 >= r.P && BitConverter.ToUInt32(X, q - 65544) == 256 && BitConverter.ToUInt32(X, q - 65540) == 256)
        {
            grid = new byte[65536]; Buffer.BlockCopy(X, q - 65536, grid, 0, 65536); pend = q - 65544;
        }
        w.Raw(r.Raw(pend - r.P));                                                  // mission parameters
        w.U8(0); w.Raw(Block20); w.U32(256); w.U32(256);
        if (grid == null) { grid = new byte[65536]; for (int i = 0; i < grid.Length; i++) grid[i] = 0xFF; c.Res.Notes.Add("grid created"); }
        w.Raw(grid); w.Raw(Block52);
        // B2 fix 02a: real EM4 LA maps store 0 map-embedded objectives (all objectives come from Mission::AddObjective in .script)
        r.P = q; w.Raw(r.Raw(4)); uint ko = r.U32(); w.U32(0);
        for (uint i = 0; i < ko; i++)
        {
            r.U32(); r.Str(); r.Raw(4); r.Str(); r.Raw(12); r.Str(); r.Raw(1);
        }
        if (ko > 0) c.Res.Notes.Add("map objectives dropped: " + ko);
        w.Raw(r.Raw(8));
        if (r.P != X.Length) throw new Em3MapException("bytes left after the end");
    }

    // ------------------------------------------------------------ public
    // protoMap: key = prototype path exactly as in the .e3m (case-insensitive), value = .e4p path to write
    // eftMap: key = floor texture path as in the .e3m, value = new path
    // children: key = .e4p path, value = further .e4p paths to list in the map's prototype table
    // missionName: written into the map (null = keep)
    public static uint DropTags = 0;                         // record tags to leave out (16 persons, 8 vehicles, 4 houses, 0x2000 open houses, 2 objects)
    public static Dictionary<string, bool> DropFinal = null;  // final .e4p paths to leave out

    public static Em3MapResult Convert(byte[] src, Dictionary<string, string> protoMap, Dictionary<string, string> eftMap,
                                       Dictionary<string, List<string>> children, string missionName)
    {
        Em3MapResult res = new Em3MapResult();
        Ctx c = new Ctx(); c.ProtoMap = protoMap; c.Res = res;
        Rd r = new Rd(src); Wr w = new Wr();
        byte[] magic = r.Raw(4);
        if (magic[0] != 'E' || magic[1] != 'M' || magic[2] != '3' || magic[3] != 'M') throw new Em3MapException("not an EM3 map");
        uint ver = r.U32(); r.U32();
        w.Raw(magic); w.U32(ver); w.U32(0x124); w.U8(0);
        uint nid = r.U32(); uint W = r.U32(); uint H = r.U32();
        if (W > 4097 || H > 4097) throw new Em3MapException("terrain size");
        w.U32(nid); w.U32(W); w.U32(H); w.Raw(r.Raw((int)(2 * W * H)));
        string eft = r.Str(); res.Eft = eft;
        string eft2;
        if (eftMap == null || !eftMap.TryGetValue(eft, out eft2)) eft2 = eft;
        w.AStr(eft2);
        int p0 = r.P; Wr tmp = new Wr(); CpPoly(r, tmp);
        byte[] border = new byte[r.P - p0]; Buffer.BlockCopy(src, p0, border, 0, border.Length);
        w.Raw(border); w.Raw(border);                                            // EM4 stores this polygon twice
        uint nobj = r.U32(); uint np = r.U32();
        if (np > 100000) throw new Em3MapException("prototype table " + np);
        for (uint i = 0; i < np; i++) r.Str();
        res.Objects = (int)nobj;
        Wr b = new Wr();
        uint kept = 0;
        for (uint i = 0; i < nobj; i++)
        {
            uint tag = r.U32();
            Wr ob = new Wr(); ob.U32(tag); CpBase(r, ob);
            int before = res.UsedFinal.Count;
            string fin = Model(r, ob, c, tag);
            // v1.12 diagnostic maps: leave some kinds of objects out
            if ((tag & DropTags) != 0 || (DropFinal != null && DropFinal.ContainsKey(fin)))
            {
                if (res.UsedFinal.Count > before) res.UsedFinal.RemoveAt(res.UsedFinal.Count - 1);
                res.Dropped++;
                continue;
            }
            b.Raw(ob.Bytes()); kept++;
        }
        uint[] order1 = new uint[] { 0x20, 0x40, 0x100, 0x80, 0, 0, 0x800, 0x1000, 0x4000 };
        foreach (uint t in order1)
        {
            if (t == 0) { uint z = r.U32(); if (z != 0) throw new Em3MapException("unexpected section with " + z + " entries"); b.U32(0); }
            else Section(r, b, c, t);
        }
        b.Raw(r.Raw(12)); uint ne = r.U32(); if (ne > 1000) throw new Em3MapException("lights " + ne);
        b.U32(ne);
        // V1.6.18 (proved in game 2026-12-17, mission 66 opened): EM4 entry/exit points are version 0x102; EM3's 0x101 made EM4 misread the rest of the map
        for (uint i = 0; i < ne; i++) { r.U32(); b.U32(0x102); b.Raw(r.Raw(36)); b.U32(500); }
        b.Raw(r.Raw(23)); b.AStr(r.Str());
        // B2 fix 02b: EM3 0x8000 DetailPolygon ground areas lack EM4's pre-baked 108-byte triangle meshes; omit instead of writing 0-triangle 0x102 buffers
        uint nGround = BitConverter.ToUInt32(r.X, r.P);
        Wr skipGround = new Wr(); Section(r, skipGround, c, 0x8000); b.U32(0);
        if (nGround > 0) res.Notes.Add("0-triangle ground areas dropped: " + nGround);
        Section(r, b, c, 0x10000); Section(r, b, c, 0x20000);
        Tail(r, b, c, missionName);
        List<string> tab = new List<string>();
        foreach (string p in res.UsedFinal)
        {
            if (IsPhysicsXml(p)) continue;   // V1.6.17: physics XML files are not prototypes; real maps never list them
            if (!tab.Contains(p)) tab.Add(p);
            List<string> ch;
            if (children != null && children.TryGetValue(p, out ch))
                foreach (string x in ch) if (!tab.Contains(x) && !IsPhysicsXml(x)) tab.Add(x);
        }
        w.U32(kept); w.U32((uint)tab.Count);
        foreach (string p in tab) w.WStr(p);
        w.Raw(b.Bytes());
        res.Data = w.Bytes();
        return res;
    }

    public static Em3MapResult Inspect(byte[] src)
    {
        return Convert(src, null, null, null, null);
    }

    // best stand-in for a missing prototype: index into names[] of the most similar file name
    // (common start of the name, +2 when it lies in the same sub folder); -1 when nothing shares minScore letters
    public static int BestMatch(string name, string sub, string[] names, string[] subs, int minScore)
    {
        int best = -1, bestScore = minScore - 1;
        string a = name.ToLowerInvariant();
        string sa = (sub == null) ? "" : sub.ToLowerInvariant();
        for (int i = 0; i < names.Length; i++)
        {
            string b = names[i];
            int lim = Math.Min(a.Length, b.Length), s = 0;
            while (s < lim && a[s] == b[s]) s++;
            if (subs != null && i < subs.Length && subs[i] == sa && sa.Length > 0) s += 2;
            if (s > bestScore) { bestScore = s; best = i; }
        }
        return best;
    }

    // indices of the most similar names, best first (at most max, only scores >= minScore)
    public static int[] BestMatches(string name, string sub, string[] names, string[] subs, int minScore, int max)
    {
        string a = name.ToLowerInvariant();
        string sa = (sub == null) ? "" : sub.ToLowerInvariant();
        List<int> idx = new List<int>(); List<int> sc = new List<int>();
        for (int i = 0; i < names.Length; i++)
        {
            string b = names[i];
            int lim = Math.Min(a.Length, b.Length), s = 0;
            while (s < lim && a[s] == b[s]) s++;
            if (subs != null && i < subs.Length && subs[i] == sa && sa.Length > 0) s += 2;
            if (s >= minScore) { idx.Add(i); sc.Add(s); }
        }
        int[] ia = idx.ToArray(); int[] sa2 = sc.ToArray();
        Array.Sort(sa2, ia);
        Array.Reverse(ia);
        if (ia.Length > max) Array.Resize(ref ia, max);
        return ia;
    }

    // the .e4p paths a prototype names inside itself (wheels, doors, ...), as Unicode texts
    public static List<string> ChildPrototypes(byte[] e4p)
    {
        List<string> res = new List<string>();
        for (int shift = 0; shift < 2; shift++)
        {
            if (e4p.Length < 2 + shift) break;
            string t = Encoding.Unicode.GetString(e4p, shift, (e4p.Length - shift) & ~1);
            ScanChildren(t, res);
        }
        return res;
    }

    static void ScanChildren(string t, List<string> res)
    {
        int i = 0;
        while (true)
        {
            int a = t.IndexOf("mod:Prototypes/", i, StringComparison.OrdinalIgnoreCase);
            if (a < 0) break;
            int e = t.IndexOf(".e4p", a, StringComparison.OrdinalIgnoreCase);
            if (e < 0 || e - a > 300) { i = a + 4; continue; }
            string s = t.Substring(a, e + 4 - a);
            bool ok = true;
            foreach (char ch in s) if (ch < 32 || ch > 126) { ok = false; break; }
            if (ok && !res.Contains(s)) res.Add(s);
            i = e + 4;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// v1.10: EMERGENCY 3 prototype (.e3p, UTF-16 XML) -> EMERGENCY 4 prototype (.e4p, binary tree).
// .e4p = Unicode text own path, u32 1, element; element = u32 1, Unicode name, u32 n + n elements,
// u32 m + m attributes (Unicode name, u32 type 1=int 2=float 4=text, value). Attribute types taken from
// LA Mod 2.1's 956 EM4 prototypes; checked against aerandir's EM4 versions of 35 EM3 prototypes.
public static class E3Proto
{
    static readonly string TypeTable =
        "Child|BurnStatus=1;Child|Filename=4;Child|ID=1;Child|Instantiate=1;Child|Name=4;Child|PosX=2;Child|PosY=2;Chil" +
        "d|PosZ=2;Child|Rotation=4;Child|Type=1;Collision|body=1;Collision|collision=1;Collision|geom=1;Door|ActionType" +
        "=1;Door|AxisX=2;Door|AxisY=2;Door|AxisZ=2;Door|CloseSound=4;Door|Entrance=1;Door|GroupId=1;Door|OpenAngle=2;Do" +
        "or|OpenSound=4;Door|Type=1;Explosion|Emitter=4;Explosion|Wreck=4;FireChild|ID=1;FireChild|Inhouse=1;FireChild|" +
        "InnerRadius=2;FireChild|Material=4;FireChild|Name=4;FireChild|OuterRadius=2;FireChild|PosX=2;FireChild|PosY=2;" +
        "FireChild|PosZ=2;FireChild|Unlink=1;Geom|Pitch=2;Geom|Roll=2;Geom|Yaw=2;Geom|bounce=2;Geom|bounceVel=2;Geom|cl" +
        "ass=1;Geom|density=2;Geom|friction=2;Geom|height=2;Geom|length=2;Geom|mass=2;Geom|radius=2;Geom|width=2;Geom|x" +
        "=2;Geom|y=2;Geom|z=2;Joint|ax=2;Joint|ax1=2;Joint|ax2=2;Joint|ay=2;Joint|ay1=2;Joint|ay2=2;Joint|az=2;Joint|az" +
        "1=2;Joint|az2=2;Joint|body=1;Joint|class=1;Joint|stopHi=2;Joint|stopHi2=2;Joint|stopLo=2;Joint|stopLo2=2;Jumpp" +
        "adTarget|IsUsed=1;JumppadTarget|PosX=2;JumppadTarget|PosY=2;JumppadTarget|PosZ=2;JumppadTarget|m00=2;JumppadTa" +
        "rget|m01=2;JumppadTarget|m02=2;JumppadTarget|m03=2;JumppadTarget|m04=2;JumppadTarget|m05=2;JumppadTarget|m06=2" +
        ";JumppadTarget|m07=2;JumppadTarget|m08=2;LargeFire|Effect=4;LargeFire|PosX=2;LargeFire|PosY=2;LargeFire|PosZ=2" +
        ";LargeFire|RotX=2;LargeFire|RotY=2;LargeFire|RotZ=2;PhysicsObject|Enabled=1;PhysicsObject|FileRef=4;PhysicsObj" +
        "ect|UseAlwayPhysicsGeometry=1;PhysicsObject|collMode=1;PhysicsObject|freezed=1;PhysicsObject|modelTransX=2;Phy" +
        "sicsObject|modelTransY=2;PhysicsObject|modelTransZ=2;PhysicsObject|name=4;PhysicsObject|noMulti=1;PhysicsObjec" +
        "t|refBody=1;PhysicsObject|static=1;PhysicsObject|version=4;PhysicsObject|x=2;PhysicsObject|y=2;PhysicsObject|z" +
        "=2;Prototype|AlphaReflection=1;Prototype|Ambient=1;Prototype|AnimalRole=1;Prototype|CastShadow=1;Prototype|Col" +
        "lision=1;Prototype|DirtSpot=1;Prototype|DirtSpotTexture=4;Prototype|Driver=4;Prototype|EditingNotes=1;Prototyp" +
        "e|FakeShadow=1;Prototype|Flags=1;Prototype|FullBurnedModelName=4;Prototype|Gender=1;Prototype|HalfBurnedModelN" +
        "ame=4;Prototype|Lit=1;Prototype|Material=4;Prototype|ModelName=4;Prototype|Name=4;Prototype|NumPassengers=1;Pr" +
        "ototype|NumTransports=1;Prototype|Placement=1;Prototype|PureAmbient=1;Prototype|ReceiveShadow=1;Prototype|Refl" +
        "ection=1;Prototype|ResistanceShot=2;Prototype|Role=1;Prototype|ShadowCull=1;Prototype|SmokeLevelDuration=2;Pro" +
        "totype|Sound=1;Prototype|SquadType=1;Prototype|TaskType=1;Prototype|TerrainClass=1;Prototype|TerrainNameFB=4;P" +
        "rototype|TerrainNameHB=4;Prototype|TerrainNameN=4;Prototype|Voice=1;Prototype|isparticle=1;RigidBody|R0=2;Rigi" +
        "dBody|R1=2;RigidBody|R2=2;RigidBody|R3=2;RigidBody|R4=2;RigidBody|R5=2;RigidBody|R6=2;RigidBody|R7=2;RigidBody" +
        "|R8=2;RigidBody|collMode=1;RigidBody|name=4;RigidBody|rollfrict=2;RigidBody|x=2;RigidBody|y=2;RigidBody|z=2;Sm" +
        "allFire|Effect=4;SmallFire|PosX=2;SmallFire|PosY=2;SmallFire|PosZ=2;SmallFire|RotX=2;SmallFire|RotY=2;SmallFir" +
        "e|RotZ=2;Smutpatch|centerX=2;Smutpatch|centerY=2;Smutpatch|centerZ=2;Smutpatch|height=1;Smutpatch|rayradius=2;" +
        "Smutpatch|smuttex=4;Smutpatch|targetX=2;Smutpatch|targetY=2;Smutpatch|targetZ=2;Smutpatch|width=1;Type|index=1" +
        ";Type|value=2;VehicleWheel|Steering=1;animation|mode=1;animation|name=4;animation|speed=2;command|name=4;contv" +
        "ol|rotation=4;defanim|name=4;extents|x=2;extents|y=2;extents|z=2;light|billboard=1;light|brightlight=1;light|b" +
        "urnstatus=1;light|capintensity=1;light|color=1;light|corona=1;light|coronasize=2;light|coronatex=4;light|darkl" +
        "ight=1;light|flashfreq=2;light|flashoffs=2;light|id=1;light|ilimit=2;light|lightmap=4;light|lighttype=1;light|" +
        "lightvis=1;light|offset=4;light|radiate=1;litpolygon|litpolycolor=1;litpolygon|texture=4;litpolygon|textured=1" +
        ";point|x=2;point|y=2;point|z=2;polydata|polygon=1;position|x=2;position|y=2;position|z=2";
    static Dictionary<string, int> types;
    static Dictionary<string, int> Types()
    {
        if (types != null) return types;
        types = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (string kv in TypeTable.Split(';'))
        {
            int e = kv.LastIndexOf('=');
            if (e > 0) types[kv.Substring(0, e)] = int.Parse(kv.Substring(e + 1));
        }
        return types;
    }
    static void WS(MemoryStream m, string s)
    {
        byte[] b = BitConverter.GetBytes((uint)s.Length); m.Write(b, 0, 4);
        byte[] t = Encoding.Unicode.GetBytes(s); m.Write(t, 0, t.Length);
    }
    static void U32(MemoryStream m, uint v) { byte[] b = BitConverter.GetBytes(v); m.Write(b, 0, 4); }
    static string FixStr(string v)
    {
        if (v.EndsWith(".e3p", StringComparison.OrdinalIgnoreCase)) v = v.Substring(0, v.Length - 4) + ".e4p";
        if (v.StartsWith("mod:Prototypes", StringComparison.OrdinalIgnoreCase)) v = v.Replace('\\', '/');
        return v;
    }
    static bool IsInt(string v)
    {
        if (v.Length == 0) return false;
        for (int i = 0; i < v.Length; i++) { char c = v[i]; if (!(char.IsDigit(c) || (i == 0 && c == '-'))) return false; }
        return v != "-";
    }
    static bool IsFloat(string v)
    {
        double d;
        return v.Length > 0 && double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d);
    }
    static int TypeOf(string el, string an, string v)
    {
        int t;
        if (Types().TryGetValue(el + "|" + an, out t)) return t;
        if (IsInt(v)) return 1;
        if (IsFloat(v)) return 2;
        return 4;
    }
    static void Val(MemoryStream m, int t, string v)
    {
        System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
        if (t == 1)
        {
            double d; int i = 0;
            if (double.TryParse(v, System.Globalization.NumberStyles.Float, ci, out d)) i = (int)d;
            byte[] b = BitConverter.GetBytes(i); m.Write(b, 0, 4);
        }
        else if (t == 2)
        {
            double d; float f = 0;
            if (double.TryParse(v, System.Globalization.NumberStyles.Float, ci, out d)) f = (float)d;
            byte[] b = BitConverter.GetBytes(f); m.Write(b, 0, 4);
        }
        else WS(m, FixStr(v));
    }
    static readonly string[] Std = new string[] { "Children", "animations", "defanim", "commands", "lights" };
    static void Node(MemoryStream m, System.Xml.XmlElement e)
    {
        U32(m, 1); WS(m, e.Name);
        List<System.Xml.XmlElement> ch = new List<System.Xml.XmlElement>();
        foreach (System.Xml.XmlNode n in e.ChildNodes) { System.Xml.XmlElement x = n as System.Xml.XmlElement; if (x != null) ch.Add(x); }
        List<string> attrN = new List<string>(); List<string> attrV = new List<string>();
        foreach (System.Xml.XmlAttribute a in e.Attributes) { attrN.Add(a.Name); attrV.Add(a.Value); }
        if (e.Name == "Prototype")
        {
            for (int i = 0; i < Std.Length; i++)
            {
                bool have = false;
                foreach (System.Xml.XmlElement x in ch) if (x.Name == Std[i]) have = true;
                if (have) continue;
                System.Xml.XmlElement nn = e.OwnerDocument.CreateElement(Std[i]);
                if (Std[i] == "defanim") nn.SetAttribute("name", "none");
                int pos = ch.Count;
                for (int j = 0; j < ch.Count; j++)
                {
                    bool later = false;
                    for (int k = i + 1; k < Std.Length; k++) if (ch[j].Name == Std[k]) later = true;
                    if (later) { pos = j; break; }
                }
                ch.Insert(pos, nn);
            }
            if (!attrN.Contains("isparticle")) { int p = attrN.IndexOf("Name") + 1; attrN.Insert(p, "isparticle"); attrV.Insert(p, "0"); }
            if (!attrN.Contains("PureAmbient")) { int p = attrN.IndexOf("Ambient"); p = (p < 0) ? attrN.Count : p + 1; attrN.Insert(p, "PureAmbient"); attrV.Insert(p, "0"); }
            if (!attrN.Contains("AlphaReflection")) { int p = attrN.IndexOf("DirtSpot"); p = (p < 0) ? attrN.Count : p + 1; attrN.Insert(p, "AlphaReflection"); attrV.Insert(p, "0"); }
            if ((attrN.Contains("Role") || attrN.Contains("SquadType")) && !attrN.Contains("AnimalRole")) { attrN.Add("AnimalRole"); attrV.Add("0"); }
        }
        U32(m, (uint)ch.Count);
        foreach (System.Xml.XmlElement x in ch) Node(m, x);
        U32(m, (uint)attrN.Count);
        for (int i = 0; i < attrN.Count; i++)
        {
            int t = TypeOf(e.Name, attrN[i], attrV[i]);
            WS(m, attrN[i]); U32(m, (uint)t); Val(m, t, attrV[i]);
        }
    }
    // e3p: the bytes of the .e3p file; ownPath: "mod:Prototypes/.../x.e4p"
    public static byte[] Convert(byte[] e3p, string ownPath)
    {
        string text;
        if (e3p.Length >= 2 && e3p[0] == 0xFF && e3p[1] == 0xFE) text = Encoding.Unicode.GetString(e3p, 2, (e3p.Length - 2) & ~1);
        else if (e3p.Length >= 3 && e3p[0] == 0xEF && e3p[1] == 0xBB && e3p[2] == 0xBF) text = Encoding.UTF8.GetString(e3p, 3, e3p.Length - 3);
        else if (e3p.Length >= 2 && e3p[1] == 0) text = Encoding.Unicode.GetString(e3p, 0, e3p.Length & ~1);
        else text = Encoding.GetEncoding(1252).GetString(e3p);
        // v1.60: some LA 2.5 .e3p files carry bytes after </Prototype> (an XML parse error otherwise)
        string clean = text.TrimEnd('\0');
        int endTag = clean.LastIndexOf("</Prototype>", StringComparison.OrdinalIgnoreCase);
        if (endTag >= 0) clean = clean.Substring(0, endTag + 12);
        System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
        doc.LoadXml(clean);
        MemoryStream m = new MemoryStream();
        WS(m, ownPath); U32(m, 1); Node(m, doc.DocumentElement);
        return m.ToArray();
    }

    static string NormProtoRef(string v)
    {
        string s = FixStr(v.Trim()).Replace('\\', '/');
        if (s.StartsWith("mod:", StringComparison.OrdinalIgnoreCase)) s = s.Substring(4);
        return s.ToLowerInvariant();
    }
    static void PruneXmlNode(System.Xml.XmlElement el, Dictionary<string, bool> drop)
    {
        List<System.Xml.XmlElement> toRemove = new List<System.Xml.XmlElement>();
        foreach (System.Xml.XmlNode n in el.ChildNodes)
        {
            System.Xml.XmlElement c = n as System.Xml.XmlElement;
            if (c == null) continue;
            bool removeChild = false;
            foreach (System.Xml.XmlAttribute a in c.Attributes)
            {
                string fixedVal = FixStr(a.Value);
                if (fixedVal.EndsWith(".e4p", StringComparison.OrdinalIgnoreCase) && drop.ContainsKey(NormProtoRef(fixedVal)))
                {
                    if (string.Equals(c.Name, "Child", StringComparison.OrdinalIgnoreCase)) removeChild = true;
                    else a.Value = "";
                }
            }
            if (removeChild) toRemove.Add(c);
            else PruneXmlNode(c, drop);
        }
        foreach (System.Xml.XmlElement r in toRemove) el.RemoveChild(r);
    }
    // B2 fix 03b: re-serialize .e3p without missing child/door/wreck .e4p references so parent prototypes carry zero broken pointers
    public static byte[] PruneRefs(byte[] e3p, string ownPath, string[] dropE4p)
    {
        if (dropE4p == null || dropE4p.Length == 0) return Convert(e3p, ownPath);
        string text;
        if (e3p.Length >= 2 && e3p[0] == 0xFF && e3p[1] == 0xFE) text = Encoding.Unicode.GetString(e3p, 2, (e3p.Length - 2) & ~1);
        else if (e3p.Length >= 3 && e3p[0] == 0xEF && e3p[1] == 0xBB && e3p[2] == 0xBF) text = Encoding.UTF8.GetString(e3p, 3, e3p.Length - 3);
        else if (e3p.Length >= 2 && e3p[1] == 0) text = Encoding.Unicode.GetString(e3p, 0, e3p.Length & ~1);
        else text = Encoding.GetEncoding(1252).GetString(e3p);
        string clean = text.TrimEnd('\0');
        int endTag = clean.LastIndexOf("</Prototype>", StringComparison.OrdinalIgnoreCase);
        if (endTag >= 0) clean = clean.Substring(0, endTag + 12);
        System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
        doc.LoadXml(clean);
        Dictionary<string, bool> drop = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (string s in dropE4p) if (!string.IsNullOrEmpty(s)) drop[NormProtoRef(s)] = true;
        PruneXmlNode(doc.DocumentElement, drop);
        MemoryStream m = new MemoryStream();
        WS(m, ownPath); U32(m, 1); Node(m, doc.DocumentElement);
        return m.ToArray();
    }

    // ---- reading .e4p
    class E4Node { public string Name; public List<string> AttrN = new List<string>(); public List<object> AttrV = new List<object>(); public List<E4Node> Ch = new List<E4Node>(); }
    static int pos; static byte[] buf;
    static uint RU() { if (pos + 4 > buf.Length) throw new Em3MapException("e4p ends early"); uint v = BitConverter.ToUInt32(buf, pos); pos += 4; return v; }
    static string RS() { uint n = RU(); if (n > 100000 || pos + 2 * (int)n > buf.Length) throw new Em3MapException("e4p text"); string s = Encoding.Unicode.GetString(buf, pos, 2 * (int)n); pos += 2 * (int)n; return s; }
    static E4Node RNode()
    {
        if (RU() != 1) throw new Em3MapException("e4p node kind");
        E4Node e = new E4Node(); e.Name = RS();
        uint nc = RU(); if (nc > 100000) throw new Em3MapException("e4p children");
        for (uint i = 0; i < nc; i++) e.Ch.Add(RNode());
        uint na = RU(); if (na > 100000) throw new Em3MapException("e4p attributes");
        for (uint i = 0; i < na; i++)
        {
            e.AttrN.Add(RS()); uint t = RU();
            if (t == 4) e.AttrV.Add(RS());
            else { e.AttrV.Add(null); pos += 4; }
        }
        return e;
    }
    static E4Node Root(byte[] e4p)
    {
        lock (Std)
        {
            buf = e4p; pos = 0; RS(); uint n = RU();
            if (n < 1) throw new Em3MapException("e4p empty");
            return RNode();
        }
    }
    // "vehicle", "person", "object" (or "bad" when the file can not be read)
    public static string Kind(byte[] e4p)
    {
        try
        {
            E4Node r = Root(e4p);
            if (r.AttrN.Contains("Role") || r.AttrN.Contains("SquadType") || r.AttrN.Contains("Voice")) return "person";
            if (r.AttrN.Contains("NumPassengers") || r.AttrN.Contains("TaskType")) return "vehicle";
            return "object";
        }
        catch (Exception) { return "bad"; }
    }
    // every text value of the prototype that names another prototype (.e4p) or a model/texture file
    public static List<string> Refs(byte[] e4p)
    {
        List<string> res = new List<string>();
        try { Collect(Root(e4p), res); } catch (Exception) { }
        return res;
    }
    static void Collect(E4Node e, List<string> res)
    {
        foreach (object o in e.AttrV)
        {
            string s = o as string;
            if (s == null || s.Length < 5) continue;
            string l = s.ToLowerInvariant();
            if ((l.EndsWith(".e4p") || l.EndsWith(".v3o") || l.EndsWith(".dds") || l.EndsWith(".tga")) && !res.Contains(s)) res.Add(s);
        }
        foreach (E4Node c in e.Ch) Collect(c, res);
    }
}

// v1.13: leaves objects out of an already converted .e4m (as written by Em3Map.Convert) - for the crash ladder.
// dropTags: record tags (2 object, 4 house, 8 vehicle, 16 person, 0x2000 open house); dropModes: person modes
// (1 normal ... 5 animal); dropProtos: final .e4p paths. The prototype table loses the prototypes no longer used.
public static class Em4Filter
{
    static int p; static byte[] X;
    static uint U() { uint v = BitConverter.ToUInt32(X, p); p += 4; return v; }
    static void Skip(int n) { if (n < 0 || p + n > X.Length) throw new Em3MapException("e4m ends early"); p += n; }
    static string W() { uint n = U(); if (n > 4000) throw new Em3MapException("e4m wide text " + n + " at " + (p - 4)); string s = Encoding.Unicode.GetString(X, p, (int)n * 2); p += (int)n * 2 + 2; return s; }
    static void A() { uint n = U(); if (n > 4000) throw new Em3MapException("e4m text " + n + " at " + (p - 4)); p += (int)n + 1; }
    static void Poly() { U(); uint n = U(); if (n > 100000) throw new Em3MapException("e4m polygon"); Skip((int)(12 * n + 4 + 24)); }
    static int PersonModeLen(uint mode)
    {
        switch (mode) { case 0: case 1: case 2: case 5: case 6: return 4; case 3: return 28; case 4: return 0; }
        throw new Em3MapException("person mode " + mode);
    }

    public static byte[] Filter(byte[] e4m, uint dropTags, int[] dropModes, Dictionary<string, bool> dropProtos, out int kept, out int total)
    {
        lock (typeof(Em4Filter))
        {
            X = e4m; p = 0;
            Skip(4); U(); U(); Skip(1); U(); uint w = U(), h = U(); Skip((int)(2 * w * h)); A(); Poly(); Poly();
            int headEnd = p;
            uint nobj = U(); uint ntab = U();
            List<string> tab = new List<string>();
            for (uint i = 0; i < ntab; i++) tab.Add(W());
            int recStart = p;
            MemoryStream keep = new MemoryStream();
            Dictionary<string, bool> used = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, bool> droppedP = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            kept = 0; total = (int)nobj;
            for (uint i = 0; i < nobj; i++)
            {
                int st = p;
                uint tag = U();
                U(); U(); U(); W(); Skip(24);                       // base
                U(); U(); W(); string proto = W();                   // model
                Skip(4 + 12 + 36 + 8); uint n = U(); Skip((int)(4 * n + 4)); A();
                n = U(); for (uint k = 0; k < n; k++) A();
                Skip(4); n = U(); Skip((int)(4 * n)); Skip(4); n = U(); Skip((int)(4 * n)); Skip(10); n = U(); Skip((int)(6 * n)); Skip(1);
                Skip(7);
                uint sv = U(); int mode = -1;
                if (sv == 0x108) { Skip(10); W(); Skip(6); W(); Skip(8); }
                else if (sv == 0x10C)
                {
                    Skip(20); n = U(); Skip((int)(5 * n)); uint m = U(); Skip((int)(8 * m)); Skip(13); W(); W(); Skip(4);
                    uint md = U(); mode = (int)md; Skip(1); Skip(md == 3 ? 32 : PersonModeLen(md)); Skip(1); A(); Skip(9);
                }
                else if (sv != 0x101) throw new Em3MapException("record kind " + sv.ToString("X"));
                bool drop = (tag & dropTags) != 0 || (dropProtos != null && dropProtos.ContainsKey(proto));
                if (!drop && mode >= 0 && dropModes != null) foreach (int dm in dropModes) if (dm == mode) drop = true;
                if (drop) { droppedP[proto] = true; continue; }
                used[proto] = true;
                keep.Write(X, st, p - st); kept++;
            }
            int rest = p;
            MemoryStream o = new MemoryStream();
            o.Write(X, 0, headEnd);
            List<string> nt = new List<string>();
            foreach (string s in tab) if (used.ContainsKey(s) || !droppedP.ContainsKey(s)) nt.Add(s);
            o.Write(BitConverter.GetBytes((uint)kept), 0, 4);
            o.Write(BitConverter.GetBytes((uint)nt.Count), 0, 4);
            foreach (string s in nt) { byte[] b = Encoding.Unicode.GetBytes(s); o.Write(BitConverter.GetBytes((uint)s.Length), 0, 4); o.Write(b, 0, b.Length); o.WriteByte(0); o.WriteByte(0); }
            byte[] kb = keep.ToArray(); o.Write(kb, 0, kb.Length);
            o.Write(X, rest, X.Length - rest);
            X = null;
            return o.ToArray();
        }
    }
}
