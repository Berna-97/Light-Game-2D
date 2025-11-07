using UnityEngine;

public class Repetition : MonoBehaviour
{
    [HideInInspector] public GameObject target;
    public float speed = 10f;
    public float explodeDistance = 0.5f;
    public float damage = 1f;

    private EnemyMoveScript enemyScript;

    public void Start()
    {
        target = GameObject.Find("Target");
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;

        if (target != null)
        {
            enemyScript = target.GetComponent<EnemyMoveScript>();
        }
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            Debug.LogWarning("Olha o target diz a repetition");
            return;
        }
        
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.transform.position,
            speed * Time.deltaTime
        );

        // Faz o rocket olhar para o alvo
        Vector3 dir = target.transform.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);

        // Destroi ao chegar perto
        if (Vector3.Distance(transform.position, target.transform.position) < explodeDistance)
        {
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}


