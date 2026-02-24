using UnityEngine;

public class TriggerSpawn : MonoBehaviour
{
    [SerializeField] private GameObject[] targets;

    private void OnTriggerEnter(Collider other)
    {
        foreach (var target in targets)
        {
            target.SetActive(true);
        }
        gameObject.SetActive(false);
    }
}
