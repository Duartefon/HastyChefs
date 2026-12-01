using UnityEngine;
using System;
using PurrNet;
using UnityEngine.InputSystem;

namespace Dialogue {
    
    public class DialogueRunner : NetworkBehaviour {

        public static DialogueRunner Local { 
            get; private set; 
        }
        [SerializeField] private DialogueTicketView view;
        [SerializeField] private AudioSource voiceSource;
        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private float walkAwayDistance = 4f;
        public event Action<bool> TalkingChanged;
        public bool IsTalking => talking;
        private static int ticketCounter;
        private Downed downed;
        private bool talking;
        private NpcDialogue currentNpc;
        private DialogueConversation conversation;
        private int lineIndex;
        private int lettersSinceBlip;
        private int openedOnFrame;

        private void Awake() {
            downed = GetComponent<Downed>();
            enabled = false;
        }

        protected override void OnSpawned() {
            base.OnSpawned();
            if (!isOwner) return;

            if (view == null) {
                return;
            }

            Local = this;
            view.Typewriter.CharacterRevealed += OnCharacterRevealed;
            view.Typewriter.Finished += view.ShowContinueHint;
            if (advanceAction != null) advanceAction.action.Enable();

            enabled = true;
        }

        protected override void OnDespawned() {
            base.OnDespawned();
            if (!isOwner) return;

            EndConversation();
            if (view != null) {
                view.Typewriter.CharacterRevealed -= OnCharacterRevealed;
                view.Typewriter.Finished -= view.ShowContinueHint;
            }

            if (Local == this) Local = null;
        }

        public void StartConversation(NpcDialogue npc) {
            if (npc == null || npc.Data == null || IsTalking) return;

            var next = npc.NextConversation();
            if (next == null || next.lines.Count == 0) return;

            talking = true;
            currentNpc = npc;
            conversation = next;
            lineIndex = 0;
            openedOnFrame = Time.frameCount;

            ticketCounter++;
            view.Open(npc.Data.NpcName, ticketCounter, npc.Data.InkColor);
            ShowCurrentLine();

            TalkingChanged?.Invoke(true);
        }

        public void EndConversation() {
            if (!IsTalking) return;

            talking = false;
            currentNpc = null;
            conversation = null;
            view.Close();

            TalkingChanged?.Invoke(false);
        }

        private void Update() {
            if (!IsTalking) return;

            if (ShouldWalkOff()) {
                EndConversation();
                return;
            }

            if (Time.frameCount == openedOnFrame) return;

            if (advanceAction != null && advanceAction.action.WasPressedThisFrame())
                Advance();
        }

        private void Advance() {
            if (view.Typewriter.IsTyping) {
                view.Typewriter.Finish();
                return;
            }

            lineIndex++;
            if (lineIndex < conversation.lines.Count)
                ShowCurrentLine();
            else
                EndConversation();
        }

        private void ShowCurrentLine() {
            lettersSinceBlip = currentNpc.Data.BlipEveryLetters - 1;
            var parsed = DialogueLineParser.Parse(conversation.lines[lineIndex]);
            view.ShowLine(parsed, currentNpc.Data.CharactersPerSecond);
        }

        private bool ShouldWalkOff() {
            if (currentNpc == null) return true;
            if (downed != null && downed.IsDowned) return true;

            float distance = Vector3.Distance(transform.position, currentNpc.transform.position);
            return distance > walkAwayDistance;
        }

        private void OnCharacterRevealed(char character, int index) {
            if (!IsTalking || !char.IsLetterOrDigit(character)) return;

            var data = currentNpc.Data;
            lettersSinceBlip++;
            if (lettersSinceBlip < data.BlipEveryLetters) return;
            lettersSinceBlip = 0;

            currentNpc.OnVoiceBlip();

            var blips = data.VoiceBlips;
            if (voiceSource == null || blips == null || blips.Length == 0) return;

            var clip = blips[UnityEngine.Random.Range(0, blips.Length)];
            if (clip == null) return;

            voiceSource.pitch = UnityEngine.Random.Range(data.PitchRange.x, data.PitchRange.y);
            voiceSource.PlayOneShot(clip, data.BlipVolume);
        }
    }
}

