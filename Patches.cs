using HarmonyLib;
using Il2Cpp;
using Il2CppSteamworks;
using Il2CppTLD.IntBackedUnit;
using MelonLoader;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace DeerClothing
{
    internal class Patches
    {
        public static GearItem leatherPantsRef = Addressables.LoadAssetAsync<GameObject>("GEAR_DeerSkinPants").WaitForCompletion().GetComponent<GearItem>();   

        [HarmonyPatch (typeof(ClothingItem), nameof(ClothingItem.Awake))]
        internal class SetDeerClothingStats
        {
            public static void Postfix(ref ClothingItem __instance)
            {
                if (__instance != null)
                {
                    if (__instance.name.ToLowerInvariant().Contains("deerskinhat"))
                    {
                        __instance.m_MaterialSwitch = leatherPantsRef.m_ClothingItem.m_MaterialSwitch;

                        __instance.m_Warmth = Settings.instance.dsh_Warmth;
                        __instance.m_Waterproofness = Settings.instance.dsh_Waterproofness;
                        __instance.m_Windproof = Settings.instance.dsh_Windproofness;
                        __instance.m_Toughness = Settings.instance.dsh_Protection;
                        __instance.m_SprintBarReductionPercent = Settings.instance.dsh_SprintReduction;
                    }
                    else if (__instance.name.ToLowerInvariant().Contains("deerskincoat"))
                    {
                        __instance.m_MaterialSwitch = leatherPantsRef.m_ClothingItem.m_MaterialSwitch;

                        __instance.m_Warmth = Settings.instance.dsc_Warmth;
                        __instance.m_Waterproofness = Settings.instance.dsc_Waterproofness;
                        __instance.m_Windproof = Settings.instance.dsc_Windproofness;
                        __instance.m_Toughness = Settings.instance.dsc_Protection;
                        __instance.m_SprintBarReductionPercent = Settings.instance.dsc_SprintReduction;
                    }
                    else if (__instance.name.ToLowerInvariant().Contains("deerskingloves"))
                    {
                        __instance.m_MaterialSwitch = leatherPantsRef.m_ClothingItem.m_MaterialSwitch;

                        __instance.m_Warmth = Settings.instance.dsg_Warmth;
                        __instance.m_Waterproofness = Settings.instance.dsg_Waterproofness;
                        __instance.m_Windproof = Settings.instance.dsg_Windproofness;
                        __instance.m_Toughness = Settings.instance.dsg_Protection;
                        __instance.m_SprintBarReductionPercent = Settings.instance.dsg_SprintReduction;
                    }
                }
            }
        }

        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class SetDeerClothingWeights
        {
            public static void Postfix(GearItem __instance)
            {
                if (__instance != null)
                {
                    if (__instance.name.ToLowerInvariant().Contains("deerskinhat"))
                    {
                        __instance.WeightKG = ItemWeight.FromKilograms(0.5f);
                        
                    }
                    else if (__instance.name.ToLowerInvariant().Contains("deerskincoat"))
                    {
                        __instance.WeightKG = ItemWeight.FromKilograms(2.0f);
                    }
                    else if (__instance.name.ToLowerInvariant().Contains("deerskingloves"))
                    {
                        __instance.WeightKG = ItemWeight.FromKilograms(1.0f);
                    }
                }
            }
        }
    }
}
