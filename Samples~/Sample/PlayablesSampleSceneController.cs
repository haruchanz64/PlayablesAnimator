using Playables.Components;
using Playables.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Playables.Samples.SampleScene
{
    /// <summary>
    /// Creates procedural <see cref="AnimationClip"/> assets at runtime and cross-fades between them
    /// through <see cref="CustomAnimController"/> with zero AnimatorController graph required.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(CustomAnimController))]
    public sealed class PlayablesSampleSceneController : MonoBehaviour
    {
        private CustomAnimController _anim;
        private AnimationClip _idleClip;
        private AnimationClip _hopClip;
        private string _activeState = "Idle";

        private void OnEnable()
        {
            ApplyActiveRenderPipelineDefaultMaterial();
        }

        private void Awake()
        {
            ApplyActiveRenderPipelineDefaultMaterial();
            if (!Application.isPlaying) return;
            _anim = GetComponent<CustomAnimController>();

            _idleClip = BuildBobClip("Procedural_Idle", amplitude: 0.15f, duration: 1.6f);
            _hopClip = BuildBobClip("Procedural_Hop", amplitude: 0.9f, duration: 0.6f);
        }

        private void Start()
        {
            if (!Application.isPlaying) return;
            PlayIdle();
        }

        private void OnDestroy()
        {
            if (!Application.isPlaying) return;
            if (_idleClip != null) Destroy(_idleClip);
            if (_hopClip != null) Destroy(_hopClip);
        }

        private void PlayIdle()
        {
            _activeState = "Idle";
            _anim.Play(new AnimPlayRequest
            {
                Clip = _idleClip,
                StateId = "Idle",
                FadeDuration = 0.25f,
                Speed = 1f,
                Layer = 0
            });
        }

        private void PlayHop()
        {
            _activeState = "Hop";
            _anim.Play(new AnimPlayRequest
            {
                Clip = _hopClip,
                StateId = "Hop",
                FadeDuration = 0.12f,
                Speed = 1f,
                Layer = 0,
                RestartIfSame = true
            });
        }

        private static AnimationClip BuildBobClip(string clipName, float amplitude, float duration)
        {
            var clip = new AnimationClip { name = clipName, legacy = false };
            var curveY = new AnimationCurve(
                new Keyframe(0f, 0.5f),
                new Keyframe(duration * 0.5f, 0.5f + amplitude),
                new Keyframe(duration, 0.5f));
            clip.SetCurve(string.Empty, typeof(Transform), "localPosition.y", curveY);
            clip.wrapMode = WrapMode.Loop;
            return clip;
        }

        private void OnGUI()
        {
            if (!Application.isPlaying || _anim == null) return;
            GUILayout.BeginArea(new Rect(16f, 16f, 340f, 135f), "Playables Sample Scene", GUI.skin.window);
            GUILayout.Label($"Active State: {_activeState}");
            GUILayout.Space(6f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Cross-Fade to Idle")) PlayIdle();
            if (GUILayout.Button("Cross-Fade to Hop")) PlayHop();
            GUILayout.EndHorizontal();

            GUILayout.EndArea();
        }

        private static void ApplyActiveRenderPipelineDefaultMaterial()
        {
            var rp = GraphicsSettings.currentRenderPipeline ?? GraphicsSettings.defaultRenderPipeline;
            if (rp == null || rp.defaultMaterial == null) return;
            foreach (var renderer in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (renderer.sharedMaterial == null ||
                    renderer.sharedMaterial.name == "Default-Material" ||
                    renderer.sharedMaterial.shader == null ||
                    renderer.sharedMaterial.shader.name == "Hidden/InternalErrorShader")
                {
                    renderer.sharedMaterial = rp.defaultMaterial;
                }
            }
        }
    }
}
