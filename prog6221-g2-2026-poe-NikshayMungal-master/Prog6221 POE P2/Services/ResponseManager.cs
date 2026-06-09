using System;
using System.Collections.Generic;
using System.Text;

namespace Prog6221_POE_P2.Services
{
    namespace Prog6221_POE_P2.Services
    {
        /// <summary>
        /// Manages all chatbot responses including keyword recognition and random responses.
        /// </summary>
        public class ResponseManager
        {
            private readonly Random _random = new();

            // Keyword-based responses (dictionary for OOP optimisation)
            private readonly Dictionary<string, List<string>> _keywordResponses = new(StringComparer.OrdinalIgnoreCase)
            {
                ["password"] = new() {
                "Make sure to use strong, unique passwords for each account. Avoid using personal details like birthdays or pet names.",
                "Enable two-factor authentication whenever possible - it adds an extra layer of security beyond just your password.",
                "Use a reputable password manager to generate and store complex passwords securely.",
                "Tip: A strong password should be at least 12 characters long and include uppercase, lowercase, numbers, and symbols."
            },
                ["phishing"] = new() {
                "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations.",
                "Never click on suspicious links or attachments, especially if the email urges urgent action.",
                "Check the sender's email address carefully - scammers often use slight misspellings like 'arnazon.com' instead of 'amazon.com'.",
                "Hover over links to see their true destination before clicking. When in doubt, go directly to the website."
            },
                ["privacy"] = new() {
                "Review your privacy settings on social media and apps regularly. Limit who can see your personal information.",
                "Be mindful of what you share online - once something is posted, it can be difficult to remove completely.",
                "Use a VPN when on public Wi-Fi to encrypt your data and protect your privacy."
            },
                ["scam"] = new() {
                "If something seems too good to be true, it probably is. Scammers prey on urgency and emotional manipulation.",
                "Never send money or gift cards to someone you've only met online or over the phone.",
                "Verify any unexpected requests for money by contacting the person directly using a known phone number."
            },
                ["malware"] = new() {
                "Keep your antivirus software updated and run regular scans to detect and remove malware.",
                "Only download software from official sources - pirated software is a common vector for malware.",
                "Be wary of pop-ups claiming your computer is infected - these are often scams themselves."
            },
                ["2fa"] = new() {
                "Two-factor authentication adds a second layer of security. Enable it on all accounts that offer it.",
                "Use authenticator apps like Google Authenticator or Microsoft Authenticator instead of SMS when possible.",
                "Store your backup codes in a secure place in case you lose access to your authenticator device."
            },
                ["social engineering"] = new() {
                "Social engineering manipulates people into revealing confidential information. Always verify identities before sharing information.",
                "Be suspicious of unsolicited calls claiming to be from your bank or IT support. Hang up and call back using a verified number.",
                "Attackers create urgency to make you act without thinking. Take a moment to verify before taking any action."
            }
            };

            // Direct response mapping (simple dictionary)
            private readonly Dictionary<string, string> _directResponses = new(StringComparer.OrdinalIgnoreCase)
            {
                ["how are you"] = "I'm functioning optimally and ready to help you with cybersecurity awareness! How can I assist you today?",
                ["what's your purpose"] = "I'm a Cybersecurity Awareness Assistant designed to educate South African citizens about staying safe online. I cover topics like password safety, phishing detection, and secure browsing.",
                ["what is your purpose"] = "I help protect South Africans from cyber threats by providing practical cybersecurity education and tips.",
                ["what can i ask you about"] = "You can ask me about: passwords, phishing, privacy, scams, malware, two-factor authentication (2FA), and social engineering. Just type your question!",
                ["who are you"] = "I'm SafeNet Assistant - your personal cybersecurity awareness chatbot. Turning Awareness into Protection!",
                ["help"] = "🔐 Available topics:\n• password - Password safety tips\n• phishing - How to spot phishing attempts\n• privacy - Protecting your personal data\n• scam - Recognising common scams\n• malware - Understanding malware threats\n• 2fa - Two-factor authentication benefits\n• social engineering - Awareness of manipulation tactics\n\nType 'exit' to end the conversation."
            };

