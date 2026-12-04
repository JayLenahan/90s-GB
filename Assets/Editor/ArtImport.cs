using UnityEditor;
using UnityEngine;
public class ArtImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.Contains("/Art/"))return;
        var t=(TextureImporter)assetImporter;
        t.textureType=TextureImporterType.Default;
        t.filterMode=FilterMode.Point;t.mipmapEnabled=false;t.alphaIsTransparency=true;
        t.textureCompression=TextureImporterCompression.Uncompressed;t.isReadable=true;t.maxTextureSize=2048;
    }
}
