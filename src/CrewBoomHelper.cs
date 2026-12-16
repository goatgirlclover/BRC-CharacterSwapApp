using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine; 
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IO;
using System.Text;
using Reptile;

using CrewBoom;
using CrewBoomAPI; 
using CrewBoom.Data;
using CrewBoomMono;

namespace CharacterSwapApp;

internal class CrewBoomHelper {
    public static bool UsingLDCrewboom = false;
    public static bool OutfitUnlocksSupported = false;

    public static int NumberOfCustomCharacters { get { return CharacterDatabase.NewCharacterCount; } }

    public static void Initialize() {
        try { UsingLDCrewboom = typeof(CrewBoom.Data.CustomCharacter).GetProperty("StreamData") != null; } 
        catch (NullReferenceException) { UsingLDCrewboom = false; }
        if (UsingLDCrewboom) OutfitUnlocksSupported = typeof(CrewBoom.Data.CustomCharacter).Assembly.GetType("CrewBoom.OutfitUnlocks") != null;
    }

    public static bool IsCustomCharacter(Characters character) {
        return CharacterDatabase.GetCharacter(character, out CustomCharacter customCharacter);
    }

    public static bool IsNoCypherCharacter(Characters character) { 
        return !CharacterDatabase.HasCypherEnabledForCharacter(character);
    }

    public static bool IsLockedCharacter(Characters character) { 
        if (!CharacterDatabase.GetFirstOrConfigCharacterId(character, out Guid guid)) return false;
        if (!CharacterDatabase.GetCharacter(character, out CustomCharacter customCharacter)) return false;
        if (customCharacter.StreamData.UnlockType == UnlockType.Locked) return true;
        if (customCharacter.StreamData.UnlockType == UnlockType.Unlockable && CharacterSaveSlots.GetCharacterData(guid, out var progress))
            return !progress.unlocked;
        return false;
    }

    public static bool IsOutfitUnlocked(Characters character, int outfit) { 
        if (character <= Characters.MAX || !CharacterDatabase.GetFirstOrConfigCharacterId(character, out Guid guid)) return true;
        return OutfitUnlocks.IsOutfitUnlocked(guid, outfit);
    }

    public static string CustomCharacterName(Characters character) {
        if (CharacterDatabase.GetCharacterName(character, out string name)) {
            return name;
        }
        return CustomCharacterInternalName(character);
    } 

    public static string CustomCharacterInternalName(Characters character) {
        if (CrewBoomAPIDatabase.IsInitialized)
        {
            if (!CrewBoomAPIDatabase.GetUserGuidForCharacter((int)character, out Guid characterGuid)) {
                return "";
            }

            if (CharacterDatabase._characterBundlePaths.TryGetValue(characterGuid, out string filePath)) {
                return Path.GetFileNameWithoutExtension(filePath);
            }
        }
        return "";
    }
}