            // Context follow-up responses
            private readonly Dictionary<string, List<string>> _followUpResponses = new(StringComparer.OrdinalIgnoreCase)
            {
                ["password"] = new() {
                "Another important tip: Enable password change notifications so you're alerted if your credentials appear in a data breach.",
                "Speaking of passwords, have you considered using a passphrase? Something like 'PurpleElephantDance!23' is both strong and memorable.",
                "Did you know that reusing passwords across accounts is one of the biggest security risks? Each account deserves its own unique password."
            },
                ["phishing"] = new() {
                "Phishing attempts often create a false sense of urgency. Legitimate companies won't demand immediate action via email.",
                "If you receive a suspicious email, report it to your email provider and delete it without clicking anything.",
                "Remember: Banks and legitimate services will never ask for your password or sensitive information via email."
            },
                ["privacy"] = new() {
                "Check which apps have access to your camera, microphone, and location. Revoke permissions for apps that don't need them.",
                "Consider using privacy-focused browsers like Firefox or Brave, which offer better tracking protection."
            }
            };

            /// <summary>
            /// Attempts to get a direct response for exact match queries.
            /// </summary>
            public bool TryGetDirectResponse(string input, out string response)
            {
                var lowerInput = input?.Trim().ToLower();

                foreach (var kvp in _directResponses)
                {
                    if (lowerInput == kvp.Key || lowerInput.Contains(kvp.Key))
                    {
                        response = kvp.Value;
                        return true;
                    }
                }

                response = string.Empty;
                return false;
            }

            /// <summary>
            /// Attempts to get a keyword-based response with random selection.
            /// </summary>
            public bool TryGetKeywordResponse(string input, out string response, out string detectedTopic)
            {
                var lowerInput = input?.ToLower();

                foreach (var kvp in _keywordResponses)
                {
                    if (lowerInput.Contains(kvp.Key))
                    {
                        detectedTopic = kvp.Key;
                        var responses = kvp.Value;
                        response = responses[_random.Next(responses.Count)];
                        return true;
                    }
                }

                response = string.Empty;
                detectedTopic = string.Empty;
                return false;
            }

            /// <summary>
            /// Gets a follow-up response for the current topic.
            /// </summary>
            public string GetFollowUpResponse(string topic)
            {
                if (_followUpResponses.TryGetValue(topic, out var responses))
                {
                    return responses[_random.Next(responses.Count)];
                }

                return "What would you like to know more about? I can tell you about passwords, phishing, privacy, scams, malware, 2FA, or social engineering.";
            }

            /// <summary>
            /// Gets a random phishing tip (delegate demonstration).
            /// </summary>
            public string GetRandomPhishingTip()
            {
                var tips = new List<string>
            {
                "🎣 Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations.",
                "🎣 Never click on suspicious links or attachments, especially if the email urges urgent action.",
                "🎣 Check the sender's email address carefully - scammers use slight misspellings to trick you.",
                "🎣 Hover over links to see where they lead before clicking.",
                "🎣 Legitimate companies will never ask for your password via email.",
                "🎣 Look for poor grammar and spelling - these are red flags for phishing attempts."
            };

                return tips[_random.Next(tips.Count)];
            }

            /// <summary>
            /// Gets the default response for unrecognised input.
            /// </summary>
            public string DefaultResponse =>
                "I'm not sure I understand. Can you try rephrasing? You can ask me about passwords, phishing, privacy, scams, malware, 2FA, or social engineering. Type 'help' to see all options.";

            /// <summary>
            /// Gets response for empty input.
            /// </summary>
            public string EmptyInputResponse =>
                "Please type a message. I'm here to help with cybersecurity awareness! Try 'help' to see what I can do.";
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