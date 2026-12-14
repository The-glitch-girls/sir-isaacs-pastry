#!/usr/bin/env python3
"""Checks the game data without Unity: every JSON in Assets/Resources parses,
and days.json has the fields and translations the game expects.
Used by CI; run locally with: python3 Tools/check_data.py"""
import glob
import json
import sys

LANGS = ("es", "en", "fr")
MOVEMENTS = ("conveyor", "reverse", "wind", "rain", "float")
REQUIRED = ("id", "customers", "time", "lives", "max_lives", "ingredients_pool_size", "title", "description")


def main():
    errors = []
    for path in sorted(glob.glob("Assets/Resources/**/*.json", recursive=True)):
        try:
            with open(path, encoding="utf-8-sig") as fh:
                json.load(fh)
        except ValueError as e:
            errors.append("%s: %s" % (path, e))

    with open("Assets/Resources/Data/days.json", encoding="utf-8-sig") as fh:
        days = json.load(fh).get("days", [])
    if not days:
        errors.append("days.json has no days")
    ids = set()
    for i, day in enumerate(days, 1):
        where = "day %d" % i
        for key in REQUIRED:
            if key not in day:
                errors.append("%s: missing %s" % (where, key))
        if day.get("id") in ids:
            errors.append("%s: duplicate id %s" % (where, day.get("id")))
        ids.add(day.get("id"))
        movement = day.get("movement", "conveyor")
        options = day.get("movements", []) if movement == "mix" else [movement]
        if not options:
            errors.append("%s: mix day without movements" % where)
        for m in options:
            if m not in MOVEMENTS:
                errors.append("%s: unknown movement %s" % (where, m))
        for key in ("title", "description"):
            for lang in LANGS:
                if not day.get(key, {}).get(lang):
                    errors.append("%s: %s has no %s" % (where, key, lang))

    for e in errors:
        print("error:", e)
    print("%d JSON problem(s)" % len(errors))
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
