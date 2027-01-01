# Hearthfire Dolls Quest Markers
# Copyright (C) 2027 LINDECKER Charles
# SPDX-License-Identifier: GPL-3.0-or-later
"""Compose the logo and the visuals of docs/images/ from the game files and the renders of the dolls.

Called by build.py. Deterministic: same inputs, same Pillow/numpy, same PNG bytes.
"""
import hashlib
import math

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

import doll
import swf
from data import DOLLS, QUESTS, ROOT

OUT = ROOT / "docs/images"

UI, LIGHT = "Futura Condensed", "Futura CondensedLight"
WHITE, GREY, DARK = (236, 236, 232), (172, 174, 176), (8, 10, 12)
MARKER = (240, 240, 236)  # body of the large markers, a little lighter than the grey of the map
GLOW = (255, 228, 170)

# One colour per quest, in the order of dolls.csv, bright enough for the terrain (Okabe-Ito derived).
QUEST_COLOURS = [
    (240, 160, 0), (236, 84, 60), (246, 232, 70), (160, 170, 192), (52, 212, 200), (176, 120, 255),
    (98, 190, 245), (240, 140, 196), (74, 132, 255), (204, 146, 92), (72, 204, 108),
]
RIGHT, LEFT, FRONT = 212, 148, 172  # yaw of the camera: which way the doll faces in the image
NOTICE = "Render from the game files — not an in-game screenshot"


