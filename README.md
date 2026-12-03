# Gk's Blitz Tweaks

Makes various tweaks to Blitz mode to smoothen out its difficulty and add a bit out variety.

Changes include:
- Guilty only lasts 3 combats
- Add 0-3 events to each act, configurable via config (Original code based on Quipsol's Spire Events mod)
- Adds 2 new starting boons at Neow in Blitz mode (pick 1 of 2 upgraded packs and pick any amount of cards from the next 3 combat card rewards)
- Adds additional possible enchantments to be rolled for Enchant reward or to be put on enchanted card rewards
  - Sown: Gain 1 E the first time this card is played
  - Flexing: Gain 3 Strength when this card is played
- Adds additional cursed enchants that share the spawn chance of the glam enchant
  - Remove exhaust (SoulsPower)
- Curse in exchange for an Ambergris potion
- Blitz merchants always offer card rewards and potions alongside the default rolled 6 (excluding the guarantees)
- Adds Quick Smith at Blitz campfires to upgrade 2 random cards in your deck

Additionally, there's also some nice console commands which don't really matter for playing:
- `blitzreroll` rerolls the current room which basically just refreshes the merchant, chest and events
- `travel` now allows you to click on a top panel map node to instantly move to it

Blitz events are automatically filtered, any event that:
- Has methods for gaining or losing gold
- References SpoilsMap, FoulPotion or LanternKey

If this automatic filtering isn't enough for a mod-added event they can add compatibility via the methods in `AllowedEvents.cs`