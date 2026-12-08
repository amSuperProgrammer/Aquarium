using UnityEngine;

public class Pickupable : MonoBehaviour, IInteractable
{
    public static Pickupable CurrentlyHeld { get; private set; }

    public string InteractionText => "Поднять";

    [SerializeField] LayerMask placementLayer;
    [SerializeField] float placementRange = 2f;

    [Tooltip("Поворот для исправления экспорта из Blender (обычно -90 по X)")]
    [SerializeField] Vector3 rotationOffset = new Vector3(-90, 0, 0);

    private Transform holdPoint;
    private Transform playerCamera;
    private Rigidbody rb;
    private Collider col;

    public bool IsHeld { get; private set; } = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            playerCamera = mainCam.transform;
            holdPoint = playerCamera.Find("HoldPoint");
        }
    }

    void Update()
    {
        if (!IsHeld) return;

        // Призрачная подсветка места установки + удержание предмета перед камерой
        if (TryGetPlacement(out Vector3 pos, out Quaternion rot))
        {
            transform.position = pos;
            transform.rotation = rot;
        }
        else
        {
            transform.position = holdPoint.position;
            transform.rotation = holdPoint.rotation * Quaternion.Euler(rotationOffset);
        }
    }

    public void Interact()
    {
        // Подбором занимается только Interactor, поэтому гонки за кадр ввода больше нет
        if (!IsHeld && CurrentlyHeld == null)
        {
            Pickup();
        }
    }

    /// <summary>Вызывается Interactor'ом при нажатии E, пока предмет в руках.</summary>
    public void PlaceDown()
    {
        if (!IsHeld) return;

        IsHeld = false;
        CurrentlyHeld = null;
        transform.SetParent(null);

        if (TryGetPlacement(out Vector3 pos, out Quaternion rot))
        {
            transform.position = pos;
            transform.rotation = rot;
        }

        rb.isKinematic = false;
        col.enabled = true;
    }

    void Pickup()
    {
        IsHeld = true;
        CurrentlyHeld = this;

        rb.isKinematic = true;
        col.enabled = false;
        transform.SetParent(holdPoint);
    }

    bool TryGetPlacement(out Vector3 position, out Quaternion rotation)
    {
        position = default;
        rotation = default;

        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, placementRange, placementLayer))
        {
            return false;
        }

        position = hit.point;
        rotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * Quaternion.Euler(rotationOffset);
        return true;
    }
}
