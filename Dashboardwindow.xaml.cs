using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace part1_POE
{

        namespace part1_POE
        {
            public partial class DashboardWindow : Window
            {
                public DashboardWindow()
                {
                    // This line MUST be first - it connects XAML to code-behind
                    InitializeComponent();

                    // Load sample data for display purposes
                    LoadSampleData();
                }

                private void LoadSampleData()
                {
                    // Check if the grid exists before trying to use it
                    if (RecentClaimsGrid == null)
                    {
                        return;
                    }
                    // Clear any existing items
                    RecentClaimsGrid.Items.Clear();

                    // Add sample data for demonstration
                    ClaimsGrid.Items.Add(new
                    {
                        ClaimId = "CL-1024",
                        ClaimType = "Conference",
                        ClaimAmount = "$1,250.00",
                        Status = "Approved",
                        SubmittedDate = "2023-10-15"
                    });

                    object V = RecentClaimsGrid.Items.Add(new
                    {
                        ClaimId = "CL-1025",
                        ClaimType = "Research Materials",
                        ClaimAmount = "$450.00",
                        Status = "Pending",
                        SubmittedDate = "2023-11-05"
                    });

                    object value = RecentClaimsGrid.Items.Add(new
                    {
                        ClaimId = "CL-1026",
                        ClaimType = "Travel",
                        ClaimAmount = "$780.00",
                        Status = "Submitted",
                        SubmittedDate = "2023-11-12"
                    });
                }
            }

            internal class ClaimsGrid
            {
                internal static object Items;
            }

            internal class RecentClaimsGrid
            {
                internal static object Items;
            }
        }
    }

}