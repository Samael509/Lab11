namespace Lab11
{
    public partial class Form1 : Form
    {

        private List<string> words = new List<string> { "вишня", "собака", "дом", "кот", "машина" };
        private string currentWord;
        private int correctCount = 0;
        private int incorrectCount = 0;

        private void NextWord()
        {
            Random rnd = new Random();
            currentWord = words[rnd.Next(words.Count)];
            labelWord.Text = currentWord;
            textBoxInput.Clear();
            textBoxInput.Focus();
        }

        public Form1()
        {
            InitializeComponent();
            NextWord();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBoxInput_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBoxInput.Text.Trim().Equals(currentWord, StringComparison.OrdinalIgnoreCase))
                {
                    correctCount++;
                    labelCorrect.Text = $"правильных: {correctCount}";
                }
                else
                {
                    incorrectCount++;
                    labelIncorrect.Text = $"ошибок: {incorrectCount}";
                }

                NextWord();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            correctCount = 0;
            incorrectCount = 0;
            labelCorrect.Text = $"правильных: {correctCount}";
            labelIncorrect.Text = $"нерправильных: {correctCount}";
            NextWord();
        }
    }
}
