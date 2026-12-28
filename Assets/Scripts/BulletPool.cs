using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance { get; private set; }

    public GameObject bulletPrefab;
    public int poolSize = 20;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();

    private void Awake()
    {
        Instance = this;
        if (bulletPrefab == null)
        {
            bulletPrefab = CreateDefaultProjectilePrefab();
        }

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(bulletPrefab, transform);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetBullet()
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }

        GameObject created = Instantiate(bulletPrefab, transform);
        created.SetActive(true);
        return created;
    }

    public void ReturnBullet(GameObject obj)
    {
        if (obj == null) return;
        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    private GameObject CreateDefaultProjectilePrefab()
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "PooledEnergyOrb";
        sphere.transform.localScale = Vector3.one * 0.35f;
        SphereCollider col = sphere.GetComponent<SphereCollider>();
        col.isTrigger = true;

        Renderer rend = sphere.GetComponent<Renderer>();
        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material mat = new Material(sh) { color = new Color(1f, 0.35f, 0.1f) };
        rend.material = mat;

        sphere.AddComponent<PooledProjectile>();
        sphere.SetActive(false);
        return sphere;
    }
}

public class PooledProjectile : MonoBehaviour
{
    public float speed = 9f;
    public int damage = 15;
    public float maxLifetime = 3f;

    private Vector3 moveDir;
    private float spawnTime;

    public void Launch(Vector3 origin, Vector3 direction, int dmg)
    {
        transform.position = origin;
        moveDir = direction.normalized;
        damage = dmg;
        spawnTime = Time.time;
    }

    private void Update()
    {
        transform.position += moveDir * (speed * Time.deltaTime);
        if (Time.time - spawnTime >= maxLifetime)
        {
            if (BulletPool.Instance != null) BulletPool.Instance.ReturnBullet(gameObject);
            else gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy")) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage(damage);
        }

        if (!other.isTrigger)
        {
            if (BulletPool.Instance != null) BulletPool.Instance.ReturnBullet(gameObject);
            else gameObject.SetActive(false);
        }
    }
}
