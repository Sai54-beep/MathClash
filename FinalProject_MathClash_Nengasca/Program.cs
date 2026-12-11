using System.Security.Cryptography;
using System.Text;
using Spectre.Console;
using System.Linq;

namespace FinalProject_MathClash_Nengasca
{
    public enum Subject
    {
        Arithmetic = 1, Measurement, Geometry, Algebra
    }
    public enum Topic
    {
        //Arithmetic SubTopics
        Addition = 1, Subtraction, Multiplication, Division, 
        //Measurement SubTopics
        UnitsofMeasurement, Perimeter, Area, Volume,
        //Geometry SubTopics
        Angles, Triangles, Polygons, Symmetry, 
        //Algebra Subtopics
        NumberPattern, MissingNumber, BasicEquation, RatioProportion
    }
    public enum Difficulty
    {
        Easy = 1, Medium, Hard
    }
    interface IDamageable
    {
        void TakeDamage(int damage);
    }
    interface ILoadable
    {
        void Load();
    }
    interface ISaveable
    {
        void Save();
    }
    interface IPasswordProtected
    {
        bool CheckPassword(string password);
    }
    //Answer Checker
    class Question
    {
        private string Text;
        private double Answer;
        private Subject Subject;
        private Topic Topic;
        private Difficulty Difficulty;
        private int Grade;

        public string text
        {
            get { return this.Text; }
            set { this.Text = value; }
        }
        public double answer
        {
            get { return this.Answer; }
            set { this.Answer = value; }
        }
        public Subject subject
        {
            get { return this.Subject; }
            set { this.Subject = value; }
        }
        public Topic topic
        {
            get { return this.Topic; }
            set { this.Topic = value; }
        }
        public Difficulty difficulty
        {
            get { return this.Difficulty; }
            set { this.Difficulty = value; }
        }
        public int grade
        {
            get { return this.Grade; }
            set { this.Grade = value; }
        }

        public Question(string text, double answer, Subject subject, Topic topic, Difficulty difficulty, int grade)
        {
            this.text = text;
            this.answer = answer;
            this.subject = subject;
            this.topic = topic;
            this.difficulty = difficulty;
            this.grade = grade;
        }

        public bool CheckingOfAnswer(double playerAnswer)
        {
            return Math.Abs(playerAnswer - Answer) < 0.01;
        }
    }
    //FeedBack
    class Feedback
    {
        private string StudentName;
        private string Date;
        private string Message;
        private bool Seen;

        public string studentName
        {
            get { return this.StudentName; }
            set { this.StudentName = value; }
        }
        public string date
        {
            get { return this.Date; }
            set { this.Date = value; }
        }
        public string message
        {
            get { return this.Message; }
            set { this.Message = value; }
        }
        public bool seen
        {
            get { return this.Seen; }
            set { this.Seen = value; }
        }
        public string status
        {
            get
            {
                if (Seen) return "Seen";
                return "New";
            }
        }

        public Feedback(string studentName, string date, string message, bool seen)
        {
            this.StudentName = studentName;
            this.Date = date;
            this.Message = message;
            this.Seen = seen;
        }
        public string ToFileLine()
        {
            return $"{StudentName}|{Date}|{status}|{Message}";
        }

    }
    //Character
    abstract class Character : IDamageable
    {
        private string Name;
        private int Health;
        private int MaxHealth;

        public string name
        {
            get { return this.Name; }
            set { this.Name = value; }
        }
        public int health
        {
            get { return this.Health; }
            set { this.Health = value; }
        }
        public int maxHealth
        {
            get { return this.MaxHealth; }
            set { this.MaxHealth = value; }
        }
        public bool isAlive
        {
            get { return Health > 0; }
        }

        public Character(string name, int maxHealth)
        {
            this.Name = name;
            this.MaxHealth = maxHealth;
            this.Health = maxHealth;
        }

        public void TakeDamage(int amount)
        {
            Health -= amount;
            if(Health < 0) 
                Health = 0;
        }

        public abstract int Attack();
    }
    //Student
    class Student : Character, IPasswordProtected
    {
        private int Matches;
        private int Wins;
        private int Losses;
        private int TotalCorrect;
        private int TotalWrong;
        private int Experience;
        private string PasswordHash = "";
        private int Grade;
        private bool MustChangePassword;
        public string Section { get; set; }

        public int matches
        {
            get { return this.Matches; }
            set { this.Matches = value; }
        }
        public int wins
        {
            get { return this.Wins; }
            set { this.Wins = value; }
        }
        public int losses
        {
            get { return this.Losses; }
            set { this.Losses = value; }
        }
        public int totalCorrect
        {
            get { return this.TotalCorrect; }
            set { this.TotalCorrect = value; }
        }
        public int totalWrong
        {
            get { return this.TotalWrong; }
            set { this.TotalWrong = value; }
        }
        public int experience
        {
            get { return this.Experience; }
            set { this.Experience = value; }
        }
        public int level
        {
            get { return Experience / 100 + 1; }
        }
        public int grade
        {
            get { return this.Grade; }
            set { this.Grade = value; }
        }
        public bool mustChangePassword
        {
            get { return MustChangePassword; }
            set { MustChangePassword = value; }
        }
        public int winrate
        {
            get
            {
                if(Matches == 0) return 0;
                return Wins * 100 / Matches;
            }
        }
        public int accuracy
        {
            get
            {
                int total = TotalCorrect + TotalWrong;
                if (total == 0) return 0;
                return TotalCorrect * 100 / total;
            }
        }
        public string passwordHash
        {
            get { return this.PasswordHash; }
            set { this.PasswordHash = value; }
        }
        public bool hasPassword
        {
            get { return !string.IsNullOrEmpty(PasswordHash); }
        }
        public void SetPassword(string password)
        {
            PasswordHash = PasswordHelper.Hash(password);
            MustChangePassword = false;
        }
        public bool CheckPassword(string password)
        {
            return PasswordHelper.Verify(name, password, PasswordHash);
        }
        public void ResetPassword()
        {
            PasswordHash = "";
            MustChangePassword = true;
        }
        public Student(string name) : base(name, 100)
        {
        }
        public Student(string name, int grade, string section,
            int matches, int wins, int losses,
            int correct, int wrong, int xp,
            string passwordHash, bool mustChangePassword) : base(name, 100)
        {
            Grade = grade;
            Section = section;
            Matches = matches;
            Wins = wins;
            Losses = losses;
            TotalCorrect = correct;
            TotalWrong = wrong;
            Experience = xp;
            PasswordHash = passwordHash;
            MustChangePassword = mustChangePassword;
        }
        public override int Attack()
        {
            return 20;
        }
        public void Heal()
        {
            health = maxHealth;
        }
        public void RecordAnswer(bool correct)
        {
            if (correct)
                TotalCorrect++;
            else
                TotalWrong++;
        }
        public void RecordMatch(bool won)
        {
            Matches++;
            if (won)
                Wins++;
            else
                Losses++;
        }
        public void AddExperience(int amount)
        {
            Experience += amount;
        }
        public string ToFileLine()
        {
            return $"{name}|{Grade}|{Section}|{Matches}|{Wins}|{Losses}|" +
                $"{TotalCorrect}|{TotalWrong}|{Experience}|" +
                $"{PasswordHash}|{(MustChangePassword ? 1 : 0)}";
        }
    }
    //Monster
    abstract class Monster : Character
    {
        public Subject Subject { get; private set; }
        public Difficulty Difficulty { get; private set; }

