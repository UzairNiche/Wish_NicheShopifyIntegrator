using Dapper;
using NicheMuhanCoporateApi;
using NicheTranferUtility.Models;
using NicheTranferUtility;

public class GetStyleERPDataServ
{
    private readonly DapperHelper _context;

    public GetStyleERPDataServ(DapperHelper dapperHelper)
    {
        _context = dapperHelper;
    }

    private static string GetTagWhereClause(StyleTransferFilter filter)
    {
        return filter switch
        {
            StyleTransferFilter.Tagged => "WHERE tg.Tag = True",
            StyleTransferFilter.Untagged => "WHERE tg.Tag = False",
            StyleTransferFilter.All => "",
            _ => ""
        };
    }

    #region Style_Season

    // 🔹 original (Tagged only – keep)
    public async Task<tbl_Import_Seasons?> GetStyleSeasonERP()
    {
        const string query = @"
            SELECT TOP 1
                s.season AS Code,
                s.description AS Description
            FROM tblGarments tg
            INNER JOIN tblSeason s ON s.seasonId = tg.seasonId
            WHERE tg.Tag = True
            ORDER BY s.seasonId;
        ";

        using var connection = _context.CreateERPConnection();
        return await connection.QueryFirstOrDefaultAsync<tbl_Import_Seasons>(query);
    }

    // 🔹 overload (ONLY WHERE changed)
    public async Task<tbl_Import_Seasons?> GetStyleSeasonERP(StyleTransferFilter filter)
    {
        var whereClause = GetTagWhereClause(filter);

        var query = $@"
            SELECT TOP 1
                s.season AS Code,
                s.description AS Description
            FROM tblGarments tg
            INNER JOIN tblSeason s ON s.seasonId = tg.seasonId
            {whereClause}
            ORDER BY s.seasonId;
        ";

        using var connection = _context.CreateERPConnection();
        return await connection.QueryFirstOrDefaultAsync<tbl_Import_Seasons>(query);
    }

    private async Task<bool> SeasonExistsAsync(string code)
    {
        const string query = "SELECT 1 FROM tbl_Import_Seasons WHERE Code = @Code;";
        using var connection = _context.CreateRMSConnection();
        return await connection.QueryFirstOrDefaultAsync<int?>(query, new { Code = code }) != null;
    }

    public async Task ImportSeasonFromERP(StyleTransferFilter filter)
    {
        var season = await GetStyleSeasonERP(filter);
        if (season == null || string.IsNullOrWhiteSpace(season.Code)) return;

        if (!await SeasonExistsAsync(season.Code))
            await InsertSeasonAsync(season);
    }

    public async Task<long> InsertSeasonAsync(tbl_Import_Seasons season)
    {
        const string query = @"
            INSERT INTO tbl_Import_Seasons
            (PUID, Version, SystemFlag_Active, OwnerUID, Code, Description)
            VALUES (0,0,0,0,@Code,@Description);
            SELECT CAST(SCOPE_IDENTITY() AS bigint);
        ";

        using var connection = _context.CreateRMSConnection();
        return await connection.ExecuteScalarAsync<long>(query, season);
    }

    #endregion

    #region Style_Color

    public async Task<IEnumerable<tbl_Import_Colors>> GetStyleColorsERP(
        StyleTransferFilter filter)
    {
        var whereClause = GetTagWhereClause(filter);

        var query = $@"
            SELECT DISTINCT
                tg.StyleID,
                tg.StyleNumber,
                gs.colourwayid,
                cl.colour AS ColorCode,
                cl.colour AS ColorDesc
            FROM 
                ((tblGarments AS tg 
                INNER JOIN tblGarmentSizes AS gs ON gs.styleId = tg.styleId)
                INNER JOIN tblColours AS cl ON cl.colourId = gs.colourwayid)
            {whereClause};
        ";

        using var connection = _context.CreateERPConnection();
        return await connection.QueryAsync<tbl_Import_Colors>(query);
    }

    private async Task<bool> ColorExistsAsync(string colorCode)
    {
        const string query = "SELECT 1 FROM tbl_Import_Colors WHERE ColorCode = @ColorCode;";
        using var connection = _context.CreateRMSConnection();
        return await connection.QueryFirstOrDefaultAsync<int?>(query, new { ColorCode = colorCode }) != null;
    }

    public async Task<long> InsertColorAsync(tbl_Import_Colors color)
    {
        const string query = @"
            INSERT INTO tbl_Import_Colors
            (PUID, Version, SystemFlag_Active, OwnerUID, GroupName, ColorCode, ColorDesc)
            VALUES (0,0,0,0,'GarmentColours',@ColorCode,@ColorDesc);
            SELECT CAST(SCOPE_IDENTITY() AS bigint);
        ";

        using var connection = _context.CreateRMSConnection();
        return await connection.ExecuteScalarAsync<long>(query, color);
    }