# ---------------------------------------------------------------- drawing primitives
class Painter:
    """Text and glyphs of the game drawn on an RGBA image; `ss` scales every size (supersampled drawings)."""

    def __init__(self, game, img, ss=1):
        self.game, self.img, self.ss = game, img, ss

    def text(self, xy, s, size, fill, font=UI, anchor="ls", tracking=0.0, halo=None, upper=False):
        """Draw one line; anchor: l/m/r + s (baseline) / m (middle of capitals). Returns its width in px."""
        s = s.upper() if upper else s
        f = self.game.fonts[font]
        mask, base = swf.text_mask(f, s, size * self.ss, tracking)
        bbox = mask.getbbox()
        if bbox is None:
            return 0
        ink_w = bbox[2] - bbox[0]
        x, y = xy[0] * self.ss, xy[1] * self.ss
        x -= bbox[0] + {"l": 0, "m": ink_w / 2, "r": ink_w}[anchor[0]]
        y -= base if anchor[1] == "s" else base - f.ascent * size * self.ss / f.em * 0.36
        pos = (round(x), round(y))
        if halo:
            colour, radius = halo
            r = radius * self.ss
            spread = mask.filter(ImageFilter.MaxFilter(2 * math.ceil(r / 2) + 1)).filter(ImageFilter.GaussianBlur(r / 2))
            self._fill(spread, colour, pos)
        self._fill(mask, fill, pos)
        return ink_w / self.ss

    def _fill(self, mask, colour, pos):
        layer = Image.new("RGBA", mask.size, colour[:3] + (255,))
        alpha = mask if len(colour) == 3 else mask.point(lambda v: v * colour[3] // 255)
        layer.putalpha(alpha)
        self.img.alpha_composite(layer, (max(pos[0], 0), max(pos[1], 0)),
                                 (max(-pos[0], 0), max(-pos[1], 0)))

    def glyph(self, im, origin, xy):
        """Paste a rendered glyph so that its origin lands on xy."""
        self.img.alpha_composite(im, (round(xy[0] * self.ss - origin[0]), round(xy[1] * self.ss - origin[1])))

    def glow_rule(self, cx, y, width, height=26, alpha=1.0):
        """The HUD's notification glow line, stretched; centered on cx."""
        line = self.game.glow_line.resize((round(width * self.ss), round(height * self.ss)), Image.Resampling.BICUBIC)
        if alpha < 1:
            line.putalpha(line.getchannel("A").point(lambda v: round(v * alpha)))
        self.img.alpha_composite(line, (round((cx - width / 2) * self.ss), round((y - height / 2) * self.ss)))


def darken(img, mask, colour=DARK):
    img.alpha_composite(Image.merge("RGBA", (*Image.new("RGB", img.size, colour).split(), mask)))


def ramp(size, stops, horizontal):
    """L mask interpolating (position 0..1, alpha 0..255) stops along one axis."""
    w, h = size
    n = w if horizontal else h
    t = np.linspace(0, 1, n)
    v = np.interp(t, [p for p, _ in stops], [a for _, a in stops]).round().astype(np.uint8)
    a = np.broadcast_to(v[None, :], (h, w)) if horizontal else np.broadcast_to(v[:, None], (h, w))
    return Image.fromarray(np.ascontiguousarray(a), "L")


def vignette(size, strength=200, inner=0.55):
    w, h = size
    ys, xs = np.mgrid[0:h, 0:w]
    d = np.hypot((xs - w / 2) / (w / 2), (ys - h / 2) / (h / 2)) / math.sqrt(2)
    a = np.clip((d - inner * 0.75) / (1 - inner * 0.75), 0, 1) ** 1.6 * strength
    return Image.fromarray(a.round().astype(np.uint8), "L")


def panel(img, box, alpha=170, radius=10):
    """Translucent black panel with a thin light border, as the menus of the game."""
    mask = Image.new("L", img.size)
    ImageDraw.Draw(mask).rounded_rectangle(box, radius, fill=alpha)
    darken(img, mask.filter(ImageFilter.GaussianBlur(1)))
    ImageDraw.Draw(img).rounded_rectangle(box, radius, outline=(200, 200, 196, 90), width=1)


def save(img, name):
    """Write a PNG, or a JPEG for the two pictures that only the mod page shows."""
    OUT.mkdir(parents=True, exist_ok=True)
    if name.startswith("nexus-"):
        path = OUT / f"{name}.jpg"
        img.save(path, quality=93, subsampling=0, optimize=True)
    else:
        path = OUT / f"{name}.png"
        img.save(path, optimize=True)
    print("wrote", path.name, img.size, hashlib.sha256(path.read_bytes()).hexdigest())


def halo(im, colour, radius, strength):
    """Glyph on a soft glow; returns (image, padding added on each side)."""
    pad = math.ceil(radius * 3)
    alpha = Image.new("L", (im.width + 2 * pad, im.height + 2 * pad))
    alpha.paste(im.getchannel("A"), (pad, pad))
    out = Image.new("RGBA", alpha.size, colour + (0,))
    out.putalpha(alpha.filter(ImageFilter.GaussianBlur(radius)).point(lambda v: min(255, round(v * strength))))
    out.alpha_composite(im, (pad, pad))
    return out, pad


# ---------------------------------------------------------------- the dolls
class Shelf:
    """The 41 dolls, each rendered once facing left; those of the covers also from other sides."""
    POSED = {("dragonborn", FRONT), *((key, RIGHT) for key in ("jester", "dwarven", "spriggan", "nightingale"))}

    def __init__(self, mod, folders, cache):
        views = {(d.key, LEFT) for d in mod.dolls} | self.POSED
        jobs = {(key, yaw): (folders[0] / mod.named(key).model, doll.Camera(yaw)) for key, yaw in sorted(views)}
        self.views = doll.render_all(jobs, folders, cache)

    def share(self, keys, labels, width, height, unit):
        """Line up dolls facing left in a frame: (px per unit, at most `unit`; slot widths; px under the ground).

        A slot is at least as wide as its label."""
        views = [self.views[key, LEFT] for key in keys]
        below = max(v.image.height - v.ground[1] for v in views)
        unit = min(unit, doll.UNIT * height / (max(v.ground[1] for v in views) + below))
        while True:
            slots = [max(v.image.width * unit / doll.UNIT + 6, label) for v, label in zip(views, labels)]
            if sum(slots) <= width:
                spare = (width - sum(slots)) / len(slots)
                return unit, [s + spare for s in slots], below * unit / doll.UNIT
            unit *= 0.99

    def stand(self, img, key, x, ground, unit, yaw=LEFT, shade=0.0, shadow=150, centred=False):
        """Draw a doll standing at (x, ground), `unit` px per mesh unit; returns its box.

        x is the middle of the body, or of the whole picture if `centred`; `shade` darkens the doll (0..1)."""
        r = self.views[key, yaw].scaled(unit / doll.UNIT)
        left = x - (r.image.width / 2 if centred else r.ground[0])
        gx = left + r.ground[0]
        if shadow:
            w, h = round(10 * unit), round(3 * unit)
            blob = Image.new("L", (w * 2, h * 3))
            ImageDraw.Draw(blob).ellipse((w // 2, h, w // 2 + w, h * 2), fill=shadow)
            blob = blob.filter(ImageFilter.GaussianBlur(unit * 0.8))
            img.alpha_composite(Image.merge("RGBA", (*Image.new("RGB", blob.size).split(), blob)),
                                (round(gx - w), round(ground - h * 1.5)))
        body = r.image
        if shade:
            dark = Image.new("RGBA", body.size, DARK + (255,))
            dark.putalpha(body.getchannel("A"))
            body = Image.blend(body, dark, shade)
        at = round(left), round(ground - r.ground[1])
        img.alpha_composite(body, at)
        return at[0], at[1], at[0] + body.width, at[1] + body.height


def big_marker(game, img, x, tip, height):
    """Quest marker of the world map, glowing, its tip at (x, tip)."""
    im, _ = game.marker(height, MARKER)
    box = im.getbbox()
    im, pad = halo(im.crop(box), (255, 236, 200), height * 0.045, 1.6)
    img.alpha_composite(im, (round(x - im.width / 2), round(tip + pad - im.height)))


# ---------------------------------------------------------------- logo, banner, cover
def logo(game, mod, shelf):
    """A doll and its quest marker on a dark round badge, transparent around it: readable on light pages, at 64 px."""
    s, ss = 1024, 4
    ys, xs = np.mgrid[0:s, 0:s]
    d = np.hypot(xs + 0.5 - s / 2, ys + 0.5 - s / 2) / (s / 2)
    t = np.clip(d, 0, 1)[..., None] ** 1.3
    face = np.round(np.array([84, 60, 40]) * (1 - t) + np.array(DARK) * t).astype(np.uint8)
    img = Image.fromarray(np.concatenate([face, np.full((s, s, 1), 255, np.uint8)], -1), "RGBA")
    box = shelf.stand(img, "dragonborn", s / 2, 912, 29, FRONT, shadow=190)
    big_marker(game, img, s / 2, box[1] - 12, 250)

    def ring(draw_ring):
        big = Image.new("L", (s * ss, s * ss))
        draw_ring(ImageDraw.Draw(big))
        return big.resize((s, s), Image.Resampling.BOX)

    img.putalpha(ring(lambda c: c.ellipse((2 * ss, 2 * ss, (s - 2) * ss, (s - 2) * ss), fill=255)))
    rim = Image.new("RGBA", (s, s), (200, 200, 196, 0))
    rim.putalpha(ring(lambda c: c.ellipse((14 * ss, 14 * ss, (s - 14) * ss, (s - 14) * ss), outline=150, width=5 * ss)))
    img.alpha_composite(rim)
    return img


def sprinkle(game, img, points, height, keep):
    """Glowing map markers on the points that `keep` accepts."""
    im, origin = game.marker(height)
    im, pad = halo(im, GLOW, height * 0.19, 1.35)
    for x, y in sorted(points, key=lambda p: (p[1], p[0])):
        if keep(x, y):
            img.alpha_composite(im, (round(x - origin[0] - pad), round(y - origin[1] - pad)))


def strip(game, mod, w, h, keep):
    """The map of the province under a wide banner, with the markers that `keep` accepts."""
    x0, x1, cy = -50.0, 42.0, 17.0
    k = w / (x1 - x0)
    terrain, proj = game.terrain(x0, x1, cy - h / k / 2, cy + h / k / 2, w)
    img = terrain.convert("RGBA")
    darken(img, Image.new("L", img.size, 60))
    sprinkle(game, img, [proj(d.x, d.y) for d in mod.dolls], 42, keep)
    return img


def banner(game, mod, shelf):
    w, h = 1280, 400
    img = strip(game, mod, w, h, lambda x, y: x > 690 and y < 130 and abs(x - 965) > 60)
    darken(img, ramp(img.size, [(0, 245), (.36, 225), (.56, 60), (.7, 0), (1, 40)], horizontal=True))
    darken(img, ramp(img.size, [(0, 120), (.2, 0), (.5, 0), (1, 220)], horizontal=False))
    for key, x, ground, unit, yaw, shade in (
            ("dwarven", 722, 340, 8.6, RIGHT, 0.15), ("glass", 1204, 340, 8.6, LEFT, 0.15),
            ("jester", 834, 356, 10.6, RIGHT, 0.05), ("chef", 1096, 356, 10.6, LEFT, 0.05)):
        shelf.stand(img, key, x, ground, unit, yaw, shade)
    box = shelf.stand(img, "dragonborn", 965, 374, 13, FRONT)
    big_marker(game, img, 965, box[1] - 6, 88)
    p = Painter(game, img)
    x = 64
    p.text((x, 104), "Hearthfire Dolls", 34, GREY, UI, "ls", 0.28, (DARK + (200,), 5), upper=True)
    p.text((x, 182), "Quest Markers", 84, WHITE, UI, "ls", 0.06, (DARK + (220,), 8), upper=True)
    p.glow_rule(x + 230, 208, 500, 26)
    p.text((x, 258), f"{DOLLS} dolls to find, {QUESTS} quests to unlock", 30, WHITE, LIGHT, "ls", 0.02, (DARK + (220,), 5))
    p.text((x, 300), "For Additional Hearthfire Dolls by Kelretu", 21, GREY, LIGHT, "ls", 0.03, (DARK + (220,), 4))
    p.text((x, 372), NOTICE, 15, GREY, LIGHT, "ls", 0.03, (DARK + (220,), 3))
    return img.convert("RGB")


def header(game, mod, shelf):
    """Wide picture behind the title of the Nexus page, which Nexus writes in the bottom left corner."""
    w, h = 1300, 372
    img = strip(game, mod, w, h, lambda x, y: x > 560 and y < 110)
    darken(img, ramp(img.size, [(0, 215), (.3, 150), (.5, 30), (.7, 0), (1, 40)], horizontal=True))
    darken(img, ramp(img.size, [(0, 90), (.2, 0), (.5, 0), (1, 230)], horizontal=False))
    for key, x, ground, unit, yaw, shade in (
            ("spriggan", 608, 318, 7.6, RIGHT, 0.2), ("forsworn", 1236, 318, 7.6, LEFT, 0.2),
            ("dwarven", 706, 330, 9.2, RIGHT, 0.1), ("glass", 1146, 330, 9.2, LEFT, 0.1),
            ("jester", 806, 342, 10.8, RIGHT, 0.0), ("chef", 1048, 342, 10.8, LEFT, 0.0)):
        shelf.stand(img, key, x, ground, unit, yaw, shade)
    box = shelf.stand(img, "dragonborn", 926, 356, 12.6, FRONT)
    big_marker(game, img, 926, box[1] - 6, 80)
    Painter(game, img).text((w - 14, 24), NOTICE, 14, GREY, LIGHT, "rs", 0.03, (DARK + (230,), 3))
    return img.convert("RGB")


def cover(game, mod, shelf):
    w, h = 1920, 1080
    south, north = -43.0, 57.0
    x0, x1 = -57, 62
    terrain, proj = game.terrain(x0, x1, south, north, round((x1 - x0) * h / (north - south)))
    img = Image.new("RGBA", (w, h), DARK + (255,))
    ox = (w - terrain.width) // 2
    img.alpha_composite(terrain.convert("RGBA"), (ox, 0))
    darken(img, Image.new("L", img.size, 60))
    points = [(proj(d.x, d.y)[0] + ox, proj(d.x, d.y)[1]) for d in mod.dolls]
    sprinkle(game, img, points, 40, lambda x, y: 250 < y < 560 and abs(x - w / 2) > 90)
    edge = ox / w
    darken(img, ramp((w, h), [(0, 255), (edge, 255), (edge + .1, 0), (.9 - edge, 0), (1 - edge, 255), (1, 255)],
                     horizontal=True))
    darken(img, ramp(img.size, [(0, 235), (.16, 170), (.27, 0), (.5, 0), (.74, 170), (.88, 235), (1, 250)],
                     horizontal=False))
    for key, x, ground, unit, yaw, shade in (
            ("nightingale", 142, 838, 15, RIGHT, 0.25), ("forsworn", 1778, 838, 15, LEFT, 0.25),
            ("spriggan", 308, 862, 18, RIGHT, 0.15), ("frost-atronach", 1606, 862, 17.5, LEFT, 0.2),
            ("dwarven", 492, 884, 20, RIGHT, 0.06), ("glass", 1418, 884, 20, LEFT, 0.06),
            ("jester", 694, 902, 23, RIGHT, 0.0), ("chef", 1222, 902, 23, LEFT, 0.0)):
        shelf.stand(img, key, x, ground, unit, yaw, shade, shadow=230)
    box = shelf.stand(img, "dragonborn", w / 2, 924, 28, FRONT, shadow=230)
    big_marker(game, img, w / 2, box[1] - 10, 160)
    p = Painter(game, img)
    p.text((w / 2, 84), "Hearthfire Dolls", 40, GREY, UI, "ms", 0.34, (DARK + (200,), 6), upper=True)
    p.text((w / 2, 188), "Quest Markers", 112, WHITE, UI, "ms", 0.07, (DARK + (220,), 12), upper=True)
    p.glow_rule(w / 2, 218, 900, 34)
    p.text((w / 2, 1000), "Find one doll, unlock the quest of its group", 46, WHITE, LIGHT, "ms", 0.02,
           (DARK + (230,), 6))
    p.text((w / 2, 1046), f"{DOLLS} dolls, {QUESTS} quests, map and compass markers  ·  for Additional Hearthfire Dolls by "
           "Kelretu", 27, GREY, LIGHT, "ms", 0.03, (DARK + (230,), 4))
    p.text((w - 16, h - 10), NOTICE, 15, GREY, LIGHT, "rs", 0.03, (DARK + (230,), 3))
    return img.convert("RGB")


# ---------------------------------------------------------------- dolls by quest
def width_of(game, s, size, font, tracking=0.02):
    box = swf.text_mask(game.fonts[font], s, size, tracking)[0].getbbox()
    return box[2] - box[0]


def by_quest(game, mod, shelf):
    """Every doll under its quest: three columns of cards, the title taking the place of the twelfth one."""
    w, margin, gap, columns = 1920, 36, 20, 3
    cw, ch = (w - 2 * margin - (columns - 1) * gap) // columns, 400
    h = 2 * margin + 4 * ch + 3 * gap
    t = np.linspace(0, 1, h)[:, None, None]
    face = np.array([50, 45, 40]) * (1 - t) + np.array([24, 21, 19]) * t
    img = Image.fromarray(np.broadcast_to(face, (h, w, 3)).round().astype(np.uint8), "RGB").convert("RGBA")
    p = Painter(game, img)

    def card(cell):
        return margin + cell % columns * (cw + gap), margin + cell // columns * (ch + gap)

    x, y = card(0)
    cx = x + cw / 2
    p.text((cx, y + 104), "Hearthfire Dolls", 34, GREY, UI, "ms", 0.3, upper=True)
    p.text((cx, y + 182), "Quest Markers", 80, WHITE, UI, "ms", 0.05, upper=True)
    p.glow_rule(cx, y + 210, 520, 26)
    p.text((cx, y + 264), f"The {DOLLS} dolls in {QUESTS} quests: find one, unlock its group", 31, WHITE, LIGHT, "ms", 0.02)
    p.text((cx, y + 306), "Additional Hearthfire Dolls by Kelretu", 23, GREY, LIGHT, "ms", 0.03)
    p.text((cx, y + 366), NOTICE, 18, GREY, LIGHT, "ms", 0.03)

    for i, theme in enumerate(mod.themes):
        x, y = card(i + 1)
        light = Image.new("L", img.size)
        ImageDraw.Draw(light).rounded_rectangle((x, y, x + cw, y + ch), 12, fill=40)
        darken(img, light, (230, 210, 190))
        ImageDraw.Draw(img).rounded_rectangle((x, y, x + cw, y + ch), 12, outline=(210, 205, 200, 70), width=1)
        colour = QUEST_COLOURS[i]
        im, _ = game.marker(36, colour)
        tw = width_of(game, theme.short, 33, UI, 0.03)
        left = x + (cw - tw - 34) / 2
        p.glyph(im, (im.width / 2, im.height / 2), (left + 11, y + 34))
        p.text((left + 34, y + 45), theme.short, 33, WHITE, UI, "ls", 0.03)
        ImageDraw.Draw(img).line((x + 24, y + 64, x + cw - 24, y + 64), fill=colour + (150,), width=2)
        quest = mod.quest(i)
        labels = [max(width_of(game, d.short, 22, UI), width_of(game, d.place, 17, LIGHT)) + 10 for d in quest]
        unit, slots, below = shelf.share([d.key for d in quest], labels, cw - 16, 262, 11.4)
        cx = x + (cw - sum(slots)) / 2
        for d, slot in zip(quest, slots):
            shelf.stand(img, d.key, cx + slot / 2, y + 340 - max(below, 8), unit, shadow=120, centred=True)
            p.text((cx + slot / 2, y + 363), d.short, 22, WHITE, UI, "ms", 0.02)
            p.text((cx + slot / 2, y + 386), d.place, 17, GREY, LIGHT, "ms", 0.02)
            cx += slot
    return img.convert("RGB")


# ---------------------------------------------------------------- map
def spread(dolls, taken, label_width, bounds):
    """Place every doll's marker and name without overlap, as near to its spot as possible.

    `dolls` is [(doll, x, y)], `taken` the boxes to avoid. Returns [(doll, tip of the marker, side of the name, spot)].
    Crowded spots come last and move their markers away, upwards if they can: a line then ends at the tip without
    running behind its own marker. Lines that run behind the marker or the name of another doll are avoided too."""
    mw, mh = 24, 36

    def box(x, y, side, lw):
        x0, x1 = x - mw / 2, x + mw / 2
        return (x0, y - mh, x1 + lw + 4, y + 2) if side == "right" else (x0 - lw - 4, y - mh, x1, y + 2)

    def crosses(a, b, t):
        return any(t[0] < a[0] + (b[0] - a[0]) * f < t[2] and t[1] < a[1] + (b[1] - a[1]) * f < t[3]
                   for f in np.linspace(0, 1, 25))

    def crowd(d):
        return sum(math.hypot(d[1] - o[1], d[2] - o[2]) < 60 for o in dolls)

    steps = [(0.0, 0.0)] + [(r * math.cos(a), r * math.sin(a)) for r in range(14, 180, 7)
                            for a in np.linspace(0, 2 * math.pi, 24, endpoint=False)]
    out, boxes = [], []
    spots = [(x, y) for _, x, y in dolls]
    for d, x, y in sorted(dolls, key=lambda d: (crowd(d), d[2], d[1])):
        best, lw = None, label_width(d)
        for dx, dy in steps:
            for side in ("right", "left"):
                b = box(x + dx, y + dy, side, lw)
                tip = x + dx, y + dy
                cost = math.hypot(dx, dy) + 0.4 * max(dy, 0) + (4 if side == "left" else 0)
                cost += 30 * sum(b[0] - 3 < sx < b[2] + 3 and b[1] < sy < b[3]
                                 for sx, sy in spots if (sx, sy) != (x, y))
                if best and cost >= best[0]:
                    continue
                if b[0] < bounds[0] or b[1] < bounds[1] or b[2] > bounds[2] or b[3] > bounds[3]:
                    continue
                if any(b[0] < t[2] and t[0] < b[2] and b[1] < t[3] and t[1] < b[3] for t in (*taken, *boxes)):
                    continue
                cost += 60 * sum(crosses((x, y), tip, t) for t in boxes)
                cost += 60 * sum(crosses(o[3], o[1], b) for o in out)
                if not best or cost < best[0]:
                    best = cost, tip, side, b
        if best is None:
            raise SystemExit(f"dolls-map: no room for {d.name}")
        boxes.append(best[3])
        out.append((d, best[1], best[2], (x, y)))
    return out


def dolls_map(game, mod):
    w, h = 1600, 1200
    x0, x1, north = -57, 62, 47.5
    k = w / (x1 - x0)
    terrain, proj = game.terrain(x0, x1, north - h / k, north, w)
    img = terrain.convert("RGBA")
    darken(img, Image.new("L", img.size, 64))
    darken(img, vignette(img.size, 190))
    darken(img, ramp(img.size, [(0, 215), (.13, 120), (.22, 0), (.9, 0), (1, 150)], horizontal=False))
    p = Painter(game, img)
    taken = [(w / 2 - 320, 0, w / 2 + 320, 156)]  # title
    for name, x, y in game.capitals():
        px, py = proj(x, y)
        em = game.emblem(name, 32)
        p.glyph(em, (em.width / 2, em.height / 2), (px, py))
        tw = width_of(game, name.upper(), 15, UI, 0.06)
        taken += [(px - 14, py - 16, px + 14, py + 16), (px - tw / 2 - 2, py + 18, px + tw / 2 + 2, py + 34)]

    legend = (28, 752, 372, 1168)
    size = 19
    placed = spread([(d, *proj(d.x, d.y)) for d in mod.dolls], [*taken, legend],
                    lambda d: width_of(game, d.short, size, UI), (12, 112, w - 12, 1146))
    draw = ImageDraw.Draw(img)
    for d, tip, _, spot in placed:
        if math.dist(tip, spot) > 3:
            colour = QUEST_COLOURS[d.theme]
            draw.line((*spot, *tip), fill=DARK + (255,), width=4)
            draw.line((*spot, *tip), fill=colour + (255,), width=2)
            draw.ellipse((spot[0] - 5, spot[1] - 5, spot[0] + 5, spot[1] + 5), fill=colour + (255,),
                         outline=DARK + (255,))
    for name, x, y in game.capitals():
        px, py = proj(x, y)
        p.text((px, py + 32), name, 15, GREY, UI, "ms", 0.06, (DARK + (230,), 3), upper=True)
    for d, (x, y), side, _ in sorted(placed, key=lambda e: e[1][1]):
        colour = QUEST_COLOURS[d.theme]
        im, _ = game.marker(34, colour)
        box = im.getchannel("A").point(lambda a: 255 * (a > 127)).getbbox()
        p.glyph(im, ((box[0] + box[2]) / 2, box[3] - 4), (x, y))  # tip of the body, inside the black outline
        p.text((x + (16 if side == "right" else -16), y - 11), d.short, size, colour, UI,
               "ls" if side == "right" else "rs", 0.02, (DARK + (255,), 4))

    p.text((w / 2, 74), f"{DOLLS} dolls across Skyrim", 56, WHITE, UI, "ms", 0.08, (DARK + (200,), 8), upper=True)
    p.glow_rule(w / 2, 98, 760, 30)
    p.text((w / 2, 140), f"Where the dolls of Additional Hearthfire Dolls wait, colored by quest", 25, GREY,
           LIGHT, "ms", 0.02, (DARK + (220,), 5))

    panel(img, legend, 205)
    lx, ly = legend[:2]
    p.text(((lx + legend[2]) / 2, ly + 38), f"{QUESTS} quests", 26, WHITE, UI, "ms", 0.12, upper=True)
    p.glow_rule((lx + legend[2]) / 2, ly + 52, 220, 18, 0.8)
    for i, theme in enumerate(mod.themes):
        y = ly + 88 + i * 30
        im, _ = game.marker(25, QUEST_COLOURS[i])
        p.glyph(im, (im.width / 2, im.height / 2), (lx + 28, y - 7))
        p.text((lx + 50, y), theme.short, 21, QUEST_COLOURS[i], UI, "ls", 0.03)
    p.text((990, 1176), "A doll inside a building is shown at the door that leads to it. A line ties a marker moved aside "
           "to its spot.", 19, GREY, LIGHT, "ms", 0.02, (DARK + (220,), 4))
    p.text((w - 14, 24), NOTICE, 16, GREY, LIGHT, "rs", 0.03, (DARK + (220,), 3))
    return img.convert("RGB")


def main(game, mod, shelf):
    for name, make in (("logo", logo), ("banner", banner), ("nexus-header", header), ("nexus-cover", cover),
                       ("dolls-by-quest", by_quest)):
        save(make(game, mod, shelf), name)
    save(dolls_map(game, mod), "dolls-map")
