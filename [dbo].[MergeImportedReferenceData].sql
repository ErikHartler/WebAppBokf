CREATE OR ALTER PROCEDURE [dbo].[MergeImportedReferenceData]
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        MERGE [Bokforing].[dbo].[Betalsatt] AS target
        USING [BokforingStaging].[dbo].[Betalsatt] AS source
            ON target.[Betalsatt] = source.[Betalsatt]
        WHEN MATCHED THEN
            UPDATE SET
                target.[Beskrivning] = source.[Beskrivning]
        WHEN NOT MATCHED BY TARGET THEN
            INSERT ([Betalsatt], [Beskrivning])
            VALUES (source.[Betalsatt], source.[Beskrivning]);

        MERGE [Bokforing].[dbo].[Enhet] AS target
        USING [BokforingStaging].[dbo].[Enhet] AS source
            ON target.[Enhet] = source.[Enhet]
        WHEN MATCHED THEN
            UPDATE SET
                target.[Beskrivning] = source.[Beskrivning]
        WHEN NOT MATCHED BY TARGET THEN
            INSERT ([Enhet], [Beskrivning])
            VALUES (source.[Enhet], source.[Beskrivning]);

        MERGE [Bokforing].[dbo].[Transaktion] AS target
        USING [BokforingStaging].[dbo].[Transaktion] AS source
            ON target.[Verifikation] = source.[Verifikation]
           AND target.[Radnummer] = source.[Radnummer]
        WHEN MATCHED THEN
            UPDATE SET
                target.[DebetKr] = source.[DebetKr],
                target.[Konto] = source.[Konto],
                target.[Kostnadsbarare] = source.[Kostnadsbarare],
                target.[KreditKr] = source.[KreditKr]
        WHEN NOT MATCHED BY TARGET THEN
            INSERT ([Verifikation], [Radnummer], [DebetKr], [Konto], [Kostnadsbarare], [KreditKr])
            VALUES (source.[Verifikation], source.[Radnummer], source.[DebetKr],
                    source.[Konto], source.[Kostnadsbarare], source.[KreditKr]);

        -- The remaining table merge statements go here, in dependency order.

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;