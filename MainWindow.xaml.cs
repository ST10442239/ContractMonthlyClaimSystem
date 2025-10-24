using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ContractMonthlyClaimSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Show SignUp page first
            MainFrame.Content = new SignUp_Page();
        }

        // Navigate to dashboard after sign up/login
        public void NavigateToDashboard()
        {
            MainFrame.Content = new Login_Page();
        }
    }
}