    public async Task InsertAllColorsFromERP(StyleTransferFilter filter)
    {
        var colors = await GetStyleColorsERP(filter);

        foreach (var color in colors)
        {
            if (!await ColorExistsAsync(color.ColorCode))
                await InsertColorAsync(color);
        }
    }

    #endregion

    #region Style_Size

    public async Task<IEnumerable<tbl_Import_SizesP>> GetStyleSizesERP(
        StyleTransferFilter filter)
    {
        var whereClause = GetTagWhereClause(filter);

        var query = $@"
            TRANSFORM FIRST(X.sizeLabel) AS SizeValue
            SELECT X.GroupName
            FROM
            (
                SELECT 
                    sw.sizeway AS GroupName,
                    sw.sizewayId,
                    sz.sizeLabel,
                    sz.sizeId,
                    (
                        SELECT COUNT(*)
                        FROM tblSizes AS s2
                        WHERE s2.sizeId < sz.sizeId
                          AND EXISTS (
                              SELECT 1
                              FROM tblGarmentSizes AS gs2
                              INNER JOIN tblGarments AS tg2 ON tg2.StyleID = gs2.StyleID
                              WHERE gs2.sizeId = s2.sizeId
                                AND tg2.sizewayId1 = sw.sizewayId
                          )
                    ) + 1 AS SeqNum
                FROM
                    ((tblGarments AS tg
                    INNER JOIN tblSizeways AS sw ON sw.sizewayId = tg.sizewayId1)
                    INNER JOIN tblGarmentSizes AS gs ON gs.StyleID = tg.StyleID)
                    INNER JOIN tblSizes AS sz ON sz.sizeId = gs.sizeId
                {whereClause}
                GROUP BY sw.sizeway, sw.sizewayId, sz.sizeLabel, sz.sizeId
            ) AS X
            GROUP BY X.GroupName
            PIVOT ""S"" & X.SeqNum
            IN (""S1"",""S2"",""S3"",""S4"",""S5"",""S6"",""S7"",""S8"",""S9"",""S10"",
                ""S11"",""S12"",""S13"",""S14"",""S15"",""S16"",""S17"",""S18"",""S19"",""S20"");
        ";

        using var connection = _context.CreateERPConnection();
        return await connection.QueryAsync<tbl_Import_SizesP>(query);
    }

    public async Task InsertAllSizesFromERP(StyleTransferFilter filter)
    {
        var sizes = await GetStyleSizesERP(filter);

        foreach (var size in sizes)
        {
            size.GroupName = size.GroupName?.Trim().ToLower();
            await InsertSizeRowIfNotExistsAsync(size);
        }
    }

    public async Task InsertSizeRowIfNotExistsAsync(tbl_Import_SizesP size)
    {
        const string query = @"
            INSERT INTO tbl_Import_SizesP
            (
                PUID, Version, SystemFlag_Active, OwnerUID,
                GroupName,
                S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,
                S11,S12,S13,S14,S15,S16,S17,S18,S19,S20
            )
            SELECT
                0,0,0,0,
                @GroupName,
                @S1,@S2,@S3,@S4,@S5,@S6,@S7,@S8,@S9,@S10,
                @S11,@S12,@S13,@S14,@S15,@S16,@S17,@S18,@S19,@S20
            WHERE NOT EXISTS
            (
                SELECT 1 FROM tbl_Import_SizesP WHERE GroupName=@GroupName
            );
        ";

        using var connection = _context.CreateRMSConnection();
        await connection.ExecuteAsync(query, size);
    }

    #endregion

    #region Styles

    public async Task<IEnumerable<tbl_Import_Styles>> GetStylesERP(
        StyleTransferFilter filter)
    {
        var whereClause = GetTagWhereClause(filter);

        var query = $@"
            SELECT
                tg.StyleID,
                tg.Stylenumber AS Code,
                tg.Garment AS Desc1,
                gl.Label AS Brand,
                sw.sizeway AS SizePGroupName,
                s.season AS Season,
                gd.categoryDescription AS Department,
                gc.categoryDescription AS Class,
                s.season AS SubClass
            FROM 
                ((((tblGarments AS tg
                INNER JOIN tblGarmentLabels AS gl ON gl.LabelId = tg.LabelId)
                INNER JOIN tblSizeways AS sw ON sw.sizewayId = tg.sizewayId1)
                INNER JOIN tblSeason AS s ON s.seasonId = tg.seasonId)
                INNER JOIN tblGarmentCategories AS gc ON gc.categoryId = tg.categoryId)
                INNER JOIN tblGarmentCategories AS gd ON gd.categoryId = tg.DepartmentId
            {whereClause};
        ";

        using var connection = _context.CreateERPConnection();
        return await connection.QueryAsync<tbl_Import_Styles>(query);
    }

