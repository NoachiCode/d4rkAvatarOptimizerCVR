#if UNITY_EDITOR
using System;
using CVR.CCKEditor.ContentBuilder;
using UnityEngine;
using UnityEditor;

namespace d4rkpl4y3r.AvatarOptimizer
{
    [InitializeOnLoad]
    public class AvatarBuildHook : CCKBuildProcessor
    {
        // Modular Avatar is at -25, we want to be after that. However usually vrcsdk removes IEditorOnly at -1024.
        // MA patches that to happen last so we can only be at -15 if MA is installed otherwise our component will be removed before getting run.
        public override int CallbackOrder => -15;


        static private bool didRunInPlayMode = false;
        [InitializeOnEnterPlayMode]
        static void OnEnterPlaymodeInEditor(EnterPlayModeOptions options)
        {
            didRunInPlayMode = false;
        }

        
        public override void OnPreProcessAvatar(GameObject avatarGameObject)
        {
            var optimizers = avatarGameObject.GetComponentsInChildren<d4rkAvatarOptimizer>(includeInactive: false);
            if (optimizers.Length > 1)
            {
                Debug.LogError($"d4rkAvatarOptimizer skipping avatar {avatarGameObject.name} because multiple optimizer components found on avatar. Remove duplicates before uploading.");
                return;
            }
            var optimizer = optimizers.Length == 1 ? optimizers[0] : null;
            if (optimizer == null && AvatarOptimizerSettings.DoOptimizeWithDefaultSettingsWhenNoComponent)
            {
                optimizer = avatarGameObject.AddComponent<d4rkAvatarOptimizer>();
                AvatarOptimizerSettings.ApplyDefaults(optimizer);
                optimizer.ApplyAutoSettings();
                optimizer.ApplyOnUpload = true;
                Debug.Log($"d4rkAvatarOptimizer added default optimizer component to avatar {avatarGameObject.name} because \"Always Optimize on Upload\" is enabled.");
            }
            if (optimizer == null)
            {
                Debug.Log($"d4rkAvatarOptimizer skipping avatar {avatarGameObject.name} because no optimizer component found.");
                return;
            }
            if (!optimizer.ApplyOnUpload)
            {
                Debug.Log($"d4rkAvatarOptimizer skipping avatar {avatarGameObject.name} because \"Apply On Upload\" is disabled on the optimizer component.");
                return;
            }
            try
            {
                if (Application.isPlaying)
                {
                    if (!AvatarOptimizerSettings.DoOptimizeInPlayMode)
                    {
                        Debug.Log($"d4rkAvatarOptimizer skipping avatar {avatarGameObject.name} because \"Optimize in Play Mode\" is disabled.");
                        return;
                    }
                    else if (didRunInPlayMode)
                    {
                        Debug.LogWarning($"d4rkAvatarOptimizer skipping avatar {avatarGameObject.name} because it has already optimized an avatar in this play session.");
                        return;
                    }
                }
                didRunInPlayMode = Application.isPlaying;
                Debug.Log($"d4rkAvatarOptimizer optimizing avatar {avatarGameObject.name}.");
                optimizer.Optimize();
                return;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                throw;
                return;
            }
        }
    }
}
#endif