        public Monster(string name, Subject subject, Difficulty difficulty, int maxHealth)
            :base (name, maxHealth)
        {
            Subject = subject;
            Difficulty = difficulty;
        }
    }
    class EasyMonster : Monster
    {
        public EasyMonster(string name, Subject subject, int maxHealth)
            : base(name, subject, Difficulty.Easy, maxHealth)
        {
        }
        public override int Attack()
        {
            return 15;
        }
    }
    class MediumMonster : Monster
    {
        public MediumMonster(string name, Subject subject, int maxHealth)
            :base(name, subject, Difficulty.Medium, maxHealth)
        {
        }
        public override int Attack()
        {
            return 20;
        }
    }
    class HardMonster : Monster
    {
        public HardMonster(string name, Subject subject, int maxHealth)
            :base(name, subject, Difficulty.Hard, maxHealth)
        {
        }
        public override int Attack()
        {
            return 25;
        }
    }
    //FileManager
    abstract class FileManager : ILoadable
    {
        protected string filePath;
        protected FileManager(string filePath)
        {
            this.filePath = filePath;
        }

        public abstract int Count {  get; }
        protected abstract string Label { get; }
        protected abstract void Clear();
        protected abstract void ProcessLine(string line, int lineNumber);
        private DateTime lastWrite;

        public void Load()
        {
            LoadFile(true);
        }
        public bool ReloadIfChanged()
        {
            if(!File.Exists(filePath)) return false;
            if(File.GetLastWriteTime(filePath) == lastWrite) return false;

            LoadFile(false);
            return true;
        }
        protected void RememberWriteTime()
        {
            if(File.Exists(filePath)) 
                lastWrite = File.GetLastWriteTime(filePath);
        }
        private void LoadFile(bool showMessage)
        {
            try
            {
                using(StreamReader reader = File.OpenText(filePath))
                {
                    Clear();
                    string line;
                    int lineNumber = 0;
                    while((line = reader.ReadLine()) != null)
                    {
                        lineNumber++;
                        line = line.Trim();
                        if (line == "" || line.StartsWith("#"))
                            continue;

                        ProcessLine(line, lineNumber);
                    }
                }
                RememberWriteTime();
                if (showMessage)
                    Console.WriteLine($"Loaded {Count} {Label}.");
            }
            catch(Exception ex)
            {
                if (showMessage)
                    Console.WriteLine($"Could not read the {Label} file: {ex.Message}");
            }
        }
    }
    //QuestionBank
    class QuestionBank : FileManager
    {
        private List<Question> questions = new List<Question>();
        private Random random = new Random();
        private Question lastQuestion;

        public QuestionBank(string filePath)
            : base(filePath)
        {
        }
        public override int Count { get { return questions.Count; } }
        protected override string Label { get { return "questions";  } }
        protected override void Clear() { questions.Clear(); }

        protected override void ProcessLine(string line, int lineNumber)
        {
            string[] parts = line.Split('|');

            int grade;
            Subject subject;
            Difficulty difficulty;
            Topic topic;
            double answer;

            if (parts.Length != 6 ||
                parts[3].Trim() == "" ||
                !int.TryParse(parts[0].Trim(), out grade) ||
                grade < 4 || grade > 6 ||
                !Enum.TryParse(parts[1].Trim(), true, out subject) ||
                !Enum.IsDefined(typeof(Subject), subject) ||
                !Enum.TryParse(parts[2].Trim(), true, out difficulty) ||
                !Enum.IsDefined(typeof(Difficulty), difficulty) ||
                !double.TryParse(parts[4].Trim(), out answer) ||
                !Enum.TryParse(parts[5].Trim(), true, out topic) ||
                !Enum.IsDefined(typeof(Topic), topic))
            {
                Console.WriteLine($"Line {lineNumber} skipped: invalid question.");
                return;
            }

            if (SubjectOf(topic) != subject)
            {
                Console.WriteLine($"Line {lineNumber} skipped: the topic does not belong to the subject.");
                return;
            }

            questions.Add(new Question(
                parts[3].Trim(),
                answer,
                subject,
                topic,
                difficulty,
                grade
            ));
        }
        private Subject SubjectOf(Topic topic)
        {
            if (topic == Topic.Addition || topic == Topic.Subtraction || topic == Topic.Multiplication || topic == Topic.Division)
                return Subject.Arithmetic;
            if (topic == Topic.UnitsofMeasurement || topic == Topic.Perimeter || topic == Topic.Area || topic == Topic.Volume)
                return Subject.Measurement;
            if (topic == Topic.Angles || topic == Topic.Triangles || topic == Topic.Polygons || topic == Topic.Symmetry)
                return Subject.Geometry;

            return Subject.Algebra;
        }
        private Question PickRandom(List<Question> matches)
        {
            if (matches.Count == 0)
                return null;

            Question q = matches[random.Next(matches.Count)];
            while(matches.Count > 1 && q == lastQuestion)
            {
                q = matches[random.Next(matches.Count)];
            }
            lastQuestion = q;
            return q;
        }
        public Question GetRandomQuestion(Subject subject, int grade, Difficulty difficulty)
        {
            List<Question> matches = new List<Question>();

            foreach (Question q in questions)
            {
                if (q.subject == subject && q.grade == grade && q.difficulty == difficulty)
                {
                    matches.Add(q);
                }
            }
            return PickRandom(matches);
        }
        public Question GetRandomQuestion(Topic topic, int grade, Difficulty difficulty)
        {
            List<Question> matches = new List<Question>();

            foreach (Question q in questions)
            {
                if (q.topic == topic &&
                    q.grade == grade &&
                    q.difficulty == difficulty)
                {
                    matches.Add(q);
                }
            }

            return PickRandom(matches);
        }
        public List<Topic> GetTopics(Subject subject, int grade)
        {
            List<Topic> result = new List<Topic>();
            
            foreach(Question q in questions)
            {
                if (q.subject == subject && q.grade == grade && (int)q.topic != 0 && !result.Contains(q.topic))
                    result.Add(q.topic);
            }
            result.Sort();
            return result;
        }
    }
    //LessonBook
    class LessonBook : FileManager
    {
        private Dictionary<string, List<string>> lessons = new Dictionary<string, List<string>>();
        private List<string> current;

        public LessonBook(string filePath) : base(filePath)
        {
        }
        public override int Count { get { return lessons.Count; } }
        protected override string Label { get { return "lessons"; } }
        protected override void Clear() { lessons.Clear(); current = null; }
        protected override void ProcessLine(string line, int lineNumber)
        {
            if (line.StartsWith("@"))
            {
                current = new List<string>();
                lessons[line.Substring(1).Trim().ToLower()] = current;
            }
            else if (current != null)
                current.Add(line);
        }
        public List<string> Get(Topic topic, int grade)
        {
            List<string> found;
            lessons.TryGetValue($"{topic}|{grade}".ToLower(), out found);
            return found;
        }
    }
    //ClassList
    class ClassList : FileManager, ISaveable
    {
        private List<Student> students = new List<Student>();
        private List<string> sections = new List<string>();
        public int Grade {  get; private set; }
        public ClassList(string filePath, int grade) : base(filePath)
        {
            Grade = grade;
        }
        public override int Count { get { return students.Count; } }
        protected override string Label { get { return "Grade " + Grade + " students"; } }
        protected override void Clear()
        {
            students.Clear();
            sections.Clear();
        }
        public List<Student> Students
        {
            get { return new List<Student>(students); }
        }
        public List<string> Sections
        {
            get { return new List<string>(sections); }
        }
        public bool AddSection(string section)
        {
            if (string.IsNullOrWhiteSpace(section))
                return false;

            section = section.Trim();

            if (sections.Contains(section, StringComparer.OrdinalIgnoreCase))
                return false;

            sections.Add(section);
            Save();

            return true;
        }
        public List<Student> GetStudentsInSection(string section)
        {
            List<Student> result = new List<Student>();

            foreach (Student s in students)
            {
                if (string.Equals(s.Section, section, StringComparison.OrdinalIgnoreCase))
                    result.Add(s);
            }

            result.Sort((a, b) =>
                string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));