    public async Task InsertAllStylesFromERP(StyleTransferFilter filter)
    {
        var styles = await GetStylesERP(filter);

        foreach (var style in styles)
        {
            style.Code = style.Code?.Trim().ToLower();
            await InsertStyleIfNotExistsAsync(style);
        }
    }

    public async Task InsertStyleIfNotExistsAsync(tbl_Import_Styles style)
    {
        const string query = @"
            INSERT INTO tbl_Import_Styles
            (
                PUID, Version, SystemFlag_Active, OwnerUID,
                Code, Desc1, Desc2, Brand, Material,
                Cost, Markup, Retail, MSRP, WholesalePrice,
                SupplierCode, SizePGroupName, Season, Department, Class, Subclass,
                SizeSGroupName, ColorGroupName, SupplierName, Weight, Size2_Caption, WebProduct
            )
            SELECT
                0,0,0,0,
                @Code, @Desc1, @Desc2, @Brand, @Material,
                @Cost, @Markup, @Retail, @MSRP, @WholesalePrice,
                @SupplierCode, @SizePGroupName, @Season, @Department, @Class, @Subclass,
                @SizeSGroupName, @ColorGroupName, @SupplierName, @Weight, @Size2_Caption, @WebProduct
            WHERE NOT EXISTS
            (
                SELECT 1 FROM tbl_Import_Styles
                WHERE Code=@Code
                AND ISNULL(WebProduct,'') = ISNULL(@WebProduct,'')
            );
        ";

        using var connection = _context.CreateRMSConnection();
        await connection.ExecuteAsync(query, new
        {
            style.Code,
            style.Desc1,
            style.Desc2,
            style.Brand,
            style.Material,
            style.Cost,
            style.Markup,
            style.Retail,
            style.MSRP,
            style.WholesalePrice,
            style.SupplierCode,
            style.SizePGroupName,
            style.Season,
            style.Department,
            style.Class,
            Subclass = style.Subclass,
            style.SizeSGroupName,
            ColorGroupName = "GarmentColours",
            style.SupplierName,
            style.Weight,
            Size2_Caption = style.Size2_Caption,
            WebProduct = style.WebProduct
        });
    }

    #endregion

    #region StyleItems

    public async Task<IEnumerable<tbl_Import_Products>> GetStylesItemERP(
        StyleTransferFilter filter)
    {
        var whereClause = GetTagWhereClause(filter);

        var query = $@"
        SELECT DISTINCT
            0 as uid,
            0 as PUID,
            0 AS VERSION,
            0 AS [SystemFlag_Active],
            0 AS [OwnerUID],
            tg.Stylenumber as StyleCode,
            tg.garment as Desc1,
            ''  AS [SizePGroupName],
            s.SizeLabel as SizePCode,
            '' AS [ColorGroupName],
            cl.colour AS ColorCode,
            'Yeronga School' AS [SupplierCode],
            ''  AS [SupplierName],
            gd.categoryDescription as Department,
            tgc.tOTALcOST1 AS COST,
            TGC.wHOLESALEpRICE1 AS RETAIL,
            gs.Barcode as UPC,
            gs.Barcode as PLU,
            '' AS [SizeSGroupName],
            '' as SIIZESCODE,
            gl.Label AS BRAND,
            gc.categoryDescription AS [Class],
            'Default' AS [SubClass],
            tblSeason.season as SeasonCode,
            TGC.wHOLESALEpRICE1 AS MSRP,
            0 AS MARKUP,
            0 AS QTY1,
            '' AS DESC2,
            0 AS WEIGHT
        FROM
            (((((((
            tblGarmentSizes as gs
            inner join tblGarments as tg on tg.StyleID = gs.styleId)
            inner join tblColours cl on cl.colourId = gs.colourwayid)
            inner join tblSizes as s on s.SizeId = gs.sizeID)
            inner join tblGarmentCategories as gd on gd.CategoryId = tg.DepartmentId)
            inner join tblGarmentLabels gl on gl.LabelId = tg.LabelId)
            inner join tblSeason on tblSeason.SeasonID = tg.SeasonID)
            inner join tblGarmentCategories as gc on gc.CategoryId = tg.CategoryId)
            inner join TBLGARMENTCOLOURS as TGC on TGC.STYLEID = TG.STYLEID
        {whereClause};
        ";

        using var connection = _context.CreateERPConnection();
        return await connection.QueryAsync<tbl_Import_Products>(query);
    }

