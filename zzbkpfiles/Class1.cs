//using Dapper;
//using NicheMuhanCoporateApi;
//using NicheTranferUtility;

//public class GetStyleERPData : IGetStyleERPData
//{
//    private readonly DapperHelper _context;

//    public GetStyleERPData(DapperHelper dapperHelper)
//    {
//        _context = dapperHelper;
//    }




//    #region Truncate tables

//    public async Task TruncateImportTablesAsync()
//    {
//        const string sql = @"
//        TRUNCATE TABLE tbl_Import_Colors;
//        TRUNCATE TABLE tbl_Import_SizesP;
//        TRUNCATE TABLE tbl_Import_Styles;
//    ";

//        using var connection = _context.CreateRMSConnection();
//        await connection.ExecuteAsync(sql);
//    }

//    #endregion

//    #region Style_Season

//    // 1️⃣ Get ONLY ONE season from ERP
//    public async Task<tbl_Import_Seasons?> GetStyleSeasonERP()
//    {
//        const string query = @"
//        SELECT TOP 1
//            s.season AS Code,
//            s.description AS Description
//        FROM tblGarments tg
//        INNER JOIN tblSeason s ON s.seasonId = tg.seasonId
//        WHERE tg.Tag = True
//        ORDER BY s.seasonId;
//    ";

//        using var connection = _context.CreateERPConnection();
//        return await connection.QueryFirstOrDefaultAsync<tbl_Import_Seasons>(query);
//    }

//    // 2️⃣ Check if season already exists in RMS
//    private async Task<bool> SeasonExistsAsync(string code)
//    {
//        const string query = @"
//        SELECT 1
//        FROM tbl_Import_Seasons
//        WHERE Code = @Code;
//    ";

//        using var connection = _context.CreateRMSConnection();
//        var result = await connection.QueryFirstOrDefaultAsync<int?>(query, new { Code = code });
//        return result.HasValue;
//    }

//    // 3️⃣ Insert season into RMS
//    public async Task<long> InsertSeasonAsync(tbl_Import_Seasons season)
//    {
//        const string insertQuery = @"
//        INSERT INTO tbl_Import_Seasons
//        (PUID, Version, SystemFlag_Active, OwnerUID, Code, Description)
//        VALUES
//        (@PUID, @Version, @SystemFlag_Active, @OwnerUID, @Code, @Description);

//        SELECT CAST(SCOPE_IDENTITY() AS bigint);
//    ";

//        using var connection = _context.CreateRMSConnection();

//        return await connection.ExecuteScalarAsync<long>(insertQuery, new
//        {
//            PUID = season.PUID,
//            Version = season.Version ?? 0,
//            SystemFlag_Active = season.SystemFlag_Active ?? 0,
//            OwnerUID = season.OwnerUID ?? 0,
//            Code = season.Code,
//            Description = season.Description
//        });
//    }

//    // 4️⃣ Main import method (SAFE & IDEMPOTENT)
//    public async Task ImportSeasonFromERP()
//    {
//        var erpSeason = await GetStyleSeasonERP();

//        if (erpSeason == null || string.IsNullOrWhiteSpace(erpSeason.Code))
//            return;

//        // 🔐 Prevent duplicate key violation
//        bool exists = await SeasonExistsAsync(erpSeason.Code);

//        if (!exists)
//        {
//            await InsertSeasonAsync(erpSeason);
//        }
//        // else: season already exists → do nothing (correct behavior)
//    }

//    #endregion


//    //#region Style_Season
//    //public async Task<tbl_Import_Seasons?> GetStyleSeasonERP()
//    //{
//    //    const string query = @"
//    //    SELECT TOP 1
//    //        s.season AS Code,
//    //        s.description AS Description
//    //    FROM tblGarments tg
//    //    INNER JOIN tblSeason s ON s.seasonId = tg.seasonId
//    //    WHERE tg.Tag = True
//    //    ORDER BY s.seasonId;
//    //";

