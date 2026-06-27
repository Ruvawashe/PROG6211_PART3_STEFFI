using System;
using System.Collections.Generic;

namespace CybersecurityChatbotGUI
{
    // ── Single quiz question ──────────────────────────────────────────────────
    public class QuizQuestion
    {
        public string       QuestionText { get; init; } = "";
        public string[]     Options      { get; init; } = Array.Empty<string>();
        public int          CorrectIndex { get; init; }   // 0-based index into Options
        public string       Explanation  { get; init; } = "";
        public bool         IsTrueFalse  { get; init; }  // true = only options are True/False
    }

    // ── Manages the quiz game ─────────────────────────────────────────────────
    public class QuizManager
    {
        private readonly List<QuizQuestion> _allQuestions;
        private List<QuizQuestion>          _sessionQuestions = new();
        private int                         _currentIndex  = 0;
        private int                         _score         = 0;
        private readonly Random             _rng           = new();

        public bool   IsActive      => _currentIndex < _sessionQuestions.Count;
        public int    Score         => _score;
        public int    TotalAnswered => _currentIndex;
        public int    TotalQuestions => _sessionQuestions.Count;

        public QuizManager()
        {
            _allQuestions = BuildQuestions();
        }

        // ── Start a new quiz session ───────────────────────────────────────────
        public void Start(int count = 10)
        {
            // Shuffle and pick 'count' questions
            var shuffled = new List<QuizQuestion>(_allQuestions);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
            }
            _sessionQuestions = shuffled.GetRange(0, Math.Min(count, shuffled.Count));
            _currentIndex = 0;
            _score        = 0;
        }

        // ── Get the current question ───────────────────────────────────────────
        public QuizQuestion? CurrentQuestion()
        {
            if (_currentIndex >= _sessionQuestions.Count) return null;
            return _sessionQuestions[_currentIndex];
        }

        // ── Submit an answer (0-based index). Returns (isCorrect, explanation) ─
        public (bool isCorrect, string explanation) SubmitAnswer(int answerIndex)
        {
            if (_currentIndex >= _sessionQuestions.Count)
                return (false, "Quiz already finished.");

            var q = _sessionQuestions[_currentIndex];
            bool correct = answerIndex == q.CorrectIndex;
            if (correct) _score++;
            _currentIndex++;
            return (correct, q.Explanation);
        }

        // ── Final score message ────────────────────────────────────────────────
        public string GetFinalFeedback()
        {
            double pct = (double)_score / _sessionQuestions.Count * 100;
            if (pct >= 80)
                return $"🏆 Great job! You're a cybersecurity pro! Score: {_score}/{_sessionQuestions.Count} ({pct:0}%)";
            if (pct >= 50)
                return $"👍 Good effort! Keep learning to stay safe online. Score: {_score}/{_sessionQuestions.Count} ({pct:0}%)";
            return $"📚 Keep learning to stay safe online! Score: {_score}/{_sessionQuestions.Count} ({pct:0}%)";
        }

