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

    Renderer _renderer;
    MaterialPropertyBlock _mpb;
    void Awake() {
        _renderer = GetComponent<Renderer>();
        _mpb = GetComponent<MaterialPropertyBlock>();
    }

    private void Update() {
        transform.position = new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z);
        
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetTexture("_GlobalEffectRT", rt);
        _mpb.SetFloat("_OrthographicCamSize", orthoCam.orthographicSize);
        _mpb.SetVector("_Position", transform.position);
        _renderer.SetPropertyBlock(_mpb);
    }


}