//    //    using var connection = _context.CreateERPConnection();
//    //    return await connection.QueryFirstOrDefaultAsync<tbl_Import_Seasons>(query);
//    //}

//    ////public async Task<tbl_Import_Seasons> GetStyleSeasonERP()
//    ////{
//    ////    const string query = @"select
//    ////                            tg.StyleID,
//    ////                            tg.StyleNumber,
//    ////                            s.season  AS Code,
//    ////                            s.description
//    ////                            from 
//    ////                            (
//    ////                            tblGarments AS tg
//    ////                            Inner Join tblSeason s
//    ////                            On s.seasonId = tg.seasonId)

//    ////                            WHERE 
//    ////                                tg.Tag = True;";
//    ////    var connection = _context.CreateERPConnection();
//    ////    return await connection.QueryFirstOrDefaultAsync<tbl_Import_Seasons>(query);
//    ////}
//    //public async Task<long> InsertSeasonAsync(tbl_Import_Seasons season)
//    //{
//    //    const string insertQuery = @"
//    //                        INSERT INTO tbl_Import_Seasons
//    //                        (PUID, Version, SystemFlag_Active, OwnerUID, Code, Description)
//    //                        VALUES
//    //                        (@PUID, @Version, @SystemFlag_Active, @OwnerUID, @Code, @Description);
//    //                        SELECT CAST(SCOPE_IDENTITY() as bigint);
//    //                    ";

//    //    using var connection = _context.CreateRMSConnection();

//    //    var newId = await connection.ExecuteScalarAsync<long>(insertQuery, new
//    //    {
//    //        PUID = season.PUID, // NULL unless you set a parent
//    //        Version = season.Version ?? 0,
//    //        SystemFlag_Active = season.SystemFlag_Active ?? 0,
//    //        OwnerUID = season.OwnerUID ?? 0,
//    //        Code = season.Code,
//    //        Description = season.Description
//    //    });

//    //    return newId;
//    //}

//    //public async Task ImportSeasonFromERP()
//    //{
//    //    var erpSeason = await GetStyleSeasonERP();

//    //    if (erpSeason != null)
//    //    {
//    //        await InsertSeasonAsync(erpSeason);
//    //    }
//    //}

//    //#endregion

//    #region Style_Color

//    //Getdata From ERP
//    public async Task<IEnumerable<tbl_Import_Colors>> GetStyleColorsERP()
//    {
//        const string query = @"
//                            SELECT DISTINCT
//                                tg.StyleID,
//                                tg.StyleNumber,
//                                gs.colourwayid,
//                                cl.colour AS ColorCode,
//                                cl.colour AS ColorDesc
//                            FROM 
//                                ((tblGarments AS tg 
//                                    INNER JOIN tblGarmentSizes AS gs 
//                                        ON gs.styleId = tg.styleId)
//                                INNER JOIN tblColours AS cl 
//                                    ON cl.colourId = gs.colourwayid)
//                            WHERE 
//                                tg.Tag = True;";

//        var connection = _context.CreateERPConnection();
//        return await connection.QueryAsync<tbl_Import_Colors>(query);
//    }

//    //Insert Color
//    public async Task<long> InsertColorAsync(tbl_Import_Colors color)
//    {
//        const string insertQuery = @"
//        INSERT INTO tbl_Import_Colors
//        (PUID, Version, SystemFlag_Active, OwnerUID, GroupName, ColorCode, ColorDesc)
//        VALUES
//        (@PUID, @Version, @SystemFlag_Active, @OwnerUID, @GroupName, @ColorCode, @ColorDesc);

//        SELECT CAST(SCOPE_IDENTITY() AS bigint);
//        ";

//        using var connection = _context.CreateRMSConnection();

//        var newId = await connection.ExecuteScalarAsync<long>(insertQuery, new
//        {
//            PUID = color.PUID,                    // optional
//            Version = color.Version ?? 0,
//            SystemFlag_Active = color.SystemFlag_Active ?? 1,
//            OwnerUID = color.OwnerUID ?? 0,

