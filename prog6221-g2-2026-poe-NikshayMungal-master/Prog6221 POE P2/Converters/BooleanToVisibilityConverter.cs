using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Prog6221_POE_P2.Converters
{
    /// <summary>
    /// Converts boolean values to Visibility for UI elements.
    /// </summary>
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                return visibility == Visibility.Visible;
            }
            return false;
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