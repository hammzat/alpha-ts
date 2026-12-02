# Character presets

A preset is a small patch applied on top of `data/list.json` (the starting
profile with its stash, kit and money) to produce a new character. Writing one
by hand is the intended way to add your own:

```json
{
  "name":        "shown by: npm run profile -- presets",
  "description": "one line, same place",
  "nickname":    "name in game, 3-15 characters",
  "side":        "Usec | Bear | Savage",
  "appearance":  "usec | bear | scav",
  "money":       250000
}
```

Every field is optional. What a preset leaves out keeps whatever
`data/list.json` has.

`appearance` picks the four character bundles (head, body, feet, hands) from
the client's own StreamingAssets; `npm run profile` checks each one is really
on disk before writing, because a missing bundle path is a crash on the first
frame of a raid rather than an error in the menu.

Instead of `appearance` a preset may carry an explicit `customization` object
in the profile's own format, if you want a mix the three names do not cover.