    public async Task TransferStyleItemsAsync(StyleTransferFilter filter)
    {
        var styleItems = (await GetStylesItemERP(filter)).ToList();
        if (!styleItems.Any()) return;

        foreach (var item in styleItems)
        {
            item.StyleCode = item.StyleCode?.Trim().ToLower();
            item.ColorGroupName = "GarmentColours";
        }

        await InsertStyleItemsAsync(styleItems);
    }

    public async Task InsertStyleItemsAsync(IEnumerable<tbl_Import_Products> items)
    {
        const string insertSql = @"
            INSERT INTO tbl_Import_Products
            (
                PUID, Version, SystemFlag_Active, OwnerUID,
                StyleCode, Desc1, SizePGroupName, SizePCode,
                ColorGroupName, ColorCode, SupplierCode, SupplierName,
                Department, Cost, Retail, UPC, PLU,
                SizeSGroupName, SizeSCode, Brand, Class, SubClass,
                SeasonCode, MSRP, Markup, Qty, Desc2, Weight
            )
            SELECT
                @PUID, @Version, @SystemFlag_Active, @OwnerUID,
                @StyleCode, @Desc1, @SizePGroupName, @SizePCode,
                @ColorGroupName, @ColorCode, @SupplierCode, @SupplierName,
                @Department, @Cost, @Retail, @UPC, @PLU,
                @SizeSGroupName, @SizeSCode, @Brand, @Class, @SubClass,
                @SeasonCode, @MSRP, @Markup, @Qty, @Desc2, @Weight
            WHERE NOT EXISTS
            (
                SELECT 1 FROM tbl_Import_Products
                WHERE StyleCode=@StyleCode
                  AND SizePCode=@SizePCode
                  AND ColorCode=@ColorCode
                  AND ISNULL(UPC,'') = ISNULL(@UPC,'')
            );
        ";

        using var connection = _context.CreateRMSConnection();
        foreach (var item in items)
            await connection.ExecuteAsync(insertSql, item);
    }

    #endregion
}


//using Dapper;
//using NicheMuhanCoporateApi;
//using NicheTranferUtility.Models;
//using NicheTranferUtility;

//public class GetStyleERPDataServ 
//{
//    private readonly DapperHelper _context;

//    public GetStyleERPDataServ(DapperHelper dapperHelper)
//    {
//        _context = dapperHelper;
//    }

//    private static string GetTagWhereClause(StyleTransferFilter filter)
//    {
//        return filter switch
//        {
//            StyleTransferFilter.Tagged => "WHERE tg.Tag = True",
//            StyleTransferFilter.Untagged => "WHERE tg.Tag = False",
//            StyleTransferFilter.All => "",
//            _ => ""
//        };
//    }

//    #region Truncate tables
//    // ❗ Used ONLY when you explicitly want to clear transactional tables
//    // ❗ NOT called after insert
//    public async Task TruncateImportTablesAsync()
//    {
//        const string sql = @"
//            TRUNCATE TABLE tbl_Import_Colors;
//            TRUNCATE TABLE tbl_Import_SizesP;
//            TRUNCATE TABLE tbl_Import_Styles;
//        ";

//        using var connection = _context.CreateRMSConnection();
//        await connection.ExecuteAsync(sql);
//    }
//    #endregion

//    #region Style_Season

//    // ✅ ERP QUERY UNCHANGED (MS Access)
//    public async Task<tbl_Import_Seasons?> GetStyleSeasonERP( )
//    {

//       // var whereClause = GetTagWhereClause(filter);

//        const string query = @"
//            SELECT TOP 1
//                s.season AS Code,
//                s.description AS Description
//            FROM tblGarments tg
//            INNER JOIN tblSeason s ON s.seasonId = tg.seasonId
//            WHERE tg.Tag = True
//            ORDER BY s.seasonId;
//        ";

//        using var connection = _context.CreateERPConnection();
//        return await connection.QueryFirstOrDefaultAsync<tbl_Import_Seasons>(query);
//    }

//    // 🔐 Prevent duplicate season insert
//    private async Task<bool> SeasonExistsAsync(string code)
//    {
//        const string query = @"
//            SELECT 1 FROM tbl_Import_Seasons WHERE Code = @Code;
//        ";

//        using var connection = _context.CreateRMSConnection();
//        return await connection.QueryFirstOrDefaultAsync<int?>(query, new { Code = code }) != null;
//    }

