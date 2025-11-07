using System.Collections.Generic;
using UnityEngine;

public class RepLauncherHold : MonoBehaviour
{
    public GameObject rocketPrefab;
    public GameObject spawnPosition;
    public float speed = 10f;
    private float initialSpacing = 0f; 
    public float spacing = 0.4f;
    public float timer = 0;
    private bool hasHeld = false;
    public float spawnRate = 0.3f;

    private TargetClickScript targetSystem;
    private List<Repetition> activeRockets = new List<Repetition>();

    void Start()
    {
        targetSystem = FindFirstObjectByType<TargetClickScript>();
        Debug.Log(targetSystem);
        if (targetSystem == null)
            Debug.LogWarning("TargetClickScript não encontrado!");
    }

    void Update()
    {
        // Dispara rocket ao clicar com o botão esquerdo 
        if (Input.GetMouseButton(0))
        {
            if (rocketPrefab == null)
            {
                Debug.LogWarning("checa como ta o prefab");
                return;
            }
            if (spawnPosition == null)
            {
                Debug.LogWarning("checa a position da repetition");
                return;
            }
             

            timer += Time.deltaTime;

            if (timer > spawnRate) {

                Debug.Log(spawnPosition.transform.position);
                hasHeld = true;
                GameObject rocketObj = Instantiate(rocketPrefab, spawnPosition.transform.position + new Vector3(0, -initialSpacing, 1), Quaternion.Euler(0, 0, 0));
      
                initialSpacing -= spacing;
                timer = 0;
            }

            //Repetition rocket = rocketObj.AddComponent<Repetition>();

            //rocket.SetTarget(targetSystem.Target); // passa o alvo atual

            //activeRockets.Add(rocket);
        }
        if (Input.GetMouseButtonUp(0) && hasHeld) 
        {
            GameObject[] rep = GameObject.FindGameObjectsWithTag("Repetition");
            hasHeld = false;
            timer = 0;
            initialSpacing = 0f;
            foreach (GameObject go in rep)
            {
                Repetition rocket = go.AddComponent<Repetition>();

                rocket.SetTarget(targetSystem.Target); // passa o alvo atual

                activeRockets.Add(rocket);
            }
        }

        // Atualiza o alvo de todos os rockets ativos (caso mude)
        foreach (var rocket in activeRockets)
        {
            if (rocket != null)
                rocket.SetTarget(targetSystem.Target);
        }

        // Remove rockets destruídos da lista
        activeRockets.RemoveAll(r => r == null);
    }
}
