using UnityEngine;
using System;
using TMPro;

namespace Dialogue {

    [RequireComponent(typeof(TMP_Text))]
    public class DialogueTypewriter : MonoBehaviour {
        [SerializeField] private DialogueTextEffects effects;
        [SerializeField] private float sentencePause = 0.3f;
        [SerializeField] private float commaPause = 0.12f;
        [SerializeField] private float ellipsisDotPause = 0.18f;

        public event Action<char, int> CharacterRevealed;
        public event Action Finished;
        public bool IsTyping { 
            get; private set; 
        }

        private TMP_Text text;
        private ParsedLine line;
        private float secondsPerCharacter;
        private float timer;
        private int revealed;
        private int total;

        private void Awake() {
            text = GetComponent<TMP_Text>();
            if (effects == null) effects = GetComponent<DialogueTextEffects>();
        }

        public void Play(ParsedLine parsedLine, float charactersPerSecond) {
            line = parsedLine;
            secondsPerCharacter = 1f / Mathf.Max(1f, charactersPerSecond);

            text.maxVisibleCharacters = 0;
            text.SetText(line.Text);
            text.ForceMeshUpdate();
            if (effects != null) effects.SetLine(line);

            total = text.textInfo.characterCount;
            revealed = 0;
            timer = line.PauseAfter(0);
            IsTyping = total > 0;

            if (!IsTyping) Finished?.Invoke();
        }

        public void Finish() {
            if (!IsTyping) return;

            revealed = total;
            text.maxVisibleCharacters = total;
            if (effects != null) effects.RevealAll();

            IsTyping = false;
            Finished?.Invoke();
        }

        private void Update() {
            if (!IsTyping) return;

            timer -= Time.deltaTime;
            while (IsTyping && timer <= 0f)
                RevealNext();
        }

        private void RevealNext() {
            int index = revealed;
            revealed++;
            text.maxVisibleCharacters = revealed;
            if (effects != null) effects.MarkRevealed(index);

            char current = text.textInfo.characterInfo[index].character;
            CharacterRevealed?.Invoke(current, index);

            if (revealed >= total)
            {
                IsTyping = false;
                Finished?.Invoke();
                return;
            }

            char next = text.textInfo.characterInfo[revealed].character;
            timer += secondsPerCharacter + PunctuationPause(current, next) + line.PauseAfter(revealed);
        }

        private float PunctuationPause(char current, char next) {
            bool nextIsGap = char.IsWhiteSpace(next);

            switch (current) {
                case '.':
                    if (next == '.') return ellipsisDotPause;
                    return nextIsGap ? sentencePause : 0f;
                case '!':
                case '?':
                case '…':
                    return nextIsGap ? sentencePause : 0f;
                case ',':
                case ';':
                case ':':
                    return nextIsGap ? commaPause : 0f;
                default:
                    return 0f;
            }
        }
    }
}
