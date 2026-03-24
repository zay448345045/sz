using UnityEngine;
using UnityEngine.Rendering;

namespace Extensions
{
    [UnityEngine.Scripting.Preserve]
    public class NOSplash
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        private static void BeforeSplashScreen()
        {
            if (Application.HasProLicense()) return;

            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                Application.focusChanged += OnFocusChanged;
            }
            else
            {
                System.Threading.Tasks.Task.Run(AsyncSkip);
            }
        }

        private static void OnFocusChanged(bool is_focus_changed)
        {
            Application.focusChanged -= OnFocusChanged;
            SplashScreen.Stop(SplashScreen.StopBehavior.StopImmediate);
        }

        private static void AsyncSkip()
        {
            SplashScreen.Stop(SplashScreen.StopBehavior.StopImmediate);
        }

    }
}
