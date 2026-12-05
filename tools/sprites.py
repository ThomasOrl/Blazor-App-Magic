"""Generates the 16x16 pixel art sprites of Cursed Maze (Le Dédale Maudit).

Usage: python tools/sprites.py wwwroot/img preview.png
"""
import os, random, sys
from PIL import Image

OUT_DIR = sys.argv[1]
os.makedirs(f"{OUT_DIR}/sprites", exist_ok=True)
os.makedirs(f"{OUT_DIR}/tiles", exist_ok=True)

def hex_rgba(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i+2], 16) for i in (0, 2, 4)) + (255,)

def draw(name, grid, palette):
    rows = [r for r in grid.strip("\n").split("\n")]
    assert len(rows) == 16, (name, len(rows))
    img = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    for y, row in enumerate(rows):
        row = row.strip()
        assert len(row) == 16, (name, y, row, len(row))
        for x, c in enumerate(row):
            if c != ".":
                img.putpixel((x, y), hex_rgba(palette[c]))
    img.save(f"{OUT_DIR}/sprites/{name}.png")
    return img

# ------------------------------------------------------------------ characters & objects
OUTLINE = "1a1020"

sprites = {}

sprites["hero"] = draw("hero", """
.......11.......
......1pp1......
.....1pPPp1.....
....1pPPPPp1..1.
...1pPPPPPPp1GG1
..1YYYYYYYYYY1G1
...1SSSSSSSS1.B.
...1SKSSSSKS1.B.
...1SSSSSSSS1.B.
....1WWWWWW1.SB.
...1pPWWWWPp1BB.
..1pPPPWWPPPp1B.
..1pPPPYYPPPp.B.
..1pPPPPPPPPp1B.
...1pPPPPPPp1.B.
....11BB.BB11...
""", {"1": OUTLINE, "p": "3c2470", "P": "6a44c2", "Y": "e2b33c", "S": "f1c27d",
      "K": "1a1020", "W": "eeeeee", "B": "7a4a22", "G": "7fe7ff"})

sprites["door"] = draw("door", """
....11111111....
...1SSSSSSSS1...
..1SS111111SS1..
.1SS1BBBBBB1SS1.
.1S1BbBbBbBB1S1.
1SS1BbBbBbBB1SS1
1S1BBbBbBbBBB1S1
1S1IIIIIIIIII1S1
1S1BBbBbBbBBB1S1
1S1BBbBbBbBYB1S1
1S1BBbBbBbBBB1S1
1S1IIIIIIIIII1S1
1S1BBbBbBbBBB1S1
1S1BBbBbBbBBB1S1
1S1BBbBbBbBBB1S1
1111111111111111
""", {"1": "1a1410", "S": "8b8680", "B": "8a5a2b", "b": "5e3a17", "I": "3a3a40", "Y": "e2b33c"})

sprites["arena"] = draw("arena", """
1..............1
11............11
1A1..........1A1
.1A1........1A1.
..1A1......1A1..
...1A1....1A1...
....1A1..1A1....
.....1A11A1.....
......1AA1......
.....1A11A1.....
..1.1A1..1A1.1..
..1GG1....1GG1..
...1G1....1G1...
..1H11....11H1..
.1H1........1H1.
.11..........11.
""", {"1": "1a1410", "A": "d8dde3", "G": "e2b33c", "H": "6b3f1d"})

# ------------------------------------------------------------------ tiles
def noise(base, var, seed):
    rnd = random.Random(seed)
    r, g, b, _ = hex_rgba(base)
    def f(x, y):
        d = rnd.randint(-var, var)
        return (max(0, min(255, r + d)), max(0, min(255, g + d)), max(0, min(255, b + d)), 255)
    return f

def tile(name, pixel_fn):
    img = Image.new("RGBA", (16, 16))
    for y in range(16):
        for x in range(16):
            img.putpixel((x, y), pixel_fn(x, y))
    img.save(f"{OUT_DIR}/tiles/{name}.png")
    return img

