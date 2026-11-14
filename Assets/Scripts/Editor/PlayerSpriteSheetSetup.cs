using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using InfiniteDungeon.Entities;

namespace InfiniteDungeon.Editor
{
    public static class PlayerSpriteSheetSetup
    {
        [MenuItem("Infinite Dungeon/Thiết Lập Animation 3 Hàng (Player Spritesheet)")]
        public static void SetupPlayerSpritesheetAndAnimator()
        {
            // 1. Cắt Sprite Sheet 128x96 thành 12 frame chuẩn
            SlicePlayerTexture("Assets/Resources/Sprites/player.png");
            SlicePlayerTexture("Assets/Art/Sprites/player.png");

            // 2. Tạo thư mục chứa Animation nếu chưa có
            string animFolder = "Assets/Art/Animations";
            if (!AssetDatabase.IsValidFolder(animFolder))
            {
                AssetDatabase.CreateFolder("Assets/Art", "Animations");
            }

            // 3. Tạo 3 Animation Clips (Idle, Run, Attack)
            var idleClip = CreateAnimationClip("Player_Idle", "Assets/Resources/Sprites/player.png", "player_idle_", 4, 6f, true);
            var runClip = CreateAnimationClip("Player_Run", "Assets/Resources/Sprites/player.png", "player_run_", 4, 10f, true);
            var attackClip = CreateAnimationClip("Player_Attack", "Assets/Resources/Sprites/player.png", "player_attack_", 4, 12f, false);

            // 4. Tạo Animator Controller với State Machine chuẩn
            string controllerPath = $"{animFolder}/Player_Controller.controller";
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // Thêm các tham số điều kiện
            controller.AddParameter("isMoving", AnimatorControllerParameterType.Bool);
            controller.AddParameter("attack", AnimatorControllerParameterType.Trigger);

            var rootStateMachine = controller.layers[0].stateMachine;

            // Tạo các State
            var idleState = rootStateMachine.AddState("Idle");
            idleState.motion = idleClip;
            rootStateMachine.defaultState = idleState;

            var runState = rootStateMachine.AddState("Run");
            runState.motion = runClip;

            var attackState = rootStateMachine.AddState("Attack");
            attackState.motion = attackClip;

            // Transition: Idle -> Run
            var idleToRun = idleState.AddTransition(runState);
            idleToRun.hasExitTime = false;
            idleToRun.duration = 0f;
            idleToRun.AddCondition(AnimatorConditionMode.If, 0, "isMoving");

            // Transition: Run -> Idle
            var runToIdle = runState.AddTransition(idleState);
            runToIdle.hasExitTime = false;
            runToIdle.duration = 0f;
            runToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "isMoving");

            // Transition: AnyState -> Attack
            var anyToAttack = rootStateMachine.AddAnyStateTransition(attackState);
            anyToAttack.hasExitTime = false;
            anyToAttack.duration = 0f;
            anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "attack");

            // Transition: Attack -> Idle
            var attackToIdle = attackState.AddTransition(idleState);
            attackToIdle.hasExitTime = true;
            attackToIdle.exitTime = 1f;
            attackToIdle.duration = 0f;

            AssetDatabase.SaveAssets();

            // 5. Gắn Animator vào Player trong Scene Hierarchy nếu đang mở
            var player = Object.FindObjectOfType<PlayerController2D>();
            if (player != null)
            {
                var anim = player.GetComponent<Animator>() ?? player.gameObject.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                EditorUtility.SetDirty(player.gameObject);
            }

            // Gắn vào Player Prefab nếu có
            string prefabPath = "Assets/Prefabs/Player.prefab";
            if (File.Exists(prefabPath))
            {
                var prefab = PrefabUtility.LoadPrefabContents(prefabPath);
                if (prefab != null)
                {
                    var anim = prefab.GetComponent<Animator>() ?? prefab.AddComponent<Animator>();
                    anim.runtimeAnimatorController = controller;
                    PrefabUtility.SaveAsPrefabAsset(prefab, prefabPath);
                    PrefabUtility.UnloadPrefabContents(prefab);
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("<color=#55FF77><b>[PlayerSpriteSheetSetup]</b> Đã cắt 12 frame Sprite, tạo 3 Animation Clip và Animator Controller thành công 100%!</color>");
        }

        private static void SlicePlayerTexture(string path)
        {
            if (!File.Exists(path)) return;

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;

            importer.isReadable = true;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.filterMode = FilterMode.Point;
            importer.spritePixelsPerUnit = 16f;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            var sheet = new List<SpriteMetaData>();

            // Row 1 (Top trong ảnh = y:64): Idle thở (4 frames)
            for (int i = 0; i < 4; i++)
            {
                sheet.Add(new SpriteMetaData
                {
                    name = $"player_idle_{i}",
                    rect = new Rect(i * 32, 64, 32, 32),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                });
            }

            // Row 2 (Middle trong ảnh = y:32): Di chuyển (4 frames)
            for (int i = 0; i < 4; i++)
            {
                sheet.Add(new SpriteMetaData
                {
                    name = $"player_run_{i}",
                    rect = new Rect(i * 32, 32, 32, 32),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                });
            }

            // Row 3 (Bottom trong ảnh = y:0): Tấn công (4 frames)
            for (int i = 0; i < 4; i++)
            {
                sheet.Add(new SpriteMetaData
                {
                    name = $"player_attack_{i}",
                    rect = new Rect(i * 32, 0, 32, 32),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                });
            }

            importer.spritesheet = sheet.ToArray();
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
        }

        private static AnimationClip CreateAnimationClip(string clipName, string texturePath, string prefix, int frameCount, float frameRate, bool loop)
        {
            string clipPath = $"Assets/Art/Animations/{clipName}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, clipPath);
            }

            clip.frameRate = frameRate;

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            // Nạp các sub-sprites
            var allSprites = AssetDatabase.LoadAllAssetsAtPath(texturePath);
            var orderedSprites = new Sprite[frameCount];
            foreach (var asset in allSprites)
            {
                if (asset is Sprite spr && spr.name.StartsWith(prefix))
                {
                    string suffix = spr.name.Substring(prefix.Length);
                    if (int.TryParse(suffix, out int idx) && idx >= 0 && idx < frameCount)
                    {
                        orderedSprites[idx] = spr;
                    }
                }
            }

            // Tạo keyframes
            var keyframes = new ObjectReferenceKeyframe[frameCount];
            for (int i = 0; i < frameCount; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / frameRate,
                    value = orderedSprites[i]
                };
            }

            var binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
            EditorUtility.SetDirty(clip);
            return clip;
        }
    }
}