            return result;
        }
        public void Prepare()
        {
            try
            {
                string directory = Path.GetDirectoryName(filePath);

                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);
                if (!File.Exists(filePath))
                    Save();
            }
            catch(Exception)
            {
                Console.WriteLine($"Could not prepare the Grade {Grade} class file.");
            }
            Load();
        }
        protected override void ProcessLine(string line, int lineNumber)
        {
            // Read section records
            if (line.StartsWith("@SECTION|"))
            {
                string[] sectionParts = line.Split('|');

                if (sectionParts.Length != 2 ||
                    string.IsNullOrWhiteSpace(sectionParts[1]))
                {
                    Console.WriteLine($"Line {lineNumber} skipped: invalid section.");
                    return;
                }

                string section = sectionParts[1].Trim();

                if (!sections.Contains(section, StringComparer.OrdinalIgnoreCase))
                    sections.Add(section);

                return;
            }

            string[] parts = line.Split('|');

            int grade = 0;
            int matches = 0;
            int wins = 0;
            int losses = 0;
            int correct = 0;
            int wrong = 0;
            int xp = 0;
            int mustChange = 0;

            bool valid = parts.Length == 11 &&
                parts[0].Trim() != "" &&
                parts[2].Trim() != "" &&
                int.TryParse(parts[1].Trim(), out grade) &&
                int.TryParse(parts[3].Trim(), out matches) &&
                int.TryParse(parts[4].Trim(), out wins) &&
                int.TryParse(parts[5].Trim(), out losses) &&
                int.TryParse(parts[6].Trim(), out correct) &&
                int.TryParse(parts[7].Trim(), out wrong) &&
                int.TryParse(parts[8].Trim(), out xp) &&
                int.TryParse(parts[10].Trim(), out mustChange);

            if (!valid || grade != Grade || (mustChange != 0 && mustChange != 1))
            {
                Console.WriteLine($"Line {lineNumber} skipped: invalid student.");
                return;
            }

            if (Find(parts[0].Trim()) != null)
            {
                Console.WriteLine($"Line {lineNumber} skipped: duplicate student.");
                return;
            }

            string studentSection = parts[2].Trim();

            if (!sections.Contains(studentSection, StringComparer.OrdinalIgnoreCase))
                sections.Add(studentSection);

            Student s = new Student(
                parts[0].Trim(),
                grade,
                studentSection,
                matches,
                wins,
                losses,
                correct,
                wrong,
                xp,
                parts[9].Trim(),
                mustChange == 1
            );

            students.Add(s);
        }
        public void Save()
        {
            try
            {
                using (StreamWriter writer = File.CreateText(filePath))
                {
                    writer.WriteLine($"#GRADE {Grade} DATA");

                    foreach (string section in sections)
                        writer.WriteLine($"@SECTION|{section}");

                    foreach (Student s in students)
                        writer.WriteLine(s.ToFileLine());
                }

                RememberWriteTime();
            }
            catch (Exception)
            {
                Console.WriteLine($"Failed to save the Grade {Grade} class list.");
            }
        }
        public Student Find(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            foreach (Student s in students)
            {
                if (string.Equals(s.name, name.Trim(), StringComparison.OrdinalIgnoreCase))
                    return s;
            }

            return null;
        }
        public void Add(Student s)
        {
            if (s == null || Find(s.name) != null)
                return;

            if (!sections.Contains(s.Section, StringComparer.OrdinalIgnoreCase))
                return;

            students.Add(s);
        }
        public bool Remove(Student s)
        {
            return students.Remove(s);
        }
        public string FindSection(string section)
        {
            foreach (string existing in sections)
            {
                if (string.Equals(
                    existing,
                    section,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return existing;
                }
            }

            return null;
        }
    }
    //ProfileManager
    class ProfileManager : ILoadable, ISaveable
    {
        private List<ClassList> classes = new List<ClassList>();
        public ProfileManager(string folder)
        {
            for (int grade = 4; grade <= 6; grade++)
                classes.Add(new ClassList(
                    Path.Combine(folder, $"Grade{grade}.txt"),
                    grade
                ));
        }
        public int Count
        {
            get
            {
                int total = 0;
                foreach (ClassList c in classes)
                    total+= c.Count;
                return total;
            }
        }
        public void Load()
        {
            foreach (ClassList c in classes)
                c.Prepare();
        }
        public bool ReloadIfChanged()
        {
            bool changed = false;
            foreach(ClassList c in classes)
            {
                if(c.ReloadIfChanged())
                    changed = true;
            }
            return changed;
        }
        public void Save()
        {
            foreach (ClassList c in classes)
                c.Save();
        }
        private ClassList GetList(int grade)
        {
            foreach(ClassList c in classes)
            {
                if (c.Grade == grade)
                    return c;
            }
            return null;
        }
        public Student FindStudent(string name)
        {
            foreach(ClassList c in classes)
            {
                Student found = c.Find(name);
                if (found != null)
                    return found;
            }
            return null;
        }
        public Student AddStudent(string name, int grade, string section)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(section))
                return null;

            name = name.Trim();
            section = section.Trim();

            ClassList target = GetList(grade);

            if (target == null || FindStudent(name) != null)
                return null;
            string existingSection = target.FindSection(section);
            if (existingSection == null)
                return null;

            section = existingSection;

            Student s = new Student(name, grade, section,
                0, 0, 0, 0, 0, 0, "", true);

            target.Add(s);
            target.Save();

            return s;
        }
        public bool AddSection(int grade, string section)
        {
            ClassList target = GetList(grade);

            if (target == null)
                return false;

            return target.AddSection(section);
        }
        public List<string> GetSections(int grade)
        {
            ClassList target = GetList(grade);

            if (target == null)
                return new List<string>();

            return target.Sections;
        }
        public List<Student> GetStudentsInSection(int grade, string section)
        {
            ClassList target = GetList(grade);

            if (target == null)
                return new List<Student>();

            return target.GetStudentsInSection(section);
        }
        public bool DeleteStudent(string name)
        {
            foreach (ClassList c in classes)
            {
                Student found = c.Find(name);
                if (found != null)
                {
                    c.Remove(found);
                    c.Save();
                    return true;
                }
            }
            return false;
        }
        public bool DeleteStudent(string name, int grade)
        {
            ClassList target = GetList(grade);

            if (target == null)
                return false;

            Student found = target.Find(name);

            if (found == null)
                return false;

            target.Remove(found);
            target.Save();

            return true;
        }
        public List<Student> GetClass(int grade)
        {
            ClassList list = GetList(grade);
            List<Student> result = new List<Student>();
            if (list != null)
                result = list.Students;
            
            result.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return result;
        }
        private List<Student> GetAll()
        {
            List<Student> all = new List<Student>();
            foreach (ClassList c in classes)
                all.AddRange(c.Students);
            return all;
        }
        public List<Student> SearchStudents(string keyword)
        {
            List<Student> result = new List<Student>();

            if (string.IsNullOrWhiteSpace(keyword))
                return result;

            string search = keyword.Trim();

            foreach (Student s in GetAll())
            {
                if (s.name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    result.Add(s);
            }

            return result;
        }
        public List<Student> GetLeaderboard()
        {
            List<Student> sorted = GetAll();
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - 1 - i; j++)
                {
                    if (RanksLower(sorted[j], sorted[j + 1]))
                    {
                        Student temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }
            return sorted;
        }
        private bool RanksLower(Student a, Student b)
        {
            return a.experience < b.experience || a.experience == b.experience && a.wins < b.wins;
        }
    }
    static class PasswordHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }
        public static bool Verify(string owner, string password, string stored)
        {
            if (string.IsNullOrEmpty(stored))
                return false;

            string[] parts = stored.Split('.');
            if(parts.Length == 3)
            {
                try
                {
                    int iterations = int.Parse(parts[0]);
                    byte[] salt = Convert.FromBase64String(parts[1]);
                    byte[] expected = Convert.FromBase64String(parts[2]);
                    byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                    return CryptographicOperations.FixedTimeEquals(actual, expected);
                }
                catch(Exception)
                {
                    return false;
                }
            }
            byte[] bytes = Encoding.UTF8.GetBytes(owner.ToLower() + ":" + password);
            byte[] legacy = Encoding.UTF8.GetBytes(Convert.ToHexString(SHA256.HashData(bytes)));
            byte[] given = Encoding.UTF8.GetBytes(stored.ToUpper());
            return legacy.Length == given.Length && CryptographicOperations.FixedTimeEquals(legacy, given);
        }
    }
    //FeedBack Manager
    class FeedbackManager : FileManager, ISaveable
    {
        private List<Feedback> feedbacks = new List<Feedback>();
        public FeedbackManager(string filePath) : base(filePath)
        {
        }
        public override int Count { get { return feedbacks.Count; } }
        protected override string Label { get { return "feedback entries"; } }
        protected override void Clear()
        {
            feedbacks.Clear();
        }
        protected override void ProcessLine(string line, int lineNumber)
        {
            string[] parts = line.Split('|', 4);
            if (parts.Length < 4 || parts[3].Trim() == "")
            {
                Console.WriteLine($"Line {lineNumber} skipped: invalid feedback");
                return;
            }
            bool seen = parts[2].Trim().ToLower() == "seen";
            feedbacks.Add(new Feedback(parts[0].Trim(), parts[1].Trim(), parts[3].Trim(), seen));
        }
        public void Save()
        {
            try
            {
                using (StreamWriter writer = File.CreateText(filePath))
                {
                    writer.WriteLine("#Student|Date|Status|Message");
                    foreach (Feedback f in feedbacks)
                        writer.WriteLine(f.ToFileLine());
                }
                RememberWriteTime();
            }
            catch
            {
                Console.WriteLine("Failed to save the feedback.");
            }
        }
        public void Submit(string studentName, string message)
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            feedbacks.Add(new Feedback(studentName, date, message, false));
            Save();
        }
        public List<Feedback> GetNewestFirst()
        {
            List<Feedback> copy = new List<Feedback>(feedbacks);
            copy.Reverse();
            return copy;
        }
        public List<Feedback> GetForStudent(string studentName)
        {
            List<Feedback> result = new List<Feedback>();
            foreach(Feedback f in feedbacks)
            {
                if (f.studentName.ToLower() == studentName.ToLower())
                    result.Add(f);
            }
            return result;
        }
        public int CountNew(string studentName)
        {
            int count = 0;

            foreach(Feedback f in feedbacks)
            {
                if(f.studentName.ToLower() == studentName.ToLower() && !f.seen) 
                    count++;
            }
            return count;
        }
        public void DeleteForStudent(string studentName)
        {
            feedbacks.RemoveAll(f => f.studentName.ToLower() == studentName.ToLower());
            Save();
        }
    }
    class TeacherAccount : FileManager, ISaveable, IPasswordProtected
    {
        private string passwordHash = "";
        public TeacherAccount(string filePath) : base(filePath)
        {
        }
        public override int Count
        {
            get
            {
                if (string.IsNullOrEmpty(passwordHash))
                    return 0;

                return 1;
            }
        }
        protected override string Label { get { return "teacher account"; } }
        protected override void Clear() { passwordHash = ""; }
        protected override void ProcessLine(string line, int lineNumber)
        {
            passwordHash = line;
        }
        public bool hasPassword
        {
            get { return !string.IsNullOrEmpty(passwordHash); }
        }
        public void SetPassword(string password)
        {
            passwordHash = PasswordHelper.Hash(password);
        }
        public bool CheckPassword(string password)
        {
            return PasswordHelper.Verify("teacher", password, passwordHash);
        }
        public void Save()
        {
            try
            {
                using (StreamWriter writer = File.CreateText(filePath))
                {
                    writer.WriteLine("#Teacher password(scrambled)");
                    writer.WriteLine(passwordHash);
                }
                RememberWriteTime();
            }
            catch (Exception)
            {
                Console.WriteLine("Failed to save the teacher password.");
            }
        }
    }
    class Game
    {
        private const string DataFolder = @"C:\Users\Relph\Documents\FINALPROJECTCPENENGASCADOCUMENTS";
        private const string QuestionFile = DataFolder + @"\Questions.txt";
        private const string PlayerFolder = DataFolder + @"\Students";
        private const string FeedBackFile = DataFolder + @"\Feedback.txt";
        private const string TeacherFile = DataFolder + @"\Teacher.txt";
        private const string LessonFolder = DataFolder + @"\Lesson.txt";
        private const int MonsterHealth = 100;
        private const int XpPerCorrect = 5;
        private const int WinBonusXp = 20;

        private QuestionBank questionbank = new QuestionBank(QuestionFile);
        private ProfileManager profiles = new ProfileManager(PlayerFolder);
        private FeedbackManager feedbacks = new FeedbackManager(FeedBackFile);
        private TeacherAccount teacher = new TeacherAccount(TeacherFile);
        private LessonBook lessons = new LessonBook(LessonFolder);
        private Random random = new Random();

        private Student student;
        private Subject CurrentSubject;
        private int CurrentGrade;
        private Difficulty CurrentDifficulty;
        private bool randomSubject = false;
        private int battleNumber = 0;

        public void Start()
        {
            Directory.CreateDirectory(DataFolder);
            Console.WriteLine(" ------- MATHCLASH -------");
            ILoadable[] files = { questionbank, profiles, lessons, feedbacks, teacher };
            foreach (ILoadable file in files)
                file.Load();
            
            Pause();

            int choice = 0;
            while (choice != 3)
            {
                choice = AskChoice("SELECT YOUR ROLE", new string[] { "Student", "Teacher", "Exit" });

                if (choice == 1)
                    StudentMode();
                else if (choice == 2)
                    TeacherMode();
            }
            Exit();
        }

        private void StudentMode()
        {
            RefreshProfiles();
            Console.WriteLine(" ------- STUDENT LOGIN -------");
            string name = AskName();
            Student found = profiles.FindStudent(name);
            if (found == null)
            {
                Console.WriteLine("\nStudent account not found.");
                Console.WriteLine("Please ask your teacher to add your account.");
                Pause();
                return;
            }
            bool firstLogin = !found.hasPassword;
            if (found.mustChangePassword || !found.hasPassword)
            {
                Console.WriteLine($"Hello, {found.name}! Please create a password.\n");

                found.SetPassword(CreatePassword());
                profiles.Save();
            }
            else if (!Login(found))
            {
                Console.WriteLine("\nToo many wrong attempts. Returning to the main menu.");
                Pause();
                return;
            }
            student = found;
            CurrentGrade = student.grade;
            Console.Clear();
            Console.WriteLine($"\nWelcome back, {student.name}");
            Console.WriteLine($"Grade {CurrentGrade}");
            Console.WriteLine($"Section: {student.Section}");
            if (firstLogin)
            {
                ShowNewPlayerGuide();
            }
            Console.WriteLine();
            Console.WriteLine($"Level {student.level} | XP: {student.experience} | Matches: {student.matches}" +
                $" | Wins: {student.wins}");
            int newFeedback = feedbacks.CountNew(student.name);
            if (newFeedback > 0)
                Console.WriteLine($"\nYou have {newFeedback} new feedback message(s) from your teacher!");
            Pause();
            ChooseSettings();
            GameMenu();
        }
        private void ResetStudentPassword()
        {
            RefreshProfiles();
            Console.WriteLine(" ------ RESET STUDENT PASSWORD ------- ");
            Console.WriteLine("Enter the student's full name: ");
            string name = Console.ReadLine().Trim();

            Student found = profiles.FindStudent(name);
            if(found == null)
            {
                Console.WriteLine("\nNo student with that name was found.");
            }
            else
            {
                found.ResetPassword();
                profiles.Save();
                Console.WriteLine($"\nPassword reset, {found.name} will create a new password at the next login.");
            }
            Pause();
        }
        private void ChooseSettings()
        {
            ChooseSubject();
            ChooseDifficulty();
        }
        private void ChooseSubject()
        {
            int s = AskChoice("CHOOSE A SUBJECT", new string[] {"Arithmetic", "Measurement and Mensuration",
            "Geometry", "Algebra", "Random Subject"});

            randomSubject = (s == 5);
            if (!randomSubject)
                CurrentSubject = (Subject)s;
        }
        private void ChooseDifficulty()
        {
            CurrentDifficulty = (Difficulty)AskChoice("CHOOSE A DIFFICULTY", new string[]
                {
                    "Easy (monster deals 15 damage)",
                    "Medium (monster deals 20 damage)",
                    "Hard (monster deals 25 damage)"
                });
        }
        private void GameMenu()
        {
            int choice = 0;
            while (choice != 8)
            {
                string feedbackLabel = "Teacher Feedback";
                int newCount = feedbacks.CountNew(student.name);
                if (newCount > 0)
                    feedbackLabel = $"Teacher FeedBack ({newCount}) new";
                choice = AskChoice($"GAME MENU ({SettingsText()})", new string[]
                {"Start Battle", "Playground", "View Lessons", "Leaderboard", "Change Subject",
                "Change Difficulty", feedbackLabel, "Exit"});

                if (choice == 1)
                    StartBattle();
                else if (choice == 2)
                    Playground();
                else if (choice == 3)
                    ViewLesson();
                else if (choice == 4)
                    ShowLeaderboard();
                else if (choice == 5)
                    ChooseSubject();
                else if (choice == 6)
                    ChooseDifficulty();
                else if (choice == 7)
                    ShowMyFeedback();
            }
        }
        private string SettingsText()
        {
            string subject = "Random Subject";
            if (!randomSubject)
                subject = CurrentSubject.ToString();

            return $"{subject}, Grade {CurrentGrade}, {CurrentDifficulty}";
        }
        private void StartBattle()
        {
            RefreshProfiles();
            student.Heal();

            string again = "y";

            while (student.isAlive && again == "y")
            {
                if (!HandleBattle())
                    return;

                if (student.isAlive)
                {
                    Console.Write("\nFight another monster? (y/n): ");
                    again = (Console.ReadLine() ?? "").Trim().ToLower();
                }
            }

            if (!student.isAlive)
            {
                Console.WriteLine("\n ------- GAME OVER -------");
                Pause();
            }
        }
        private bool HandleBattle()
        {
            Monster monster = CreateMonster();
            int number = battleNumber + 1;
            int correct = 0, wrong = 0, xpGained = 0;
            int levelbefore = student.level;

            while (student.isAlive && monster.isAlive)
            {
                Subject subject = monster.Subject;

                if (randomSubject)
                    subject = (Subject)random.Next(1, 5);

                Question q = questionbank.GetRandomQuestion(
                    subject,
                    CurrentGrade,
                    monster.Difficulty
                );

                if (q == null)
                {
                    Console.WriteLine($"No questions available for {subject} at {monster.Difficulty} difficulty.");
                    Pause();
                    return false;
                }
                Console.Clear();
                Console.WriteLine($" ------- BATTLE {number} -------");
                Console.WriteLine($"{monster.name} ({monster.Difficulty}), Grade {CurrentGrade}");
                Console.WriteLine();

                if (randomSubject)
                {
                    Console.WriteLine($"Subject: {subject}");
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{student.name} HP: {student.health} / {student.maxHealth}   ");
                Console.ResetColor();
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"   {monster.name} HP: {monster.health} / {monster.maxHealth}");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine($"\n{q.text}");
                Console.Write("Enter your answer: ");

                double answer;
                while (!double.TryParse(Console.ReadLine(), out answer))
                    Console.WriteLine("Please enter a number: ");

                if(q.CheckingOfAnswer(answer))
                {
                    int xp = XpPerCorrect * (int)monster.Difficulty;
                    int damage = Strike(student, monster);
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine($"\nYou got it correct! You damaged the {monster.name} for {damage}" +
                        $" damage. (+{xp} XP)");
                    Console.ResetColor();
                    student.RecordAnswer(true);
                    student.AddExperience(xp);
                    correct++;
                    xpGained += xp;
                }
                else
                {
                    int damage = Strike(monster, student);
                    ShowIncorrect(q, answer);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"The {monster.name} damaged you for {damage} damage.");
                    Console.ResetColor();
                    student.RecordAnswer(false);
                    wrong++;
                }
                Pause();
            }
            battleNumber = number;

            bool won = student.isAlive;
            if(won)
            {
                student.AddExperience(WinBonusXp);
                xpGained += WinBonusXp;
            }
            student.RecordMatch(won);
            profiles.Save();

            Console.Clear();
            Console.WriteLine($" ------- BATTLE {number} ------- ");
            if (won)
            { 
                Console.Write($"You defeated the {monster.name}! ");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"(+{WinBonusXp} bonus XP)");
                Console.ResetColor();
                Console.WriteLine();
            }
            else
                Console.WriteLine($"The {monster.name} defeated you...");

            Console.Write($"{student.name} has ");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.Write($"{correct}");
            Console.ResetColor();
            Console.Write(" correct answers and ");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.Write($"{wrong}");
            Console.ResetColor();
            Console.Write(" wrong answers.");
            Console.WriteLine();
            Console.WriteLine($"Total Health: {student.health}");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"XP gained: {xpGained} | Total XP: {student.experience}");
            Console.ResetColor();
            if (student.level > levelbefore)
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"YOU HAVE LEVELED UP! You are now level {student.level}!");
                Console.ResetColor();
            }
            return true;
        }
        private int Strike(Character attacker, IDamageable defender)
        {
            int damage = attacker.Attack();
            defender.TakeDamage(damage);
            return damage;
        }
        private Monster CreateMonster()
        {
            string name = CurrentSubject + "Monster";

            Subject monsterSubject = CurrentSubject;

            if (randomSubject)
            {
                name = "Mixed Monster";
                monsterSubject = (Subject)random.Next(1, 5);
            }

            if (CurrentDifficulty == Difficulty.Easy)
                return new EasyMonster(name, monsterSubject, MonsterHealth);

            if (CurrentDifficulty == Difficulty.Medium)
                return new MediumMonster(name, monsterSubject, MonsterHealth);

            return new HardMonster(name, monsterSubject, MonsterHealth);
        }
        private void ShowIncorrect(Question q, double answer)
        {
            Console.WriteLine($"\nIncorrect! You answered {answer}.");
            Console.WriteLine($"The correct answer is {q.answer}");
        }
        private void Playground()
        {
            Subject subject = CurrentSubject;

            if (randomSubject)
            {
                int subjectChoice = AskChoice("PLAYGROUND : CHOOSE A SUBJECT", new string[] {"Arithmetic", "Measurement and Mensuration",
                "Geometry", "Algebra", "Random Subject"});
                

                if (subjectChoice == 5)
                    subject = (Subject)random.Next(1, 5);
                else
                    subject = (Subject)subjectChoice;
            }

            List<Topic> topics = questionbank.GetTopics(subject, CurrentGrade);

            if(topics.Count == 0)
            {
                Console.WriteLine($"No topics are available for {subject} in Grade {CurrentGrade}");
                Pause();
                return;
            }

            string[] topicOptions = new string[topics.Count];

            for(int i = 0; i < topics.Count; i++)
                topicOptions[i] = TopicName(topics[i]);

            int choice = AskChoice($"{subject.ToString().ToUpper()} - GRADE {CurrentGrade}: CHOOSE A TOPIC", topicOptions);

            Topic topic = topics[choice - 1];

            int correct = 0, attempted = 0;
            bool practicing = true;

            while (practicing)
            {
                Question q = questionbank.GetRandomQuestion(topic, CurrentGrade, CurrentDifficulty);
                if (q == null)
                {
                    Console.WriteLine("No questions match that selection.");
                    Pause();
                    return;
                }

                Console.Clear();

                Console.WriteLine(" ------- PLAYGROUND -------- ");
                Console.WriteLine($"{subject} > {TopicName(topic)} | Grade {CurrentGrade} | {CurrentDifficulty}");
                Console.WriteLine($"Score: {correct} / {attempted}    (type q to stop)");
                Console.WriteLine($"\n{q.text}");
                Console.Write("Your Answer: ");

                double answer;

                if (!AskAnswer(out answer))
                {
                    practicing = false;
                }
                else
                {
                    attempted++;
                    if (q.CheckingOfAnswer(answer))
                    {
                        correct++;
                        Console.WriteLine("\nCorrect!");
                    }
                    else
                        ShowIncorrect(q, answer);

                    Pause();
                }
            }
            int percent = 0;

            if(attempted > 0)
                percent = correct * 100 / attempted;

            Console.Clear();

            Console.WriteLine(" ------- PRACTICE SUMMARY -------");
            Console.WriteLine($"You answered {correct} out of {attempted} correctly ({percent}%)");

            Pause();
        }
        private bool AskAnswer(out double answer)
        {
            while(true)
            {
                string input = Console.ReadLine().Trim().ToLower();

                if (input == "q")
                {
                    answer = 0;
                    return false;
                }
                if (double.TryParse(input, out answer))
                    return true;

                Console.WriteLine("Please enter a number (or q to stop): ");
            }
        }
        private string TopicName(Topic topic)
        {
            if (topic == Topic.UnitsofMeasurement) return "Units of Measurement";
            if (topic == Topic.NumberPattern) return "Number Pattern";
            if (topic == Topic.MissingNumber) return "Missing Number";
            if (topic == Topic.BasicEquation) return "Basic Equation";
            if (topic == Topic.RatioProportion) return "Ratio and Proportion";
            return topic.ToString();
        }
        private void TeacherMode()
        {
            if (!teacher.hasPassword)
            {
                Console.WriteLine("No teacher password has been set yet. Create one now.\n");
                teacher.SetPassword(CreatePassword());
                teacher.Save();
                Console.WriteLine("\nPassword saved.");
                Pause();
            }
            else if (!Login(teacher))
            {
                Console.WriteLine("\nToo many wrong attempts. Returning to the main menu.");
                Pause();
                return;
            }
            int choice = 0;

            while (choice != 8)
            {
                choice = AskChoice("TEACHER MENU", new string[]
                {
                    "Add/Edit/View Classes",
                    "Student Progress",
                    "Leaderboard",
                    "Student Search",
                    "Give Feedback",
                    "Feedback History",
                    "Reset Student Password",
                    "Back"
                });

                if (choice == 1)
                    ViewEditClasses();
                else if (choice == 2)
                    ShowStudentProgress();
                else if (choice == 3)
                    ShowLeaderboard();
                else if (choice == 4)
                    ShowStudentSearch();
                else if (choice == 5)
                    GiveFeedback();
                else if (choice == 6)
                    ShowFeedbackHistory();
                else if (choice == 7)
                    ResetStudentPassword();
            }
        }
        private void ViewEditClasses()
        {
            while (true)
            {
                RefreshProfiles();

                int choice = AskChoice("VIEW / EDIT CLASSES", new string[]
                {
                   "Grade 4",
                   "Grade 5",
                    "Grade 6",
                    "Back"
                });

                if (choice == 4)
                    return;

                int grade = choice + 3;

                ManageGrade(grade);
            }
        }
        private void ManageGrade(int grade)
        {
            while (true)
            {
                RefreshProfiles();

                List<string> sections = profiles.GetSections(grade);

                List<string> options = new List<string>();

                options.Add("Create New Section");
                options.AddRange(sections);
                options.Add("Back");

                int choice = AskChoice($"GRADE {grade} - SECTIONS", options.ToArray());

                if (choice == options.Count)
                    return;

                if (choice == 1)
                {
                    CreateSection(grade);
                }
                else
                {
                    string selectedSection = sections[choice - 2];

                    ManageSection(grade, selectedSection);
                }
            }
        }
        private void CreateSection(int grade)
        {
            Console.Clear();

            Console.WriteLine($"------- CREATE SECTION FOR GRADE {grade} -------");
            Console.Write("Enter section name: ");

            string section = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(section))
            {
                Console.WriteLine("\nPlease enter a section name.");
            }
            else if (section.Contains("|"))
            {
                Console.WriteLine("\nSection names cannot contain the | character.");
            }
            else if (profiles.AddSection(grade, section))
            {
                Console.WriteLine($"\nSection {section} successfully created!");
            }
            else
            {
                Console.WriteLine("\nSection already exists or contains invalid characters.");
            }

            Pause();
        }
        private void ShowStudentProgress()
        {
            RefreshProfiles();
            Console.WriteLine(" ------- STUDENT PROGRESS -------");
            List<Student> all = profiles.GetLeaderboard();

            if(all.Count == 0)
            {
                Console.WriteLine("No students yet.");
            }
            else
            {
                Console.WriteLine($"{"NAME",-15}{"Lvl",-5}{"XP",-7}{"Matches",-9}{"Wins",-6}{"Losses",-8}{"Correct",-9}" +
                    $"{"Wrong",-7}Accuracy");
                Console.WriteLine(new string('-', 75));

                foreach(Student s in all)
                {
                    Console.WriteLine($"{s.name,-15}{s.level,-5}{s.experience,-7}{s.matches,-9}{s.wins,-6}{s.losses,-8}" +
                        $"{s.totalCorrect,-9}{s.totalWrong,-7}{s.accuracy}%");
                }
                Console.WriteLine($"\nTotal students: {all.Count}");
            }
            Pause();
        }
        private void ShowStudentSearch()
        {
            RefreshProfiles();
            Console.WriteLine(" ------- STUDENT SEARCH -------");
            Console.Write("Enter a name(or part of a name): ");
            string keyword = Console.ReadLine().Trim();

            if(keyword == "")
            {
                Console.WriteLine("\nNothing to search for.");
            }
            else
            {
                List<Student> results = profiles.SearchStudents(keyword);

                if(results.Count == 0)
                {
                    Console.WriteLine("\nNo students found.");
                }
                else
                {
                    Console.WriteLine($"\nFound {results.Count} student(s): \n");
                    foreach(Student s in results)
                    {
                        Console.WriteLine(s.name);
                        Console.WriteLine($"   Level {s.level} | XP: {s.experience}");
                        Console.WriteLine($"   Matches: {s.matches} | Wins: {s.wins} | Losses: {s.losses} | Win rate: {s.winrate}%");
                        Console.WriteLine($"   Correct: {s.totalCorrect} | Wrong: {s.totalWrong} | Accuracy: {s.accuracy}%\n");
                    }
                }
            }
            Pause();
        }
        private void ShowLeaderboard()
        {
            RefreshProfiles();
            Console.WriteLine(" ------- LEADERBOARD ------- ");
            List<Student> ranked = profiles.GetLeaderboard();

            if(ranked.Count == 0)
            {
                Console.WriteLine("No players yet. Play a match to get on the board!");
            }
            else
            {
                Console.WriteLine($"{"Rank",-6}{"Name",-15}{"Lvl",-5}{"XP",-7}{"Matches",-9}{"Wins",-6}Win%");
                Console.WriteLine(new string('-', 52));

                for(int i = 0; i < ranked.Count && i < 10; i++)
                {
                    Student s = ranked[i];
                    Console.WriteLine($"{(i + 1),-6}{s.name,-15}{s.level,-5}{s.experience,-7}{s.matches,-9}" +
                        $"{s.wins,-6}{s.winrate}%");
                }
            }
            Pause();
        }
        private void ShowMyFeedback()
        {
            Console.WriteLine(" ------- FEEDBACK FROM YOUR TEACHER ------- ");
            List<Feedback> mine = feedbacks.GetForStudent(student.name);

            if(mine.Count == 0)
            {
                Console.WriteLine("You have no feedback(s) yet. Keep practicing!");
            }
            else
            {
                int shown = mine.Count;
                if (shown > 20) shown = 20;
                Console.WriteLine($"Showing your {shown} newest of {mine.Count} message(s): \n");
                for(int i = 0; i < shown; i++)
                {
                    string tag = "";
                    if (!mine[i].seen)
                        tag = "  [NEW]";
                    Console.WriteLine($"[{mine[i].date}]{tag}");
                    Console.WriteLine($"  {mine[i].message}\n");

                    mine[i].seen = true;
                }
                feedbacks.Save();
            }
            Pause();
        }
        private void GiveFeedback()
        {
            RefreshProfiles();
            Console.WriteLine(" ------- GIVE FEEDBACK -------");
            Console.Write("Enter the student's name: ");
            string keyword = Console.ReadLine().Trim();

            if (keyword == "")
            {
                Console.WriteLine("\nNothing to search for.");
                Pause();
                return;
            }
            List<Student> matches = profiles.SearchStudents(keyword);
            if(matches.Count == 0)
            {
                Console.WriteLine("\nNo students found.");
                Pause();
                return;
            }
            Student chosen = matches[0];
            if(matches.Count > 1)
            {
                string[] names = new string[matches.Count];
                for(int i = 0; i < matches.Count; i++)
                    names[i] = matches[i].name;

                chosen = matches[AskChoice("WHICH STUDENT?", names) - 1];
            }
            Console.WriteLine($" ------- FEEDBACK FOR {chosen.name.ToUpper()} -------");
            Console.WriteLine("Write your message. (Leave it empty to cancel.)\n");
            Console.Write("> ");
            string message = Console.ReadLine().Trim();

            if(message == "")
            {
                Console.WriteLine("\nNo feedback was sent.");
            }
            else
            {
                feedbacks.Submit(chosen.name, message);
                Console.WriteLine($"\nFeedback sent to {chosen.name}.");
            }
            Pause();
        }
        private void ShowFeedbackHistory()
        {
            Console.WriteLine(" ------- FEEDBACK HISTORY ------- ");
            List<Feedback> all = feedbacks.GetNewestFirst();

            if(all.Count == 0)
            {
                Console.WriteLine("You have not given any feedback yet.");
            }
            else
            {
                int shown = all.Count;
                if (shown > 20) shown = 20;

                Console.WriteLine($"Showing the {shown} newest of {all.Count} message(s):\n");
                for(int i = 0; i < shown; i++)
                {
                    Console.WriteLine($"[{all[i].date}] To: {all[i].studentName} ({all[i].status})");
                    Console.WriteLine($"  {all[i].message}\n");
                }
            }
            Pause();
        }
        private void ManageSection(int grade, string section)
        {
            while (true)
            {
                RefreshProfiles();

                List<Student> students = profiles.GetStudentsInSection(grade, section);

                Console.Clear();

                var table = new Table();

                table.Border(TableBorder.Rounded);
                table.Title($"GRADE {grade}  - {Markup.Escape(section)}");

                table.AddColumn("No.");
                table.AddColumn("Student Name");
                table.AddColumn("Level");
                table.AddColumn("XP");
                table.AddColumn("Matches");
                table.AddColumn("Wins");
                table.AddColumn("Losses");

                for (int i = 0; i < students.Count; i++)
                {
                    Student s = students[i];

                    table.AddRow(
                        (i + 1).ToString(),
                        Markup.Escape(s.name),
                        s.level.ToString(),
                        s.experience.ToString(),
                        s.matches.ToString(),
                        s.wins.ToString(),
                        s.losses.ToString()
                    );
                }

                if (students.Count == 0)
                {
                    table.AddRow("-", "No students enrolled", "-", "-", "-", "-", "-");
                }

                AnsiConsole.Write(table);

                Console.WriteLine();
                Console.WriteLine($"Total Students: {students.Count}");

                Console.WriteLine("\n ------- CLASS MANAGEMENT -------");
                Console.WriteLine(" 1 - Add Student");
                Console.WriteLine(" 2 - Delete Student");
                Console.WriteLine(" 3 - Back");

                Console.Write("\nEnter your choice: ");

                string input = Console.ReadLine()?.Trim() ?? "";

                if (!int.TryParse(input, out int choice) || choice < 1 || choice > 3)
                {
                    Console.WriteLine("\nInvalid choice. Please select 1, 2, or 3.");
                    Pause();
                    continue;
                }

                if (choice == 1)
                    AddStudentToSelectedClass(grade, section);
                else if (choice == 2)
                    DeleteStudentFromSelectedClass(grade, section);
                else
                    return;
            }
        }
        private void AddStudentToSelectedClass(int grade, string section)
        {
            Console.Clear();

            Console.WriteLine($"------- ADD STUDENT TO {section} -------");

            string name = AskName();

            Student added = profiles.AddStudent(name, grade, section);

            if (added == null)
            {
                Console.WriteLine("\nA student with that name already exists.");
            }
            else
            {
                Console.WriteLine($"\nSuccessfully added {added.name}!");
                Console.WriteLine($"Grade: {grade}");
                Console.WriteLine($"Section: {section}");
                Console.WriteLine("The student can create a password during their first login.");
            }

            Pause();
        }
        private void DeleteStudentFromSelectedClass(int grade, string section)
        {
            Console.Clear();

            Console.WriteLine($" ------- DELETE STUDENT FROM GRADE {grade} -------");

            Console.Write("Enter the student's full name: ");
            string name = Console.ReadLine()?.Trim() ?? "";

            if (name == "")
            {
                Console.WriteLine("\nPlease enter a student name.");
                Pause();
                return;
            }

            List<Student> students = profiles.GetStudentsInSection(grade, section);

            Student found = students.Find(s => string.Equals(s.name, name, StringComparison.OrdinalIgnoreCase));

            if (found == null)
            {
                Console.WriteLine($"\nNo student named {name} was found in Grade {grade}.");
                Pause();
                return;
            }

            Console.Write($"\nDelete {found.name} permanently? (y/n): ");
            string confirm = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (confirm == "y")
            {
                if (profiles.DeleteStudent(found.name, grade))
                {
                    feedbacks.DeleteForStudent(found.name);

                    Console.WriteLine($"\n{found.name} has been deleted from Grade {grade}.");
                }
                else
                {
                    Console.WriteLine("\nUnable to delete the student.");
                }
            }
            else
            {
                Console.WriteLine("\nDelete cancelled.");
            }

            Pause();
        }
        private void ShowLesson(Topic topic, List<string> lines)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" ------- LESSON: {TopicName(topic).ToUpper()} (GRADE {CurrentGrade}) -------");
            Console.ResetColor();

            foreach (string line in lines)
            {
                if (line.EndsWith(":") || line.StartsWith("Example:"))
                    Console.WriteLine();
                Console.WriteLine(line.StartsWith("Step") ? "  " + line : line);
            }
            Pause();
        }
        private void ViewLesson()
        {
            int s = AskChoice($"LESSONS - GRADE {CurrentGrade}: SELECT A SUBJECT", new string[]
            {
                "Arithmetic", "Measurement and Mensuration", "Geometry", "Algebra", "Back"
            });
            if (s == 5)
                return;

            List<Topic> topics = questionbank.GetTopics((Subject)s, CurrentGrade);
            if(topics.Count == 0)
            {
                Console.WriteLine("No topics are available for that subject.");
                Pause();
                return;
            }
            int c = 0;
            while(c != topics.Count + 1)
            {
                string[] options = new string[topics.Count + 1];
                for (int i = 0; i < topics.Count; i++)
                    options[i] = TopicName(topics[i]);
                options[topics.Count] = "Back";

                c = AskChoice("SELECT A TOPIC TO STUDY", options);
                if (c == options.Length)
                    break;

                List<string> lesson = lessons.Get(topics[c - 1], CurrentGrade);
                if (lesson == null)
                {
                    Console.WriteLine("No lesson for this topic yet.");
                    Pause();
                }
                else
                    ShowLesson(topics[c - 1], lesson);
            }
        }
        private void ShowNewPlayerGuide()
        {
            Console.WriteLine("\n ------- INSTRUCTIONS ON HOW TO PLAY MATHCLASH -------");

            Console.WriteLine(" - Account: Ask your teacher to create your student account.");
            Console.WriteLine(" - First Login: Create your own password when logging in for the first time.");
            Console.WriteLine(" - Grade Level: Your grade is assigned by your teacher.");
            Console.WriteLine(" - Setup: Choose a Subject (or Random) and Difficulty (Easy/Medium/Hard).");
            Console.WriteLine(" - Lessons: Study any topic from View Lessons in the game menu, then practice it in the Playground.");
            Console.WriteLine(" - Battles: Answer math questions correctly to damage monsters and earn XP.");
            Console.WriteLine(" - Progression: Defeat monsters for bonus XP, level up every 100 XP, and climb the Leaderboard.");
            Console.WriteLine(" - Playground: Practice specific topics at your own pace without losing health or matches.");
            Console.WriteLine(" - Feedback: Check Teacher Feedback in the game menu to read notes from your teacher.");
        }
        public void Exit()
        {
            Console.Clear();
            Console.WriteLine("Thanks for playing MATHCLASH!");
            Console.ReadKey();
        }
        private int AskChoice(string title, string[] options)
        {
            int choice = 0;
            while(choice < 1 || choice > options.Length)
            {
                Console.Clear();
                Console.WriteLine($" ------- {title} ------- ");
                for(int i = 0; i < options.Length; i++)
                {
                    Console.WriteLine($"{i + 1} - {options[i]}");
                }
                Console.Write("Your choice: ");
                int.TryParse(Console.ReadLine(), out choice);
            }
            Console.Clear();
            return choice;
        }
        private string AskName()
        {
            string name = "";
            while(name == "")
            {
                Console.Write("Enter your name: ");
                name = Console.ReadLine().Trim().Replace('|', ' ').Trim();
            }
            return name;
        }
        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        private string ReadPassword()
        {
            string password = "";
            while(true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                    break;
                if(key.Key == ConsoleKey.Backspace)
                {
                    if(password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if(!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return password;
        }
        private string CreatePassword()
        {
            while (true)
            {
                Console.Write("Create a password (at least 8 characters): ");
                string first = ReadPassword();

                if (first.Length < 8)
                {
                    Console.WriteLine("That password is too short. Try again.\n");
                    continue;
                }
                Console.Write("Type the password again: ");
                string second = ReadPassword();

                if (first == second)
                {
                    Console.WriteLine("Password successfully created!");
                    return first;
                }

                Console.WriteLine("The passwords do not match. Try again.\n");
            }
        }
        private bool Login(IPasswordProtected account)
        {
            for(int attempt = 1; attempt <= 3; attempt++)
            {
                Console.Write("Enter Password: ");
                string typed = ReadPassword();

                if (account.CheckPassword(typed))
                    return true;

                Console.WriteLine($"Wrong password. ({3 - attempt} tries left)");
            }
            return false;       
        }
        private void RefreshProfiles()
        {
            profiles.ReloadIfChanged();

            if(student != null)
            {
                Student updated = profiles.FindStudent(student.name);
                if (updated != null)
                    student = updated;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            game.Start();
        }
    }
}
