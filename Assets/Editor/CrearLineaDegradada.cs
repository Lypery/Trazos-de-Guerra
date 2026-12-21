//Archivo para crear la linea degradada de la hoja del título
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class CrearLineaDegradada
{
    [MenuItem("Tools/Generar Linea Degradada")]
    public static void Generar()
    {
        int width = 128;
        int height = 2;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);

        for (int x = 0; x < width; x++)
        {
            float alpha = x / (float)(width - 1);
            Color c = new Color(1f, 1f, 1f, alpha);
            for (int y = 0; y < height; y++)
                tex.SetPixel(x, y, c);
        }

        tex.Apply();
        string path = "Assets/Sprites/Linea_Degradada.png";
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
    }
}
#endif