namespace lb6_7
{
    public partial class Form1 : Form
    {
        private const string QuestionsFile = "questions.TXT";
        private const string AnswersFile = "answer.TXT";
        private const string ResultFile = "data.bin";
        private const int QuestionCount = 5;

        // Правильні відповіді — рядки answer.TXT після рядка "/".
        private readonly List<string> correctAnswers = new();

        public int mark;

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            dataGridView1.AllowUserToAddRows = false;
        }

        private static string DataPath(string fileName) => Path.Combine(AppContext.BaseDirectory, fileName);

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < QuestionCount; i++)
                dataGridView1.Rows.Add(i + 1, null);

            try
            {
                LoadQuestions();
                LoadAnswers();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                MessageBox.Show(this, $"Не вдалося завантажити тест:\n{ex.Message}", "Тест",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtAnswer.Enabled = false;
            }
        }

        private void LoadQuestions()
        {
            string[] questions = File.ReadAllLines(DataPath(QuestionsFile));
            if (questions.Length < QuestionCount)
                throw new InvalidDataException($"У {QuestionsFile} має бути {QuestionCount} питань.");

            // Розміщення питань на формі не змінилося.
            label5.Text = questions[0];
            label4.Text = questions[1];
            label3.Text = questions[2];
            label2.Text = questions[3];
            label1.Text = questions[4];
        }

        /// <summary>
        /// answer.TXT: групи варіантів відповідей, розділені порожніми рядками,
        /// далі рядок "/" і правильні відповіді по одній на рядок.
        /// Раніше позиція правильних відповідей ніде не запам'ятовувалась, і
        /// перевірка порівнювала відповіді з першими рядками файлу.
        /// </summary>
        private void LoadAnswers()
        {
            string[] lines = File.ReadAllLines(DataPath(AnswersFile));
            var groups = new Action<string>[]
            {
                item => comboBox1.Items.Add(item),
                item => checkedListBox2.Items.Add(item),
                item => listBox1.Items.Add(item),
                item => checkedListBox1.Items.Add(item),
                item => comboBox2.Items.Add(item),
            };

            int group = 0;
            for (int t = 0; t < lines.Length; t++)
            {
                if (lines[t] == "/")
                {
                    correctAnswers.AddRange(lines.Skip(t + 1));
                    break;
                }

                if (string.IsNullOrEmpty(lines[t]))
                    group++;
                else if (group < groups.Length)
                    groups[group](lines[t]);
            }

            if (correctAnswers.Count < QuestionCount)
                throw new InvalidDataException($"У {AnswersFile} після рядка \"/\" мають бути {QuestionCount} правильних відповідей.");
        }

        private static string CheckedItemsText(CheckedListBox list) =>
            string.Join(", ", list.CheckedItems.Cast<object>());

        // Write answer — зведення вибраних відповідей у таблицю.
        private void BtAnswer_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows[0].Cells[1].Value = comboBox1.Text;
            dataGridView1.Rows[1].Cells[1].Value = CheckedItemsText(checkedListBox1);
            dataGridView1.Rows[2].Cells[1].Value = listBox1.SelectedItem;
            dataGridView1.Rows[3].Cells[1].Value = comboBox2.Text;
            dataGridView1.Rows[4].Cells[1].Value = CheckedItemsText(checkedListBox2);
            button1.Enabled = true;
        }

        // Check — підрахунок оцінки.
        private void button1_Click(object sender, EventArgs e)
        {
            mark = 0;
            for (int row = 0; row < QuestionCount && row < correctAnswers.Count; row++)
            {
                var answer = dataGridView1.Rows[row].Cells[1].Value?.ToString();
                if (answer != null && answer == correctAnswers[row])
                    mark++;
            }

            SaveResult();
            MessageBox.Show(this, "Your mark is: " + mark, "Тест", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Записує результат у data.bin. Раніше запис відбувався при кожному кліку
        /// по одному зі списків відповідей — ще до перевірки.
        /// </summary>
        private void SaveResult()
        {
            try
            {
                using var fs = new FileStream(DataPath(ResultFile), FileMode.Create);
                using var writer = new BinaryWriter(fs);
                writer.Write("Your mark is: " + mark);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Не вдалося зберегти результат — оцінку все одно показуємо.
            }
        }
    }
}
