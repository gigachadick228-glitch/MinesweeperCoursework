using System;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace MinesweeperCoursework
{
    // Единое место для управления фоновой музыкой и звуковыми эффектами.
    internal static class AudioManager
    {
        private static WindowsMediaPlayer menuPlayer;
        private static WindowsMediaPlayer effectPlayer;
        private static bool musicEnabled = true;

        public static bool IsMusicEnabled
        {
            get { return musicEnabled; }
        }

        private static string GetResourcePath(string fileName)
        {
            return Path.Combine(Application.StartupPath, "Resources", fileName);
        }

        // Музыка запускается один раз и продолжает играть между всеми формами.
        public static void PlayMenuMusic()
        {
            if (!musicEnabled) return;

            try
            {
                string path = GetResourcePath("меню.mp3");
                if (!File.Exists(path)) return;

                if (menuPlayer == null)
                {
                    menuPlayer = new WindowsMediaPlayer();
                    menuPlayer.settings.autoStart = false;
                    menuPlayer.settings.volume = 65;
                    menuPlayer.settings.setMode("loop", true);
                    menuPlayer.uiMode = "invisible";
                }

                if (!string.Equals(menuPlayer.URL, path, StringComparison.OrdinalIgnoreCase))
                    menuPlayer.URL = path;

                // Не перезапускаем уже играющую композицию при переходах между формами.
                if (menuPlayer.playState != WMPPlayState.wmppsPlaying)
                    menuPlayer.controls.play();
            }
            catch
            {
                // Ошибка воспроизведения не должна мешать запуску игры.
            }
        }

        public static void SetMusicEnabled(bool enabled)
        {
            musicEnabled = enabled;

            if (musicEnabled)
            {
                PlayMenuMusic();
            }
            else
            {
                StopMenuMusic();
            }
        }

        public static void StopMenuMusic()
        {
            try
            {
                if (menuPlayer != null)
                    menuPlayer.controls.stop();
            }
            catch { }
        }

        public static void PlayEffect(string fileName)
        {
            try
            {
                string path = GetResourcePath(fileName);
                if (!File.Exists(path)) return;

                if (effectPlayer == null)
                {
                    effectPlayer = new WindowsMediaPlayer();
                    effectPlayer.settings.autoStart = false;
                    effectPlayer.settings.volume = 85;
                    effectPlayer.settings.setMode("loop", false);
                    effectPlayer.uiMode = "invisible";
                }

                effectPlayer.controls.stop();
                effectPlayer.URL = path;
                effectPlayer.controls.play();
            }
            catch
            {
                // Звуковой эффект не должен прерывать игровой процесс.
            }
        }

        public static void StopAll()
        {
            StopMenuMusic();
            try
            {
                if (effectPlayer != null)
                    effectPlayer.controls.stop();
            }
            catch { }
        }
    }
}
