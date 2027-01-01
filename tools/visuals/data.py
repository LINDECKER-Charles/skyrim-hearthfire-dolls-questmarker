# Hearthfire Dolls Quest Markers
# Copyright (C) 2027 LINDECKER Charles
# SPDX-License-Identifier: GPL-3.0-or-later
"""The mod as its sources describe it: data/dolls.csv, data/texts/english.json and the Papyrus scripts.

Everything the images say comes from here. The places of the dolls come from work/game-assets/dolls/dolls.json, read
from AdditionalHearthfireDolls.esp by GameAssets and checked against dolls.csv.
"""
import csv
import json
import math
import re
from dataclasses import dataclass
from functools import cached_property
from pathlib import Path

from game import CELL

ROOT = Path(__file__).resolve().parents[2]
DOLLS, QUESTS = 41, 11
NEAR = 8  # cells: a doll stands at most this far from the map marker of its place


@dataclass(frozen=True)
class Doll:
    index: int
    theme: int
    key: str
    name: str
    place: str
    objective: str
    model: str  # path in the folder of the doll mod
    x: float  # position on the world map: the doll, or the door that leads to it
    y: float

    @property
    def short(self):
        """The name without "Doll", where the picture already says it."""
        return self.name.removesuffix(" Doll")


@dataclass(frozen=True)
class Theme:
    key: str
    title: str
    started: str

    @property
    def short(self):
        return self.title.removeprefix("Dolls: ")


class Mod:
    def __init__(self, assets):
        self.texts = json.loads((ROOT / "data/texts/english.json").read_text(encoding="utf-8"))
        with open(ROOT / "data/dolls.csv", encoding="utf-8", newline="") as fh:
            rows = list(csv.DictReader(fh))
        placed = {d["ref"]: d for d in json.loads((Path(assets) / "dolls/dolls.json").read_text(encoding="utf-8"))}
        keys = list(dict.fromkeys(r["theme"] for r in rows))
        if (len(rows), len(keys), set(placed)) != (DOLLS, QUESTS, {r["doll_ref"] for r in rows}):
            raise SystemExit("dolls.csv and AdditionalHearthfireDolls.esp do not hold the same 41 dolls in 11 quests")
        if [r["theme"] for r in rows] != sorted((r["theme"] for r in rows), key=keys.index):
            raise SystemExit("dolls.csv is not sorted by quest")
        self.themes = [Theme(k, self.texts["themes"][k]["title"], self.texts["themes"][k]["started"]) for k in keys]
        self.dolls = []
        for i, r in enumerate(rows):
            d, name = placed[r["doll_ref"]], self.texts["dolls"][r["doll"]]
            if d["item"] != r["editor_id"]:
                raise SystemExit(f"{r['doll_ref']}: {r['editor_id']} in dolls.csv, {d['item']} in the plugin")
            objective = self.texts["objectives"][r["place_kind"].lower()].format(doll=name, place=r["place_name"])
            self.dolls.append(Doll(i, keys.index(r["theme"]), r["doll"], name, r["place_name"], objective,
                                   d["model"], d["x"], d["y"]))

    def quest(self, theme):
        return [d for d in self.dolls if d.theme == theme]

    def named(self, key):
        return next(d for d in self.dolls if d.key == key)

    def check_positions(self, markers):
        """Dolls of a place that has a map marker must stand near that marker: a wrong door or axis shows up."""
        by_name = {m["name"]: m for m in markers}
        known = [(d, by_name[d.place]) for d in self.dolls if d.place in by_name]
        for d, m in known:
            cells = math.hypot(d.x - m["x"], d.y - m["y"]) / CELL
            if cells > NEAR:
                raise SystemExit(f"{d.name} is {cells:.1f} cells away from {d.place}")
        return len(known)

    # ------------------------------------------------------------ scripts
    @cached_property
    def config_psc(self):
        return (ROOT / "src/Papyrus/HFDQM_Config.psc").read_text(encoding="utf-8-sig")

    @cached_property
    def name(self):
        return re.search(r'ModName = "([^"]+)"', self.config_psc)[1]

    @cached_property
    def version(self):
        """What Version() of the tracker returns: the "Version" row of the MCM shows it."""
        tracker = (ROOT / "src/Papyrus/HFDQM_Tracker.psc").read_text(encoding="utf-8-sig")
        return re.search(r'String Function Version\(\)\s+Return "([^"]+)"', tracker)[1]

    def menu(self, key):
        """English text of the menu entry $HFDQM_<key>, which the script must use."""
        if f'"$HFDQM_{key}"' not in self.config_psc:
            raise SystemExit(f"$HFDQM_{key} is no longer used by HFDQM_Config.psc")
        return self.texts["menu"][key]


# One save, shown by every illustration: a player who settled in Whiterun and changed a few settings.
FOUND = ("executioner", "whiterun-guard", "falkreath-guard", "riften-guard", "steel-plate", "blacksmith", "companion")
MODES = {"voice": "ModeAlways", "war": "ModeNever"}  # the other quests are left on "On discovery"
UNMARKED = ("armor",)  # quests whose markers are switched off
TRACKED = "trades"  # quest open in the journal
STANDING_AT = "companion"  # the last doll found: the compass is read from there


class Scenario:
    """What the save above gives on screen, by the rules of HFDQM_Tracker."""

    def __init__(self, mod):
        keys = [t.key for t in mod.themes]
        self.found = {mod.named(n).index for n in FOUND}
        self.modes = [MODES.get(k, "ModeDiscovery") for k in keys]
        self.unmarked = {keys.index(k) for k in UNMARKED}
        self.tracked = keys.index(TRACKED)
        self.size = [len(mod.quest(t)) for t in range(QUESTS)]
        self.count = [sum(d.index in self.found for d in mod.quest(t)) for t in range(QUESTS)]
        self.completed = {t for t in range(QUESTS) if self.count[t] == self.size[t]}
        self.revealed = {t for t in range(QUESTS) if self.count[t] or self.modes[t] == "ModeAlways"}
        self.running = sorted(t for t in self.revealed - self.completed if self.modes[t] != "ModeNever")
        self.marked = [d for d in mod.dolls
                       if d.theme in self.running and d.theme not in self.unmarked and d.index not in self.found]
        self.standing = mod.named(STANDING_AT)
        if (self.tracked not in self.running or not 0 < self.count[self.tracked] or not self.completed
                or self.standing.index not in self.found or not self.unmarked <= set(self.running)):
            raise SystemExit("the scenario of the illustrations contradicts itself")
