using UnityEngine;
using UnityEngine.Events;

public class MapStructure : MonoBehaviour
{
    public float Priority => priority;

    [SerializeField] private Collider boundingBox;
    [SerializeField] private GameObject model;
    [SerializeField] private float priority;

    [SerializeField] private UnityEvent OnStructureLoadedEvent;
    [SerializeField] private UnityEvent OnStructureUnloadedEvent;

    private bool isLoaded;

    private void Start()
    {
        if (boundingBox == null) return;
        RaycastHit[] hits = Physics.BoxCastAll(boundingBox.bounds.center, boundingBox.bounds.extents, Vector3.down, Quaternion.identity, 0f);
        foreach (var hit in hits)
        {
            if (hit.collider.TryGetComponent(out MapStructure otherStructure) && otherStructure != this)
            {
                if (otherStructure.Priority > this.Priority)
                {
                    Destroy(this.gameObject);
                }
                else if (otherStructure.Priority < this.Priority)
                {
                    Destroy(otherStructure.gameObject);
                }
                else
                {
                    continue;
                }
            }
        }
    }

    private void Update()
    {
        bool isChunkLoaded = MapGenerator.Instance.IsChunkLoaded(transform.position);
        if (isChunkLoaded && !isLoaded)
        {
            isLoaded = true;
            if (model != null) model.SetActive(true); 
            OnStructureLoadedEvent?.Invoke();
        }
        else if (!isChunkLoaded && isLoaded)
        {
            isLoaded = false;
            if (model != null) model.SetActive(false); 
            OnStructureUnloadedEvent?.Invoke();
        }
    }
}