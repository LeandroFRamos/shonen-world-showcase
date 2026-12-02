using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace ShonenWorld
{
    /// <summary>
    /// Joystick virtual "flutuante": o polegar toca em qualquer ponto da metade esquerda da tela
    /// e arrasta. Só aparece em aparelhos com toque (celular/tablet).
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] RectTransform baseRing;
        [SerializeField] RectTransform knob;
        [SerializeField] float radius = 110f;

        RectTransform area;
        Vector2 origin;
        Vector2 restPosition;

        void Awake()
        {
            area = (RectTransform)transform;
            bool touch = Application.isMobilePlatform || Touchscreen.current != null;
            if (!touch) { gameObject.SetActive(false); return; }
            restPosition = baseRing.anchoredPosition;
            SetVisualAlpha(0.35f);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out origin)) return;
            baseRing.localPosition = origin;
            knob.localPosition = origin;
            SetVisualAlpha(0.8f);
            OnDrag(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out var local)) return;
            Vector2 delta = Vector2.ClampMagnitude(local - origin, radius);
            knob.localPosition = origin + delta;
            if (PlayerController.Instance) PlayerController.Instance.ExternalInput = delta / radius;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (PlayerController.Instance) PlayerController.Instance.ExternalInput = Vector2.zero;
            baseRing.anchoredPosition = restPosition;
            knob.anchoredPosition = restPosition;
            SetVisualAlpha(0.35f);
        }

        void SetVisualAlpha(float a)
        {
            foreach (var g in new[] { baseRing.GetComponent<UnityEngine.UI.Graphic>(), knob.GetComponent<UnityEngine.UI.Graphic>() })
                if (g) { var c = g.color; c.a = a; g.color = c; }
        }
    }
}
