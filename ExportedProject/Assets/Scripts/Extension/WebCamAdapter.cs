using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.Events;

public class WebCamAdapter : MonoBehaviour
{
    private static WebCamAdapter _instance;

    public static WebCamAdapter GetInstance()
    {
        if (_instance == null)
            new GameObject("WebCamAdapter").AddComponent<WebCamAdapter>();
        return _instance;
    }

    private List<WebCamAdapterTexture> _registeredTextures = new List<WebCamAdapterTexture>();

    public void Register(WebCamAdapterTexture texture)
    {
        _registeredTextures.Add(texture);
    }
    
    public void Unregister(WebCamAdapterTexture texture)
    {
        _registeredTextures.Remove(texture);
    }

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(this);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(this);
    }

    private void Update()
    {
        foreach (var texture in _registeredTextures)
        {
            texture.Update();
        }
    }

    private void FixedUpdate()
    {
        foreach (var texture in _registeredTextures)
        {
            texture.FixedUpdate();
        }
    }
}