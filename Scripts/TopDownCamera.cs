using UnityEngine;
using UnityEngine.InputSystem;

namespace ShonenWorld
{
    /// <summary>
    /// Câmera atrás e acima do herói, olhando ao longo da ponte (rumo ao País da Água), como o mockup
    /// A_topdown_ponte_2 que o dono escolheu (18/11): herói grande no terço de baixo, ~10–15 m de ponte à
    /// frente. Nunca gira com o herói. Duas regulagens prontas (tecla C troca; ?cam=aberta na URL):
    /// "mockup" (perto) e "aberta" (um pouco mais longe). Tudo editável no Inspector.
    /// </summary>
    public class TopDownCamera : MonoBehaviour
    {
        [System.Serializable]
        public struct Preset
        {
            public string name;
            [Tooltip("Inclinação para baixo, em graus (90 = de cima).")] public float pitch;
            [Tooltip("Distância da câmera até o ponto que ela olha (m).")] public float distance;
            [Tooltip("Campo de visão vertical com a tela deitada (paisagem).")] public float fov;
            [Tooltip("Quanto o ponto olhado fica à frente do herói (m): empurra o herói para o terço de baixo.")] public float forwardOffset;
        }

        [SerializeField] Transform target;
        [Tooltip("Direção para onde a câmera olha (90 = leste, ao longo da ponte).")]
        [SerializeField] float yaw = 90f;
        [SerializeField] Preset[] presets =
        {
            new Preset { name = "mockup", pitch = 40f, distance = 9f, fov = 50f, forwardOffset = 2.8f },
            new Preset { name = "aberta", pitch = 45f, distance = 12.5f, fov = 50f, forwardOffset = 3.6f },
        };
        [SerializeField] int presetIndex = 0;
        [Tooltip("Com a tela em pé (celular), abre o campo de visão para caber a largura da ponte.")]
        [SerializeField] float portraitFov = 72f;
        [SerializeField] float followSharpness = 8f;
        [Tooltip("Quanto a câmera se adianta na direção em que o herói anda (metros por m/s).")]
        [SerializeField] float lookAhead = 0.12f;
        [SerializeField] float maxFocusX = 150f;
        [SerializeField] float maxFocusZ = 36f;

        public Preset Current => presets[Mathf.Clamp(presetIndex, 0, presets.Length - 1)];

        Vector3 focus;
        Vector3 lead;
        Vector3 lastPos;
        bool hasLast;
        Camera cam;
        float pitch, distance, fov, forwardOffset; // valores atuais (suavizados na troca de regulagem)

        public void SetTarget(Transform t) => target = t;

        static TopDownCamera instance;
        float shakeAmp, shakeUntil, shakeDur;

        void Awake()
        {
            instance = this;
            cam = GetComponent<Camera>();
            string url = Application.absoluteURL ?? "";
            if (url.Contains("cam=aberta")) presetIndex = 1;
            SnapToPreset();
        }

        void SnapToPreset()
        {
            var p = Current;
            pitch = p.pitch; distance = p.distance; fov = p.fov; forwardOffset = p.forwardOffset;
        }

        /// <summary>Troca entre as regulagens prontas (mockup / aberta).</summary>
        public void NextPreset() => presetIndex = (presetIndex + 1) % presets.Length;

        /// <summary>Tremor de câmera (golpes, quebra de caixa, dash, mini-boss).</summary>
        public static void Shake(float amplitude, float duration)
        {
            if (!instance) return;
            if (Time.unscaledTime < instance.shakeUntil && amplitude < instance.shakeAmp) return;
            instance.shakeAmp = amplitude;
            instance.shakeDur = duration;
            instance.shakeUntil = Time.unscaledTime + duration;
        }

        void Start()
        {
            if (target) focus = DesiredFocus();
            Apply(1f);
        }

        void LateUpdate()
        {
            var k = Keyboard.current;
            if (k != null && k.cKey.wasPressedThisFrame) NextPreset();

            // Suaviza a troca de regulagem.
            var p = Current;
            float s = 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime);
            pitch = Mathf.Lerp(pitch, p.pitch, s);
            distance = Mathf.Lerp(distance, p.distance, s);
            fov = Mathf.Lerp(fov, p.fov, s);
            forwardOffset = Mathf.Lerp(forwardOffset, p.forwardOffset, s);

            if (!target) return;
            Apply(1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        }

        Vector3 Forward => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        Vector3 DesiredFocus()
        {
            Vector3 p = target.position;
            // Movimento real (não a intenção): parado contra o corrimão, a câmera não adianta.
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector3 v = hasLast ? (p - lastPos) / dt : Vector3.zero;
            v.y = 0f;
            v = Vector3.ClampMagnitude(v, 12f); // ignora teletransportes (reinício da run)
            lastPos = p;
            hasLast = true;
            lead = Vector3.Lerp(lead, v * lookAhead, 1f - Mathf.Exp(-3f * Time.deltaTime));
            Vector3 f = p + Forward * forwardOffset + lead;
            return new Vector3(Mathf.Clamp(f.x, -maxFocusX, maxFocusX), p.y, // acompanha a altura (ponte x mar)
                               Mathf.Clamp(f.z, -maxFocusZ, maxFocusZ));
        }

        void Apply(float k)
        {
            if (target) focus = Vector3.Lerp(focus, DesiredFocus(), k);
            if (cam) cam.fieldOfView = cam.aspect < 1f ? portraitFov : fov;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 shake = Vector3.zero;
            if (Time.unscaledTime < shakeUntil)
            {
                float fade = (shakeUntil - Time.unscaledTime) / Mathf.Max(0.01f, shakeDur);
                shake = Random.insideUnitSphere * shakeAmp * fade;
            }
            transform.SetPositionAndRotation(focus - rot * Vector3.forward * distance + shake, rot);
        }
    }
}
