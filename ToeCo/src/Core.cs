using BoneLib;
using MelonLoader;
using UnityEngine;
[assembly: MelonInfo(typeof(ToeCo.Core), "ToeCo", "1.0.0", "pietr", null)]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace ToeCo
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
        }
    }
}