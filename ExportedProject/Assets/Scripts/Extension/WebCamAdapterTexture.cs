using System;
using Manager;
using UnityEngine;

public sealed class WebCamAdapterTexture : RenderTexture
{
    private WebCamTexture _webCamTexture;
    private Material _adapterMaterial;
    private Texture2D _texture2D;
    private static readonly int TargetRatio = Shader.PropertyToID("_TargetRatio");
    private const string AdapterShaderName = "Hidden/TextureAdapter";
    private float _targetRatio;

    public bool isPlaying => _webCamTexture.isPlaying;
    public bool didUpdateThisFrame => _webCamTexture.didUpdateThisFrame;

    public int updateCount = 0;
    
    public WebCamAdapterTexture(WebCamTexture webCamTexture, CameraParameter param) : this(webCamTexture, param.Width, param.Height)
    {
    }
    
    public WebCamAdapterTexture(WebCamTexture webCamTexture, int width, int height, int depth = 24, RenderTextureFormat format = RenderTextureFormat.Default) : base(width, height, depth, format)
    {
        WebCamAdapter.GetInstance().Register(this);
        _webCamTexture = webCamTexture;
        _adapterMaterial = new Material(Shader.Find(AdapterShaderName));
        _texture2D = new Texture2D(width, height, TextureFormat.RGBA32, false);
    }
    
    public WebCamAdapterTexture(string name, int width, int height, int fps = 30) : base(width, height, 24)
    {
        WebCamAdapter.GetInstance().Register(this);
        _webCamTexture = new WebCamTexture(name);
        _adapterMaterial = new Material(Shader.Find(AdapterShaderName));
        _texture2D = new Texture2D(width, height, TextureFormat.RGBA32, false);
    }
    
    ~WebCamAdapterTexture()
    {
        WebCamAdapter.GetInstance().Unregister(this);
    }
    
    public void Play()
    {
        _webCamTexture.Play();
        updateCount = 5;
    }
    
    public void Pause()
    {
        // _webCamTexture.Pause();
        _webCamTexture.Stop();
        updateCount = 5;
    }
    
    public void Stop()
    {
        _webCamTexture.Stop();
        updateCount = 5;
    }
    
    public Color32[] GetPixels32()
    {
        RenderTexture.active = this;
        _texture2D.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        _texture2D.Apply();
        RenderTexture.active = null;
        return _texture2D.GetPixels32();
    }
    
    public Color32[] GetPixels32(Color32[] colors)
    {
        var pix = GetPixels32();
        if (colors.Length != pix.Length) throw new ArgumentException("colors.Length != pix.Length");
        Array.Copy(pix, colors, colors.Length);
        return colors;
    }

    public void FixedUpdate()
    {
        if (updateCount > 0)
        {
            updateCount--;
            Graphics.Blit(Texture2D.blackTexture, this);
        }
    }
    
    public void Update()
    {
        if (updateCount > 0) return;
        if (_webCamTexture.didUpdateThisFrame)
        {
            _targetRatio = (float)width / height / ((float)_webCamTexture.width / _webCamTexture.height);
            _adapterMaterial.SetFloat(TargetRatio, _targetRatio);
            Graphics.Blit(_webCamTexture, this, _adapterMaterial);
        }
    }
}