//    public async Task<long> InsertSeasonAsync(tbl_Import_Seasons season)
//    {
//        const string query = @"
//            INSERT INTO tbl_Import_Seasons
//            (PUID, Version, SystemFlag_Active, OwnerUID, Code, Description)
//            VALUES
//            (@PUID, @Version, @SystemFlag_Active, @OwnerUID, @Code, @Description);
//            SELECT CAST(SCOPE_IDENTITY() AS bigint);
//        ";

//        using var connection = _context.CreateRMSConnection();
//        // return await connection.ExecuteScalarAsync<long>(query, season);
//        return await connection.ExecuteScalarAsync<long>(query, new
//        {
//            PUID = 0,
//            Version = 0,
//            SystemFlag_Active = 0,
//            OwnerUID = 0,
//            Code = season.Code,
//            Description = season.Description
//        });
//    }

//    // ✅ SAFE & IDEMPOTENT
//    public async Task ImportSeasonFromERP()
//    {
//        var season = await GetStyleSeasonERP();

//        if (season == null || string.IsNullOrWhiteSpace(season.Code))
//            return;

//        if (!await SeasonExistsAsync(season.Code))
//        {
//            await InsertSeasonAsync(season);
//        }
//    }



//    #endregion

//    #region Style_Color

//    // ✅ ERP QUERY UNCHANGED
//    public async Task<IEnumerable<tbl_Import_Colors>> GetStyleColorsERP()
//    {
//        const string query = @"
//            SELECT DISTINCT
//                tg.StyleID,
//                tg.StyleNumber,
//                gs.colourwayid,
//                cl.colour AS ColorCode,
//                cl.colour AS ColorDesc
//            FROM 
//                ((tblGarments AS tg 
//                INNER JOIN tblGarmentSizes AS gs ON gs.styleId = tg.styleId)
//                INNER JOIN tblColours AS cl ON cl.colourId = gs.colourwayid)
//            WHERE tg.Tag = True;
//        ";

//        using var connection = _context.CreateERPConnection();
//        return await connection.QueryAsync<tbl_Import_Colors>(query);
//    }

//    private async Task<bool> ColorExistsAsync(string colorCode)
//    {
//        const string query = @"SELECT 1 FROM tbl_Import_Colors WHERE ColorCode = @ColorCode;";
//        using var connection = _context.CreateRMSConnection();
//        return await connection.QueryFirstOrDefaultAsync<int?>(query, new { ColorCode = colorCode }) != null;
//    }

//    public async Task<long> InsertColorAsync(tbl_Import_Colors color)
//    {
//        const string query = @"
//            INSERT INTO tbl_Import_Colors
//            (PUID, Version, SystemFlag_Active, OwnerUID, GroupName, ColorCode, ColorDesc)
//            VALUES
//            (@PUID, @Version, @SystemFlag_Active, @OwnerUID, @GroupName, @ColorCode, @ColorDesc);
//            SELECT CAST(SCOPE_IDENTITY() AS bigint);
//        ";

//        using var connection = _context.CreateRMSConnection();
//        // return await connection.ExecuteScalarAsync<long>(query, color);
//        var newId = await connection.ExecuteScalarAsync<long>(query, new
//        {
//            PUID = 0,                    // optional
//            Version = 0,
//            SystemFlag_Active = 0,
//            OwnerUID = 0,

//            GroupName = "GarmentColours",          // can be NULL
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
//            if (!await ColorExistsAsync(color.ColorCode))
//            {
//                await InsertColorAsync(color);
//            }
//        }
//    }

//    #endregion

//    #region Style_Size
//    // ✅ ERP QUERY UNCHANGED (TRANSFORM QUERY)
//    public async Task<IEnumerable<tbl_Import_SizesP>> GetStyleSizesERP()
//    {
//        const string query = @"
//            TRANSFORM FIRST(X.sizeLabel) AS SizeValue
//            SELECT X.GroupName
//            FROM
//            (
//                SELECT 
//                    sw.sizeway AS GroupName,
//                    sw.sizewayId,
//                    sz.sizeLabel,
//                    sz.sizeId,
//                    (
//                        SELECT COUNT(*)
//                        FROM tblSizes AS s2
//                        WHERE s2.sizeId < sz.sizeId
//                          AND EXISTS (
//                              SELECT 1
//                              FROM tblGarmentSizes AS gs2
//                              INNER JOIN tblGarments AS tg2 ON tg2.StyleID = gs2.StyleID
//                              WHERE gs2.sizeId = s2.sizeId
//                                AND tg2.sizewayId1 = sw.sizewayId
//                          )
//                    ) + 1 AS SeqNum
//                FROM
//                    ((tblGarments AS tg
//                    INNER JOIN tblSizeways AS sw ON sw.sizewayId = tg.sizewayId1)
//                    INNER JOIN tblGarmentSizes AS gs ON gs.StyleID = tg.StyleID)
//                    INNER JOIN tblSizes AS sz ON sz.sizeId = gs.sizeId
//                WHERE tg.Tag = True
//                GROUP BY sw.sizeway, sw.sizewayId, sz.sizeLabel, sz.sizeId
//            ) AS X
//            GROUP BY X.GroupName
//            PIVOT ""S"" & X.SeqNum
//            IN (""S1"",""S2"",""S3"",""S4"",""S5"",""S6"",""S7"",""S8"",""S9"",""S10"",
//                ""S11"",""S12"",""S13"",""S14"",""S15"",""S16"",""S17"",""S18"",""S19"",""S20"");
//        ";