//            GroupName = color.GroupName,          // can be NULL
//            ColorCode = color.ColorCode,
//            ColorDesc = color.ColorDesc
//        });

//        return newId;
//    }

//    public async Task InsertAllColorsFromERP()
//    {
//        var colors = await GetStyleColorsERP();

//        foreach (var color in colors)
//        {
//            await InsertColorAsync(color);
//        }
//    }

//    #endregion

//    #region Style_Size

//    public async Task<IEnumerable<tbl_Import_SizesP>> GetStyleSizesERP()
//    {
//        const string query = @"
//        TRANSFORM FIRST(X.sizeLabel) AS SizeValue
//        SELECT X.GroupName
//        FROM
//        (
//            SELECT 
//                sw.sizeway AS GroupName,
//                sw.sizewayId,
//                sz.sizeLabel,
//                sz.sizeId,
//                (
//                    SELECT COUNT(*)
//                    FROM tblSizes AS s2
//                    WHERE s2.sizeId < sz.sizeId
//                      AND EXISTS (
//                          SELECT 1
//                          FROM tblGarmentSizes AS gs2
//                          INNER JOIN tblGarments AS tg2 ON tg2.StyleID = gs2.StyleID
//                          WHERE gs2.sizeId = s2.sizeId
//                            AND tg2.sizewayId1 = sw.sizewayId
//                      )
//                ) + 1 AS SeqNum
//            FROM
//                ((tblGarments AS tg
//                INNER JOIN tblSizeways AS sw ON sw.sizewayId = tg.sizewayId1)
//                INNER JOIN tblGarmentSizes AS gs ON gs.StyleID = tg.StyleID)
//                INNER JOIN tblSizes AS sz ON sz.sizeId = gs.sizeId
//            WHERE tg.Tag = True
//            GROUP BY sw.sizeway, sw.sizewayId, sz.sizeLabel, sz.sizeId
//        ) AS X
//        GROUP BY X.GroupName
//        PIVOT ""S"" & X.SeqNum
//        IN (""S1"",""S2"",""S3"",""S4"",""S5"",""S6"",""S7"",""S8"",""S9"",""S10"",
//            ""S11"",""S12"",""S13"",""S14"",""S15"",""S16"",""S17"",""S18"",""S19"",""S20"");
//    ";

//        var connection = _context.CreateERPConnection();
//        return await connection.QueryAsync<tbl_Import_SizesP>(query);
//    }

//    public async Task<long> InsertSizeRowAsync(tbl_Import_SizesP size)
//    {
//        const string insertQuery = @"
//        INSERT INTO tbl_Import_SizesP
//        (PUID, Version, SystemFlag_Active, OwnerUID, GroupName,
//         S1, S2, S3, S4, S5, S6, S7, S8, S9, S10,
//         S11, S12, S13, S14, S15, S16, S17, S18, S19, S20)
//        VALUES
//        (@PUID, @Version, @SystemFlag_Active, @OwnerUID, @GroupName,
//         @S1, @S2, @S3, @S4, @S5, @S6, @S7, @S8, @S9, @S10,
//         @S11, @S12, @S13, @S14, @S15, @S16, @S17, @S18, @S19, @S20);

//        SELECT CAST(SCOPE_IDENTITY() AS bigint);
//    ";

//        using var connection = _context.CreateRMSConnection();

//        var newId = await connection.ExecuteScalarAsync<long>(insertQuery, new
//        {
//            PUID = size.PUID,
//            Version = size.Version ?? 0,
//            SystemFlag_Active = size.SystemFlag_Active ?? 0,
//            OwnerUID = size.OwnerUID ?? 0,

//            GroupName = size.GroupName,

