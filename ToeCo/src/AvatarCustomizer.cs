using UnityEngine;
using System.Collections;
using System;

#if UNITY_EDITOR
using SLZ.Marrow;
using UltEvents;
#else
using Il2CppUltEvents;
using MelonLoader;
using Il2CppSLZ.Marrow;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Il2CppInterop.Runtime.Attributes;
#endif

namespace ToeCo {
#if UNITY_EDITOR
[RequireComponent(typeof(UltEvents.UltEvent))]
#else
    [RegisterTypeInIl2Cpp]
#endif
    public class AvatarCustomizer : MonoBehaviour {
#if UNITY_EDITOR
        public static RigManager RigManager => null;

        public float JumpVelocityMutliplier = 1;
        public float StrengthLowerMutliplier = 1;
        public float StrengthUpperMutliplier = 1;
        public float AgilityMutliplier = 1;
        public float SpeedMutliplier = 1;
        public float VitalityMutliplier = 1;
        public float TotalMassMultiplier = 1;

        void OnValidate() {
            LifeCycleEvents lifeCycleEvents = GetComponent<LifeCycleEvents>();
            lifeCycleEvents.AwakeEvent.Clear();
            var ultEvent = lifeCycleEvents.AwakeEvent;
            AddFloatCall(SetJump, JumpVelocityMutliplier, ultEvent);
            AddFloatCall(SetStrengthLow, StrengthLowerMutliplier, ultEvent);
            AddFloatCall(SetStrengthUp, StrengthUpperMutliplier, ultEvent);
            AddFloatCall(SetAgility, AgilityMutliplier, ultEvent);
            AddFloatCall(SetSpeed, SpeedMutliplier, ultEvent);
            AddFloatCall(SetVitality, VitalityMutliplier, ultEvent);
            AddFloatCall(SetMass, TotalMassMultiplier, ultEvent);
        }
        private void AddFloatCall(Action<float> action, float value, UltEvent ultEvent) {
            var call = ultEvent.AddPersistentCall(action);

            call.SetArguments(value);
        }
#else

        public static RigManager RigManager => BoneLib.Player.RigManager;
        // Multipliers (Markiplier hehe)
        public Il2CppValueField<float> JumpVelocityMutliplier = 1;
        public Il2CppValueField<float> StrengthLowerMutliplier = 1;
        public Il2CppValueField<float> StrengthUpperMutliplier = 1;
        public Il2CppValueField<float> AgilityMutliplier = 1;
        public Il2CppValueField<float> SpeedMutliplier = 1;
        public Il2CppValueField<float> VitalityMutliplier = 1;
        public Il2CppValueField<float> TotalMassMultiplier = 1;
#endif
        // check and stuff
        private bool _isSetup = false;

        // Set
        public void SetJump(float a) {
            JumpVelocityMutliplier = a;
        }
        public void SetStrengthLow(float a) {
            StrengthLowerMutliplier = a;
        }
        public void SetStrengthUp(float a) {
            StrengthUpperMutliplier = a;
        }
        public void SetAgility(float a) {
            AgilityMutliplier = a;
        }
        public void SetSpeed(float a) {
            SpeedMutliplier = a;
        }
        public void SetVitality(float a) {
            VitalityMutliplier = a;
        }
        public void SetMass(float a) {
            TotalMassMultiplier = a;
        }

        public IEnumerator OnEnable () {
            yield return new WaitForSeconds(1);
#if !UNITY_EDITOR
            _isSetup = true;
            var remapHeptaRig = RigManager.remapHeptaRig;
            var avatar = RigManager.avatar;
            remapHeptaRig.jumpVelocity *= JumpVelocityMutliplier.Get();
            avatar._strengthUpper *= StrengthUpperMutliplier.Get();
            avatar._strengthLower *= StrengthLowerMutliplier.Get();
            avatar._agility *= AgilityMutliplier.Get();
            avatar._speed *= SpeedMutliplier.Get();
            avatar._vitality *= VitalityMutliplier.Get();
            // Don't think this will work?
            avatar._massTotal *= TotalMassMultiplier.Get();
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
