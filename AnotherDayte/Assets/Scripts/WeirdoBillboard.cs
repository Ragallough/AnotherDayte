using UnityEngine;

public class WeirdoBillboard : MonoBehaviour
{

    private Transform cameraTransform;
    private Transform startTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startTransform = gameObject.transform;
        cameraTransform = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(cameraTransform);
        transform.rotation = Quaternion.Euler(startTransform.rotation.x,transform.rotation.eulerAngles.y,startTransform.rotation.z);
    }
}
