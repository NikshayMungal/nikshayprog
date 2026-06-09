using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;

namespace Prog6221_POE_P2.Services
{
    /// <summary>
    /// Handles audio playback for the application.
    /// </summary>
    public static class AudioService
    {
        /// <summary>
        /// Plays the welcome voice greeting.
        /// </summary>
        public static void PlayWelcomeGreeting()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return;
            }

            try
            {
                string audioPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "greeting.wav");

                if (File.Exists(audioPath))
                {
                    using var player = new SoundPlayer(audioPath);
                    player.PlaySync();
                }
            }
            catch
            {
                // Silently fail if audio cannot be played
            }
        }
    }
}
// ===============================================================
// Code Attribution
// Usage: 2. Basic Interaction with a Chatbot | Chatbot WPF C#
// Author: QuasimodoPrograms
// Link: https://www.youtube.com/playlist?list=PL3g0PHY_11p4PD7Dt4X9KCLpOiyCsW8UD
// Date Accessed: 13 May 2026
// Date Published: 2019
// Platform: YouTube
// ===============================================================

// ===============================================================
// Code Attribution
// Usage: 3. Memorizing User's Answers | Chatbot WPF C#
// Author: QuasimodoPrograms
// Link: https://www.youtube.com/playlist?list=PL3g0PHY_11p4PD7Dt4X9KCLpOiyCsW8UD
// Date Accessed: 13 May 2026
// Date Published: 2019
// Platform: YouTube
// ===============================================================

// ===============================================================
// Code Attribution
// Usage: 4. Appropriate Reaction | Chatbot WPF C#
// Author: QuasimodoPrograms
// Link: https://www.youtube.com/playlist?list=PL3g0PHY_11p4PD7Dt4X9KCLpOiyCsW8UD
// Date Accessed: 13 May 2026
// Date Published: 2019
// Platform: YouTube
// ===============================================================

// ===============================================================
// Code Attribution
// Usage: 4. Appropriate Reaction | Chatbot WPF C#
// Author: QuasimodoPrograms
// Link: https://www.youtube.com/playlist?list=PL3g0PHY_11p4PD7Dt4X9KCLpOiyCsW8UD
// Date Accessed: 13 May 2026
// Date Published: 2019
// Platform: YouTube
// ===============================================================