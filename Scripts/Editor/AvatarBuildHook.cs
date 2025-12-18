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
                Debug.LogError($"Multiple d4rkAvatarOptimizer components found on avatar {avatarGameObject.name}. Remove duplicates before uploading.");
                return false;
            }
            var optimizer = optimizers.Length == 1 ? optimizers[0] : null;
            if (optimizer == null && AvatarOptimizerSettings.DoOptimizeWithDefaultSettingsWhenNoComponent)
            {
                optimizer = avatarGameObject.AddComponent<d4rkAvatarOptimizer>();
                AvatarOptimizerSettings.ApplyDefaults(optimizer);
                optimizer.ApplyAutoSettings();
                optimizer.ApplyOnUpload = true;
            }
            if (optimizer == null || !optimizer.ApplyOnUpload)
            {
                return;
            }
            try
            {
                if (Application.isPlaying)
                {
                    if (!AvatarOptimizerSettings.DoOptimizeInPlayMode)
                    {
                        return;
                    }
                    else if (didRunInPlayMode)
                    {
                        Debug.LogWarning($"Only one avatar can be optimized per play mode session. Skipping optimization of {avatarGameObject.name}");
                        return;
                    }
                }
                didRunInPlayMode = Application.isPlaying;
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