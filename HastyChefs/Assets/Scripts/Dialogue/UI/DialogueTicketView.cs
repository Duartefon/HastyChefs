using UnityEngine;
using PrimeTween;
using TMPro;

namespace Dialogue {

    [RequireComponent(typeof(CanvasGroup))]

    public class DialogueTicketView : MonoBehaviour {
        [SerializeField] private RectTransform ticket;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text ticketNumberLabel;
        [SerializeField] private DialogueTypewriter typewriter;
        [SerializeField] private RectTransform continueHint;
        [SerializeField] private string ticketNumberFormat = "#{0:000}";
        [SerializeField] private float maxTilt = 3.5f;
        [SerializeField] private float dropDistance = 420f;
        [SerializeField] private float openDuration = 0.5f;
        [SerializeField] private float closeDuration = 0.3f;
        [SerializeField] private float hintBounce = 6f;

        public DialogueTypewriter Typewriter => typewriter;

        private CanvasGroup canvasGroup;
        private Vector2 restingPosition;
        private float tilt;
        private Sequence motion;
        private Tween feed;
        private Tween hint;
        private Vector2 hintRestingPosition;

        private void Awake() {
            canvasGroup = GetComponent<CanvasGroup>();
            restingPosition = ticket.anchoredPosition;
            if (continueHint != null) hintRestingPosition = continueHint.anchoredPosition;

            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            ticket.gameObject.SetActive(false);
        }

        public void Open(string npcName, int ticketNumber, Color inkColor) {
            nameLabel.text = npcName;
            nameLabel.color = inkColor;
            if (ticketNumberLabel != null)
                ticketNumberLabel.text = string.Format(ticketNumberFormat, ticketNumber);

            StopAll();
            ticket.gameObject.SetActive(true);
            SetHintVisible(false);

            tilt = Random.Range(-maxTilt, maxTilt);
            Vector2 above = restingPosition + Vector2.up * dropDistance;

            motion = Sequence.Create()
                .Group(Tween.Alpha(canvasGroup, 0f, 1f, openDuration * 0.4f))
                .Group(Tween.UIAnchoredPosition(ticket, above, restingPosition, openDuration, Ease.OutBack))
                .Group(Tween.LocalEulerAngles(ticket, new Vector3(0f, 0f, -tilt * 4f), new Vector3(0f, 0f, tilt),
                    openDuration * 1.4f, Ease.OutElastic));
        }

        public void ShowLine(ParsedLine line, float charactersPerSecond) {
            SetHintVisible(false);

            if (!motion.isAlive) {
                feed.Stop();
                ticket.localScale = Vector3.one;
                feed = Tween.PunchScale(ticket, new Vector3(0.015f, -0.035f, 0f), 0.22f, frequency: 6);
            }

            typewriter.Play(line, charactersPerSecond);
        }

        public void ShowContinueHint() => SetHintVisible(true);

        public void Close() {
            if (!ticket.gameObject.activeSelf) return;

            StopAll();
            SetHintVisible(false);

            Vector2 above = restingPosition + Vector2.up * dropDistance;
            motion = Sequence.Create()
                .Group(Tween.UIAnchoredPosition(ticket, ticket.anchoredPosition, above, closeDuration, Ease.InBack))
                .Group(Tween.LocalEulerAngles(ticket, new Vector3(0f, 0f, tilt), new Vector3(0f, 0f, tilt * -5f),
                    closeDuration, Ease.InQuad))
                .Group(Tween.Alpha(canvasGroup, canvasGroup.alpha, 0f, closeDuration, Ease.InQuad))
                .ChainCallback(() => ticket.gameObject.SetActive(false));
        }

        private void SetHintVisible(bool visible) {
            if (continueHint == null) return;

            hint.Stop();
            continueHint.anchoredPosition = hintRestingPosition;
            continueHint.gameObject.SetActive(visible);

            if (visible)
                hint = Tween.UIAnchoredPositionY(continueHint, hintRestingPosition.y, hintRestingPosition.y - hintBounce,
                    0.35f, Ease.InOutSine, cycles: -1, cycleMode: CycleMode.Yoyo);
        }

        private void StopAll() {
            motion.Stop();
            feed.Stop();
            ticket.localScale = Vector3.one;
        }

        private void OnDisable() {
            StopAll();
            hint.Stop();
        }
    }
}

