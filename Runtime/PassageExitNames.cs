using System;
using EFT;
using HarmonyLib;

// CustomMapLoader 1.9.3 sends the same Russian locale.json keys for every language.
// Translate each incoming locale once, before EFT merges it into its language cache.
[HarmonyPatch(typeof(LocalizationManager), nameof(LocalizationManager.UpdateLocale))]
internal static class PassageExitNames
{
    static void Prefix(string localeId, Locale newLocale)
    {
        if (newLocale == null ||
            string.Equals(localeId, "ru", StringComparison.OrdinalIgnoreCase) ||
            localeId?.StartsWith("ru-", StringComparison.OrdinalIgnoreCase) == true ||
            localeId?.StartsWith("ru_", StringComparison.OrdinalIgnoreCase) == true)
            return;

        // Partial updates (including the main menu) may not contain any map keys.
        if (newLocale.ContainsKey("Passage_Square")) newLocale["Passage_Square"] = "West Square";
        if (newLocale.ContainsKey("Passage_East")) newLocale["Passage_East"] = "East Street";
        if (newLocale.ContainsKey("Passage_Rear")) newLocale["Passage_Rear"] = "Behind the Factory";
    }
}
