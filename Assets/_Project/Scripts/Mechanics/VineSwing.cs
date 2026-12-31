using UnityEngine;
using TropicalMonkey.Player;

namespace TropicalMonkey.Mechanics
{
    /// <summary>
    /// Liana colgante con balanceo pendular suave.
    /// El mono se agarra al tocar el extremo y salta con impulso al pulsar A / Espacio.
    /// </summary>
    public class VineSwing : MonoBehaviour
    {
        [Header("Balanceo Pendular")]
        [SerializeField] private float maxSwingAngle = 32f;
        [SerializeField] private float swingSpeed = 2.1f;
        [SerializeField] private Transform grabHandle;

        private void Update()
        {
            float angle = Mathf.Sin(Time.time * swingSpeed) * maxSwingAngle;
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void TryGrab(Collider other)
        {
            MonkeyController monkey = other.GetComponent<MonkeyController>();
            if (monkey != null && monkey.CanGrabVine && grabHandle != null)
            {
                monkey.AttachToVine(grabHandle);
            }
        }

        public void SetGrabHandle(Transform handle)
        {
            grabHandle = handle;
        }
    }

    /// <summary>
    /// Detector de agarre en el extremo inferior de la liana.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class VineGrabTrigger : MonoBehaviour
    {
        [SerializeField] private VineSwing parentVine;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            if (parentVine == null) parentVine = GetComponentInParent<VineSwing>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (parentVine != null)
            {
                parentVine.TryGrab(other);
            }
        }
    }
}