//        using var connection = _context.CreateERPConnection();
//        return await connection.QueryAsync<tbl_Import_SizesP>(query);
//    }

//    private async Task<bool> SizeGroupExistsAsync(string groupName)
//    {
//        const string query = @"SELECT 1 FROM tbl_Import_SizesP WHERE GroupName = @GroupName;";
//        using var connection = _context.CreateRMSConnection();
//        return await connection.QueryFirstOrDefaultAsync<int?>(query, new { GroupName = groupName }) != null;
//    }


//    public async Task InsertSizeRowIfNotExistsAsync(tbl_Import_SizesP size)
//    {
//        const string query = @"
//        INSERT INTO tbl_Import_SizesP
//        (
//            PUID, Version, SystemFlag_Active, OwnerUID,
//            GroupName,
//            S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,
//            S11,S12,S13,S14,S15,S16,S17,S18,S19,S20
//        )
//        SELECT
//            0, 0, 0, 0,
//            @GroupName,
//            @S1,@S2,@S3,@S4,@S5,@S6,@S7,@S8,@S9,@S10,
//            @S11,@S12,@S13,@S14,@S15,@S16,@S17,@S18,@S19,@S20
//        WHERE NOT EXISTS
//        (
//            SELECT 1
//            FROM tbl_Import_SizesP
//            WHERE GroupName = @GroupName
//        );
//    ";

//        using var connection = _context.CreateRMSConnection();
//        await connection.ExecuteAsync(query, size);
//    }

//    public async Task InsertAllSizesFromERP()
//    {
//        var sizes = await GetStyleSizesERP();

//        foreach (var size in sizes)
//        {
//            // normalize (important for safety)
//            size.GroupName = size.GroupName?.Trim().ToLower();

//            await InsertSizeRowIfNotExistsAsync(size);
//        }
//    }

//    #endregion

//    #region Styles

//    // ✅ ERP QUERY UNCHANGED
//    public async Task<IEnumerable<tbl_Import_Styles>> GetStylesERP()
//    {
//        const string query = @"
//            SELECT
//                tg.StyleID,
//                tg.Stylenumber AS Code,
//                tg.Garment AS Desc1,
//                gl.Label AS Brand,
//                sw.sizeway AS SizePGroupName,
//                s.season AS Season,
//                gd.categoryDescription AS Department,
//                gc.categoryDescription AS Class,
//                s.season AS SubClass
//            FROM 
//                ((((tblGarments AS tg
//                INNER JOIN tblGarmentLabels AS gl ON gl.LabelId = tg.LabelId)
//                INNER JOIN tblSizeways AS sw ON sw.sizewayId = tg.sizewayId1)
//                INNER JOIN tblSeason AS s ON s.seasonId = tg.seasonId)
//                INNER JOIN tblGarmentCategories AS gc ON gc.categoryId = tg.categoryId)
//                INNER JOIN tblGarmentCategories AS gd ON gd.categoryId = tg.DepartmentId
//            WHERE tg.Tag = True;
//        ";

//        using var connection = _context.CreateERPConnection();
//        return await connection.QueryAsync<tbl_Import_Styles>(query);
//    }

//    public async Task InsertStyleIfNotExistsAsync(tbl_Import_Styles style)
//    {
//        const string query = @"
//        INSERT INTO tbl_Import_Styles
//        (
//            PUID, Version, SystemFlag_Active, OwnerUID,
//            Code, Desc1, Desc2, Brand, Material,
//            Cost, Markup, Retail, MSRP, WholesalePrice,
//            SupplierCode, SizePGroupName, Season, Department, Class, Subclass,
//            SizeSGroupName, ColorGroupName, SupplierName, Weight, Size2_Caption, WebProduct
//        )
//        SELECT
//            0, 0, 0, 0,
//            @Code, @Desc1, @Desc2, @Brand, @Material,
//            @Cost, @Markup, @Retail, @MSRP, @WholesalePrice,
//            @SupplierCode, @SizePGroupName, @Season, @Department, @Class, @Subclass,
//            @SizeSGroupName, @ColorGroupName, @SupplierName, @Weight, @Size2_Caption, @WebProduct
//        WHERE NOT EXISTS
//        (
//            SELECT 1
//            FROM tbl_Import_Styles
//            WHERE Code = @Code
//              AND ISNULL(WebProduct, '') = ISNULL(@WebProduct, '')
//        );
//    ";

