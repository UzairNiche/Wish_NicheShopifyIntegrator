using Microsoft.Extensions.Configuration;
using NicheMuhanCoporateApi;
using NicheShopifyIntegratorV1;
using NicheTranferUtility.Models;
using System.IO;
using System.Windows;
using System.Windows.Controls;
namespace NicheTranferUtility.Views
{
    public partial class TransferView : UserControl
    {
        private readonly ProductRepository _productRepo;
        private readonly FileLoggerServ _logger;

        public TransferView()
        {
            InitializeComponent();
            // Attach event handlers after UI is initialized
            rbDefaultSeason.Checked += RbDefaultSeason_Checked;
            rbDefaultSeason.Unchecked += RbDefaultSeason_Unchecked;
            rbOtherOptions.Checked += RbOtherOptions_Checked;
            rbOtherOptions.Unchecked += RbOtherOptions_Unchecked;
            rbSalesOrders.Checked += RbSalesOrders_Checked;
            rbInvoices.Checked += RbInvoices_Checked;

            //btnTransfer.Click += BtnTransfer_Click;
            //btnExit.Click += BtnExit_Click;
            // Setup Dapper helper + repository
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            IConfiguration cfg = builder.Build();
            IDapperHelper dapper = new DapperHelper(cfg);
            _productRepo = new ProductRepository(dapper);
            // Load seasons
            Loaded += TransferView_Loaded;


            // ✅ Logger
            _logger = new FileLoggerServ(cfg);
        }
        private async void TransferView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadSeasonsAsync();
            await LoadPricePointsAsync();
            //
            await LoadSalesOrder();
            await LoadInvoicesAsync();
            // call counts only after UI is fully loaded
            await UpdateOrderCountsAsync();

            await LoadRecevingLocationRMS();
            await LoadIssueLocationRMS();
        }
        // --- Season Transfer Option Event Handlers ---
        private void RbDefaultSeason_Checked(object sender, RoutedEventArgs e)
        {
            // Disable all options when "Default" is checked
            DisableAllSeasonOptions();
        }
        private void RbDefaultSeason_Unchecked(object sender, RoutedEventArgs e)
        {
            // No action needed here, as Other Options will handle enabling
        }
        private void RbOtherOptions_Checked(object sender, RoutedEventArgs e)
        {
            // Enable all options when "Other Options" is checked
            EnableAllSeasonOptions();
        }
        private void RbOtherOptions_Unchecked(object sender, RoutedEventArgs e)
        {
            // Disable all options when "Other Options" is unchecked
            DisableAllSeasonOptions();
        }

        private void EnableAllSeasonOptions()
        {
            chkDepartment.IsEnabled = true;
            chkCategory.IsEnabled = true;
            chkRange.IsEnabled = true;
            chkStory.IsEnabled = true;
            chkExistingSeason.IsEnabled = true;
            chkUserDefined.IsEnabled = true;
            // Sub-controls start disabled until their checkbox is checked
            cmbExistingSeason.IsEnabled = chkExistingSeason.IsChecked == true;
            txtUserDefinedSeason.IsEnabled = chkUserDefined.IsChecked == true;
        }

        private void DisableAllSeasonOptions()
        {
            chkDepartment.IsEnabled = false;
            chkCategory.IsEnabled = false;
            chkRange.IsEnabled = false;
            chkStory.IsEnabled = false;
            chkExistingSeason.IsEnabled = false;
            chkUserDefined.IsEnabled = false;
            cmbExistingSeason.IsEnabled = false;
            txtUserDefinedSeason.IsEnabled = false;
            // Uncheck all to reset
            UncheckAllSeasonOptions();
        }

        private void UncheckAllSeasonOptions()
        {
            chkDepartment.IsChecked = false;
            chkCategory.IsChecked = false;
            chkRange.IsChecked = false;
            chkStory.IsChecked = false;
            chkExistingSeason.IsChecked = false;
            chkUserDefined.IsChecked = false;
        }

