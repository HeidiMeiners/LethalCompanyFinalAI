using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 3f;

    void Start()
    {
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("enemigo");
            Global.enemy++;
            if (Global.enemy == 10)
            {
                Destroy(collision.gameObject);
            }
        }
        if (collision.gameObject.CompareTag("Enemy1"))
        {
            Debug.Log("enemigo1");
            Global.enemy1 ++;
            if (Global.enemy1 == 10)
            {
                Destroy(collision.gameObject);
            }
        }
        if (collision.gameObject.CompareTag("Enemy2"))
        {
            Debug.Log("enemigo2");
            Global.enemy2++;
            if (Global.enemy2 == 10)
            {
                Destroy(collision.gameObject);
            }
        }
        if (collision.gameObject.CompareTag("Enemy3"))
        {
            Debug.Log("enemigo3");
            Global.enemy3++;
            if (Global.enemy3 == 10)
            {
                Destroy(collision.gameObject);
            }
        }
        if (collision.gameObject.CompareTag("Enemy4"))
        {
            Debug.Log("enemigo4");
            Global.enemy4++;
            if (Global.enemy4 == 10)
            {
                Destroy(collision.gameObject);
            }
        }
        Destroy(gameObject);
    }
}