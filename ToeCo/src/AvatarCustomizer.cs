using UnityEngine;
using System.Collections;

#if UNITY_EDITOR
using SLZ.Marrow;
#else
using MelonLoader;
using Il2CppSLZ.Marrow;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Il2CppInterop.Runtime.Attributes;
#endif

namespace ToeCo {
#if UNITY_EDITOR
#else
    [RegisterTypeInIl2Cpp]
#endif
    public class AvatarCustomizer : MonoBehaviour {
#if UNITY_EDITOR
        public static RigManager RigManager => null;
#else
        public static RigManager RigManager => BoneLib.Player.RigManager;
#endif
        // Multipliers (Markiplier hehe)
        public float JumpVelocityMutliplier = 1;
        public float StrengthLowerMutliplier = 1;
        public float StrengthUpperMutliplier = 1;
        public float AgilityMutliplier = 1;
        public float SpeedMutliplier = 1;
        public float VitalityMutliplier = 1;
        public float TotalMassMultiplier = 1;

        // check and stuff
        private bool _isSetup = false;

        public IEnumerator OnEnable () {
            yield return new WaitForSeconds(1);
#if !UNITY_EDITOR
            _isSetup = true;
            var remapHeptaRig = RigManager.remapHeptaRig;
            var avatar = RigManager.avatar;
            remapHeptaRig.jumpVelocity *= JumpVelocityMutliplier;
            avatar._strengthUpper *= StrengthUpperMutliplier;
            avatar._strengthLower *= StrengthLowerMutliplier;
            avatar._agility *= AgilityMutliplier;
            avatar._speed *= SpeedMutliplier;
            avatar._vitality *= VitalityMutliplier;
            // Don't think this will work?
            avatar._massTotal *= TotalMassMultiplier;
#endif
        }
        public void OnDisable() {
            if (!_isSetup)
                return;
#if !UNITY_EDITOR
            var remapHeptaRig = RigManager.remapHeptaRig;
            var avatar = RigManager.avatar;
            remapHeptaRig.jumpVelocity /= JumpVelocityMutliplier;
            avatar._strengthUpper /= StrengthUpperMutliplier;
            avatar._strengthLower /= StrengthLowerMutliplier;
            avatar._agility /= AgilityMutliplier;
            avatar._speed /= SpeedMutliplier;
            avatar._vitality /= VitalityMutliplier;
            // Don't think this will work?
            avatar._massTotal /= TotalMassMultiplier;
#endif
        }
    }
}
