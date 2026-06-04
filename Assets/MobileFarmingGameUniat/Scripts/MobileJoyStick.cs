using UnityEngine;

public class MobileJoyStick : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private RectTransform joyStickOutLine;
    [SerializeField] private RectTransform joyStickKnob;

    [Header("Settings")]
    [SerializeField] private float moveFactor;
    private bool canControl;
    private Vector3 clickedPosition;
    private Vector3 move;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HideJoyStick();
    }

    // Update is called once per frame
    void Update()
    {
        if (canControl)
        {
            ControlJoyStick();
        }
    }

    public void ClickOnJoyStickZoneCallBack()
    {
        clickedPosition = Input.mousePosition; // Posicion del click
        joyStickOutLine.position = clickedPosition; // Posicion del joystick
        ShowJoyStick();
    }

    private void ShowJoyStick()
    {
        joyStickOutLine.gameObject.SetActive(true);
        canControl = true;
    }

    private void HideJoyStick()
    {
        joyStickOutLine.gameObject.SetActive(false);
        canControl = false;
        move = Vector3.zero;
    }

    private void ControlJoyStick()
    {
        Vector3 currentPosition = Input.mousePosition;
        Vector3 direction = currentPosition - clickedPosition;

        float canvasScale = GetComponentInParent<Canvas>().GetComponent<RectTransform>().localScale.x;
        float moveMagnitude = direction.magnitude * moveFactor * canvasScale; // Magnitud del movimiento
        float absoluteWidth = joyStickOutLine.rect.width / 2; // Ancho absoluto del joystick
        float realWidth = absoluteWidth * canvasScale;

        moveMagnitude = Mathf.Min(moveMagnitude, realWidth);
        move = direction.normalized * moveMagnitude;
        Vector3 targetPosition = clickedPosition + move;


        // joyStickKnob.position = clickedPosition + direction;
        joyStickKnob.position = targetPosition;

        if (Input.GetMouseButtonUp(0))
        {
            HideJoyStick();
        }
    }

    public Vector3 GetMoveVector()
    {
        float canvasScale = GetComponentInParent<Canvas>().GetComponent<RectTransform>().localScale.x;
        return move / canvasScale;
    }
}
