using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

[RequireComponent(typeof(ARRaycastManager))]
public class ARPlacementManager : MonoBehaviour
{
    private ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    public GameObject hologramPrefab;

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            GameObject obj = Instantiate(hologramPrefab, hitPose.position, hitPose.rotation);

            Renderer renderer = obj.GetComponent<Renderer>();

            if (ImagePicker.LoadedTexture != null)
            {
                renderer.material.mainTexture = ImagePicker.LoadedTexture;
            }

            // Make image larger
            obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            // Play sound
            AudioSource audio = obj.GetComponent<AudioSource>();
            audio.Play();
        }
    }
}