def bricks(base, joint, var, seed, height=4, width=8):
    n = noise(base, var, seed)
    mortar = hex_rgba(joint)
    def f(x, y):
        course = y // height
        offset = (width // 2) * (course % 2)
        if y % height == height - 1 or (x + offset) % width == width - 1:
            return mortar
        if y % height == 0:  # lit top edge
            c = n(x, y); return tuple(min(255, v + 25) for v in c[:3]) + (255,)
        return n(x, y)
    return f

def speckles(base, var, seed, colours, density):
    n = noise(base, var, seed)
    rnd = random.Random(seed * 7)
    points = {(rnd.randrange(16), rnd.randrange(16)): hex_rgba(rnd.choice(colours)) for _ in range(density)}
    return lambda x, y: points.get((x, y), n(x, y))

tiles = {}
# Walls
tiles["hedge"] = tile("hedge", speckles("2c5524", 14, 1, ["1b3a15", "3f7232", "4c8a3a", "16300f"], 70))
tiles["sandstone"] = tile("sandstone", bricks("b47c42", "5e3a1a", 10, 2))
def ice_block(x, y):
    base = noise("8fcdf0", 8, 3)(x, y)
    if (x + y) % 9 == 0 or (x - y) % 13 == 0: return hex_rgba("e6f8ff")
    if x == 0 or y == 0: return hex_rgba("c8ecff")
    if x == 15 or y == 15: return hex_rgba("4f93c2")
    return base
tiles["ice-block"] = tile("ice-block", ice_block)
_obsidian = bricks("2a1733", "0c0610", 7, 6, height=8, width=8)
def obsidian(x, y):
    if (x % 8 == 7 and y % 8 in (3, 4)) or (y % 8 == 7 and x % 8 == 3): return hex_rgba("ff6a1f")
    return _obsidian(x, y)
tiles["obsidian"] = tile("obsidian", obsidian)
moss_bricks = bricks("5c5c55", "2e2e2a", 10, 5)
moss_rng = random.Random(9)
moss_spots = {(moss_rng.randrange(16), moss_rng.randrange(16)) for _ in range(28)}
tiles["mossy-stone"] = tile("mossy-stone", lambda x, y: hex_rgba(random.Random(x+y).choice(["5f7f34", "6f9a3c"])) if (x, y) in moss_spots else moss_bricks(x, y))
# Floors
tiles["grass"] = tile("grass", speckles("4f7a36", 8, 11, ["3e6529", "62953f", "6fa84a", "e8d84a"], 26))
tiles["sand"] = tile("sand", speckles("d9bb78", 7, 12, ["c4a160", "e8cf93", "b8945a"], 30))
def snow(x, y):
    if (x * 7 + y * 3) % 23 == 0: return hex_rgba("ffffff")
    if (x + 2 * y) % 19 == 0: return hex_rgba("bfdcee")
    return noise("e6f2fa", 5, x * 16 + y)(x, y)
tiles["snow"] = tile("snow", snow)
tiles["basalt"] = tile("basalt", speckles("5a4a44", 8, 14, ["4a3c37", "6a5850", "ff8a2a", "c8501a"], 22))
tiles["mud"] = tile("mud", speckles("5b4329", 9, 15, ["4a3520", "6d5233", "3a2a19", "7a8a3c"], 34))

# ------------------------------------------------------------------ preview sheet
everything = list(sprites.items()) + list(tiles.items())
scale = 6
sheet = Image.new("RGBA", (len(everything) * (16 * scale + 6), 16 * scale + 12), (40, 36, 32, 255))
for i, (name, img) in enumerate(everything):
    sheet.paste(img.resize((16 * scale, 16 * scale), Image.NEAREST), (i * (16 * scale + 6) + 3, 6), img.resize((16 * scale, 16 * scale), Image.NEAREST))
sheet.save(sys.argv[2])
print(len(sprites), "sprites,", len(tiles), "tiles")
