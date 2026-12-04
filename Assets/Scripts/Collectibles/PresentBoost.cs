using UnityEngine;

public class PresentBoost : MonoBehaviour
{
    private bool collected = false;

    void OnTriggerEnter(Collider other)
    {
        SnowballController snowball = other.GetComponentInParent<SnowballController>();
        if (snowball != null)
        {
            collected = true;
            snowball.SpeedUp();
            SoundManager.Instance.PlayCollect();
            ScoreManager.Instance.AddScore(50);
            Destroy(gameObject);
        }
    }
}
