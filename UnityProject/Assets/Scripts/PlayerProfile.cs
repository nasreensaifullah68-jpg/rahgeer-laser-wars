using UnityEngine;

namespace Rahgeer.LaserWars
{
    public sealed class PlayerProfile : MonoBehaviour
    {
        public string PlayerName = "Player";
        public Texture2D FaceTexture { get; private set; }

        public void SetFaceTexture(Texture2D texture)
        {
            FaceTexture = texture;
        }

        public void ClearFaceTexture()
        {
            if (FaceTexture != null) Destroy(FaceTexture);
            FaceTexture = null;
        }

        // Wire a UI button to this method. Camera permission and a preview/consent
        // screen should be handled by the UI before applying the returned texture.
        public void CaptureSelfie()
        {
            if (WebCamTexture.devices.Length == 0) return;
            var camera = new WebCamTexture();
            camera.Play();
            StartCoroutine(CaptureAfterCameraStarts(camera));
        }

        private System.Collections.IEnumerator CaptureAfterCameraStarts(WebCamTexture camera)
        {
            float timeout = 5f;
            while (camera.width <= 16 && timeout > 0f)
            {
                timeout -= Time.deltaTime;
                yield return null;
            }
            if (camera.width > 16 && camera.height > 16)
            {
                var copy = new Texture2D(camera.width, camera.height, TextureFormat.RGBA32, false);
                copy.SetPixels(camera.GetPixels());
                copy.Apply();
                SetFaceTexture(copy);
            }
            camera.Stop();
            Destroy(camera);
        }
    }
}