        // Unified handler for all season option checkboxes (enforces single selection)
        private void SeasonOption_Checked(object sender, RoutedEventArgs e)
        {
            var currentCheckbox = sender as CheckBox;
            if (currentCheckbox == null) return;

            // Enforce single selection: uncheck all others
            chkDepartment.IsChecked = (currentCheckbox == chkDepartment);
            chkCategory.IsChecked = (currentCheckbox == chkCategory);
            chkRange.IsChecked = (currentCheckbox == chkRange);
            chkStory.IsChecked = (currentCheckbox == chkStory);
            chkExistingSeason.IsChecked = (currentCheckbox == chkExistingSeason);
            chkUserDefined.IsChecked = (currentCheckbox == chkUserDefined);

            // Enable sub-controls based on which one is checked
            cmbExistingSeason.IsEnabled = (currentCheckbox == chkExistingSeason);
            txtUserDefinedSeason.IsEnabled = (currentCheckbox == chkUserDefined);

            // Reload seasons if Existing Season is selected
            if (currentCheckbox == chkExistingSeason)
            {
                LoadSeasonsAsync();
            }
        }

        private void SeasonOption_Unchecked(object sender, RoutedEventArgs e)
        {
            var currentCheckbox = sender as CheckBox;
            if (currentCheckbox == null) return;

            // Disable sub-controls if their checkbox is unchecked
            if (currentCheckbox == chkExistingSeason)
            {
                cmbExistingSeason.IsEnabled = false;
            }
            else if (currentCheckbox == chkUserDefined)
            {
                txtUserDefinedSeason.IsEnabled = false;
            }
        }

