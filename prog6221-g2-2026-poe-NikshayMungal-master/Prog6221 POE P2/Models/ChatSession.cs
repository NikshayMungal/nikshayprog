using System;
using System.Collections.Generic;
using System.Text;

namespace Prog6221_POE_P2.Models
{
    public class ChatSession
    {
        public string UserName { get; set; } = string.Empty;
        public bool IsInitialised { get; set; } = false;
        public string CurrentTopic { get; set; } = string.Empty;

        // Memory: Store user interests
        public List<string> UserInterests { get; set; } = new List<string>();

        // Track conversation history
        public List<ChatMessage> ConversationHistory { get; set; } = new List<ChatMessage>();

        // Last few topics for context
        public Queue<string> RecentTopics { get; set; } = new Queue<string>();

        /// <summary>
        /// Adds a topic to memory and maintains recent topics list.
        /// </summary>
        public void RememberTopic(string topic)
        {
            if (!UserInterests.Contains(topic.ToLower()))
            {
                UserInterests.Add(topic.ToLower());
            }

            RecentTopics.Enqueue(topic.ToLower());
            if (RecentTopics.Count > 5)
            {
                RecentTopics.Dequeue();
            }
            CurrentTopic = topic.ToLower();
        }

        /// <summary>
        /// Gets the last discussed topic.
        /// </summary>
        public string GetLastTopic()
        {
            if (RecentTopics.Count > 0)
            {
                return RecentTopics.Peek();
            }
            return CurrentTopic;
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