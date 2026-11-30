"""Bakes FFXIV Collect title ownership into NiceTitle/Resources/titles.json.

Usage:
    python Tools/bake_titles.py                 fetch https://ffxivcollect.com/api/titles
    python Tools/bake_titles.py --input X.json  use a response saved from the browser

The API sits behind a Cloudflare check that may reject scripts; then open
https://ffxivcollect.com/api/titles in a browser, save the page as JSON and pass it with --input.
"""

import argparse
import datetime
import json
import pathlib
import sys
import urllib.request

API_URL = "https://ffxivcollect.com/api/titles"
OUTPUT = pathlib.Path(__file__).resolve().parent.parent / "NiceTitle" / "Resources" / "titles.json"

THRESHOLDS = [
    ("Ultimate", 1.2),
    ("Legendary", 4.0),
    ("Epic", 20.0),
    ("Rare", 40.0),
]


def load(input_path):
    if input_path:
        return json.loads(pathlib.Path(input_path).read_text(encoding="utf-8"))
    request = urllib.request.Request(API_URL, headers={"User-Agent": "NiceTitle-baker", "Accept": "application/json"})
    try:
        with urllib.request.urlopen(request, timeout=60) as response:
            return json.loads(response.read().decode("utf-8"))
    except Exception as error:
        sys.exit(f"fetch failed ({error}); save {API_URL} from a browser and rerun with --input")


def parse_owned(value):
    if value is None:
        return None
    text = str(value).strip().rstrip("%")
    try:
        return float(text)
    except ValueError:
        return None


def rarity_of(owned):
    for name, limit in THRESHOLDS:
        if owned < limit:
            return name
    return "Common"


def bake(data):
    results = data["results"] if isinstance(data, dict) else data
    titles = []
    skipped = 0
    for row in results:
        owned = parse_owned(row.get("owned"))
        if owned is None:
            skipped += 1
            continue
        titles.append({
            "id": int(row["id"]),
            "name": row.get("name") or "",
            "femaleName": row.get("female_name") or row.get("name") or "",
            "owned": owned,
            "rarity": rarity_of(owned),
        })
    titles.sort(key=lambda t: t["id"])
    return titles, skipped


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--input")
    args = parser.parse_args()

    titles, skipped = bake(load(args.input))
    if not titles:
        sys.exit("no titles with ownership data, nothing written")

    payload = {
        "generated": datetime.date.today().isoformat(),
        "source": API_URL,
        "thresholds": {name: limit for name, limit in THRESHOLDS},
        "titles": titles,
    }
    OUTPUT.write_text(json.dumps(payload, ensure_ascii=False, indent=1) + "\n", encoding="utf-8")

    counts = {}
    for title in titles:
        counts[title["rarity"]] = counts.get(title["rarity"], 0) + 1
    print(f"wrote {len(titles)} titles to {OUTPUT} (skipped {skipped} without ownership)")
    for name in ["Ultimate", "Legendary", "Epic", "Rare", "Common"]:
        print(f"  {name:<10} {counts.get(name, 0)}")


if __name__ == "__main__":
    main()