        // --- Order Type Event Handlers ---
        private void RbSalesOrders_Checked(object sender, RoutedEventArgs e)
        {
            ShowSalesOrderOptions();
            UpdateOrderCountsAsync();
        }
        private void RbInvoices_Checked(object sender, RoutedEventArgs e)
        {
            ShowInvoiceOptions();
            UpdateOrderCountsAsync();
        }
        // Method to show Sales Orders options
        private void ShowSalesOrderOptions()
        {
            if (rbOriginalOrderQtys != null && rbBalanceQtys != null)
            {
                rbOriginalOrderQtys.IsEnabled = true;
                rbBalanceQtys.IsEnabled = true;
            }
        }
        // Method to show Invoices options
        private void ShowInvoiceOptions()
        {
            if (rbOriginalOrderQtys != null && rbBalanceQtys != null)
            {
                rbOriginalOrderQtys.IsEnabled = false;
                rbBalanceQtys.IsEnabled = false;
            }
        }
        // --- End of Order Type Event Handlers ---
        private async Task LoadSeasonsAsync()
        {
            try
            {
                var seasons = await _productRepo.GetSeasonFromERP();
                cmbExistingSeason.ItemsSource = seasons;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load seasons: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async Task LoadPricePointsAsync()
        {
            try
            {
                var pricePoints = await _productRepo.GetPricePointsFromERP();
                cmbPricePoints.ItemsSource = pricePoints;
                //
                cmbMSRPPricePoints.ItemsSource = pricePoints;
                cmbPricePointsOrder.ItemsSource = pricePoints;
            }
            catch (Exception)
            {
                MessageBox.Show($"Failed to load PricePoint: {1}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async Task LoadSalesOrder()
        {
            try
            {

                var salesOrders = await _productRepo.GetOrdersFromERP();
                cmbSalesOrders.ItemsSource = salesOrders;

            }
            catch (Exception)
            {
                MessageBox.Show($"Failed to load salesOrders Dropdown", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private async Task LoadInvoicesAsync()
        {
            try
            {

                var salesOrders = await _productRepo.GetInvoicesForSelectionAsync();
                cmbInvoices.ItemsSource = salesOrders;

            }
            catch (Exception)
            {
                MessageBox.Show($"Failed to load salesOrders Dropdown", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        private async Task LoadRecevingLocationRMS()
        {
            try
            {
                var receivingLocations = await _productRepo.GetReceiveingLocationsFromRMS();
                cmbReceivingLocation.ItemsSource = receivingLocations;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Failed to load Receiving Location dropdown",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private async Task LoadIssueLocationRMS()
        {
            try
            {
                var issueLocations = await _productRepo.GetIssueLocationsFromRMS();
                cmbIssueLocation.ItemsSource = issueLocations;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Failed to load Receiving Location dropdown",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private async Task UpdateOrderCountsAsync()
        {
            try
            {
                if (rbSalesOrders == null || rbInvoices == null || rbAllOrders == null)
                    return;
                // ✅ When "Styles" transfer is selected
                if (rbStyles.IsChecked == true)
                {
                    var styleCounts = await _productRepo.GetStyleCountInfoFromERP();
                    rbAllStyles.Content = $"All Styles ({styleCounts.AllStyleCount})";
                    rbTaggedStyles.Content = $"Tagged Styles ({styleCounts.TaggesStyleCount})";
                    rbUntaggedStyles.Content = $"Untagged Styles ({styleCounts.UnTaggedStyleCount})";
                }

                if (rbSalesOrders.IsChecked == true)
                {
                    var salesOrderCounts = await _productRepo.GetOrderCountInfoFromERP();
                    rbAllOrders.Content = $"All Sales Orders ({salesOrderCounts.AllOrderCount})";
                    rbTaggedOrders.Content = $"Tagged Sales Orders ({salesOrderCounts.TaggesOrderCount})";
                    rbUntaggedOrders.Content = $"Untagged Sales Orders ({salesOrderCounts.UnTaggedOrderCount})";
                }
                else if (rbInvoices.IsChecked == true)
                {
                    var invoiceCounts = await _productRepo.GetInvoiceCountInfoFromERP();
                    rbAllOrders.Content = $"All Invoices ({invoiceCounts.AllInvoiceCount})";
                    rbTaggedOrders.Content = $"Tagged Invoices ({invoiceCounts.TaggesInvoiceCount})";
                    rbUntaggedOrders.Content = $"Untagged Invoices ({invoiceCounts.UnTaggedInvoiceCount})";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update counts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnTransfer_Click(object sender, RoutedEventArgs e)
        {
            btnTransfer.IsEnabled = false;
            btnExit.IsEnabled = false;

            ProgressSection.Visibility = Visibility.Visible;
            transferProgressBar.Value = 0;
            progressStatusText.Text = "Transferring...";

            bool transferSuccess = false;
            long auditId = 0;                 // ✅ ADD
            int totalFound = 0;               // ✅ ADD (repo can update later)
            int totalInserted = 0;            // ✅ ADD

            await _logger.LogAsync("Transfer started.");

            try
            {
                // ==========================
                // STYLE TRANSFER
                // ==========================
                if (rbStyles.IsChecked == true)
                {
                    await _logger.LogAsync("Style transfer selected.");

                    StyleTransferFilter filter = StyleTransferFilter.Tagged;

                    if (rbTaggedStyles.IsChecked == true)
                    {
                        await _logger.LogAsync("Tagged Styles transfer started.");
                        filter = StyleTransferFilter.Tagged;
                    }
                    else if (rbAllStyles.IsChecked == true)
                    {
                        await _logger.LogAsync("All Styles transfer started.");
                        filter = StyleTransferFilter.All;
                    }
                    else if (rbUntaggedStyles.IsChecked == true)
                    {
                        await _logger.LogAsync("Untagged Styles transfer started.");
                        filter = StyleTransferFilter.Untagged;
                    }

                    //  AUDIT START (ONLY ADDITION)
                    auditId = await _productRepo.CreateStyleTransferAuditAsync(filter);

                    //  existing transfer call
                    transferSuccess =
                        await _productRepo.TransferTagedStyleERPtoRMS(filter,auditId);

                    // ℹ️ counts can be updated inside repo later
                    // keeping 0 for now (no logic change)
                }

                // ==========================
                // ORDER TRANSFER
                // ==========================
                else if (rbOrders.IsChecked == true)
                {
                    if (rbInvoices.IsChecked == true)
                    {
                        string issueLocation = cmbIssueLocation.SelectedValue?.ToString();
                        string receivingLocation = cmbReceivingLocation.SelectedValue?.ToString();
                        string retailPrice = cmbPricePointsOrder.SelectedValue?.ToString();
                        string costPrice = "Sales Order Price";

                        await _logger.LogAsync(
                            $"Invoice transfer started | IssueLocation={issueLocation}, ReceivingLocation={receivingLocation}, RetailPrice={retailPrice}");

                        if (string.IsNullOrEmpty(issueLocation) ||
                            string.IsNullOrEmpty(receivingLocation) ||
                            string.IsNullOrEmpty(retailPrice))
                        {
                            await _logger.LogAsync("Invoice transfer validation failed.");
                            MessageBox.Show(
                                "Please select Issue Location, Receiving Location, and Retail Price.",
                                "Validation Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }

                        transferSuccess = await _productRepo.TransferTagedInvoiceERPtoRMS(
                            issueLocation,
                            receivingLocation,
                            retailPrice,
                            costPrice
                        );
                    }
                    else if (rbSalesOrders.IsChecked == true)
                    {
                        await _logger.LogAsync("Sales Order transfer selected (not implemented).");
                        MessageBox.Show("Sales Order transfer is not implemented yet.");
                    }
                }

                // ==========================
                // PROGRESS
                // ==========================
                if (transferSuccess)
                {
                    for (int i = 0; i <= 100; i++)
                    {
                        transferProgressBar.Value = i;
                        await Task.Delay(10);
                    }

                    await _logger.LogAsync("Transfer completed successfully.");

                    // ✅ AUDIT SUCCESS
                    if (auditId > 0)
                    {
                        await _productRepo.UpdateStyleTransferAuditAsync(
                            auditId,
                            true,
                            null,
                            totalFound,
                            totalInserted
                        );
                    }
                }
                else
                {
                    await _logger.LogAsync("Transfer completed but marked as FAILED.");

                    // ✅ AUDIT FAILED (NO EXCEPTION)
                    if (auditId > 0)
                    {
                        await _productRepo.UpdateStyleTransferAuditAsync(
                            auditId,
                            false,
                            "Transfer returned false",
                            totalFound,
                            totalInserted
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                await _logger.LogAsync("Transfer failed with exception.", ex);

                // ✅ AUDIT FAILED (EXCEPTION)
                if (auditId > 0)
                {
                    await _productRepo.UpdateStyleTransferAuditAsync(
                        auditId,
                        false,
                        ex.Message,
                        totalFound,
                        totalInserted
                    );
                }

                MessageBox.Show(
                    $"Transfer failed: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                ProgressSection.Visibility = Visibility.Collapsed;
                btnTransfer.IsEnabled = true;
                btnExit.IsEnabled = true;
            }

            MessageBox.Show(
                transferSuccess ? "Transfer completed successfully!" : "Transfer failed.",
                transferSuccess ? "Success" : "Error",
                MessageBoxButton.OK,
                transferSuccess ? MessageBoxImage.Information : MessageBoxImage.Error
            );
        }


        //private async void BtnTransfer_Click(object sender, RoutedEventArgs e)
        //{
        //    btnTransfer.IsEnabled = false;
        //    btnExit.IsEnabled = false;

        //    ProgressSection.Visibility = Visibility.Visible;
        //    transferProgressBar.Value = 0;
        //    progressStatusText.Text = "Transferring...";

        //    bool transferSuccess = false;

        //    await _logger.LogAsync("Transfer started.");

        //    try
        //    {
        //        // ==========================
        //        // STYLE TRANSFER
        //        // ==========================
        //        if (rbStyles.IsChecked == true)
        //        {
        //            await _logger.LogAsync("Style transfer selected.");

        //            // ✅ ADD THIS (no removal)
        //            StyleTransferFilter filter = StyleTransferFilter.Tagged;

        //            if (rbTaggedStyles.IsChecked == true)
        //            {
        //                await _logger.LogAsync("Tagged Styles transfer started.");
        //                filter = StyleTransferFilter.Tagged;
        //            }
        //            else if (rbAllStyles.IsChecked == true)
        //            {
        //                await _logger.LogAsync("All Styles transfer started.");
        //                filter = StyleTransferFilter.All;
        //            }
        //            else if (rbUntaggedStyles.IsChecked == true)
        //            {
        //                await _logger.LogAsync("Untagged Styles transfer started.");
        //                filter = StyleTransferFilter.Untagged;
        //            }

        //            // ✅ ONLY CHANGE: method overload with filter
        //            transferSuccess =
        //                await _productRepo.TransferTagedStyleERPtoRMS(filter);
        //        }

        //        // ==========================
        //        // ORDER TRANSFER
        //        // ==========================
        //        else if (rbOrders.IsChecked == true)
        //        {
        //            // --------------------------
        //            // INVOICE TRANSFER
        //            // --------------------------
        //            if (rbInvoices.IsChecked == true)
        //            {
        //                string issueLocation = cmbIssueLocation.SelectedValue?.ToString();
        //                string receivingLocation = cmbReceivingLocation.SelectedValue?.ToString();
        //                string retailPrice = cmbPricePointsOrder.SelectedValue?.ToString();
        //                string costPrice = "Sales Order Price";

        //                await _logger.LogAsync(
        //                    $"Invoice transfer started | IssueLocation={issueLocation}, ReceivingLocation={receivingLocation}, RetailPrice={retailPrice}");

        //                if (string.IsNullOrEmpty(issueLocation) ||
        //                    string.IsNullOrEmpty(receivingLocation) ||
        //                    string.IsNullOrEmpty(retailPrice))
        //                {
        //                    await _logger.LogAsync("Invoice transfer validation failed.");
        //                    MessageBox.Show(
        //                        "Please select Issue Location, Receiving Location, and Retail Price.",
        //                        "Validation Error",
        //                        MessageBoxButton.OK,
        //                        MessageBoxImage.Warning);
        //                    return;
        //                }

        //                transferSuccess = await _productRepo.TransferTagedInvoiceERPtoRMS(
        //                    issueLocation,
        //                    receivingLocation,
        //                    retailPrice,
        //                    costPrice
        //                );
        //            }

        //            // --------------------------
        //            // SALES ORDER TRANSFER
        //            // --------------------------
        //            else if (rbSalesOrders.IsChecked == true)
        //            {
        //                await _logger.LogAsync("Sales Order transfer selected (not implemented).");
        //                MessageBox.Show("Sales Order transfer is not implemented yet.");
        //            }
        //        }

        //        // ==========================
        //        // PROGRESS
        //        // ==========================
        //        if (transferSuccess)
        //        {
        //            for (int i = 0; i <= 100; i++)
        //            {
        //                transferProgressBar.Value = i;
        //                await Task.Delay(10);
        //            }

        //            await _logger.LogAsync("Transfer completed successfully.");
        //        }
        //        else
        //        {
        //            await _logger.LogAsync("Transfer completed but marked as FAILED.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await _logger.LogAsync("Transfer failed with exception.", ex);

        //        MessageBox.Show(
        //            $"Transfer failed: {ex.Message}",
        //            "Error",
        //            MessageBoxButton.OK,
        //            MessageBoxImage.Error);
        //    }
        //    finally
        //    {
        //        ProgressSection.Visibility = Visibility.Collapsed;
        //        btnTransfer.IsEnabled = true;
        //        btnExit.IsEnabled = true;
        //    }

        //    MessageBox.Show(
        //        transferSuccess ? "Transfer completed successfully!" : "Transfer failed.",
        //        transferSuccess ? "Success" : "Error",
        //        MessageBoxButton.OK,
        //        transferSuccess ? MessageBoxImage.Information : MessageBoxImage.Error
        //    );
        //}


        //private async void BtnTransfer_Click(object sender, RoutedEventArgs e)
        //{
        //    btnTransfer.IsEnabled = false;
        //    btnExit.IsEnabled = false;

        //    ProgressSection.Visibility = Visibility.Visible;
        //    transferProgressBar.Value = 0;
        //    progressStatusText.Text = "Transferring...";

        //    bool transferSuccess = false;

        //    await _logger.LogAsync("Transfer started.");

        //    try
        //    {
        //        // ==========================
        //        // STYLE TRANSFER
        //        // ==========================
        //        if (rbStyles.IsChecked == true)
        //        {
        //            await _logger.LogAsync("Style transfer selected.");

        //            if (rbTaggedStyles.IsChecked == true)
        //            {
        //                await _logger.LogAsync("Tagged Styles transfer started.");
        //                transferSuccess = await _productRepo.TransferTagedStyleERPtoRMS();
        //            }
        //            else if (rbAllStyles.IsChecked == true)
        //            {
        //                await _logger.LogAsync("All Styles transfer started.");
        //                transferSuccess = await _productRepo.TransferTagedStyleERPtoRMS();
        //            }
        //            else if (rbUntaggedStyles.IsChecked == true)
        //            {
        //                await _logger.LogAsync("Untagged Styles selected (not implemented).");
        //                MessageBox.Show("Untagged Styles transfer is not implemented yet.");
        //            }
        //        }

        //        // ==========================
        //        // ORDER TRANSFER
        //        // ==========================
        //        else if (rbOrders.IsChecked == true)
        //        {
        //            // --------------------------
        //            // INVOICE TRANSFER
        //            // --------------------------
        //            if (rbInvoices.IsChecked == true)
        //            {
        //                string issueLocation = cmbIssueLocation.SelectedValue?.ToString();
        //                string receivingLocation = cmbReceivingLocation.SelectedValue?.ToString();
        //                string retailPrice = cmbPricePointsOrder.SelectedValue?.ToString();
        //                string costPrice = "Sales Order Price";

        //                await _logger.LogAsync(
        //                    $"Invoice transfer started | IssueLocation={issueLocation}, ReceivingLocation={receivingLocation}, RetailPrice={retailPrice}");

        //                if (string.IsNullOrEmpty(issueLocation) ||
        //                    string.IsNullOrEmpty(receivingLocation) ||
        //                    string.IsNullOrEmpty(retailPrice))
        //                {
        //                    await _logger.LogAsync("Invoice transfer validation failed.");
        //                    MessageBox.Show(
        //                        "Please select Issue Location, Receiving Location, and Retail Price.",
        //                        "Validation Error",
        //                        MessageBoxButton.OK,
        //                        MessageBoxImage.Warning);
        //                    return;
        //                }

        //                transferSuccess = await _productRepo.TransferTagedInvoiceERPtoRMS(
        //                    issueLocation,
        //                    receivingLocation,
        //                    retailPrice,
        //                    costPrice
        //                );
        //            }

        //            // --------------------------
        //            // SALES ORDER TRANSFER
        //            // --------------------------
        //            else if (rbSalesOrders.IsChecked == true)
        //            {
        //                await _logger.LogAsync("Sales Order transfer selected (not implemented).");
        //                MessageBox.Show("Sales Order transfer is not implemented yet.");
        //            }
        //        }

        //        // ==========================
        //        // PROGRESS
        //        // ==========================
        //        if (transferSuccess)
        //        {
        //            for (int i = 0; i <= 100; i++)
        //            {
        //                transferProgressBar.Value = i;
        //                await Task.Delay(10);
        //            }

        //            await _logger.LogAsync("Transfer completed successfully.");
        //        }
        //        else
        //        {
        //            await _logger.LogAsync("Transfer completed but marked as FAILED.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await _logger.LogAsync("Transfer failed with exception.", ex);

        //        MessageBox.Show(
        //            $"Transfer failed: {ex.Message}",
        //            "Error",
        //            MessageBoxButton.OK,
        //            MessageBoxImage.Error);
        //    }
        //    finally
        //    {
        //        ProgressSection.Visibility = Visibility.Collapsed;
        //        btnTransfer.IsEnabled = true;
        //        btnExit.IsEnabled = true;
        //    }

        //    MessageBox.Show(
        //        transferSuccess ? "Transfer completed successfully!" : "Transfer failed.",
        //        transferSuccess ? "Success" : "Error",
        //        MessageBoxButton.OK,
        //        transferSuccess ? MessageBoxImage.Information : MessageBoxImage.Error
        //    );
        //}

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }
    }
}