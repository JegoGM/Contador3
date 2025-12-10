namespace Contador3
{
   
    public partial class MainPage : ContentPage
    {
        
        private int scoreA = 0;
        private int scoreB = 0;

        public MainPage()
        {
            InitializeComponent();
            UpdateScoreDisplay();
        }

        
        private void UpdateScoreDisplay()
        {
            
            LblScoreA.Text = scoreA.ToString();
            LblScoreB.Text = scoreB.ToString();
        }

        private void OnGoalScoredA(object sender, EventArgs e)
        {
            scoreA++;
            UpdateScoreDisplay();
        }

        private void OnGoalScoredB(object sender, EventArgs e)
        {
            scoreB++;
            UpdateScoreDisplay();
        }

    
        private void OnResetClicked(object sender, EventArgs e)
        {
            scoreA = 0;
            scoreB = 0;
            UpdateScoreDisplay();
        }
    }
}