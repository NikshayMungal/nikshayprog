# Cybersecurity Awareness Chatbot – Part 2

## Overview

The Cybersecurity Awareness Chatbot is a C# GUI application developed for the PROG6221 Programming 2A Portfolio of Evidence. This project focuses on educating South African citizens about cybersecurity threats through an interactive and user-friendly chatbot interface.

Part 2 extends the Part 1 console chatbot into a full Graphical User Interface (GUI) application using Windows Presentation Foundation (WPF) or Windows Forms. The chatbot now includes keyword recognition, memory recall, sentiment detection, dynamic responses, and improved conversation flow. 

---

## Features Implemented

### GUI-Based Chatbot

* User-friendly graphical interface
* Clean layout with organised sections
* Interactive chat display area
* Input textbox and send button
* Styled colours and spacing for readability
* ASCII art integrated into the GUI
* Voice greeting plays when the application starts

### Cybersecurity Keyword Recognition

The chatbot recognises cybersecurity-related topics such as:

* Password safety
* Phishing scams
* Privacy and data protection
* Safe browsing

Example:

```text
User: Tell me about password safety
Bot: Use strong and unique passwords for every account.
```

### Randomised Responses

The chatbot uses lists and arrays to provide different responses for the same topic to create a more natural conversation experience.

### Conversation Flow

The chatbot supports follow-up interactions such as:

* “Tell me more”
* “Give me another tip”
* “Explain more”

This creates a smoother conversational experience instead of restarting the interaction each time.

### Memory and Recall

The chatbot remembers user information such as:

* User name
* Favourite cybersecurity topic

Example:

```text
User: I’m interested in privacy
Bot: Great! I’ll remember that you’re interested in privacy.
```

### Sentiment Detection

The chatbot detects simple emotional cues such as:

* Worried
* Curious
* Frustrated

It adjusts responses accordingly to provide encouragement and support.

Example:

```text
User: I’m worried about scams
Bot: It’s understandable to feel worried. Let me share some ways to stay safe online.
```

### Error Handling

* Prevents crashes from invalid input
* Handles empty textboxes
* Provides fallback responses for unknown questions

Example:

```text
I’m not sure I understand. Could you try rephrasing that?
```

### Code Structure and Optimisation

The application is structured using:

* Classes
* Methods
* Lists
* Dictionaries
* Object-Oriented Programming principles

The codebase is organised for easy expansion in Part 3.

---

## Technologies Used

* C#
* .NET
* Windows Forms / WPF
* Visual Studio
* GitHub
* GitHub Actions (CI)

---

## Project Structure

```text
CybersecurityAwarenessBot/
│
├── Assets/
│   ├── greeting.wav
│   └── ascii_art.txt
│
├── Classes/
│   ├── Chatbot.cs
│   ├── ResponseManager.cs
│   ├── SentimentAnalyzer.cs
│   └── MemoryManager.cs
│
├── Forms/
│   └── MainForm.cs
│
├── .github/
│   └── workflows/
│       └── dotnet.yml
│
├── README.md
└── Program.cs
```

---

## How to Run the Application
What the Application looks like:
<img width="1345" height="987" alt="image" src="https://github.com/user-attachments/assets/d9141393-fc70-4895-88b0-9b8c43559994" />

When I asked about Phising:
<img width="1361" height="1037" alt="image" src="https://github.com/user-attachments/assets/24c8b477-283a-4c20-98e9-6c823a6fbec0" />


### Requirements

* Visual Studio 2022 or newer
* .NET Framework / .NET SDK installed

### Steps

1. Clone the repository:

```bash
git clone https://github.com/your-username/your-repository.git
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages if prompted.

4. Build the project:

```bash
Build → Build Solution
```

5. Run the application:

```bash
Press F5
```

---

## GitHub and CI Setup

This project includes:

* Minimum of 6 meaningful commits
* GitHub Actions Continuous Integration workflow
* Automated build checks

Example commit messages:

```text
Initial project setup
Added GUI chat interface
Implemented keyword recognition
Added sentiment detection
Implemented memory recall feature
Configured GitHub Actions CI workflow
```

---

## Example Interactions

### Password Safety

```text
User: Give me password tips
Bot: Use strong passwords with uppercase letters, numbers, and symbols.
```

### Phishing Awareness

```text
User: What is phishing?
Bot: Phishing is a scam where attackers trick users into revealing sensitive information.
```

### Sentiment Detection

```text
User: I’m worried about online scams
Bot: It’s completely understandable to feel that way. Let me help you stay safe online.
```

---

## Video Presentation

The project includes an unlisted YouTube presentation demonstrating:

* Application functionality
* GUI design
* Code structure
* Logic and implementation techniques

---
Code Attribution:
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

## Academic Context

This project was developed according to the requirements of the PROG6221 Programming 2A Portfolio of Evidence for Part 2. 

---
My Youtube link- https://youtu.be/zYzUd3SWLis

## Author
St10473535
**Nikshay Mungal**
Programming 2A – PROG6221
