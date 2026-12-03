using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class imageSpawner : MonoBehaviour
{
    private ARTrackedImageManager m_imageManager;
    [SerializeField] private GameObject prefabTierra;
    [SerializeField] private GameObject prefabOtraCosa;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Awake()
    {
        m_imageManager = GetComponent<ARTrackedImageManager>();
    }

    private void OnEnable()
    {
        m_imageManager.trackablesChanged.AddListener(ImageTrackeada);
    }

    private void OnDisable()
    {
        
    }

    void ImageTrackeada(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (ARTrackedImage trackingImage in args.added)
        {
            if (trackingImage.referenceImage.name == "Tierra")
            {
                Instantiate(prefabTierra, trackingImage.transform);
            }
            if (trackingImage.referenceImage.name == "Mercurio")
            {
                Instantiate(prefabOtraCosa, trackingImage.transform);
            }
        }
    }
}
