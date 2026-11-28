using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;

public class ImagePicker : MonoBehaviour
{
    public static Texture2D LoadedTexture;

    public void PickImage()
    {
        NativeGallery.Permission permission = NativeGallery.GetImageFromGallery((path) =>
        {
            if (path != null)
            {
                byte[] bytes = File.ReadAllBytes(path);
                Texture2D texture = new Texture2D(2, 2);
                texture.LoadImage(bytes);

                LoadedTexture = RemoveBackground(texture);
            }
        }, "Select an image", "image/*");
    }

    Texture2D RemoveBackground(Texture2D original)
    {
        Texture2D newTex = new Texture2D(original.width, original.height);

        Color[] pixels = original.GetPixels();

        for (int i = 0; i < pixels.Length; i++)
        {
            Color c = pixels[i];

            // Simple background removal (white detection)
            if (c.r > 0.9f && c.g > 0.9f && c.b > 0.9f)
                pixels[i].a = 0;
        }

        newTex.SetPixels(pixels);
        newTex.Apply();

        return newTex;
    }
}