//            size.S1,
//            size.S2,
//            size.S3,
//            size.S4,
//            size.S5,
//            size.S6,
//            size.S7,
//            size.S8,
//            size.S9,
//            size.S10,
//            size.S11,
//            size.S12,
//            size.S13,
//            size.S14,
//            size.S15,
//            size.S16,
//            size.S17,
//            size.S18,
//            size.S19,
//            size.S20
//        });

//        return newId;
//    }

//    public async Task InsertAllSizesFromERP()
//    {
//        var sizes = await GetStyleSizesERP();

//        foreach (var sizeRow in sizes)
//        {
//            await InsertSizeRowAsync(sizeRow);
//        }
//    }

//    #endregion


//    #region Styles

//    public async Task<IEnumerable<tbl_Import_Styles>> GetStylesERP()
//    {
//        const string query = @"
//        SELECT
//            tg.StyleID,
//            tg.Stylenumber AS Code,
//            tg.Garment AS Desc1,
//            gl.Label AS Brand,
//            sw.sizeway AS SizePGroupName,
//            s.season AS Season,
//            gd.categoryDescription AS Department,
//            gc.categoryDescription AS Class,
//            s.season AS SubClass
//        FROM 
//            ((((tblGarments AS tg
//            INNER JOIN tblGarmentLabels AS gl 
//                ON gl.LabelId = tg.LabelId)
//            INNER JOIN tblSizeways AS sw 
//                ON sw.sizewayId = tg.sizewayId1)
//            INNER JOIN tblSeason AS s 
//                ON s.seasonId = tg.seasonId)
//            INNER JOIN tblGarmentCategories AS gc 
//                ON gc.categoryId = tg.categoryId)
//            INNER JOIN tblGarmentCategories AS gd 
//                ON gd.categoryId = tg.DepartmentId
//        WHERE 
//            tg.Tag = True;
//    ";

//        var connection = _context.CreateERPConnection();
//        return await connection.QueryAsync<tbl_Import_Styles>(query);
//    }

//    public async Task<long> InsertStyleAsync(tbl_Import_Styles style)
//    {
//        const string insertQuery = @"
//        INSERT INTO tbl_Import_Styles
//        (PUID, Version, SystemFlag_Active, OwnerUID,
//         Code, Desc1, Desc2, Brand, Material,
//         Cost, Markup, Retail, MSRP, WholesalePrice,
//         SupplierCode, SizePGroupName, Season, Department, Class, Subclass,
//         SizeSGroupName, ColorGroupName, SupplierName, Weight, Size2_Caption, WebProduct)
//        VALUES
//        (@PUID, @Version, @SystemFlag_Active, @OwnerUID,
//         @Code, @Desc1, @Desc2, @Brand, @Material,
//         @Cost, @Markup, @Retail, @MSRP, @WholesalePrice,
//         @SupplierCode, @SizePGroupName, @Season, @Department, @Class, @Subclass,
//         @SizeSGroupName, @ColorGroupName, @SupplierName, @Weight, @Size2_Caption, @WebProduct);

//        SELECT CAST(SCOPE_IDENTITY() as bigint);
//    ";

//        using var connection = _context.CreateRMSConnection();

//        var newId = await connection.ExecuteScalarAsync<long>(insertQuery, new
//        {
//            PUID = style.PUID,
//            Version = style.Version ?? 0,
//            SystemFlag_Active = style.SystemFlag_Active ?? 0,
//            OwnerUID = style.OwnerUID ?? 0,

//            style.Code,
//            style.Desc1,
//            style.Desc2,
//            style.Brand,
//            style.Material,

//            style.Cost,
//            style.Markup,
//            style.Retail,
//            style.MSRP,
//            style.WholesalePrice,

//            style.SupplierCode,
//            style.SizePGroupName,
//            style.Season,
//            style.Department,
//            style.Class,
//            Subclass = style.Subclass,

//            style.SizeSGroupName,
//            style.ColorGroupName,
//            style.SupplierName,
//            style.Weight,
//            Size2_Caption = style.Size2_Caption,
//            style.WebProduct
//        });

//        return newId;
//    }

