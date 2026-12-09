using UnityEngine;
using System.Collections;
public class SnowballController : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float rotationSpeed = 180f;
    public float horizontalSpeed = 4f;
    public float boostAmount = 2f;
    public float maxSpeed = 20f;
    private float originalSpeed;
    private Coroutine boostCoroutine;
    public float minX = -3f;
    public float maxX = 3f;
    void Start()
    {
        originalSpeed = forwardSpeed;
    }

    void Update()
    {
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime, Space.World);
        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * horizontalSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime, Space.World);
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }
    
    public void SpeedUp()
    {
        forwardSpeed = Mathf.Min(forwardSpeed + boostAmount, maxSpeed);
        if (boostCoroutine != null)
        {
            StopCoroutine(boostCoroutine);
        }
        
        boostCoroutine = StartCoroutine(SpeedBoost());
    }
    private IEnumerator SpeedBoost()
    {
        yield return new WaitForSeconds(2f);
        forwardSpeed = originalSpeed;
        boostCoroutine = null;
    }

}