//        using var connection = _context.CreateRMSConnection();
//        await connection.ExecuteAsync(query, new
//        {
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
//            ColorGroupName = "GarmentColours",
//            style.SupplierName,
//            style.Weight,
//            Size2_Caption = style.Size2_Caption,
//            WebProduct = style.WebProduct
//        });
//    }

//    public async Task InsertAllStylesFromERP()
//    {
//        var styles = await GetStylesERP();

//        foreach (var style in styles)
//        {
//            // normalize for safety
//            style.Code = style.Code?.Trim().ToLower();

//            await InsertStyleIfNotExistsAsync(style);
//        }
//    }


//    //private async Task<bool> StyleExistsAsync(string code)
//    //{
//    //    const string query = @"SELECT 1 FROM tbl_Import_Styles WHERE Code = @Code;";
//    //    using var connection = _context.CreateRMSConnection();
//    //    return await connection.QueryFirstOrDefaultAsync<int?>(query, new { Code = code }) != null;
//    //}

//    //public async Task<long> InsertStyleAsync(tbl_Import_Styles style)
//    //{
//    //    const string query = @"
//    //        INSERT INTO tbl_Import_Styles
//    //        (PUID, Version, SystemFlag_Active, OwnerUID,
//    //         Code, Desc1, Desc2, Brand, Material,
//    //         Cost, Markup, Retail, MSRP, WholesalePrice,
//    //         SupplierCode, SizePGroupName, Season, Department, Class, Subclass,
//    //         SizeSGroupName, ColorGroupName, SupplierName, Weight, Size2_Caption, WebProduct)
//    //        VALUES
//    //        (@PUID, @Version, @SystemFlag_Active, @OwnerUID,
//    //         @Code, @Desc1, @Desc2, @Brand, @Material,
//    //         @Cost, @Markup, @Retail, @MSRP, @WholesalePrice,
//    //         @SupplierCode, @SizePGroupName, @Season, @Department, @Class, @Subclass,
//    //         @SizeSGroupName, @ColorGroupName, @SupplierName, @Weight, @Size2_Caption, @WebProduct);
//    //        SELECT CAST(SCOPE_IDENTITY() AS bigint);
//    //    ";

//    //    using var connection = _context.CreateRMSConnection();
//    //    //return await connection.ExecuteScalarAsync<long>(query, style);
//    //    var newId = await connection.ExecuteScalarAsync<long>(query, new
//    //    {
//    //        PUID = 0,
//    //        Version = 0,
//    //        SystemFlag_Active = 0,
//    //        OwnerUID = 0,

//    //        style.Code,
//    //        style.Desc1,
//    //        style.Desc2,
//    //        style.Brand,
//    //        style.Material,

//    //        style.Cost,
//    //        style.Markup,
//    //        style.Retail,
//    //        style.MSRP,
//    //        style.WholesalePrice,

//    //        style.SupplierCode,
//    //        style.SizePGroupName,
//    //        style.Season,
//    //        style.Department,
//    //        style.Class,
//    //        Subclass = style.Subclass,

//    //        style.SizeSGroupName,
//    //        ColorGroupName= "GarmentColours",
//    //        style.SupplierName,
//    //        style.Weight,
//    //        Size2_Caption = style.Size2_Caption,
//    //        style.WebProduct
//    //    });

//    //    return newId;
//    //}

//    //public async Task InsertAllStylesFromERP()
//    //{
//    //    var styles = await GetStylesERP();

//    //    foreach (var style in styles)
//    //    {
//    //        if (!await StyleExistsAsync(style.Code))
//    //        {
//    //            await InsertStyleAsync(style);
//    //        }
//    //    }
//    //}

//    #endregion

//    #region StyleItems - tbl_Import_Products