//    public async Task InsertAllStylesFromERP()
//    {
//        var styles = await GetStylesERP();

//        foreach (var style in styles)
//        {
//            await InsertStyleAsync(style);
//        }
//    }


//    #endregion





//}




////////
//// </summary> 
///        //private async void BtnTransfer_Click(object sender, RoutedEventArgs e)
//{
//    btnTransfer.IsEnabled = false;
//    btnExit.IsEnabled = false;

//    ProgressSection.Visibility = Visibility.Visible;
//    transferProgressBar.Value = 0;
//    progressStatusText.Text = "Transferring...";

//    bool transferSuccess = false;

//    try
//    {
//        // ==========================
//        // STYLE TRANSFER
//        // ==========================
//        if (rbStyles.IsChecked == true)
//        {
//            if (rbTaggedStyles.IsChecked == true)
//            {
//                transferSuccess = await _productRepo.TransferTagedStyleERPtoRMS();
//            }
//            else if (rbAllStyles.IsChecked == true)
//            {
//                transferSuccess = await _productRepo.TransferTagedStyleERPtoRMS();
//            }
//            else if (rbUntaggedStyles.IsChecked == true)
//            {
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
//                string costPrice = "Sales Order Price"; // based on your UI

//                if (string.IsNullOrEmpty(issueLocation) ||
//                    string.IsNullOrEmpty(receivingLocation) ||
//                    string.IsNullOrEmpty(retailPrice))
//                {
//                    MessageBox.Show(
//                        "Please select Issue Location, Receiving Location, and Retail Price.",
//                        "Validation Error",
//                        MessageBoxButton.OK,
//                        MessageBoxImage.Warning);
//                    return;
//                }

//                transferSuccess = await _productRepo
//                    .TransferTagedInvoiceERPtoRMS(
//                        issueLocation,
//                        receivingLocation,
//                        retailPrice,
//                        costPrice
//                    );
//            }

//            // --------------------------
//            // SALES ORDER TRANSFER
//            // --------------------------
//            else if (rbSalesOrders.IsChecked == true)
//            {
//                MessageBox.Show("Sales Order transfer is not implemented yet.");
//            }
//        }

//        // ==========================
//        // PROGRESS (after transfer)
//        // ==========================
//        if (transferSuccess)
//        {
//            for (int i = 0; i <= 100; i++)
//            {
//                transferProgressBar.Value = i;
//                await Task.Delay(10);
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        MessageBox.Show($"Transfer failed: {ex.Message}", "Error",
//            MessageBoxButton.OK, MessageBoxImage.Error);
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

//    try
//    {
//        // --- STYLE TRANSFER ---
//        if (rbStyles.IsChecked == true)
//        {
//            // Only Tagged Styles
//            if (rbTaggedStyles.IsChecked == true)
//            {
//                transferSuccess = await _productRepo.TransferTagedStyleERPtoRMS();
//            }

//            // All Styles (Optional future use)
//            else if (rbAllStyles.IsChecked == true)
//            {
//                transferSuccess = await _productRepo.TransferTagedStyleERPtoRMS();
//            }

//            // Untagged Not Implemented
//            else if (rbUntaggedStyles.IsChecked == true)
//            {
//                MessageBox.Show("Untagged Styles transfer is not implemented yet.");
//            }
//        }

//        // Fake progress animation AFTER transfer completes
//        if (transferSuccess)
//        {
//            for (int i = 0; i <= 100; i++)
//            {
//                transferProgressBar.Value = i;
//                await Task.Delay(10);
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        MessageBox.Show($"Transfer failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
//    }

//    ProgressSection.Visibility = Visibility.Collapsed;
//    btnTransfer.IsEnabled = true;
//    btnExit.IsEnabled = true;

//    if (transferSuccess)
//        MessageBox.Show("Tagged Styles transferred successfully!", "Success");
//    else
//        MessageBox.Show("Transfer failed. Please check logs.", "Error");
//}