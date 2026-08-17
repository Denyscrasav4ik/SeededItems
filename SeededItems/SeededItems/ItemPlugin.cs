using BepInEx;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SeededItems
{
    [BepInPlugin("denyscrasav4ik.thedumbfactory.seededitems", "Seeded Items", "1.0.0")]
    public class ItemPlugin : BaseUnityPlugin
    {
        private void Awake()
        {
            var harmony = new Harmony("denyscrasav4ik.thedumbfactory.seededitems");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(LevelGenerator))]
    public class LevelGeneratorItemSeedPatch
    {
        private static int randomOffset = 0;

        [HarmonyPatch(nameof(LevelGenerator.StartGenerate))]
        [HarmonyPrefix]
        public static void ResetOffset()
        {
            randomOffset = 0;
        }

        [HarmonyPatch(nameof(LevelGenerator.Generate), MethodType.Enumerator)]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var defaultRandomCtor = typeof(System.Random).GetConstructor(Type.EmptyTypes);

            var deterministicRandomMethod = typeof(LevelGeneratorItemSeedPatch).GetMethod(nameof(SeededRandom));

            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Newobj && (System.Reflection.ConstructorInfo)instruction.operand == defaultRandomCtor)
                {
                    yield return new CodeInstruction(OpCodes.Call, deterministicRandomMethod);
                }
                else
                {
                    yield return instruction;
                }
            }
        }

        public static System.Random SeededRandom()
        {
            randomOffset++;

            int baseSeed = Singleton<CoreGameManager>.Instance.Seed();

            return new System.Random(baseSeed + randomOffset);
        }
    }
}
