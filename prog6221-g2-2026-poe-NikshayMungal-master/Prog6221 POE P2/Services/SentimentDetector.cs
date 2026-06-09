using System;
using System.Collections.Generic;
using System.Text;

namespace Prog6221_POE_P2.Services
{
    public class SentimentDetector
    {
        private readonly Dictionary<string, List<string>> _sentimentKeywords = new()
        {
            ["worried"] = new() { "worried", "nervous", "anxious", "scared", "fear", "concerned", "stressed" },
            ["frustrated"] = new() { "frustrated", "annoyed", "angry", "upset", "tired of", "sick of" },
            ["curious"] = new() { "curious", "interested", "tell me more", "want to learn", "how does", "explain" },
            ["confused"] = new() { "confused", "don't understand", "unclear", "what does that mean", "huh" },
            ["grateful"] = new() { "thank", "thanks", "helpful", "appreciate", "awesome" }
        };

        private readonly Dictionary<string, List<string>> _empatheticResponses = new()
        {
            ["worried"] = new() {
                "It's completely understandable to feel that way. Cybersecurity can be daunting at first. Let me share some tips to help put your mind at ease.",
                "Your concern is valid - online threats are real. But with the right knowledge, you can protect yourself effectively. Let's learn together!",
                "Many people feel that way, but you're taking the right step by learning about cybersecurity. I'm here to help you every step of the way."
            },
            ["frustrated"] = new() {
                "I understand your frustration. Cybersecurity can feel overwhelming, but let's break it down into simpler steps.",
                "Take a deep breath - we'll work through this together. What specific aspect is causing you difficulty?",
                "I hear you. Let me try to explain things more clearly and help you overcome this frustration."
            },
            ["curious"] = new() {
                "I love your curiosity! That's exactly the attitude that keeps you safe online.",
                "Great question! I'm glad you're interested in learning more about staying protected.",
                "Your curiosity is your best defense against cyber threats. Let me share some insights on that."
            },
            ["confused"] = new() {
                "That's a tricky concept, but I'll break it down for you. Let me explain more clearly.",
                "I understand this can be confusing. Let me rephrase that in simpler terms.",
                "No worries - cybersecurity has many complex terms. Let me walk you through this step by step."
            },
            ["grateful"] = new() {
                "You're very welcome! I'm glad I could help you stay safe online.",
                "Thank you! Your safety online is my top priority.",
                "I appreciate that! Remember, staying informed is the key to cybersecurity."
            }
        };

        private static readonly Random _random = new();

        /// <summary>
        /// Detects sentiment from user input.
        /// </summary>
        public string DetectSentiment(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var lowerInput = input.ToLower();

            foreach (var sentiment in _sentimentKeywords)
            {
                if (sentiment.Value.Any(keyword => lowerInput.Contains(keyword)))
                {
                    return sentiment.Key;
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Gets an empathetic response based on detected sentiment.
        /// </summary>
        public string GetEmpatheticResponse(string sentiment)
        {
            if (_empatheticResponses.TryGetValue(sentiment, out var responses))
            {
                return responses[_random.Next(responses.Count)];
            }
            return string.Empty;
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