        // ── Question bank (10+ questions, mixed MC and True/False) ───────────
        private static List<QuizQuestion> BuildQuestions()
        {
            return new List<QuizQuestion>
            {
                // Q1 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "What should you do if you receive an email asking for your password?",
                    Options      = new[] { "A) Reply with your password", "B) Delete the email", "C) Report the email as phishing", "D) Ignore it" },
                    CorrectIndex = 2,
                    Explanation  = "Correct! Reporting phishing emails helps prevent scams. Legitimate organisations will never ask for your password via email."
                },
                // Q2 – True/False
                new QuizQuestion
                {
                    QuestionText = "True or False: Using the same password for multiple accounts is safe as long as it is complex.",
                    Options      = new[] { "True", "False" },
                    CorrectIndex = 1,
                    Explanation  = "FALSE! Reusing passwords is dangerous. If one site is breached, attackers can access all your accounts using the same credentials.",
                    IsTrueFalse  = true
                },
                // Q3 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "What does 2FA stand for?",
                    Options      = new[] { "A) Two-Factor Authentication", "B) Two-File Archive", "C) Trusted Firewall Access", "D) Two-Factor Authorisation only for banks" },
                    CorrectIndex = 0,
                    Explanation  = "Correct! 2FA = Two-Factor Authentication. It adds a second verification step so stolen passwords alone can't grant access."
                },
                // Q4 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "Which of the following is the SAFEST type of password?",
                    Options      = new[] { "A) password123", "B) Your name + birthday", "C) A random passphrase: Purple-Cloud-River-7", "D) 12345678" },
                    CorrectIndex = 2,
                    Explanation  = "Correct! A random passphrase of 4+ unrelated words is long, memorable, and extremely hard to crack."
                },
                // Q5 – True/False
                new QuizQuestion
                {
                    QuestionText = "True or False: HTTPS websites are always completely safe and cannot be used for phishing.",
                    Options      = new[] { "True", "False" },
                    CorrectIndex = 1,
                    Explanation  = "FALSE! Phishing sites can and do use HTTPS. HTTPS only encrypts the connection — it does NOT guarantee the site is legitimate.",
                    IsTrueFalse  = true
                },
                // Q6 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "What is ransomware?",
                    Options      = new[] { "A) Software that speeds up your PC", "B) Malware that encrypts your files and demands payment", "C) A type of antivirus", "D) A VPN tool" },
                    CorrectIndex = 1,
                    Explanation  = "Correct! Ransomware locks or encrypts your files and demands a ransom to restore access. Always keep offline backups!"
                },
                // Q7 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "What does VPN stand for, and what does it do?",
                    Options      = new[] { "A) Virus Protection Network — removes malware", "B) Virtual Private Network — encrypts your internet connection", "C) Verified Personal Node — confirms your identity", "D) Virtual Public Network — shares your IP publicly" },
                    CorrectIndex = 1,
                    Explanation  = "Correct! A VPN (Virtual Private Network) encrypts your connection and hides your IP address, keeping your activity private."
                },
                // Q8 – True/False
                new QuizQuestion
                {
                    QuestionText = "True or False: Public Wi-Fi hotspots are generally safe to use for banking and shopping.",
                    Options      = new[] { "True", "False" },
                    CorrectIndex = 1,
                    Explanation  = "FALSE! Public Wi-Fi is risky — attackers can intercept unencrypted traffic. Always use a VPN and avoid sensitive logins on public networks.",
                    IsTrueFalse  = true
                },
                // Q9 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "Which of the following best describes 'social engineering'?",
                    Options      = new[] { "A) Hacking using computer algorithms", "B) Tricking people into revealing sensitive information", "C) Installing antivirus software", "D) Designing secure computer networks" },
                    CorrectIndex = 1,
                    Explanation  = "Correct! Social engineering exploits human psychology — not technical vulnerabilities — to obtain sensitive information or access."
                },
                // Q10 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "What is the 3-2-1 backup rule?",
                    Options      = new[] { "A) 3 passwords, 2 devices, 1 antivirus", "B) Back up 3 times a day for 21 days", "C) 3 copies of data, on 2 different media, with 1 copy offsite", "D) 3 cloud accounts, 2 hard drives, 1 USB" },
                    CorrectIndex = 2,
                    Explanation  = "Correct! The 3-2-1 rule: keep 3 copies of your data, on 2 different types of media, with at least 1 copy stored offsite or in the cloud."
                },
                // Q11 – True/False
                new QuizQuestion
                {
                    QuestionText = "True or False: A Trojan horse virus spreads automatically across a network without user interaction.",
                    Options      = new[] { "True", "False" },
                    CorrectIndex = 1,
                    Explanation  = "FALSE! That describes a worm. A Trojan disguises itself as legitimate software to trick users into installing it manually.",
                    IsTrueFalse  = true
                },
                // Q12 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "Which action is BEST for protecting your privacy on social media?",
                    Options      = new[] { "A) Share your full birthday and address", "B) Accept all friend requests to grow your network", "C) Regularly review and tighten your privacy settings", "D) Use the same username across all platforms" },
                    CorrectIndex = 2,
                    Explanation  = "Correct! Regularly reviewing privacy settings ensures you control who sees your data. Limit personal information shared publicly."
                },
                // Q13 – Multiple Choice
                new QuizQuestion
                {
                    QuestionText = "Spear phishing differs from regular phishing because it is:",
                    Options      = new[] { "A) Sent via text message only", "B) Targeted at specific individuals using personal details", "C) Easier to detect due to bad grammar", "D) Only used against large corporations" },
                    CorrectIndex = 1,
                    Explanation  = "Correct! Spear phishing is personalised — attackers research their victim and craft convincing messages using real names, roles, or info."
                }
            };
        }
    }
}