//    // ==============================
//    // STEP 1: GET FROM ERP (UNCHANGED)
//    // ==============================
//    public async Task<IEnumerable<tbl_Import_Products>> GetStylesItemERP()
//    {
//        const string query = @"
//        select DISTINCT
//            0 as uid,
//            0 as PUID,
//            0 AS VERSION,
//            0 AS [SystemFlag_Active],
//            0 AS [OwnerUID],
//            tg.Stylenumber as StyleCode,
//            tg.garment as Desc1,
//            ''  AS [SizePGroupName],
//            s.SizeLabel as SizePCode,
//            '' AS [ColorGroupName],
//            cl.colour AS ColorCode,
//            'Yeronga School' AS [SupplierCode],
//            ''  AS [SupplierName],
//            gd.categoryDescription as Department,
//            tgc.tOTALcOST1 AS COST,
//            TGC.wHOLESALEpRICE1 AS RETAIL,
//            gs.Barcode as UPC,
//            gs.Barcode as PLU,
//            '' AS [SizeSGroupName],
//            '' as SIIZESCODE,
//            gl.Label AS BRAND,
//            gc.categoryDescription AS [Class],
//            'Default' AS [SubClass],
//            tblSeason.season as SeasonCode,
//            TGC.wHOLESALEpRICE1 AS MSRP,
//            0 AS MARKUP,
//            0 AS QTY1,
//            '' AS DESC2,
//            0 AS WEIGHT
//        FROM
//            (((((((
//            tblGarmentSizes as gs
//            inner join tblGarments as tg on tg.StyleID = gs.styleId)
//            inner join tblColours cl on cl.colourId = gs.colourwayid)
//            inner join tblSizes as s on s.SizeId = gs.sizeID)
//            inner join tblGarmentCategories as gd on gd.CategoryId = tg.DepartmentId)
//            inner join tblGarmentLabels gl on gl.LabelId = tg.LabelId)
//            inner join tblSeason on tblSeason.SeasonID = tg.SeasonID)
//            inner join tblGarmentCategories as gc on gc.CategoryId = tg.CategoryId)
//            inner join TBLGARMENTCOLOURS as TGC on TGC.STYLEID = TG.STYLEID
//        WHERE tg.Tag = True;
//    ";

//        using var connection = _context.CreateERPConnection();
//        return await connection.QueryAsync<tbl_Import_Products>(query);
//    }

//    // ==============================
//    // STEP 2: INSERT (SAFE + IDEMPOTENT)
//    // ==============================
//    public async Task InsertStyleItemsAsync(IEnumerable<tbl_Import_Products> items)
//    {
//        const string insertSql = @"
//        INSERT INTO tbl_Import_Products
//        (
//            PUID,
//            Version,
//            SystemFlag_Active,
//            OwnerUID,
//            StyleCode,
//            Desc1,
//            SizePGroupName,
//            SizePCode,
//            ColorGroupName,
//            ColorCode,
//            SupplierCode,
//            SupplierName,
//            Department,
//            Cost,
//            Retail,
//            UPC,
//            PLU,
//            SizeSGroupName,
//            SizeSCode,
//            Brand,
//            Class,
//            SubClass,
//            SeasonCode,
//            MSRP,
//            Markup,
//            Qty,
//            Desc2,
//            Weight
//        )
//        SELECT
//            @PUID,
//            @Version,
//            @SystemFlag_Active,
//            @OwnerUID,
//            @StyleCode,
//            @Desc1,
//            @SizePGroupName,
//            @SizePCode,
//            @ColorGroupName,
//            @ColorCode,
//            @SupplierCode,
//            @SupplierName,
//            @Department,
//            @Cost,
//            @Retail,
//            @UPC,
//            @PLU,
//            @SizeSGroupName,
//            @SizeSCode,
//            @Brand,
//            @Class,
//            @SubClass,
//            @SeasonCode,
//            @MSRP,
//            @Markup,
//            @Qty,
//            @Desc2,
//            @Weight
//        WHERE NOT EXISTS
//        (
//            SELECT 1
//            FROM tbl_Import_Products
//            WHERE StyleCode = @StyleCode
//              AND SizePCode = @SizePCode
//              AND ColorCode = @ColorCode
//              AND ISNULL(UPC,'') = ISNULL(@UPC,'')
//        );
//    ";

//        using var connection = _context.CreateRMSConnection();

//        foreach (var item in items)
//        {
//            await connection.ExecuteAsync(insertSql, item);
//        }
//    }


//    // ==============================
//    // STEP 3: ORCHESTRATOR (MINIMAL FIX)
//    // ==============================
//    public async Task TransferStyleItemsAsync()
//    {
//        var styleItems = (await GetStylesItemERP()).ToList();

//        if (!styleItems.Any())
//            return;

//        // 🔐 Normalize ONLY in C# (NO QUERY CHANGE)
//        foreach (var item in styleItems)
//        {
//            item.StyleCode = item.StyleCode?.Trim().ToLower();
//            item.ColorGroupName = "GarmentColours"; // match colors table
//        }

//        await InsertStyleItemsAsync(styleItems);
//    }

//    #endregion

//}
