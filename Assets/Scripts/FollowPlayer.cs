
using UnityEngine;
using UnityEngine.InputSystem;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] GameObject cameraReg;
    [SerializeField] GameObject camerFront;

    [SerializeField] private Vector3[] cameraOffset = { new Vector3(0, 7.33f, -13.35f), new Vector3(13.8303413f, 3.09132862f, -0.816539943f) };
    private Vector3[] cameraRotate = { new Vector3(15f, 0f, 0f), new Vector3(1f, -90f, 0f) };
    private int viewOption = 0;
    // public InputAction cameraView;
    public InputAction switchCamera;
    bool _firstCameraActive = true;
    GameObject activeCmaera;
    private void OnEnable()
    {
        cameraReg.gameObject.SetActive(_firstCameraActive);

        camerFront.gameObject.SetActive(!_firstCameraActive);
        switchCamera.Enable();
        activeCmaera = cameraReg;
        // cameraView.Enable();
    }

    private void OnDisable()
    {
        switchCamera.Disable();
        //cameraView.Disable();
    }

    private void Update()
    {
        if (switchCamera.WasPressedThisFrame())
        {
            _firstCameraActive = !_firstCameraActive;
            cameraReg.gameObject.SetActive(_firstCameraActive);
            camerFront.gameObject.SetActive(!_firstCameraActive);
            activeCmaera = _firstCameraActive == true ? cameraReg : camerFront;
            viewOption = _firstCameraActive == true ? 0 : 1;
            //Debug.Log(viewOption);
            //activeCmaera.transform.rotation = Quaternion.Euler(cameraRotate[viewOption]);
        }
        // if (cameraView.WasPressedThisFrame())
        // {
        //     if (viewOption == 1) viewOption = 0;
        //     else if (viewOption == 0) viewOption = 1;

        //     activeCamera.transform.rotation = Quaternion.Euler(cameraRotate[viewOption]);
        // }
    }

    private void LateUpdate()
    {
        activeCmaera.transform.position = transform.position + cameraOffset[viewOption];

    }
}