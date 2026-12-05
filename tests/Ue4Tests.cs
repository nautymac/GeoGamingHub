// UE4 Universal Fix 2 helpers:  HubTest.exe <GeoGamingHub.exe> <out dir> ue4unit
// EnsureUe4StartupFixes: UF2's d3dx.ini [Constants] showed the help OSD at every start (y20 = 1.0) and set
// convergence back to the convergence preset (post convergence = $convergence_preset) after the saved value was
// applied (SPRAWL, 2026-11-29: saved 99.76, started at 120).
using System;
using System.IO;
using System.Linq;
using System.Text;

static partial class HubTest
{
    static void Ue4Unit(string installer)
    {
        string f = Path.Combine(outDir, "ue4_d3dx.ini");
        File.WriteAllLines(f, new[] {
            "[Constants]",
            "y20 = 1.0",
            "x4 = 1.0",
            "global persist $convergence_preset",
            "post convergence = $convergence_preset",
            "",
            "[CommandListOSDKB]",
            "if y20==0.0",
            "y20=1.0",
            "else if y20==1.0",
            "y20=0.0",
            "endif",
            "",
            "[CommandListDPS]",
            "$convergence_preset = 2",
            "convergence = $convergence_preset",
        }, Encoding.Default);

        Ok((bool)S("MainForm", "EnsureUe4StartupFixes", f), "EnsureUe4StartupFixes: changes the UF2 file");
        var l = File.ReadAllLines(f, Encoding.Default);
        Eq(l[1], "y20 = 0.0", "help OSD off at start ([Constants] y20)");
        Ok(l[4].TrimStart().StartsWith(";"), "post convergence = $convergence_preset commented out");
        Eq(l[3], "global persist $convergence_preset", "the preset variable stays declared (preset key keeps working)");
        Eq(l[8], "y20=1.0", "the F2 toggle command list is untouched");
        Eq(l[15], "convergence = $convergence_preset", "the preset key's own command list is untouched");
        Ok(!(bool)S("MainForm", "EnsureUe4StartupFixes", f), "second run changes nothing");
        Ok(!(bool)S("MainForm", "EnsureUe4StartupFixes", Path.Combine(outDir, "missing_d3dx.ini")), "missing file: false");

        // the package's own d3dx.ini (a copy): afterwards no active startup preset line and the help off
        string pkg = Path.Combine(Path.GetDirectoryName(installer), @"Packages\Geo-11_UE4\d3dx.ini");
        if (!File.Exists(pkg)) { Console.WriteLine("skip (missing) " + pkg); return; }
        string copy = Path.Combine(outDir, "ue4_pkg_d3dx.ini");
        File.Copy(pkg, copy, true);
        S("MainForm", "EnsureUe4StartupFixes", copy);
        var c = File.ReadAllLines(copy, Encoding.Default).Select(x => x.Trim()).ToList();
        int cs = c.IndexOf("[Constants]"), ce = c.FindIndex(cs + 1, x => x.StartsWith("["));
        var cons = c.Skip(cs + 1).Take(ce - cs - 1).ToList();
        Ok(cons.Contains("y20 = 0.0") && !cons.Any(x => x.StartsWith("y20") && x.EndsWith("1.0")), "package d3dx.ini: y20 = 0.0 in [Constants]");
        Ok(!cons.Any(x => x.StartsWith("post convergence") && x.Contains("$convergence_preset")), "package d3dx.ini: no active post convergence = $convergence_preset");
        Ok(!(bool)S("MainForm", "EnsureUe4StartupFixes", copy), "package d3dx.ini: second run changes nothing");
    }

    // Overlay mode shown for a d3dx.ini: the generic geo-11 packages ship hunting=1 (overlay on from the first frame);
    // unmarked, that shows as 2 (hidden at start). After the hub wrote the file (marker) a chosen 1 stays 1.
    static void OverlayUnit(string installer)
    {
        string f = Path.Combine(outDir, "ovl_d3dx.ini");
        File.WriteAllLines(f, new[] { "[Hunting]", "hunting=1", "toggle_hunting = no_modifiers NO_VK_DECIMAL VK_NUMPAD0" }, Encoding.Default);
        Eq((int)S("MainForm", "OverlayModeToShow", f), 2, "hunting=1 without the hub's marker shows as 2 (hidden at start)");
        S("MainForm", "MarkOverlayModeChosen", f);
        Eq((int)S("MainForm", "OverlayModeToShow", f), 1, "hunting=1 with the marker stays 1 (the user picked it)");
        int n = File.ReadAllLines(f, Encoding.Default).Length;
        S("MainForm", "MarkOverlayModeChosen", f);
        Eq(File.ReadAllLines(f, Encoding.Default).Length, n, "the marker is written once");
        Eq(File.ReadAllLines(f, Encoding.Default)[1], "hunting=1", "marking does not touch the key");
        File.WriteAllLines(f, new[] { "[Hunting]", "hunting=0" }, Encoding.Default);
        Eq((int)S("MainForm", "OverlayModeToShow", f), 0, "hunting=0 stays 0 (UF2)");
        File.WriteAllLines(f, new[] { "[Hunting]", "hunting = 2" }, Encoding.Default);
        Eq((int)S("MainForm", "OverlayModeToShow", f), 2, "hunting=2 stays 2");
        File.WriteAllLines(f, new[] { "[Hunting]" }, Encoding.Default);
        Eq((int)S("MainForm", "OverlayModeToShow", f), -1, "no hunting key: -1");
        Eq((int)S("MainForm", "OverlayModeToShow", Path.Combine(outDir, "missing_d3dx.ini")), -1, "missing file: -1");

        foreach (var rel in new[] { @"Packages\Geo-11_DX11\x64\d3dx.ini", @"Packages\Geo-11_Unity\x64\d3dx.ini", @"Packages\Geo-11_UE4\d3dx.ini" })
        {
            string pkg = Path.Combine(Path.GetDirectoryName(installer), rel);
            if (!File.Exists(pkg)) { Console.WriteLine("skip (missing) " + pkg); continue; }
            int m = (int)S("MainForm", "OverlayModeToShow", pkg);
            Ok(m == 0 || m == 2, rel + ": package default never shows the overlay at start (" + m + ")");
        }
    }
}
