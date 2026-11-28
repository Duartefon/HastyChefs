using UnityEngine;
using TMPro;

namespace Dialogue {

    public class DialogueTextEffects : MonoBehaviour {

        [SerializeField] private float popDuration = 0.12f;
        [SerializeField] private float popDrop = 6f;
        [SerializeField] private float waveHeight = 5f;
        [SerializeField] private float waveSpeed = 6f;
        [SerializeField] private float waveSpacing = 0.45f;
        [SerializeField] private float shakeStrength = 1.6f;
        [SerializeField] private float shakeRate = 24f;
        [SerializeField] private Color glitchColor = new Color(0.1f, 0.85f, 0.45f);
        [Range(0f, 1f)][SerializeField] private float glitchChance = 0.18f;
        [SerializeField] private float glitchOffset = 7f;
        [SerializeField] private float glitchRate = 11f;

        private TMP_Text text;
        private TextEffect[] effects = System.Array.Empty<TextEffect>();
        private float[] revealTimes = System.Array.Empty<float>();
        private bool hasEffects;
        private float lastRevealTime;

        private void Awake() {
            text = GetComponent<TMP_Text>();
        }

        public void SetLine(ParsedLine line) {
            effects = line.Effects;
            hasEffects = false;

            foreach (TextEffect effect in effects)
                if (effect != TextEffect.None) { hasEffects = true; break; }

            if (revealTimes.Length < effects.Length)
                revealTimes = new float[effects.Length];

            for (int i = 0; i < revealTimes.Length; i++)
                revealTimes[i] = float.MaxValue;
        }

        public void MarkRevealed(int index) {
            if (index >= 0 && index < revealTimes.Length)
                revealTimes[index] = Time.time;
            lastRevealTime = Time.time;
        }

        public void RevealAll() {
            for (int i = 0; i < revealTimes.Length; i++)
                if (revealTimes[i] == float.MaxValue) revealTimes[i] = float.MinValue;
            lastRevealTime = Time.time;
        }

        private void LateUpdate() {
            if (text == null || effects.Length == 0) return;

            float now = Time.time;

            if (!hasEffects && now - lastRevealTime > popDuration + 0.1f) return;

            text.ForceMeshUpdate();
            TMP_TextInfo info = text.textInfo;
            int visibleLimit = Mathf.Min(info.characterCount, text.maxVisibleCharacters);

            for (int i = 0; i < visibleLimit; i++) {
                TMP_CharacterInfo character = info.characterInfo[i];
                if (!character.isVisible) continue;

                TextEffect effect = i < effects.Length ? effects[i] : TextEffect.None;
                float pop = PopProgress(i, now);

                if (effect == TextEffect.None && pop >= 1f) continue;

                int materialIndex = character.materialReferenceIndex;
                int vertexIndex = character.vertexIndex;
                Vector3[] vertices = info.meshInfo[materialIndex].vertices;
                Color32[] colors = info.meshInfo[materialIndex].colors32;

                Vector3 center = (vertices[vertexIndex] + vertices[vertexIndex + 2]) * 0.5f;
                Vector3 offset = new Vector3(0f, (1f - pop) * -popDrop, 0f);
                float scale = BackOut(pop);

                if ((effect & TextEffect.Wave) != 0)
                    offset.y += Mathf.Sin(now * waveSpeed + i * waveSpacing) * waveHeight;

                if ((effect & TextEffect.Shake) != 0) {
                    float step = Mathf.Floor(now * shakeRate);
                    offset.x += (Noise(i, step) - 0.5f) * 2f * shakeStrength;
                    offset.y += (Noise(i + 101, step) - 0.5f) * 2f * shakeStrength;
                }

                if ((effect & TextEffect.Glitch) != 0) {
                    float step = Mathf.Floor(now * glitchRate);
                    if (Noise(i, step) < glitchChance) {
                        offset.x += (Noise(i + 57, step) - 0.5f) * 2f * glitchOffset;
                        Color32 tint = glitchColor;
                        for (int v = 0; v < 4; v++) {
                            tint.a = colors[vertexIndex + v].a;
                            colors[vertexIndex + v] = tint;
                        }
                    }
                }

                for (int v = 0; v < 4; v++)
                    vertices[vertexIndex + v] = center + (vertices[vertexIndex + v] - center) * scale + offset;
            }

            text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
        }

        private float PopProgress(int index, float now) {
            if (index >= revealTimes.Length) return 1f;
            float revealedAt = revealTimes[index];
            if (revealedAt == float.MinValue) return 1f;
            return Mathf.Clamp01((now - revealedAt) / popDuration);
        }

        private static float BackOut(float t) {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float k = t - 1f;
            return 1f + c3 * k * k * k + c1 * k * k;
        }

        private static float Noise(int index, float step) {
            float n = Mathf.Sin(index * 12.9898f + step * 78.233f) * 43758.5453f;
            return n - Mathf.Floor(n);
        }
    }
}
