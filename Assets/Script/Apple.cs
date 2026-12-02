using UnityEngine;

public class Apple : MonoBehaviour
{
    public bool isPositive = true;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isPositive)
                AudioManager.instance.PlayGreenApple();
            else
                AudioManager.instance.PlayRedApple();

            GameManager.instance.CollectApple(isPositive);
            Destroy(gameObject);
        }
    }
}