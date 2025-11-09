using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetInteractiveShaderEffects : MonoBehaviour {
    [SerializeField]
    RenderTexture rt;
    [SerializeField]
    Transform target;
    [SerializeField]
    Camera orthoCam;

    [SerializeField]
    Material waterMaterial;
    void Awake() {
    }

    private void Update() {
        transform.position = new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z);
        
        waterMaterial.SetVector("_Position", transform.position);
        waterMaterial.SetTexture("GlobalEffectRT", rt);
        waterMaterial.SetFloat("_OrthographicCamSize", orthoCam.orthographicSize);
    }


}