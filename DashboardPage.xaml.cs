using System.Windows;
using System.Windows.Controls;
using ContractMonthlyClaimSystem.Lecturer;
using ContractMonthlyClaimSystem.Programme_Coordinator;
using ContractMonthlyClaimSystem.Programme_Manager;
using ContractMonthlyClaimSystem.ProgrammeManager;

namespace ContractMonthlyClaimSystem
{
    public partial class DashboardPage : UserControl
    {
        private readonly string _role;

        public DashboardPage(string role)
        {
            InitializeComponent();
            _role = role;
            ConfigureRoleAccess(_role);
        }

        private void ConfigureRoleAccess(string role)
        {
            if (BtnSubmitClaims == null ||
                BtnUploadDocs == null ||
                BtnViewHistory == null ||
                BtnTrackStatus == null ||
                BtnReviewClaims == null ||
                BtnVerifyDocs == null ||
                BtnGenerateReports == null ||
                BtnApproveClaims == null ||
                BtnAuditTrail == null ||
                BtnExportReports == null ||
                BtnCheckStats == null)
            {
                return;
            }

            
            BtnSubmitClaims.Visibility = Visibility.Collapsed;
            BtnUploadDocs.Visibility = Visibility.Collapsed;
            BtnViewHistory.Visibility = Visibility.Collapsed;
            BtnTrackStatus.Visibility = Visibility.Collapsed;
            BtnReviewClaims.Visibility = Visibility.Collapsed;
            BtnVerifyDocs.Visibility = Visibility.Collapsed;
            BtnGenerateReports.Visibility = Visibility.Collapsed;
            BtnApproveClaims.Visibility = Visibility.Collapsed;
            BtnAuditTrail.Visibility = Visibility.Collapsed;
            BtnExportReports.Visibility = Visibility.Collapsed;
            BtnCheckStats.Visibility = Visibility.Collapsed;

        
            switch (role)
            {
                case "Lecturer":
                    BtnSubmitClaims.Visibility = Visibility.Visible;
                    BtnUploadDocs.Visibility = Visibility.Visible;
                    BtnViewHistory.Visibility = Visibility.Visible;
                    BtnTrackStatus.Visibility = Visibility.Visible;
                    break;

                case "Program Coordinator":
                    BtnReviewClaims.Visibility = Visibility.Visible;
                    BtnVerifyDocs.Visibility = Visibility.Visible;
                    BtnGenerateReports.Visibility = Visibility.Visible;
                    break;

                case "Program Manager":
                    BtnApproveClaims.Visibility = Visibility.Visible;
                    BtnAuditTrail.Visibility = Visibility.Visible;
                    BtnExportReports.Visibility = Visibility.Visible;
                    BtnCheckStats.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void SubmitClaims_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new SubmitClaim_Page();
        private void UploadDocs_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new UploadDocumentsPage();
        private void History_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new ViewHistoryPage();
        private void Status_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new TrackStatusPage();

        
        private void ReviewClaims_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new ReviewClaimsPage();
        private void VerifyDocs_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new VerifyDocumentsPage();
        private void GenerateReports_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new GenerateReportsPage();

        
        private void ApproveClaims_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new ApproveClaimsPage();
        private void AuditTrail_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new AuditTrailPage();
        private void ExportReports_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new ExportReportsPage();
        private void CheckStats_Click(object sender, RoutedEventArgs e) => MainPageContent.Content = new CheckStatisticsPage();
    }
}